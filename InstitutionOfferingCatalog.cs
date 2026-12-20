namespace TheSingularityWorkshop.Economy;

/// <summary>Stable semantic identity for an Economy-owned institution or venue offering.</summary>
public readonly record struct InstitutionOfferingId
{
    public InstitutionOfferingId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > 128 ||
            normalized[0] == '.' ||
            normalized[^1] == '.' ||
            normalized.Any(character => !(char.IsAsciiLetterOrDigit(character) || character is '.' or '-' or '_')))
            throw new ArgumentException("Offering identifiers use 1-128 lowercase ASCII letters, digits, dots, hyphens, or underscores.", nameof(value));

        Value = normalized;
    }

    public string Value { get; }
    public override string ToString() => Value;
}

/// <summary>Economic institution represented by an offering; this does not describe a physical building.</summary>
public enum InstitutionOfferingKind
{
    Exchange,
    Casino,
    Bank,
    MarketHall,
    TabletopShop,
    PersonalVault
}

/// <summary>Evidence-backed maturity of the economic capability, not the readiness of a host or building.</summary>
public enum InstitutionOfferingMaturity
{
    Concept,
    Specified,
    Experimental,
    Implemented
}

/// <summary>Interaction the offering can truthfully advertise as supported by its current Economy contract.</summary>
public enum InstitutionInteractionIntent
{
    InspectOffering,
    BrowseCatalog,
    InspectAccountMetadata,
    PlayWithoutWager,
    PlaceSimulatedWager
}

/// <summary>Trusted host conditions required before a host may expose a protected offering.</summary>
public enum InstitutionAuthorizationRequirement
{
    AuthenticatedHostPrincipal,
    TrustedProfileIdentity,
    HostAuthorization,
    DurableHostPersistence
}

/// <summary>Provenance for the source material supporting an offering declaration.</summary>
public sealed record InstitutionOfferingProvenance
{
    public InstitutionOfferingProvenance(Uri sourceRepository, string sourceArtifact, string sourceRevision)
    {
        ArgumentNullException.ThrowIfNull(sourceRepository);
        if (!sourceRepository.IsAbsoluteUri || sourceRepository.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("Source repository must be an absolute HTTPS URI.", nameof(sourceRepository));
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceArtifact);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRevision);
        var revision = sourceRevision.Trim();
        if (revision.Length != 40 || revision.Any(character => !Uri.IsHexDigit(character)))
            throw new ArgumentException("Source revision must be an immutable 40-character Git commit SHA.", nameof(sourceRevision));

        SourceRepository = sourceRepository;
        SourceArtifact = sourceArtifact.Trim();
        SourceRevision = revision.ToLowerInvariant();
    }

    public Uri SourceRepository { get; }
    public string SourceArtifact { get; }
    public string SourceRevision { get; }
}

/// <summary>A source-backed reference to an independently selectable Economy capability.</summary>
public sealed record InstitutionEconomicCapability
{
    public InstitutionEconomicCapability(CapabilityId capabilityId, CapabilityMaturity maturity, string evidence)
    {
        if (string.IsNullOrWhiteSpace(capabilityId.Value))
            throw new ArgumentException("A capability identifier is required.", nameof(capabilityId));
        if (!Enum.IsDefined(maturity))
            throw new ArgumentOutOfRangeException(nameof(maturity));
        ArgumentException.ThrowIfNullOrWhiteSpace(evidence);

        CapabilityId = capabilityId;
        Maturity = maturity;
        Evidence = evidence.Trim();
    }

    public CapabilityId CapabilityId { get; }
    public CapabilityMaturity Maturity { get; }
    public string Evidence { get; }
}

/// <summary>
/// Host-neutral, data-only projection of one Economy institution or venue.
/// It declares economic meaning and evidence, never physical geometry or executable host behavior.
/// </summary>
public sealed record InstitutionOffering
{
    private readonly IReadOnlyList<InstitutionEconomicCapability> _capabilities;
    private readonly IReadOnlyList<InstitutionInteractionIntent> _supportedIntents;
    private readonly IReadOnlyList<InstitutionAuthorizationRequirement> _authorizationRequirements;

