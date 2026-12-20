using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class InstitutionOfferingCatalogTests
{
    private static InstitutionOfferingProvenance Provenance(string artifact) =>
        new(new Uri("https://github.com/TrentBest/TheSingularityWorkshop.Economy"),
            artifact, "development");

    private static InstitutionOffering Offering(
        string id = "institution.exchange",
        InstitutionOfferingKind kind = InstitutionOfferingKind.Exchange,
        IEnumerable<InstitutionAuthorizationRequirement>? authorization = null) =>
        new(
            new InstitutionOfferingId(id),
            1,
            "Singularity Exchange",
            kind,
            InstitutionOfferingMaturity.Specified,
            Provenance("docs/PAGES_EXPERIENCE.md"),
            new[]
            {
                new InstitutionEconomicCapability(
                    new CapabilityId("ledger.simulation"),
                    CapabilityMaturity.Stable,
                    "SimulationLedger.cs")
            },
            new[] { InstitutionInteractionIntent.InspectOffering },
            authorization);

    [Fact]
    public void OfferingSnapshotsCollectionsAndPreservesSourceProvenance()
    {
        var capabilities = new List<InstitutionEconomicCapability>
        {
            new(new CapabilityId("ledger.simulation"), CapabilityMaturity.Stable, "SimulationLedger.cs")
        };
        var intents = new List<InstitutionInteractionIntent> { InstitutionInteractionIntent.InspectOffering };
        var offering = new InstitutionOffering(
            new InstitutionOfferingId("institution.exchange"), 2, "Singularity Exchange",
            InstitutionOfferingKind.Exchange, InstitutionOfferingMaturity.Specified,
            Provenance("docs/PAGES_EXPERIENCE.md"), capabilities, intents);

        capabilities.Clear();
        intents.Clear();

        Assert.Single(offering.Capabilities);
        Assert.Equal(InstitutionInteractionIntent.InspectOffering, Assert.Single(offering.SupportedIntents));
        Assert.Equal("docs/PAGES_EXPERIENCE.md", offering.Provenance.SourceArtifact);
        Assert.Equal("development", offering.Provenance.SourceRevision);
        Assert.Equal(2, offering.Revision);
    }

    [Fact]
    public void CatalogRejectsDuplicateSemanticIdentities()
    {
        var first = Offering();
        var second = Offering();

        Assert.Throws<ArgumentException>(() => new InstitutionOfferingCatalog(new[] { first, second }));
    }

    [Fact]
    public void CatalogReturnsStableIdentityLookupAndDeterministicOrdering()
    {
        var casino = Offering("institution.casino", InstitutionOfferingKind.Casino);
        var exchange = Offering();

        var catalog = new InstitutionOfferingCatalog(new[] { casino, exchange });

        Assert.True(catalog.TryGet(new InstitutionOfferingId("INSTITUTION.EXCHANGE"), out var found));
        Assert.Same(exchange, found);
        Assert.Equal(new[] { "institution.casino", "institution.exchange" },
            catalog.Offerings.Select(item => item.Id.Value));
    }

    [Fact]
    public void PersonalVaultRequiresAuthenticatedHostBoundary()
    {
        Assert.Throws<ArgumentException>(() =>
            Offering("institution.personal-vault", InstitutionOfferingKind.PersonalVault));

        var vault = Offering(
            "institution.personal-vault",
            InstitutionOfferingKind.PersonalVault,
            new[]
            {
                InstitutionAuthorizationRequirement.AuthenticatedHostPrincipal,
                InstitutionAuthorizationRequirement.TrustedProfileIdentity,
                InstitutionAuthorizationRequirement.HostAuthorization,
                InstitutionAuthorizationRequirement.DurableHostPersistence
            });

        Assert.Contains(InstitutionAuthorizationRequirement.AuthenticatedHostPrincipal,
            vault.AuthorizationRequirements);
        Assert.Contains(InstitutionAuthorizationRequirement.TrustedProfileIdentity,
            vault.AuthorizationRequirements);
        Assert.Contains(InstitutionAuthorizationRequirement.HostAuthorization,
            vault.AuthorizationRequirements);
        Assert.Contains(InstitutionAuthorizationRequirement.DurableHostPersistence,
            vault.AuthorizationRequirements);
    }

    [Fact]
    public void RejectsInvalidRevisionAndDuplicateIntents()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new InstitutionOffering(
                new InstitutionOfferingId("institution.exchange"), 0, "Exchange",
                InstitutionOfferingKind.Exchange, InstitutionOfferingMaturity.Specified,
                Provenance("docs/PAGES_EXPERIENCE.md"),
                Array.Empty<InstitutionEconomicCapability>(),
                new[] { InstitutionInteractionIntent.InspectOffering }));

        Assert.Throws<ArgumentException>(() =>
            new InstitutionOffering(
                new InstitutionOfferingId("institution.exchange"), 1, "Exchange",
                InstitutionOfferingKind.Exchange, InstitutionOfferingMaturity.Specified,
                Provenance("docs/PAGES_EXPERIENCE.md"),
                Array.Empty<InstitutionEconomicCapability>(),
                new[]
                {
                    InstitutionInteractionIntent.InspectOffering,
                    InstitutionInteractionIntent.InspectOffering
                }));
    }
}
