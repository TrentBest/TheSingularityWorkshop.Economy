namespace TheSingularityWorkshop.Economy;

/// <summary>
/// A host-authorized employment agreement for a fictional economy. Economy validates
/// economic identities and settles wages; the host remains responsible for hiring,
/// worker identity, authorization, and evidence that work was completed.
/// </summary>
public sealed record EmploymentAgreement
{
    public EmploymentAgreement(
        Guid id,
        EconomyEntityId employer,
        EconomyEntityId employee,
        Guid employerAccountId,
        Guid employeeAccountId,
        SimulatedCurrencyId currencyId,
        decimal wagePerUnit,
        int maximumUnitsPerSettlement,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("An agreement identifier is required.", nameof(id));
        if (employer.Value == Guid.Empty) throw new ArgumentException("An employer is required.", nameof(employer));
        if (employee.Value == Guid.Empty) throw new ArgumentException("An employee is required.", nameof(employee));
        if (employer == employee) throw new ArgumentException("An employer cannot employ itself.", nameof(employee));
        if (employerAccountId == Guid.Empty) throw new ArgumentException("An employer account is required.", nameof(employerAccountId));
        if (employeeAccountId == Guid.Empty) throw new ArgumentException("An employee account is required.", nameof(employeeAccountId));
        if (employerAccountId == employeeAccountId) throw new ArgumentException("Employment requires separate employer and employee accounts.");
        if (currencyId.Value == Guid.Empty) throw new ArgumentException("A simulated currency is required.", nameof(currencyId));
        if (wagePerUnit <= 0m) throw new ArgumentOutOfRangeException(nameof(wagePerUnit));
        if (maximumUnitsPerSettlement <= 0) throw new ArgumentOutOfRangeException(nameof(maximumUnitsPerSettlement));
        if (endsAt <= startsAt) throw new ArgumentException("The agreement end must be after its start.", nameof(endsAt));

        Id = id;
        Employer = employer;
        Employee = employee;
        EmployerAccountId = employerAccountId;
        EmployeeAccountId = employeeAccountId;
        CurrencyId = currencyId;
        WagePerUnit = wagePerUnit;
        MaximumUnitsPerSettlement = maximumUnitsPerSettlement;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    public Guid Id { get; }
    public EconomyEntityId Employer { get; }
    public EconomyEntityId Employee { get; }
    public Guid EmployerAccountId { get; }
    public Guid EmployeeAccountId { get; }
    public SimulatedCurrencyId CurrencyId { get; }
    public decimal WagePerUnit { get; }
    public int MaximumUnitsPerSettlement { get; }
    public DateTimeOffset StartsAt { get; }
    public DateTimeOffset EndsAt { get; }
}

/// <summary>Auditable result of one accepted work-completion wage settlement.</summary>
public sealed record EmploymentWageReceipt(
    Guid OperationId,
    Guid AgreementId,
    Guid WorkEventId,
    EconomyEntityId Employer,
    EconomyEntityId Employee,
    int Units,
    SimulatedAmount GrossWage,
    SimulationLedgerReceipt LedgerReceipt,
    bool IsReplay = false);

/// <summary>
/// Process-local employment agreement and wage coordinator backed by SimulationLedger.
/// Work-event IDs and operation IDs are independently unique; exact retries are replayed.
/// This is not a durable payroll service or an authentication/work-verification system.
/// </summary>
public sealed class EmploymentBook
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly Dictionary<Guid, EmploymentAgreement> _agreements = new();
    private readonly Dictionary<Guid, EmploymentWageReceipt> _receipts = new();
    private readonly Dictionary<Guid, WageFingerprint> _operations = new();
    private readonly Dictionary<Guid, Guid> _workEvents = new();

    public EmploymentBook(SimulationLedger ledger) =>
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));

    /// <summary>Registers an agreement only when both accounts match the declared parties and currency.</summary>
    public void RegisterAgreement(EmploymentAgreement agreement)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        lock (_sync)
        {
            if (_agreements.ContainsKey(agreement.Id))
                throw new InvalidOperationException($"Employment agreement {agreement.Id} is already registered.");

            _ledger.ValidateAccountOwner(agreement.EmployerAccountId, agreement.Employer);
            _ledger.ValidateAccountOwner(agreement.EmployeeAccountId, agreement.Employee);
            _ledger.ValidateAccountCurrency(agreement.EmployerAccountId, agreement.CurrencyId);
            _ledger.ValidateAccountCurrency(agreement.EmployeeAccountId, agreement.CurrencyId);
            _agreements.Add(agreement.Id, agreement);
        }
    }

    /// <summary>
    /// Pays an agreed wage for host-verified completed work. The host must authorize the
    /// caller and validate the work event before invoking this method.
    /// </summary>
    public EmploymentWageReceipt PayWage(
        Guid operationId,
        Guid agreementId,
        Guid workEventId,
        int units,
        DateTimeOffset completedAt)
    {
        if (operationId == Guid.Empty) throw new ArgumentException("An operation identifier is required.", nameof(operationId));
        if (agreementId == Guid.Empty) throw new ArgumentException("An agreement identifier is required.", nameof(agreementId));
        if (workEventId == Guid.Empty) throw new ArgumentException("A work-event identifier is required.", nameof(workEventId));
        if (units <= 0) throw new ArgumentOutOfRangeException(nameof(units));

        lock (_sync)
        {
            if (_operations.TryGetValue(operationId, out var prior))
            {
                var requested = new WageFingerprint(agreementId, workEventId, units);
                if (prior != requested)
                    throw new InvalidOperationException("The wage operation identifier was already used for a different request.");
                return _receipts[operationId] with
                {
                    IsReplay = true,
                    LedgerReceipt = _receipts[operationId].LedgerReceipt with { IsReplay = true }
                };
            }

            if (_workEvents.TryGetValue(workEventId, out var priorOperation))
                throw new InvalidOperationException(
                    priorOperation == operationId
                        ? "The work event was already settled."
                        : "A work event can be settled only once.");

            if (!_agreements.TryGetValue(agreementId, out var agreement))
                throw new KeyNotFoundException($"Employment agreement {agreementId} is not registered.");
            if (completedAt < agreement.StartsAt || completedAt > agreement.EndsAt)
                throw new InvalidOperationException("The work completion falls outside the employment agreement.");
            if (units > agreement.MaximumUnitsPerSettlement)
                throw new InvalidOperationException("The work completion exceeds the agreement's settlement limit.");

            var total = checked(agreement.WagePerUnit * units);
            var amount = new SimulatedAmount(total, agreement.CurrencyId);
            var ledgerReceipt = _ledger.Transfer(
                operationId, agreement.EmployerAccountId, agreement.EmployeeAccountId, amount, completedAt);
            var receipt = new EmploymentWageReceipt(
                operationId, agreement.Id, workEventId, agreement.Employer, agreement.Employee,
                units, amount, ledgerReceipt);

            _operations.Add(operationId, new WageFingerprint(agreementId, workEventId, units));
            _workEvents.Add(workEventId, operationId);
            _receipts.Add(operationId, receipt);
            return receipt;
        }
    }

    /// <summary>Returns wage receipts in settlement order-independent snapshot form.</summary>
    public IReadOnlyList<EmploymentWageReceipt> History
    {
        get
        {
            lock (_sync)
                return Array.AsReadOnly(_receipts.Values.OrderBy(receipt => receipt.LedgerReceipt.OccurredAt)
                    .ThenBy(receipt => receipt.OperationId).ToArray());
        }
    }

    private readonly record struct WageFingerprint(Guid AgreementId, Guid WorkEventId, int Units);
}