    public InstitutionOffering(
        InstitutionOfferingId id,
        int revision,
        string name,
        InstitutionOfferingKind kind,
        InstitutionOfferingMaturity maturity,
        InstitutionOfferingProvenance provenance,
        IEnumerable<InstitutionEconomicCapability> capabilities,
        IEnumerable<InstitutionInteractionIntent> supportedIntents,
        IEnumerable<InstitutionAuthorizationRequirement>? authorizationRequirements = null)
    {
        if (string.IsNullOrWhiteSpace(id.Value))
            throw new ArgumentException("An offering identifier is required.", nameof(id));
        if (revision < 1)
            throw new ArgumentOutOfRangeException(nameof(revision));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if (!Enum.IsDefined(maturity))
            throw new ArgumentOutOfRangeException(nameof(maturity));
        ArgumentNullException.ThrowIfNull(provenance);
        ArgumentNullException.ThrowIfNull(capabilities);
        ArgumentNullException.ThrowIfNull(supportedIntents);

        var capabilitySnapshot = capabilities.ToArray();
        var intentSnapshot = supportedIntents.ToArray();
        var authorizationSnapshot = (authorizationRequirements ?? Array.Empty<InstitutionAuthorizationRequirement>()).ToArray();
        if (capabilitySnapshot.Any(item => item is null) ||
            capabilitySnapshot.Select(item => item.CapabilityId).Distinct().Count() != capabilitySnapshot.Length)
            throw new ArgumentException("Capability references must be non-null and unique.", nameof(capabilities));
        if (intentSnapshot.Any(item => !Enum.IsDefined(item)) ||
            intentSnapshot.Distinct().Count() != intentSnapshot.Length)
            throw new ArgumentException("Supported interaction intents must be valid and unique.", nameof(supportedIntents));
        if (authorizationSnapshot.Any(item => !Enum.IsDefined(item)) ||
            authorizationSnapshot.Distinct().Count() != authorizationSnapshot.Length)
            throw new ArgumentException("Authorization requirements must be valid and unique.", nameof(authorizationRequirements));
        if (kind == InstitutionOfferingKind.PersonalVault &&
            !authorizationSnapshot.Contains(InstitutionAuthorizationRequirement.AuthenticatedHostPrincipal))
            throw new ArgumentException("Personal vault offerings require an authenticated host principal.", nameof(authorizationRequirements));

        Id = id;
        Revision = revision;
        Name = name.Trim();
        Kind = kind;
        Maturity = maturity;
        Provenance = provenance;
        _capabilities = Array.AsReadOnly(capabilitySnapshot);
        _supportedIntents = Array.AsReadOnly(intentSnapshot);
        _authorizationRequirements = Array.AsReadOnly(authorizationSnapshot);
    }

    public InstitutionOfferingId Id { get; }
    public int Revision { get; }
    public string Name { get; }
    public InstitutionOfferingKind Kind { get; }
    public InstitutionOfferingMaturity Maturity { get; }
    public InstitutionOfferingProvenance Provenance { get; }
    public IReadOnlyList<InstitutionEconomicCapability> Capabilities => _capabilities;
    public IReadOnlyList<InstitutionInteractionIntent> SupportedIntents => _supportedIntents;
    public IReadOnlyList<InstitutionAuthorizationRequirement> AuthorizationRequirements => _authorizationRequirements;
}

/// <summary>Immutable snapshot of Economy's institution offerings, keyed by stable semantic identity.</summary>
public sealed class InstitutionOfferingCatalog
{
    private readonly IReadOnlyDictionary<InstitutionOfferingId, InstitutionOffering> _offerings;

    public InstitutionOfferingCatalog(IEnumerable<InstitutionOffering> offerings)
    {
        ArgumentNullException.ThrowIfNull(offerings);
        var snapshot = offerings.ToArray();
        if (snapshot.Any(offering => offering is null))
            throw new ArgumentException("An offering catalog cannot contain null entries.", nameof(offerings));
        if (snapshot.Select(offering => offering.Id).Distinct().Count() != snapshot.Length)
            throw new ArgumentException("Offering identifiers must be unique.", nameof(offerings));

        _offerings = new System.Collections.ObjectModel.ReadOnlyDictionary<InstitutionOfferingId, InstitutionOffering>(
            snapshot.ToDictionary(offering => offering.Id));
    }

    public IReadOnlyCollection<InstitutionOffering> Offerings => _offerings.Values
        .OrderBy(offering => offering.Id.Value, StringComparer.Ordinal)
        .ToArray();

    public bool TryGet(InstitutionOfferingId id, out InstitutionOffering? offering) =>
        _offerings.TryGetValue(id, out offering);
}
