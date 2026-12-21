namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Data-only description of a fictional informal or shadow-market network.
/// It is not a transaction processor, real-world marketplace, identity system, or access-control mechanism.
/// </summary>
public sealed class InformalMarketNetwork
{
    private readonly IReadOnlyList<MarketParticipant> _participants;
    private readonly IReadOnlyList<MarketOffer> _offers;
    private readonly IReadOnlyList<MarketObligation> _obligations;
    private readonly IReadOnlyList<MarketEvidence> _evidence;

    public InformalMarketNetwork(
        string id,
        string name,
        InformalMarketType type,
        IEnumerable<MarketParticipant> participants,
        IEnumerable<MarketOffer> offers,
        IEnumerable<MarketObligation> obligations,
        IEnumerable<MarketEvidence> evidence)
    {
        Id = NormalizeId(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        ArgumentNullException.ThrowIfNull(participants);
        ArgumentNullException.ThrowIfNull(offers);
        ArgumentNullException.ThrowIfNull(obligations);
        ArgumentNullException.ThrowIfNull(evidence);

        var participantSnapshot = participants.ToArray();
        var offerSnapshot = offers.ToArray();
        var obligationSnapshot = obligations.ToArray();
        var evidenceSnapshot = evidence.ToArray();

        EnsureUnique(participantSnapshot.Select(x => x.Id), "participant");
        EnsureUnique(offerSnapshot.Select(x => x.Id), "offer");
        EnsureUnique(obligationSnapshot.Select(x => x.Id), "obligation");
        EnsureUnique(evidenceSnapshot.Select(x => x.Id), "evidence");

        var participantIds = participantSnapshot.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        if (offerSnapshot.Any(x => !participantIds.Contains(x.PublisherId)))
            throw new ArgumentException("Every offer publisher must be a participant.", nameof(offers));
        if (obligationSnapshot.Any(x => !participantIds.Contains(x.DebtorId) || !participantIds.Contains(x.CreditorId)))
            throw new ArgumentException("Every obligation debtor and creditor must be participants.", nameof(obligations));

        Name = name.Trim();
        Type = type;
        _participants = Array.AsReadOnly(participantSnapshot);
        _offers = Array.AsReadOnly(offerSnapshot);
        _obligations = Array.AsReadOnly(obligationSnapshot);
        _evidence = Array.AsReadOnly(evidenceSnapshot);
    }

    public string Id { get; }
    public string Name { get; }
    public InformalMarketType Type { get; }
    public IReadOnlyList<MarketParticipant> Participants => _participants;
    public IReadOnlyList<MarketOffer> Offers => _offers;
    public IReadOnlyList<MarketObligation> Obligations => _obligations;
    public IReadOnlyList<MarketEvidence> Evidence => _evidence;

    private static string NormalizeId(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var id = value.Trim().ToLowerInvariant();
        if (id.Length > 128 || id[0] == '.' || id[^1] == '.' ||
            id.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_')))
            throw new ArgumentException("Identifiers use lowercase ASCII letters, digits, dots, hyphens, or underscores.", parameterName);
        return id;
    }

    private static void EnsureUnique(IEnumerable<string> ids, string kind)
    {
        var values = ids.ToArray();
        if (values.Any(string.IsNullOrWhiteSpace) || values.Distinct(StringComparer.Ordinal).Count() != values.Length)
            throw new ArgumentException($"Market {kind} identifiers must be non-empty and unique.");
    }
}

public enum InformalMarketType { CommunityExchange, ShadowMarket }
public enum MarketParticipantRole { Resident, Vendor, Broker, Supplier, Buyer, MutualAidGroup, LegitimateFront }
public enum MarketVisibility { Public, Discreet, Restricted }
public enum MarketEvidenceStatus { Rumor, Reported, Corroborated, Verified }
public enum MarketObligationKind { Favor, Barter, Labor, Debt, Delivery, Restitution }
public enum MarketObligationStatus { Proposed, Accepted, Fulfilled, Disputed, Defaulted }
public enum MarketExposureLevel { Low, Guarded, Elevated, Severe }

/// <summary>Fictional actor identity within this network; it is not an authenticated host identity.</summary>
public sealed record MarketParticipant(string Id, string DisplayName, MarketParticipantRole Role)
{
    public string Id { get; } = Required(Id, nameof(Id));
    public string DisplayName { get; } = Required(DisplayName, nameof(DisplayName));
    public MarketParticipantRole Role { get; } = Enum.IsDefined(Role) ? Role : throw new ArgumentOutOfRangeException(nameof(Role));

    private static string Required(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim();
    }
}

/// <summary>A fictional offer; consideration is descriptive and never implies redeemable currency.</summary>
public sealed record MarketOffer(
    string Id,
    string PublisherId,
    string Description,
    string Consideration,
    MarketVisibility Visibility,
    MarketExposureLevel Exposure)
{
    public string Id { get; } = Required(Id, nameof(Id));
    public string PublisherId { get; } = Required(PublisherId, nameof(PublisherId));
    public string Description { get; } = Required(Description, nameof(Description));
    public string Consideration { get; } = Required(Consideration, nameof(Consideration));
    public MarketVisibility Visibility { get; } = Enum.IsDefined(Visibility) ? Visibility : throw new ArgumentOutOfRangeException(nameof(Visibility));
    public MarketExposureLevel Exposure { get; } = Enum.IsDefined(Exposure) ? Exposure : throw new ArgumentOutOfRangeException(nameof(Exposure));

    private static string Required(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim();
    }
}

/// <summary>Non-currency reciprocal obligation. Monetary settlement remains in SimulationLedger.</summary>
public sealed record MarketObligation(
    string Id,
    string DebtorId,
    string CreditorId,
    MarketObligationKind Kind,
    string Description,
    MarketObligationStatus Status)
{
    public string Id { get; } = Required(Id, nameof(Id));
    public string DebtorId { get; } = Required(DebtorId, nameof(DebtorId));
    public string CreditorId { get; } = Required(CreditorId, nameof(CreditorId));
    public MarketObligationKind Kind { get; } = Enum.IsDefined(Kind) ? Kind : throw new ArgumentOutOfRangeException(nameof(Kind));
    public string Description { get; } = Required(Description, nameof(Description));
    public MarketObligationStatus Status { get; } = Enum.IsDefined(Status) ? Status : throw new ArgumentOutOfRangeException(nameof(Status));

    private static string Required(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim();
    }
}

/// <summary>Provenance-weighted statement; rumor is deliberately distinct from verified fact.</summary>
public sealed record MarketEvidence(
    string Id,
    string SubjectId,
    string Statement,
    MarketEvidenceStatus Status,
    string Source)
{
    public string Id { get; } = Required(Id, nameof(Id));
    public string SubjectId { get; } = Required(SubjectId, nameof(SubjectId));
    public string Statement { get; } = Required(Statement, nameof(Statement));
    public MarketEvidenceStatus Status { get; } = Enum.IsDefined(Status) ? Status : throw new ArgumentOutOfRangeException(nameof(Status));
    public string Source { get; } = Required(Source, nameof(Source));

    private static string Required(string value, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return value.Trim();
    }
}
