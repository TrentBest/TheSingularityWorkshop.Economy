using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Versioned, deterministic wire representation of an Economy institution catalog.
/// This is an export contract, not a second economic ledger or an executable capability API.
/// </summary>
public sealed record InstitutionOfferingCatalogExport
{
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private InstitutionOfferingCatalogExport(
        int schemaVersion,
        string provider,
        string providerRevision,
        IReadOnlyList<InstitutionOfferingExport> offerings)
    {
        SchemaVersion = schemaVersion;
        Provider = provider;
        ProviderRevision = providerRevision;
        Offerings = offerings;
    }

    /// <summary>Wire schema version; consumers must reject versions they do not understand.</summary>
    public int SchemaVersion { get; }

    /// <summary>Canonical provider repository URI.</summary>
    public string Provider { get; }

    /// <summary>Exact immutable Git commit that produced this export.</summary>
    public string ProviderRevision { get; }

    /// <summary>Stable identity-sorted offering snapshot.</summary>
    public IReadOnlyList<InstitutionOfferingExport> Offerings { get; }

    /// <summary>
    /// Creates a detached wire snapshot. The revision is supplied by the build/export caller
    /// because a commit cannot embed its own hash without creating a self-reference.
    /// </summary>
    public static InstitutionOfferingCatalogExport Create(
        InstitutionOfferingCatalog catalog,
        string providerRevision)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var revision = NormalizeCommitSha(providerRevision, nameof(providerRevision));

        var offerings = catalog.Offerings
            .OrderBy(item => item.Id.Value, StringComparer.Ordinal)
            .Select(InstitutionOfferingExport.FromDomain)
            .ToArray();

        return new InstitutionOfferingCatalogExport(
            CurrentSchemaVersion,
            "https://github.com/TrentBest/TheSingularityWorkshop.Economy",
            revision,
            Array.AsReadOnly(offerings));
    }

    /// <summary>Serializes the export with fixed camel-case names, enum tokens, and ordering.</summary>
    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    private static string NormalizeCommitSha(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var revision = value.Trim();
        if (revision.Length != 40 || revision.Any(character => !Uri.IsHexDigit(character)))
            throw new ArgumentException("Provider revision must be an immutable 40-character Git commit SHA.", parameterName);

        return revision.ToLowerInvariant();
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}

/// <summary>Detached data-transfer representation of one institution offering.</summary>
public sealed record InstitutionOfferingExport(
    string Id,
    int Revision,
    string Name,
    string Kind,
    string Maturity,
    InstitutionOfferingProvenanceExport Provenance,
    IReadOnlyList<InstitutionEconomicCapabilityExport> Capabilities,
    IReadOnlyList<string> SupportedIntents,
    IReadOnlyList<string> AuthorizationRequirements)
{
    internal static InstitutionOfferingExport FromDomain(InstitutionOffering offering)
    {
        ArgumentNullException.ThrowIfNull(offering);

        return new InstitutionOfferingExport(
            offering.Id.Value,
            offering.Revision,
            offering.Name,
            ToCamelCase(offering.Kind),
            ToCamelCase(offering.Maturity),
            new InstitutionOfferingProvenanceExport(
                offering.Provenance.SourceRepository.AbsoluteUri,
                offering.Provenance.SourceArtifact,
                offering.Provenance.SourceRevision),
            Array.AsReadOnly(offering.Capabilities
                .OrderBy(item => item.CapabilityId.Value, StringComparer.Ordinal)
                .Select(item => new InstitutionEconomicCapabilityExport(
                    item.CapabilityId.Value,
                    ToCamelCase(item.Maturity),
                    item.Evidence))
                .ToArray()),
            Array.AsReadOnly(offering.SupportedIntents
                .Select(ToCamelCase)
                .OrderBy(value => value, StringComparer.Ordinal)
                .ToArray()),
            Array.AsReadOnly(offering.AuthorizationRequirements
                .Select(ToCamelCase)
                .OrderBy(value => value, StringComparer.Ordinal)
                .ToArray()));
    }

    private static string ToCamelCase<TEnum>(TEnum value) where TEnum : struct, Enum =>
        JsonNamingPolicy.CamelCase.ConvertName(value.ToString());
}

/// <summary>Immutable source evidence carried by an exported offering.</summary>
public sealed record InstitutionOfferingProvenanceExport(
    string SourceRepository,
    string SourceArtifact,
    string SourceRevision);

/// <summary>Immutable capability declaration carried by an exported offering.</summary>
public sealed record InstitutionEconomicCapabilityExport(
    string CapabilityId,
    string Maturity,
    string Evidence);
