namespace TheSingularityWorkshop.Economy;

/// <summary>Stable identity for an institution in a simulated banking environment.</summary>
public readonly record struct BankInstitutionId(Guid Value)
{
    public static BankInstitutionId New() => new(Guid.NewGuid());
}

/// <summary>Stable identity for bank-deposit metadata; it is not a spendable account balance.</summary>
public readonly record struct BankDepositAccountId(Guid Value)
{
    public static BankDepositAccountId New() => new(Guid.NewGuid());
}

/// <summary>
/// Describes a deposit relationship around an existing simulated ledger account.
/// The ledger account remains the sole source of spendable cash and balance history.
/// </summary>
public sealed record BankDepositAccount
{
    public BankDepositAccount(
        BankDepositAccountId id,
        BankInstitutionId institutionId,
        Guid ledgerAccountId,
        EconomyEntityId owner,
        SimulatedCurrencyId currencyId,
        DateTimeOffset openedAt,
        string displayLabel)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("A deposit-account identity is required.", nameof(id));
        if (institutionId.Value == Guid.Empty)
            throw new ArgumentException("A bank institution identity is required.", nameof(institutionId));
        if (ledgerAccountId == Guid.Empty)
            throw new ArgumentException("A canonical ledger-account reference is required.", nameof(ledgerAccountId));
        if (owner.Value == Guid.Empty)
            throw new ArgumentException("A deposit-account owner is required.", nameof(owner));
        if (currencyId.Value == Guid.Empty)
            throw new ArgumentException("A simulated currency identity is required.", nameof(currencyId));
        ArgumentException.ThrowIfNullOrWhiteSpace(displayLabel);

        Id = id;
        InstitutionId = institutionId;
        LedgerAccountId = ledgerAccountId;
        Owner = owner;
        CurrencyId = currencyId;
        OpenedAt = openedAt;
        DisplayLabel = displayLabel.Trim();
    }

    public BankDepositAccountId Id { get; }
    public BankInstitutionId InstitutionId { get; }
    public Guid LedgerAccountId { get; }
    public EconomyEntityId Owner { get; }
    public SimulatedCurrencyId CurrencyId { get; }
    public DateTimeOffset OpenedAt { get; }
    public string DisplayLabel { get; }
}

/// <summary>
/// Process-local registry for simulated deposit-account metadata.
/// It never stores, copies, or calculates a cash balance; all cash remains in SimulationLedger.
/// </summary>
public sealed class BankDepositAccountBook
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly Dictionary<BankDepositAccountId, BankDepositAccount> _accounts = new();
    private readonly Dictionary<Guid, BankDepositAccountId> _ledgerAccounts = new();
    private readonly Dictionary<Guid, string> _operations = new();

    public BankDepositAccountBook(SimulationLedger ledger)
    {
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
    }

    /// <summary>Registers metadata only after its owner and currency match a canonical ledger account.</summary>
    public BankDepositAccount Register(BankDepositAccount account, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(account);
        if (operationId == Guid.Empty)
            throw new ArgumentException("A registration operation identity is required.", nameof(operationId));

        var fingerprint = $"{account.Id.Value:N}:{account.InstitutionId.Value:N}:{account.LedgerAccountId:N}:{account.Owner.Value:N}:{account.CurrencyId.Value:N}:{account.OpenedAt:O}:{account.DisplayLabel}";
        lock (_sync)
        {
            if (_operations.TryGetValue(operationId, out var existing))
            {
                if (!StringComparer.Ordinal.Equals(existing, fingerprint))
                    throw new InvalidOperationException("The operation identity was already used for a different deposit-account registration.");
                return _accounts[account.Id];
            }

            _ledger.ValidateAccountReference(account.LedgerAccountId, account.Owner, account.CurrencyId);
            if (_accounts.ContainsKey(account.Id))
                throw new InvalidOperationException("The deposit-account identity is already registered.");
            if (_ledgerAccounts.ContainsKey(account.LedgerAccountId))
                throw new InvalidOperationException("A canonical ledger account can back only one deposit-account record.");

            _accounts.Add(account.Id, account);
            _ledgerAccounts.Add(account.LedgerAccountId, account.Id);
            _operations.Add(operationId, fingerprint);
            return account;
        }
    }

    public BankDepositAccount Get(BankDepositAccountId id)
    {
        lock (_sync)
            return _accounts.TryGetValue(id, out var account)
                ? account
                : throw new KeyNotFoundException("The deposit account is not registered.");
    }

    public IReadOnlyList<BankDepositAccount> GetForInstitution(BankInstitutionId institutionId)
    {
        lock (_sync)
            return Array.AsReadOnly(_accounts.Values
                .Where(account => account.InstitutionId == institutionId)
                .OrderBy(account => account.OpenedAt)
                .ThenBy(account => account.Id.Value)
                .ToArray());
    }
}
