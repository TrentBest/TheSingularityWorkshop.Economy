using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class SimulationPurchaseBookTests
{
    private static readonly SimulatedCurrency Currency =
        new(new SimulatedCurrencyId(Guid.Parse("71000000-0000-0000-0000-000000000011")),
            "Singularity Simulation Credit", "SSC", 2);

    private sealed record Fixture(
        SimulationLedger Ledger,
        SimulationPurchaseBook Purchases,
        CommerceItem Item,
        Guid BuyerAccountId,
        Guid SellerAccountId);

    private static Fixture Create(decimal buyerOpeningBalance = 100m, int stock = 3)
    {
        var buyerOwner = new EconomyEntityId(Guid.Parse("73000000-0000-0000-0000-000000000011"));
        var sellerOwner = new EconomyEntityId(Guid.Parse("73000000-0000-0000-0000-000000000012"));
        var buyerAccount = Guid.Parse("72000000-0000-0000-0000-000000000011");
        var sellerAccount = Guid.Parse("72000000-0000-0000-0000-000000000012");
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(new SimulationAccount(buyerAccount, buyerOwner, Currency));
        ledger.RegisterAccount(new SimulationAccount(sellerAccount, sellerOwner, Currency));
        if (buyerOpeningBalance > 0m)
            ledger.Issue(Guid.Parse("74000000-0000-0000-0000-000000000011"),
                buyerAccount, new SimulatedAmount(buyerOpeningBalance, Currency.Id), DateTimeOffset.UnixEpoch);

        var item = new CommerceItem(
            new CommerceItemId(Guid.Parse("75000000-0000-0000-0000-000000000011")),
            sellerOwner, "CORE Spying", new Money(10m, "SSC"),
            kind: CommerceProductKind.Digital,
            catalogState: CommerceCatalogEntryState.Active);
        var purchases = new SimulationPurchaseBook(ledger);
        purchases.RegisterListing(item, sellerAccount, new SimulatedAmount(10m, Currency.Id), stock);
        return new Fixture(ledger, purchases, item, buyerAccount, sellerAccount);
    }

    [Fact]
    public void PurchasePostsBalancedLedgerAndConsumesStock()
    {
        var fixture = Create();
        var operationId = Guid.Parse("76000000-0000-0000-0000-000000000011");

        var receipt = fixture.Purchases.Purchase(
            operationId, fixture.Item.Id, fixture.BuyerAccountId, 2, DateTimeOffset.UnixEpoch.AddMinutes(1));

        Assert.False(receipt.IsReplay);
        Assert.Equal(20m, receipt.Total.Value);
        Assert.Equal(Currency.Id, receipt.Total.CurrencyId);
        Assert.NotNull(receipt.LedgerReceipt);
        Assert.False(receipt.LedgerReceipt!.IsReplay);
        Assert.Equal(SimulationLedgerOperationKind.Transfer, receipt.LedgerReceipt.Kind);
        Assert.Equal(80m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(20m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(1, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Purchases.History);
    }

    [Fact]
    public void ExactRetryReplaysPurchaseAndLedgerReceiptsWithoutDoubleSettlement()
    {
        var fixture = Create();
        var operationId = Guid.Parse("76000000-0000-0000-0000-000000000012");
        var first = fixture.Purchases.Purchase(
            operationId, fixture.Item.Id, fixture.BuyerAccountId, 1, DateTimeOffset.UnixEpoch);

        var replay = fixture.Purchases.Purchase(
            operationId, fixture.Item.Id, fixture.BuyerAccountId, 1, DateTimeOffset.UnixEpoch.AddMinutes(5));

        Assert.False(first.IsReplay);
        Assert.True(replay.IsReplay);
        Assert.True(replay.LedgerReceipt!.IsReplay);
        Assert.Equal(90m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(10m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(2, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Purchases.History);
    }

    [Fact]
    public void ConflictingOperationReuseIsRejectedWithoutSideEffects()
    {
        var fixture = Create();
        var operationId = Guid.Parse("76000000-0000-0000-0000-000000000013");
        fixture.Purchases.Purchase(
            operationId, fixture.Item.Id, fixture.BuyerAccountId, 1, DateTimeOffset.UnixEpoch);

        Assert.Throws<InvalidOperationException>(() => fixture.Purchases.Purchase(
            operationId, fixture.Item.Id, fixture.BuyerAccountId, 2, DateTimeOffset.UnixEpoch));

        Assert.Equal(90m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(10m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(2, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Single(fixture.Purchases.History);
    }

    [Fact]
    public void InsufficientFundsRejectsWithoutChangingLedgerOrStock()
    {
        var fixture = Create(buyerOpeningBalance: 5m);

        Assert.Throws<InvalidOperationException>(() => fixture.Purchases.Purchase(
            Guid.Parse("76000000-0000-0000-0000-000000000014"),
            fixture.Item.Id, fixture.BuyerAccountId, 1, DateTimeOffset.UnixEpoch));

        Assert.Equal(5m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(3, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Purchases.History);
    }

    [Fact]
    public void UnavailableStockRejectsWithoutChangingLedgerOrStock()
    {
        var fixture = Create(stock: 0);

        Assert.Throws<InvalidOperationException>(() => fixture.Purchases.Purchase(
            Guid.Parse("76000000-0000-0000-0000-000000000015"),
            fixture.Item.Id, fixture.BuyerAccountId, 1, DateTimeOffset.UnixEpoch));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(0, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Purchases.History);
    }

    [Fact]
    public void BuyerCannotPurchaseFromItsOwnSellerAccount()
    {
        var fixture = Create();
        Assert.Throws<InvalidOperationException>(() => fixture.Purchases.Purchase(
            Guid.Parse("76000000-0000-0000-0000-000000000016"),
            fixture.Item.Id, fixture.SellerAccountId, 1, DateTimeOffset.UnixEpoch));

        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.BuyerAccountId));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.Equal(3, fixture.Purchases.GetAvailableQuantity(fixture.Item.Id));
        Assert.Empty(fixture.Purchases.History);
    }
}
