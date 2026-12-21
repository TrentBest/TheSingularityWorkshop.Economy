namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Identifies a host-validated collectible award. SourceRevision pins the source repository
/// snapshot; optional world/entity fields preserve domain-event provenance without storing a
/// visitor-session identifier.
/// </summary>
public sealed record VisitorCollectibleProvenance
{
    public VisitorCollectibleProvenance(
        string awardId,
        string sourceExperienceKey,
        string activityKey,
        string sourceRevision,
        DateTimeOffset awardedAt,
        string? sourceInstanceId = null,
        string? sourceEntityId = null,
        long? sourceWorldRevision = null,
        long? sourceSimulationTick = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(awardId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceExperienceKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(activityKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRevision);

        var normalizedAwardId = awardId.Trim();
        if (normalizedAwardId.Length > 256 || normalizedAwardId.Any(char.IsControl))
            throw new ArgumentException("A collectible award identifier must be at most 256 printable characters.", nameof(awardId));

        var normalizedRevision = sourceRevision.Trim().ToLowerInvariant();
        if (normalizedRevision.Length != 40 || normalizedRevision.Any(character => !Uri.IsHexDigit(character)))
            throw new ArgumentException("The source revision must be a full 40-character Git commit SHA.", nameof(sourceRevision));

        var hasWorldProvenance = sourceInstanceId is not null || sourceEntityId is not null
            || sourceWorldRevision is not null || sourceSimulationTick is not null;
        if (hasWorldProvenance)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceInstanceId);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceEntityId);
            if (sourceWorldRevision is null || sourceSimulationTick is null)
                throw new ArgumentException("World provenance requires both a world revision and simulation tick.");
            if (sourceWorldRevision < 0 || sourceSimulationTick < 0)
                throw new ArgumentOutOfRangeException(nameof(sourceWorldRevision), "World revision and simulation tick cannot be negative.");
        }

        AwardId = normalizedAwardId;
        SourceExperienceKey = NormalizeKey(sourceExperienceKey, nameof(sourceExperienceKey));
        ActivityKey = NormalizeKey(activityKey, nameof(activityKey));
        SourceRevision = normalizedRevision;
        AwardedAt = awardedAt;
        SourceInstanceId = sourceInstanceId?.Trim();
        SourceEntityId = sourceEntityId?.Trim();
        SourceWorldRevision = sourceWorldRevision;
        SourceSimulationTick = sourceSimulationTick;
    }

    public string AwardId { get; }
    public string SourceExperienceKey { get; }
    public string ActivityKey { get; }
    public string SourceRevision { get; }
    public DateTimeOffset AwardedAt { get; }
    public string? SourceInstanceId { get; }
    public string? SourceEntityId { get; }
    public long? SourceWorldRevision { get; }
    public long? SourceSimulationTick { get; }

    private static string NormalizeKey(string value, string parameterName)
    {
        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length == 0 || normalized.Any(character =>
                !(character is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '.' or '_')))
            throw new ArgumentException("A source key must use lowercase letters, digits, '.', '_' or '-'.", parameterName);
        return normalized;
    }
}

/// <summary>
/// Receipt for selling one host-awarded collectible to a simulated marketplace.
/// The nested purchase receipt carries the canonical SimulationLedger receipt.
/// </summary>
public sealed record VisitorCollectibleSaleReceipt(
    Guid OperationId,
    CommerceItemId ItemId,
    string ItemName,
    EconomyEntityId Seller,
    VisitorCollectibleProvenance Provenance,
    SimulationPurchaseReceipt Purchase)
{
    public bool IsReplay => Purchase.IsReplay;
    public SimulationLedgerReceipt LedgerReceipt =>
        Purchase.LedgerReceipt ?? throw new InvalidOperationException("A completed collectible sale is missing its ledger receipt.");
}

