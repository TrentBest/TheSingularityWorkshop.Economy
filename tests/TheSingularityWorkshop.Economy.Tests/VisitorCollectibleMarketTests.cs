using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class VisitorCollectibleMarketTests
{
    private const string BunniesRevision = "f3d9d0f3baacf0b3771476627bc9d69ab276a846";
    private static readonly SimulatedCurrency Currency =
        new(new SimulatedCurrencyId(Guid.Parse("81000000-0000-0000-0000-000000000001")),
            "Singularity Simulation Credit", "SSC", 2);

    private sealed record Fixture(
        SimulationLedger Ledger,
        VisitorCollectibleMarket Market,
        CommerceItem Item,
        Guid MarketAccountId,
        Guid SellerAccountId,
        string AwardId);

    private static Fixture Create(decimal marketOpeningBalance = 100m)
    {
        var marketplace = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000001"));
        var seller = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000002"));
        var marketAccount = Guid.Parse("83000000-0000-0000-0000-000000000001");
        var sellerAccount = Guid.Parse("83000000-0000-0000-0000-000000000002");
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(new SimulationAccount(marketAccount, marketplace, Currency));
        ledger.RegisterAccount(new SimulationAccount(sellerAccount, seller, Currency));
        if (marketOpeningBalance > 0m)
            ledger.Issue(Guid.Parse("84000000-0000-0000-0000-000000000001"),
                marketAccount, new SimulatedAmount(marketOpeningBalance, Currency.Id), DateTimeOffset.UnixEpoch);

        var item = new CommerceItem(
            new CommerceItemId(Guid.Parse("85000000-0000-0000-0000-000000000001")),
            seller, "Lucky Warren Token", new Money(12.5m, "SSC"),
            kind: CommerceProductKind.Physical,
            catalogState: CommerceCatalogEntryState.Active);
        const string awardId = "rabbit-foot:field-station-alpha:1";
        var provenance = new VisitorCollectibleProvenance(
            awardId, "singularity-bunnies", "return-visit-rabbit-conversion",
            BunniesRevision, DateTimeOffset.UnixEpoch.AddHours(1),
            sourceInstanceId: "field-station-alpha",
            sourceEntityId: "1",
            sourceWorldRevision: 1,
            sourceSimulationTick: 42);
        var market = new VisitorCollectibleMarket(ledger, marketAccount, marketplace, Currency.Id);
        market.RegisterCollectible(item, sellerAccount, new SimulatedAmount(12.5m, Currency.Id), provenance);
        return new Fixture(ledger, market, item, marketAccount, sellerAccount, awardId);
    }

    [Fact]
    public void SaleCreditsVisitorAndDebitsMarketplaceWithSourceProvenance()
    {
        var fixture = Create();
        var operationId = Guid.Parse("87000000-0000-0000-0000-000000000001");

        var receipt = fixture.Market.Sell(operationId, fixture.Item.Id, DateTimeOffset.UnixEpoch.AddHours(2));

        Assert.False(receipt.IsReplay);
        Assert.Equal("Lucky Warren Token", receipt.ItemName);
        Assert.Equal(fixture.AwardId, receipt.Provenance.AwardId);
        Assert.Equal("singularity-bunnies", receipt.Provenance.SourceExperienceKey);
        Assert.Equal("field-station-alpha", receipt.Provenance.SourceInstanceId);
        Assert.Equal("1", receipt.Provenance.SourceEntityId);
        Assert.Equal(1, receipt.Provenance.SourceWorldRevision);
        Assert.Equal(42, receipt.Provenance.SourceSimulationTick);
        Assert.Equal(BunniesRevision, receipt.Provenance.SourceRevision);
        Assert.Equal(12.5m, receipt.Purchase.Total.Value);
        Assert.Equal(SimulationLedgerOperationKind.Transfer, receipt.LedgerReceipt.Kind);
        Assert.Equal(87.5m, fixture.Ledger.GetBalance(fixture.MarketAccountId));
        Assert.Equal(12.5m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.False(fixture.Market.IsAvailable(fixture.Item.Id));
    }

    [Fact]
    public void ExactRetryReplaysTheSameSaleWithoutPayingTwice()
    {
        var fixture = Create();
        var operationId = Guid.Parse("87000000-0000-0000-0000-000000000002");

        var first = fixture.Market.Sell(operationId, fixture.Item.Id, DateTimeOffset.UnixEpoch);
        var replay = fixture.Market.Sell(operationId, fixture.Item.Id, DateTimeOffset.UnixEpoch.AddHours(1));

        Assert.False(first.IsReplay);
        Assert.True(replay.IsReplay);
        Assert.True(replay.LedgerReceipt.IsReplay);
        Assert.Equal(87.5m, fixture.Ledger.GetBalance(fixture.MarketAccountId));
        Assert.Equal(12.5m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
    }

    [Fact]
    public void EmptyMarketplaceReserveRejectsSaleWithoutConsumingCollectible()
    {
        var fixture = Create(marketOpeningBalance: 0m);

        Assert.Throws<InvalidOperationException>(() => fixture.Market.Sell(
            Guid.Parse("87000000-0000-0000-0000-000000000003"),
            fixture.Item.Id, DateTimeOffset.UnixEpoch));

        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.MarketAccountId));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.SellerAccountId));
        Assert.True(fixture.Market.IsAvailable(fixture.Item.Id));
    }

    [Fact]
    public void SameAwardCannotBeListedAsTwoDifferentItems()
    {
        var fixture = Create();
        var duplicate = new CommerceItem(
            new CommerceItemId(Guid.Parse("85000000-0000-0000-0000-000000000002")),
            new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000002")),
            "Duplicate Lucky Warren Token", new Money(12.5m, "SSC"),
            kind: CommerceProductKind.Physical,
            catalogState: CommerceCatalogEntryState.Active);
        var provenance = new VisitorCollectibleProvenance(
            fixture.AwardId, "singularity-bunnies", "return-visit-rabbit-conversion",
            BunniesRevision, DateTimeOffset.UnixEpoch);

        Assert.Throws<InvalidOperationException>(() => fixture.Market.RegisterCollectible(
            duplicate, fixture.SellerAccountId, new SimulatedAmount(12.5m, Currency.Id), provenance));
        Assert.True(fixture.Market.IsAvailable(fixture.Item.Id));
    }

    [Fact]
    public void SellerAccountMustBelongToTheCollectibleOwner()
    {
        var fixture = Create();
        var wrongOwnerAccount = Guid.Parse("83000000-0000-0000-0000-000000000003");
        fixture.Ledger.RegisterAccount(new SimulationAccount(
            wrongOwnerAccount,
            new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000003")),
            Currency));
        var otherItem = new CommerceItem(
            new CommerceItemId(Guid.Parse("85000000-0000-0000-0000-000000000003")),
            new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000002")),
            "Another Lucky Warren Token", new Money(12.5m, "SSC"),
            kind: CommerceProductKind.Physical,
            catalogState: CommerceCatalogEntryState.Active);
        var provenance = new VisitorCollectibleProvenance(
            "rabbit-foot:field-station-alpha:2",
            "singularity-bunnies", "return-visit-rabbit-conversion",
            BunniesRevision, DateTimeOffset.UnixEpoch);

        Assert.Throws<InvalidOperationException>(() => fixture.Market.RegisterCollectible(
            otherItem, wrongOwnerAccount, new SimulatedAmount(12.5m, Currency.Id), provenance));
    }

    [Fact]
    public void SellerAccountMustUseTheMarketplaceCurrency()
    {
        var marketplace = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000011"));
        var seller = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000012"));
        var marketAccount = Guid.Parse("83000000-0000-0000-0000-000000000011");
        var sellerAccount = Guid.Parse("83000000-0000-0000-0000-000000000012");
        var otherCurrency = new SimulatedCurrency(
            new SimulatedCurrencyId(Guid.Parse("81000000-0000-0000-0000-000000000012")),
            "Other Simulation Credit", "OSC", 2);
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(new SimulationAccount(marketAccount, marketplace, Currency));
        ledger.RegisterAccount(new SimulationAccount(sellerAccount, seller, otherCurrency));
        var market = new VisitorCollectibleMarket(ledger, marketAccount, marketplace, Currency.Id);
        var item = new CommerceItem(
            new CommerceItemId(Guid.Parse("85000000-0000-0000-0000-000000000011")),
            seller, "Lucky Warren Token", new Money(12.5m, "SSC"),
            kind: CommerceProductKind.Physical,
            catalogState: CommerceCatalogEntryState.Active);
        var provenance = new VisitorCollectibleProvenance(
            "rabbit-foot:field-station-alpha:currency-mismatch",
            "singularity-bunnies", "return-visit-rabbit-conversion",
            BunniesRevision, DateTimeOffset.UnixEpoch);

        Assert.Throws<InvalidOperationException>(() => market.RegisterCollectible(
            item, sellerAccount, new SimulatedAmount(12.5m, Currency.Id), provenance));
    }

    [Fact]
    public void SourceRevisionMustBeAnImmutableFullCommitSha()
    {
        Assert.Throws<ArgumentException>(() => new VisitorCollectibleProvenance(
            "rabbit-foot:field-station-alpha:3",
            "singularity-bunnies", "return-visit-rabbit-conversion", "development", DateTimeOffset.UnixEpoch));
    }

    [Fact]
    public void WorldProvenanceMustBeCompleteAndNonNegative()
    {
        Assert.Throws<ArgumentException>(() => new VisitorCollectibleProvenance(
            "rabbit-foot:field-station-alpha:4",
            "singularity-bunnies", "return-visit-rabbit-conversion", BunniesRevision, DateTimeOffset.UnixEpoch,
            sourceInstanceId: "field-station-alpha", sourceEntityId: "4"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new VisitorCollectibleProvenance(
            "rabbit-foot:field-station-alpha:5",
            "singularity-bunnies", "return-visit-rabbit-conversion", BunniesRevision, DateTimeOffset.UnixEpoch,
            sourceInstanceId: "field-station-alpha", sourceEntityId: "5",
            sourceWorldRevision: -1, sourceSimulationTick: 0));
    }
}
