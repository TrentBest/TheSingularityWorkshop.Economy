using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class InstitutionOfferingCatalogTests
{
    private static InstitutionOfferingProvenance Provenance(string artifact) =>
        new(new Uri("https://github.com/TrentBest/TheSingularityWorkshop.Economy"),
            artifact, "b57e447aa8f9df270b149a1d7a3519fc27a0e900");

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
        Assert.Equal("b57e447aa8f9df270b149a1d7a3519fc27a0e900", offering.Provenance.SourceRevision);
        Assert.Equal(2, offering.Revision);
    }

    [Fact]
    public void ProvenanceRejectsMutableBranchNamesAndMalformedCommitIds()
    {
        var repository = new Uri("https://github.com/TrentBest/TheSingularityWorkshop.Economy");

        Assert.Throws<ArgumentException>(() =>
            new InstitutionOfferingProvenance(repository, "docs/PAGES_EXPERIENCE.md", "development"));
        Assert.Throws<ArgumentException>(() =>
            new InstitutionOfferingProvenance(repository, "docs/PAGES_EXPERIENCE.md", "not-a-commit"));
        var uppercase = new InstitutionOfferingProvenance(
            repository, "docs/PAGES_EXPERIENCE.md", "B57E447AA8F9DF270B149A1D7A3519FC27A0E900");
        Assert.Equal("b57e447aa8f9df270b149a1d7a3519fc27a0e900", uppercase.SourceRevision);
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

    [Fact]
    public void WorkshopDistrictCatalogExposesSixSourceBackedInstitutionsWithoutPretendingTheyAreBuildings()
    {
        var catalog = EconomyInstitutionOfferings.CreateWorkshopDistrict();

        Assert.Equal(6, catalog.Offerings.Count);
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.exchange");
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.casino");
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.bank");
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.market-hall");
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.surps-shop");
        Assert.Contains(catalog.Offerings, item => item.Id.Value == "institution.personal-vault");
        Assert.All(catalog.Offerings, item =>
        {
            Assert.Equal(1, item.Revision);
            Assert.Equal("b57e447aa8f9df270b149a1d7a3519fc27a0e900", item.Provenance.SourceRevision);
            Assert.NotEmpty(item.Capabilities);
            Assert.Contains(InstitutionInteractionIntent.InspectOffering, item.SupportedIntents);
        });
    }

    [Fact]
    public void PersonalVaultOfferingIsInspectionOnlyAndDeclaresEveryHostSecurityPrerequisite()
    {
        var catalog = EconomyInstitutionOfferings.CreateWorkshopDistrict();
        Assert.True(catalog.TryGet(new InstitutionOfferingId("institution.personal-vault"), out var vault));

        Assert.Equal(new[] { InstitutionInteractionIntent.InspectOffering }, vault!.SupportedIntents);
        Assert.Equal(4, vault.AuthorizationRequirements.Count);
        Assert.DoesNotContain(InstitutionInteractionIntent.PlayWithoutWager, vault.SupportedIntents);
    }

    [Fact]
    public void CatalogSerializationIsDeterministicAndCarriesOfferingProvenance()
    {
        var first = EconomyInstitutionOfferings.CreateWorkshopDistrict();
        var second = new InstitutionOfferingCatalog(first.Offerings.Reverse());
        var options = new System.Text.Json.JsonSerializerOptions();
        options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(
            System.Text.Json.JsonNamingPolicy.CamelCase));

        var firstJson = System.Text.Json.JsonSerializer.Serialize(first.Offerings, options);
        var secondJson = System.Text.Json.JsonSerializer.Serialize(second.Offerings, options);

        Assert.Equal(firstJson, secondJson);
        Assert.Contains("\"SourceRevision\":\"b57e447aa8f9df270b149a1d7a3519fc27a0e900\"", firstJson);
        Assert.Contains("\"institution.personal-vault\"", firstJson);
        Assert.Contains("\"durableHostPersistence\"", firstJson);
    }

    [Fact]
    public void VersionedExportIsDeterministicAndCarriesProviderAndEvidenceRevisions()
    {
        const string providerRevision = "0123456789abcdef0123456789abcdef01234567";
        var first = EconomyInstitutionOfferings.CreateWorkshopDistrict();
        var reversed = new InstitutionOfferingCatalog(first.Offerings.Reverse());

        var firstJson = InstitutionOfferingCatalogExport.Create(first, providerRevision).ToJson();
        var reversedJson = InstitutionOfferingCatalogExport.Create(reversed, providerRevision.ToUpperInvariant()).ToJson();

        Assert.Equal(firstJson, reversedJson);
        Assert.Contains("\"schemaVersion\": 1", firstJson);
        Assert.Contains("\"providerRevision\": \"0123456789abcdef0123456789abcdef01234567\"", firstJson);
        Assert.Contains("\"id\": \"institution.personal-vault\"", firstJson);
        Assert.Contains("\"durableHostPersistence\"", firstJson);
        Assert.Contains("\"sourceRevision\": \"b57e447aa8f9df270b149a1d7a3519fc27a0e900\"", firstJson);
    }

    [Fact]
    public void VersionedExportRejectsMutableOrMalformedProviderRevision()
    {
        var catalog = EconomyInstitutionOfferings.CreateWorkshopDistrict();

        Assert.Throws<ArgumentException>(() =>
            InstitutionOfferingCatalogExport.Create(catalog, "development"));
        Assert.Throws<ArgumentException>(() =>
            InstitutionOfferingCatalogExport.Create(catalog, "not-a-commit"));
    }


    [Fact]
    public void VersionedExportSchemaMatchesTheDomainCapabilityMaturityVocabulary()
    {
        var schemaPath = Path.Combine(AppContext.BaseDirectory, "schemas", "institution-offerings.v1.schema.json");
        using var schema = System.Text.Json.JsonDocument.Parse(File.ReadAllText(schemaPath));

        var maturityValues = schema.RootElement
            .GetProperty("properties")
            .GetProperty("offerings")
            .GetProperty("items")
            .GetProperty("properties")
            .GetProperty("capabilities")
            .GetProperty("items")
            .GetProperty("properties")
            .GetProperty("maturity")
            .GetProperty("enum")
            .EnumerateArray()
            .Select(value => value.GetString())
            .ToArray();

        Assert.Equal(new[] { "concept", "experimental", "preview", "stable" }, maturityValues);
    }


    [Fact]
    public void CanonicalExportFixtureMatchesTheDeterministicDomainExport()
    {
        const string providerRevision = "0a704072e945cb198f87622d401e57ab35d88594";
        var fixturePath = Path.Combine(AppContext.BaseDirectory, "exports", "institution-offerings.v1.json");
        var fixture = File.ReadAllText(fixturePath).Trim();
        var generated = InstitutionOfferingCatalogExport
            .Create(EconomyInstitutionOfferings.CreateWorkshopDistrict(), providerRevision)
            .ToJson();

        Assert.Equal(fixture, generated);
    }

}