/// <summary>
/// Coordinates one-time visitor-collectible buybacks through the existing simulated purchase
/// book and ledger. The marketplace account is the buyer; the visitor's account is the seller.
/// This is process-local simulation, not durable custody, a trusted visitor identity service,
/// or a real-money market.
/// </summary>
public sealed class VisitorCollectibleMarket
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly SimulationPurchaseBook _purchases;
    private readonly Guid _marketAccountId;
    private readonly EconomyEntityId _marketplace;
    private readonly Dictionary<CommerceItemId, Listing> _listings = new();
    private readonly HashSet<string> _awardIds = new(StringComparer.Ordinal);

    public VisitorCollectibleMarket(
        SimulationLedger ledger,
        Guid marketAccountId,
        EconomyEntityId marketplace,
        SimulatedCurrencyId currencyId)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        if (marketAccountId == Guid.Empty)
            throw new ArgumentException("A marketplace account is required.", nameof(marketAccountId));
        if (marketplace.Value == Guid.Empty)
            throw new ArgumentException("A marketplace identity is required.", nameof(marketplace));
        if (currencyId.Value == Guid.Empty)
            throw new ArgumentException("A simulated currency identity is required.", nameof(currencyId));

        ledger.ValidateAccountOwner(marketAccountId, marketplace);
        ledger.ValidateAccountCurrency(marketAccountId, currencyId);
        _ledger = ledger;
        _purchases = new SimulationPurchaseBook(ledger);
        _marketAccountId = marketAccountId;
        _marketplace = marketplace;
        CurrencyId = currencyId;
    }

    public SimulatedCurrencyId CurrencyId { get; }

    /// <summary>
    /// Lists a single host-awarded collectible for a fixed simulated-currency quote.
    /// The caller must validate the award with its trusted host/session boundary before
    /// registering it; browser-local visit history is not award authority.
    /// </summary>
    public void RegisterCollectible(
        CommerceItem item,
        Guid sellerAccountId,
        SimulatedAmount askingPrice,
        VisitorCollectibleProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(provenance);
        if (item.CatalogState != CommerceCatalogEntryState.Active)
            throw new InvalidOperationException("Only an active commerce item can be listed as a collectible.");
        if (item.Seller == _marketplace)
            throw new InvalidOperationException("The marketplace cannot sell a collectible to itself.");
        if (askingPrice.CurrencyId != CurrencyId)
            throw new InvalidOperationException("The collectible quote must use the marketplace currency.");

        lock (_sync)
        {
            if (_listings.ContainsKey(item.Id))
                throw new InvalidOperationException($"Collectible item {item.Id.Value} is already registered.");
            if (_awardIds.Contains(provenance.AwardId))
                throw new InvalidOperationException($"Collectible award {provenance.AwardId} has already been listed.");

            _ledger.ValidateAccountCurrency(sellerAccountId, CurrencyId);
            _purchases.RegisterListing(item, sellerAccountId, askingPrice, openingQuantity: 1);
            _listings.Add(item.Id, new Listing(item, provenance));
            _awardIds.Add(provenance.AwardId);
        }
    }

    /// <summary>
    /// Sells the listed collectible to the marketplace. One item is consumed and the seller
    /// receives the authored quote through one balanced, idempotent ledger operation.
    /// </summary>
    public VisitorCollectibleSaleReceipt Sell(
        Guid operationId,
        CommerceItemId itemId,
        DateTimeOffset occurredAt)
    {
        lock (_sync)
        {
            if (!_listings.TryGetValue(itemId, out var listing))
                throw new KeyNotFoundException($"Collectible item {itemId.Value} is not registered.");

            var purchase = _purchases.Purchase(operationId, itemId, _marketAccountId, 1, occurredAt);
            return new VisitorCollectibleSaleReceipt(
                operationId, itemId, listing.Item.Name, listing.Item.Seller, listing.Provenance, purchase);
        }
    }

    /// <summary>Returns whether the one-time collectible remains available for sale.</summary>
    public bool IsAvailable(CommerceItemId itemId)
    {
        lock (_sync)
            return _listings.ContainsKey(itemId) && _purchases.GetAvailableQuantity(itemId) == 1;
    }

    private sealed record Listing(CommerceItem Item, VisitorCollectibleProvenance Provenance);
}
