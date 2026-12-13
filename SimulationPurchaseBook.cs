namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Immutable outcome of one simulated purchase. A successful purchase exposes the canonical
/// ledger receipt that moved the simulated currency. A replay returns both receipts marked
/// as replay; it does not debit, credit, or decrement stock again.
/// </summary>
public sealed record SimulationPurchaseReceipt(
    Guid OperationId,
    CommerceItemId ItemId,
    Guid BuyerAccountId,
    Guid SellerAccountId,
    int Quantity,
    SimulatedAmount UnitPrice,
    SimulatedAmount Total,
    DateTimeOffset OccurredAt,
    bool IsReplay = false)
{
    /// <summary>
    /// Canonical cash-journal receipt for a committed purchase. It is populated before
    /// Purchase returns successfully; null is used only while the operation is staged internally.
    /// </summary>
    public SimulationLedgerReceipt? LedgerReceipt { get; init; }
}

/// <summary>
/// Coordinates one-item simulated purchases across a fictional-currency ledger and private
/// process-local stock. The book owns both the stock mutation and the ledger posting boundary;
/// callers cannot mutate its stock independently. This is not durable or distributed.
/// </summary>
public sealed class SimulationPurchaseBook
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly Dictionary<CommerceItemId, Listing> _listings = new();
    private readonly Dictionary<Guid, (PurchaseFingerprint Fingerprint, SimulationPurchaseReceipt Receipt)> _operations = new();
    private readonly List<SimulationPurchaseReceipt> _history = new();

    public SimulationPurchaseBook(SimulationLedger ledger)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        _ledger = ledger;
    }

    /// <summary>
    /// Registers an item with an opening stock quantity and a typed simulated-currency quote.
    /// The quote, not CommerceItem.Price's legacy three-letter unit code, is the settlement amount.
    /// Buyer and seller accounts must already be registered in the supplied ledger.
    /// </summary>
    public void RegisterListing(
        CommerceItem item,
        Guid sellerAccountId,
        SimulatedAmount unitPrice,
        int openingQuantity)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (sellerAccountId == Guid.Empty)
            throw new ArgumentException("A seller account is required.", nameof(sellerAccountId));
        if (unitPrice.Value <= 0m)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "A purchase price must be positive.");
        if (unitPrice.CurrencyId.Value == Guid.Empty)
            throw new ArgumentException("A simulated currency identity is required.", nameof(unitPrice));
        if (openingQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(openingQuantity));

        _ledger.ValidateAccountOwner(sellerAccountId, item.Seller);

        lock (_sync)
        {
            if (_listings.ContainsKey(item.Id))
                throw new InvalidOperationException($"Item {item.Id.Value} already has a purchase listing.");

            _listings.Add(item.Id, new Listing(item, sellerAccountId, unitPrice, openingQuantity));
        }
    }

    /// <summary>Returns the current process-local available quantity for a registered item.</summary>
    public int GetAvailableQuantity(CommerceItemId itemId)
    {
        lock (_sync)
            return GetListing(itemId).AvailableQuantity;
    }

    /// <summary>Returns a detached snapshot of successful purchase receipts.</summary>
    public IReadOnlyList<SimulationPurchaseReceipt> History
    {
        get
        {
            lock (_sync)
                return Array.AsReadOnly(_history.ToArray());
        }
    }

    /// <summary>
    /// Revalidates stock and commits buyer debit, seller credit, and stock decrement as one
    /// coordinated in-process operation. The returned purchase receipt carries the canonical
    /// ledger receipt. Exact retries replay both receipt layers; conflicting operation-ID reuse fails.
    /// </summary>
    public SimulationPurchaseReceipt Purchase(
        Guid operationId,
        CommerceItemId itemId,
        Guid buyerAccountId,
        int quantity,
        DateTimeOffset occurredAt)
    {
        if (operationId == Guid.Empty)
            throw new ArgumentException("A purchase operation identifier is required.", nameof(operationId));
        if (itemId.Value == Guid.Empty)
            throw new ArgumentException("A commerce item identifier is required.", nameof(itemId));
        if (buyerAccountId == Guid.Empty)
            throw new ArgumentException("A buyer account is required.", nameof(buyerAccountId));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "A purchase quantity must be positive.");

        lock (_sync)
        {
            var listing = GetListing(itemId);
            var fingerprint = new PurchaseFingerprint(itemId, buyerAccountId, quantity, listing.UnitPrice);
            if (_operations.TryGetValue(operationId, out var previous))
            {
                if (previous.Fingerprint != fingerprint)
                    throw new InvalidOperationException(
                        $"Purchase operation identifier {operationId} was already used for a different request.");

                var priorLedgerReceipt = previous.Receipt.LedgerReceipt
                    ?? throw new InvalidOperationException("A completed purchase is missing its ledger receipt.");
                return previous.Receipt with
                {
                    IsReplay = true,
                    LedgerReceipt = priorLedgerReceipt with { IsReplay = true }
                };
            }

            if (buyerAccountId == listing.SellerAccountId)
                throw new InvalidOperationException("A buyer cannot purchase from the same account that receives the sale.");

            if (listing.AvailableQuantity < quantity)
                throw new InvalidOperationException("The listing does not have sufficient available stock.");

            var totalValue = checked(listing.UnitPrice.Value * quantity);
            var total = new SimulatedAmount(totalValue, listing.UnitPrice.CurrencyId);
            var nextQuantity = checked(listing.AvailableQuantity - quantity);
            var receipt = new SimulationPurchaseReceipt(
                operationId, itemId, buyerAccountId, listing.SellerAccountId,
                quantity, listing.UnitPrice, total, occurredAt);

            // A purchase operation owns its ledger operation ID. Reject IDs already consumed
            // elsewhere, and also detect a concurrent external collision at the Post boundary.
            if (_ledger.GetReceipt(operationId) is not null)
                throw new InvalidOperationException(
                    $"Purchase operation identifier {operationId} is already present in the simulation ledger.");

            // Allocate the local operation/history records before the ledger commit. If ledger
            // validation rejects the posting, remove these staged records and leave stock untouched.
            _operations.Add(operationId, (fingerprint, receipt));
            try
            {
                _history.Add(receipt);
                var ledgerReceipt = _ledger.Post(operationId, new[]
                {
                    new SimulationLedgerPosting(buyerAccountId, total.CurrencyId, -total.Value),
                    new SimulationLedgerPosting(listing.SellerAccountId, total.CurrencyId, total.Value)
                }, occurredAt);
                if (ledgerReceipt.IsReplay)
                    throw new InvalidOperationException(
                        "The purchase operation identifier was concurrently consumed by another ledger operation.");

                receipt = receipt with { LedgerReceipt = ledgerReceipt };
                _operations[operationId] = (fingerprint, receipt);
                _history[^1] = receipt;
            }
            catch
            {
                _operations.Remove(operationId);
                if (_history.Count > 0 && _history[^1].OperationId == operationId)
                    _history.RemoveAt(_history.Count - 1);
                throw;
            }

            // All potentially rejecting validation and ledger work has succeeded. The listing
            // is private to this book, so this final assignment cannot race another purchase.
            listing.AvailableQuantity = nextQuantity;
            return receipt;
        }
    }

    private Listing GetListing(CommerceItemId itemId)
    {
        if (itemId.Value == Guid.Empty)
            throw new ArgumentException("A commerce item identifier is required.", nameof(itemId));
        if (!_listings.TryGetValue(itemId, out var listing))
            throw new KeyNotFoundException($"Purchase listing {itemId.Value} is not registered.");
        return listing;
    }

    private sealed class Listing(
        CommerceItem item,
        Guid sellerAccountId,
        SimulatedAmount unitPrice,
        int availableQuantity)
    {
        public CommerceItem Item { get; } = item;
        public Guid SellerAccountId { get; } = sellerAccountId;
        public SimulatedAmount UnitPrice { get; } = unitPrice;
        public int AvailableQuantity { get; set; } = availableQuantity;
    }

    private readonly record struct PurchaseFingerprint(
        CommerceItemId ItemId,
        Guid BuyerAccountId,
        int Quantity,
        SimulatedAmount UnitPrice);
}
