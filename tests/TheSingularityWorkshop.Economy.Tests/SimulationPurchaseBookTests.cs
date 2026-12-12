using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class SimulationPurchaseBookTests
{
    private static readonly DateTimeOffset Time =
        new(2026, 12, 5, 4, 0, 0, TimeSpan.Zero);

    private sealed record Fixture(
        SimulationLedger Ledger,
        SimulationPurchaseBook Book,
        SimulatedCurrency Currency,
        SimulationAccount Buyer,
        SimulationAccount Seller,
        CommerceItem Item);

    private static Fixture CreateFixture(decimal buyerOpeningBalance = 100m, int stock = 5)
    {
        var currency = new SimulatedCurrency(SimulatedCurrencyId.New(), "Singularity Denomination", "SD", 2);
        var buyer = new SimulationAccount(Guid.NewGuid(), EconomyEntityId.New(), currency);
        var seller = new SimulationAccount(Guid.NewGuid(), EconomyEntityId.New(), currency);
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(buyer);
        ledger.RegisterAccount(seller);
        ledger.Issue(Guid.NewGuid(), buyer.Id, new SimulatedAmount(buyerOpeningBalance, currency.Id), Time);

        var item = new CommerceItem(
            CommerceItemId.New(), seller.Owner, "SURPS Rulebook", new Money(12m, "GLD"));
        var book = new SimulationPurchaseBook(ledger);
        book.RegisterListing(item, seller.Id, new SimulatedAmount(12m, currency.Id), stock);
        return new Fixture(ledger, book, currency, buyer, seller, item);
    }

    [Fact]
    public void ListingRejectsSellerAccountOwnedByAnotherEntity()
    {
        var fixture = CreateFixture();
        var item = new CommerceItem(
            CommerceItemId.New(), EconomyEntityId.New(), "Misattributed item", new Money(12m, "GLD"));

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.RegisterListing(
                item, fixture.Seller.Id, new SimulatedAmount(12m, fixture.Currency.Id), 1));
    }

    [Fact]
    public void PurchaseDebitsBuyerCreditsSellerAndDecrementsStockOnce()
    {
        var fixture = CreateFixture();
        var operationId = Guid.NewGuid();

        var receipt = fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 2, Time);
        var ledgerReceipt = Assert.IsType<SimulationLedgerReceipt>(receipt.LedgerReceipt);

        Assert.Equal(24m, receipt.Total.Value);
        Assert.Equal(operationId, ledgerReceipt.OperationId);
        Assert.Equal(SimulationLedgerOperationKind.Transfer, ledgerReceipt.Kind);
        Assert.Equal(24m, ledgerReceipt.Amount.Value);
        Assert.Equal(2, ledgerReceipt.Postings?.Count ?? 0);
        Assert.False(ledgerReceipt.IsReplay);
        Assert.Equal(76m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(24m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(3, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Book.History);
        Assert.Equal(operationId, Assert.Single(
            fixture.Ledger.GetEntries(fixture.Buyer.Id),
            entry => entry.OperationId == operationId).OperationId);
    }

    [Fact]
    public void ExactRetryReturnsBothReceiptsAsReplayWithoutDuplicatingMoneyStockOrHistory()
    {
        var fixture = CreateFixture();
        var operationId = Guid.NewGuid();

        var first = fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 2, Time);
        var replay = fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 2, Time.AddMinutes(1));

        Assert.False(first.IsReplay);
        Assert.True(replay.IsReplay);
        var firstLedgerReceipt = Assert.IsType<SimulationLedgerReceipt>(first.LedgerReceipt);
        var replayLedgerReceipt = Assert.IsType<SimulationLedgerReceipt>(replay.LedgerReceipt);
        Assert.False(firstLedgerReceipt.IsReplay);
        Assert.True(replayLedgerReceipt.IsReplay);
        Assert.Equal(firstLedgerReceipt with { IsReplay = true }, replayLedgerReceipt);
        Assert.Equal(first.OccurredAt, replay.OccurredAt);
        Assert.Equal(76m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(24m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(3, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Book.History);
    }

    [Fact]
    public void ConflictingOperationIdReuseIsRejectedWithoutSideEffects()
    {
        var fixture = CreateFixture();
        var operationId = Guid.NewGuid();
        fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 1, Time);

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 2, Time));

        Assert.Equal(88m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(12m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(4, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Book.History);
    }

    [Fact]
    public void InsufficientFundsLeavesMoneyStockAndHistoryUnchanged()
    {
        var fixture = CreateFixture(buyerOpeningBalance: 10m);
        var operationId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 1, Time));

        Assert.Equal(10m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(5, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Book.History);
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
    }

    [Fact]
    public void UnavailableStockLeavesMoneyAndHistoryUnchanged()
    {
        var fixture = CreateFixture(stock: 0);
        var operationId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 1, Time));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(0, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Book.History);
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
    }

    [Fact]
    public void OverflowingTotalLeavesMoneyStockAndHistoryUnchanged()
    {
        var fixture = CreateFixture(stock: int.MaxValue);
        var item = new CommerceItem(
            CommerceItemId.New(), fixture.Seller.Owner, "Expensive artifact", new Money(1m, "GLD"));
        fixture.Book.RegisterListing(
            item, fixture.Seller.Id,
            new SimulatedAmount(decimal.MaxValue, fixture.Currency.Id), int.MaxValue);

        var operationId = Guid.NewGuid();
        Assert.Throws<OverflowException>(() =>
            fixture.Book.Purchase(operationId, item.Id, fixture.Buyer.Id, 2, Time));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(int.MaxValue, fixture.Book.GetAvailableQuantity(item.Id));
        Assert.Empty(fixture.Book.History);
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
    }

    [Fact]
    public void LedgerPrecisionRejectionLeavesStockAndPurchaseHistoryUnchanged()
    {
        var fixture = CreateFixture();
        var item = new CommerceItem(
            CommerceItemId.New(), fixture.Seller.Owner, "Fractional artifact", new Money(1m, "GLD"));
        fixture.Book.RegisterListing(
            item, fixture.Seller.Id, new SimulatedAmount(1.001m, fixture.Currency.Id), 2);
        var operationId = Guid.NewGuid();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            fixture.Book.Purchase(operationId, item.Id, fixture.Buyer.Id, 1, Time));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(2, fixture.Book.GetAvailableQuantity(item.Id));
        Assert.Empty(fixture.Book.History);
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
    }

    [Fact]
    public void OperationIdAlreadyUsedByAnotherLedgerOperationCannotConsumeStock()
    {
        var fixture = CreateFixture();
        var operationId = Guid.NewGuid();
        fixture.Ledger.Transfer(
            operationId, fixture.Buyer.Id, fixture.Seller.Id,
            new SimulatedAmount(12m, fixture.Currency.Id), Time);

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Buyer.Id, 1, Time));

        Assert.Equal(88m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(12m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(5, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Book.History);
    }

    [Fact]
    public void SellerCannotPurchaseFromItsOwnListing()
    {
        var fixture = CreateFixture();
        var operationId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.Purchase(operationId, fixture.Item.Id, fixture.Seller.Id, 1, Time));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.Buyer.Id));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.Seller.Id));
        Assert.Equal(5, fixture.Book.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Book.History);
    }
}
