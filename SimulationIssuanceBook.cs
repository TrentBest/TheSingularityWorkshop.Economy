namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Declares an explicit policy for creating fictional simulated value in one ledger account.
/// A null maximum-total value is an intentional unbounded lifetime policy, not an unknown limit.
/// </summary>
public sealed record SimulationIssuancePolicy
{
    public SimulationIssuancePolicy(
        Guid id,
        string version,
        string name,
        string reason,
        Guid destinationAccountId,
        SimulatedCurrencyId currencyId,
        decimal maximumPerOperation,
        decimal? maximumTotalIssuance,
        bool isExperimental)
    {
        if (id == Guid.Empty) throw new ArgumentException("A policy identifier is required.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        if (destinationAccountId == Guid.Empty)
            throw new ArgumentException("A destination account is required.", nameof(destinationAccountId));
        if (currencyId.Value == Guid.Empty)
            throw new ArgumentException("A simulated currency is required.", nameof(currencyId));
        if (maximumPerOperation <= 0m)
            throw new ArgumentOutOfRangeException(nameof(maximumPerOperation));
        if (maximumTotalIssuance is <= 0m)
            throw new ArgumentOutOfRangeException(nameof(maximumTotalIssuance));

        Id = id;
        Version = version.Trim();
        Name = name.Trim();
        Reason = reason.Trim();
        DestinationAccountId = destinationAccountId;
        CurrencyId = currencyId;
        MaximumPerOperation = maximumPerOperation;
        MaximumTotalIssuance = maximumTotalIssuance;
        IsExperimental = isExperimental;
    }

    public Guid Id { get; }
    public string Version { get; }
    public string Name { get; }
    public string Reason { get; }
    public Guid DestinationAccountId { get; }
    public SimulatedCurrencyId CurrencyId { get; }
    public decimal MaximumPerOperation { get; }
    public decimal? MaximumTotalIssuance { get; }
    public bool AllowsUnboundedLifetimeIssuance => MaximumTotalIssuance is null;
    public bool IsExperimental { get; }
}

/// <summary>Policy-linked evidence for one explicit simulated issuance.</summary>
public sealed record SimulationIssuanceReceipt(
    Guid PolicyId,
    string PolicyVersion,
    string PolicyName,
    string Reason,
    SimulatedAmount Amount,
    decimal CumulativePolicyIssuance,
    SimulationLedgerReceipt LedgerReceipt,
    bool IsReplay);

/// <summary>
/// Applies registered issuance policies through SimulationLedger.Issue.
/// Policy caps, operation identity, and policy-linked receipts are process-local.
/// The underlying ledger remains the canonical balance/journal authority.
/// </summary>
public sealed class SimulationIssuanceBook
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly Dictionary<Guid, SimulationIssuancePolicy> _policies = new();
    private readonly Dictionary<Guid, decimal> _issuedTotals = new();
    private readonly Dictionary<Guid, (string Fingerprint, SimulationIssuanceReceipt Receipt)> _operations = new();

    public SimulationIssuanceBook(SimulationLedger ledger)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        _ledger = ledger;
    }

    /// <summary>Registers one immutable issuance policy for a previously registered account.</summary>
    public void RegisterPolicy(SimulationIssuancePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        lock (_sync)
        {
            if (_policies.ContainsKey(policy.Id))
                throw new InvalidOperationException("The issuance policy is already registered.");

            // Validate that the destination exists before any issuance can be requested.
            _ = _ledger.GetBalance(policy.DestinationAccountId);
            _policies.Add(policy.Id, policy);
            _issuedTotals.Add(policy.Id, 0m);
        }
    }

    /// <summary>
    /// Issues value under a registered policy. Exact operation retries replay the same receipt;
    /// reusing an operation identifier for different policy/value is rejected.
    /// </summary>
    public SimulationIssuanceReceipt Issue(
        Guid operationId,
        Guid policyId,
        SimulatedAmount amount,
        DateTimeOffset occurredAt)
    {
        if (operationId == Guid.Empty)
            throw new ArgumentException("An issuance operation identifier is required.", nameof(operationId));
        if (amount.Value <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Issued value must be positive.");

        lock (_sync)
        {
            if (!_policies.TryGetValue(policyId, out var policy))
                throw new KeyNotFoundException("The issuance policy is not registered.");

            var fingerprint = $"{policy.Id:N}:{policy.Version}:{amount.Value}:{amount.CurrencyId.Value:N}";
            if (_operations.TryGetValue(operationId, out var existing))
            {
                if (!StringComparer.Ordinal.Equals(existing.Fingerprint, fingerprint))
                    throw new InvalidOperationException("The operation identifier was already used for a different issuance request.");
                return existing.Receipt with
                {
                    LedgerReceipt = existing.Receipt.LedgerReceipt with { IsReplay = true },
                    IsReplay = true
                };
            }

            if (amount.CurrencyId != policy.CurrencyId)
                throw new InvalidOperationException("Issued currency must match the policy currency.");
            if (amount.Value > policy.MaximumPerOperation)
                throw new InvalidOperationException("Issuance exceeds the policy's per-operation maximum.");

            var currentTotal = _issuedTotals[policy.Id];
            var nextTotal = checked(currentTotal + amount.Value);
            if (policy.MaximumTotalIssuance is decimal maximum && nextTotal > maximum)
                throw new InvalidOperationException("Issuance exceeds the policy's cumulative maximum.");

            var ledgerReceipt = _ledger.Issue(
                operationId, policy.DestinationAccountId, amount, occurredAt);
            var receipt = new SimulationIssuanceReceipt(
                policy.Id, policy.Version, policy.Name, policy.Reason,
                amount, nextTotal, ledgerReceipt, false);

            _issuedTotals[policy.Id] = nextTotal;
            _operations.Add(operationId, (fingerprint, receipt));
            return receipt;
        }
    }

    /// <summary>Returns the total value issued under a registered policy in this process.</summary>
    public decimal GetIssuedTotal(Guid policyId)
    {
        lock (_sync)
        {
            if (!_issuedTotals.TryGetValue(policyId, out var total))
                throw new KeyNotFoundException("The issuance policy is not registered.");
            return total;
        }
    }
}
