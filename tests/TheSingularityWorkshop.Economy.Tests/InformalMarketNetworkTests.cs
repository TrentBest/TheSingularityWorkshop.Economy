using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class InformalMarketNetworkTests
{
    private static InformalMarketNetwork CommunityNetwork() => new(
        "market.informal.river-street",
        "River Street Exchange",
        InformalMarketType.CommunityExchange,
        new[]
        {
            new MarketParticipant("resident.ada", "Ada", MarketParticipantRole.Resident),
            new MarketParticipant("group.repair-circle", "Repair Circle", MarketParticipantRole.MutualAidGroup)
        },
        new[]
        {
            new MarketOffer("offer.repair", "group.repair-circle", "Repair a neighbor's bicycle",
                "Two hours of garden help", MarketVisibility.Public, MarketExposureLevel.Low)
        },
        new[]
        {
            new MarketObligation("obligation.garden-hours", "resident.ada", "group.repair-circle",
                MarketObligationKind.Labor, "Provide two hours of garden help", MarketObligationStatus.Accepted)
        },
        new[]
        {
            new MarketEvidence("evidence.noticeboard", "offer.repair", "Offer posted on the community board",
                MarketEvidenceStatus.Verified, "fixture:community-board")
        });

    [Fact]
    public void NetworkPreservesNonCurrencyOffersObligationsAndEvidence()
    {
        var network = CommunityNetwork();

        Assert.Equal(InformalMarketType.CommunityExchange, network.Type);
        Assert.Equal("Two hours of garden help", Assert.Single(network.Offers).Consideration);
        Assert.Equal(MarketObligationKind.Labor, Assert.Single(network.Obligations).Kind);
        Assert.Equal(MarketEvidenceStatus.Verified, Assert.Single(network.Evidence).Status);
    }

    [Fact]
    public void NetworkRejectsOffersFromUnknownParticipants()
    {
        Assert.Throws<ArgumentException>(() => new InformalMarketNetwork(
            "market.shadow.fence-network", "Lantern Exchange", InformalMarketType.ShadowMarket,
            new[] { new MarketParticipant("buyer.one", "Buyer One", MarketParticipantRole.Buyer) },
            new[] { new MarketOffer("offer.one", "broker.missing", "Fictional reclaimed artifact",
                "A favor", MarketVisibility.Discreet, MarketExposureLevel.Elevated) },
            Array.Empty<MarketObligation>(), Array.Empty<MarketEvidence>()));
    }

    [Fact]
    public void NetworkRejectsObligationsWithUnknownParties()
    {
        Assert.Throws<ArgumentException>(() => new InformalMarketNetwork(
            "market.informal.test", "Test Exchange", InformalMarketType.CommunityExchange,
            new[] { new MarketParticipant("person.one", "Person One", MarketParticipantRole.Resident) },
            Array.Empty<MarketOffer>(),
            new[] { new MarketObligation("debt.one", "person.one", "person.missing",
                MarketObligationKind.Favor, "Return a borrowed tool", MarketObligationStatus.Accepted) },
            Array.Empty<MarketEvidence>()));
    }

    [Fact]
    public void RumorDoesNotBecomeVerifiedEvidenceAndVisibilityIsOnlyDescriptive()
    {
        var network = new InformalMarketNetwork(
            "market.shadow.lantern-exchange", "Lantern Exchange", InformalMarketType.ShadowMarket,
            new[]
            {
                new MarketParticipant("broker.one", "Moth", MarketParticipantRole.Broker),
                new MarketParticipant("buyer.one", "Buyer One", MarketParticipantRole.Buyer)
            },
            new[]
            {
                new MarketOffer("offer.relic", "broker.one", "Fictional disputed relic",
                    "A reciprocal favor", MarketVisibility.Restricted, MarketExposureLevel.Severe)
            },
            Array.Empty<MarketObligation>(),
            new[]
            {
                new MarketEvidence("rumor.relic", "offer.relic", "Ownership is disputed",
                    MarketEvidenceStatus.Rumor, "fixture:street-rumor")
            });

        Assert.Equal(MarketVisibility.Restricted, Assert.Single(network.Offers).Visibility);
        Assert.Equal(MarketEvidenceStatus.Rumor, Assert.Single(network.Evidence).Status);
        Assert.Empty(network.Obligations);
    }

    [Fact]
    public void NetworkRejectsDuplicateOfferIdentities()
    {
        var participant = new MarketParticipant("vendor.one", "Vendor One", MarketParticipantRole.Vendor);
        var offer = new MarketOffer("offer.same", "vendor.one", "A fictional service",
            "A favor", MarketVisibility.Public, MarketExposureLevel.Low);

        Assert.Throws<ArgumentException>(() => new InformalMarketNetwork(
            "market.informal.duplicate", "Duplicate Test", InformalMarketType.CommunityExchange,
            new[] { participant }, new[] { offer, offer },
            Array.Empty<MarketObligation>(), Array.Empty<MarketEvidence>()));
    }
}
