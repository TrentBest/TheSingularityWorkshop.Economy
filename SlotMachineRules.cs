namespace TheSingularityWorkshop.Economy;

/// <summary>Classifies the rule that produced a slot-machine payout.</summary>
public enum SlotMachineOutcomeKind
{
    NoWin,
    GuaranteedReturn,
    Pair,
    ThreeOfAKind
}

/// <summary>
/// Immutable, host-neutral slot-machine configuration. Multipliers are gross payout
/// multiples, including any returned stake. A guaranteed multiplier applies to every spin.
/// </summary>
public sealed class SlotMachineDefinition
{
    public SlotMachineDefinition(
        Guid id,
        string version,
        SimulatedCurrency currency,
        IEnumerable<string> symbols,
        IReadOnlyDictionary<string, decimal> pairGrossMultipliers,
        IReadOnlyDictionary<string, decimal> threeOfAKindGrossMultipliers,
        decimal? guaranteedGrossMultiplier = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("An activity identifier is required.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(symbols);
        ArgumentNullException.ThrowIfNull(pairGrossMultipliers);
        ArgumentNullException.ThrowIfNull(threeOfAKindGrossMultipliers);

        var symbolArray = symbols.Select(s => s?.Trim() ?? string.Empty).ToArray();
        if (symbolArray.Length < 2 || symbolArray.Any(string.IsNullOrWhiteSpace) ||
            symbolArray.Distinct(StringComparer.Ordinal).Count() != symbolArray.Length)
            throw new ArgumentException("At least two distinct, non-empty symbols are required.", nameof(symbols));

        ValidatePaytable(pairGrossMultipliers, symbolArray, nameof(pairGrossMultipliers));
        ValidatePaytable(threeOfAKindGrossMultipliers, symbolArray, nameof(threeOfAKindGrossMultipliers));
        if (guaranteedGrossMultiplier is < 0m)
            throw new ArgumentOutOfRangeException(nameof(guaranteedGrossMultiplier));

        Id = id;
        Version = version.Trim();
        Currency = currency;
        Symbols = Array.AsReadOnly(symbolArray);
        PairGrossMultipliers = new System.Collections.ObjectModel.ReadOnlyDictionary<string, decimal>(
            pairGrossMultipliers.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal));
        ThreeOfAKindGrossMultipliers = new System.Collections.ObjectModel.ReadOnlyDictionary<string, decimal>(
            threeOfAKindGrossMultipliers.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal));
        GuaranteedGrossMultiplier = guaranteedGrossMultiplier;
    }

    public Guid Id { get; }
    public string Version { get; }
    public SimulatedCurrency Currency { get; }
    public IReadOnlyList<string> Symbols { get; }
    public IReadOnlyDictionary<string, decimal> PairGrossMultipliers { get; }
    public IReadOnlyDictionary<string, decimal> ThreeOfAKindGrossMultipliers { get; }
    public decimal? GuaranteedGrossMultiplier { get; }

    private static void ValidatePaytable(
        IReadOnlyDictionary<string, decimal> table,
        IReadOnlyCollection<string> symbols,
        string parameterName)
    {
        foreach (var entry in table)
        {
            if (!symbols.Contains(entry.Key, StringComparer.Ordinal))
                throw new ArgumentException($"Paytable symbol '{entry.Key}' is not configured.", parameterName);
            if (entry.Value < 0m)
                throw new ArgumentOutOfRangeException(parameterName, "Gross payout multipliers cannot be negative.");
        }
    }
}

/// <summary>Supplies a random reel index; upper bound is exclusive.</summary>
public interface ISlotMachineRandomSource
{
    int Next(int minimumInclusive, int maximumExclusive);
}

/// <summary>Non-cryptographic platform random source for local simulation.</summary>
public sealed class SystemSlotMachineRandomSource : ISlotMachineRandomSource
{
    public int Next(int minimumInclusive, int maximumExclusive) =>
        Random.Shared.Next(minimumInclusive, maximumExclusive);
}

/// <summary>Immutable, authoritative outcome for one completed slot-machine spin.</summary>
public sealed record SlotMachineDecision(
    Guid SpinId,
    Guid ActivityId,
    string RuleVersion,
    IReadOnlyList<string> Symbols,
    SlotMachineOutcomeKind Outcome,
    SimulatedAmount Stake,
    SimulatedAmount GrossPayout,
    decimal GrossPayoutMultiplier,
    decimal NetChange);

/// <summary>
/// Evaluates three already-resolved reel symbols. This pure rule layer does not animate,
/// generate randomness, place wagers, issue value, or mutate a ledger.
/// </summary>
public static class SlotMachineRules
{
    public static SlotMachineDecision Resolve(
        SlotMachineDefinition definition,
        Guid spinId,
        SimulatedAmount stake,
        IReadOnlyList<string> resolvedSymbols)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(resolvedSymbols);
        if (spinId == Guid.Empty) throw new ArgumentException("A spin identifier is required.", nameof(spinId));
        if (stake.Value <= 0m) throw new ArgumentOutOfRangeException(nameof(stake), "A spin stake must be positive.");
        if (stake.CurrencyId != definition.Currency.Id)
            throw new InvalidOperationException("Spin stake currency must match the machine currency.");
        if (resolvedSymbols.Count != 3 || resolvedSymbols.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A slot spin must contain exactly three non-empty symbols.", nameof(resolvedSymbols));
        if (resolvedSymbols.Any(s => !definition.Symbols.Contains(s, StringComparer.Ordinal)))
            throw new ArgumentException("A resolved reel symbol is not part of the machine definition.", nameof(resolvedSymbols));

        var triple = resolvedSymbols[0] == resolvedSymbols[1] && resolvedSymbols[1] == resolvedSymbols[2];
        var pair = !triple && (resolvedSymbols[0] == resolvedSymbols[1] ||
                               resolvedSymbols[0] == resolvedSymbols[2] ||
                               resolvedSymbols[1] == resolvedSymbols[2]);

        var multiplier = 0m;
        var outcome = SlotMachineOutcomeKind.NoWin;
        if (triple && definition.ThreeOfAKindGrossMultipliers.TryGetValue(resolvedSymbols[0], out var tripleMultiplier))
        {
            multiplier = tripleMultiplier;
            outcome = SlotMachineOutcomeKind.ThreeOfAKind;
        }
        else if (pair)
        {
            var pairSymbol = resolvedSymbols[0] == resolvedSymbols[1] || resolvedSymbols[0] == resolvedSymbols[2]
                ? resolvedSymbols[0]
                : resolvedSymbols[1];
            if (definition.PairGrossMultipliers.TryGetValue(pairSymbol, out var pairMultiplier))
            {
                multiplier = pairMultiplier;
                outcome = SlotMachineOutcomeKind.Pair;
            }
        }

        if (definition.GuaranteedGrossMultiplier is decimal guaranteed && multiplier < guaranteed)
        {
            multiplier = guaranteed;
            if (outcome == SlotMachineOutcomeKind.NoWin)
                outcome = SlotMachineOutcomeKind.GuaranteedReturn;
        }

        var grossValue = decimal.Round(
            checked(stake.Value * multiplier),
            definition.Currency.DecimalPlaces,
            MidpointRounding.AwayFromZero);
        var grossPayout = new SimulatedAmount(grossValue, definition.Currency.Id);
        var symbols = Array.AsReadOnly(resolvedSymbols.ToArray());
        return new SlotMachineDecision(
            spinId, definition.Id, definition.Version, symbols, outcome,
            stake, grossPayout, multiplier, grossValue - stake.Value);
    }
}

/// <summary>
/// Resolves a spin using an injected random source, then delegates all payout semantics
/// to SlotMachineRules. The random source is not a cryptographic or audited randomness service.
/// </summary>
public sealed class SlotMachineEngine
{
    private readonly SlotMachineDefinition _definition;
    private readonly ISlotMachineRandomSource _random;

    public SlotMachineEngine(SlotMachineDefinition definition, ISlotMachineRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(random);
        _definition = definition;
        _random = random;
    }

    public SlotMachineDecision Spin(Guid spinId, SimulatedAmount stake)
    {
        var symbols = new string[3];
        for (var reel = 0; reel < symbols.Length; reel++)
        {
            var index = _random.Next(0, _definition.Symbols.Count);
            if (index < 0 || index >= _definition.Symbols.Count)
                throw new InvalidOperationException("The random source returned an index outside the configured reel.");
            symbols[reel] = _definition.Symbols[index];
        }

        return SlotMachineRules.Resolve(_definition, spinId, stake, symbols);
    }
}
