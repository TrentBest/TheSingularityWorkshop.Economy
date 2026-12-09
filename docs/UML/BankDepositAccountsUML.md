# Bank deposit-account metadata UML

## Type neighborhood

```mermaid
classDiagram
    class BankInstitutionId
    class BankDepositAccountId
    class BankDepositAccount {
      +BankDepositAccountId Id
      +BankInstitutionId InstitutionId
      +Guid LedgerAccountId
      +EconomyEntityId Owner
      +SimulatedCurrencyId CurrencyId
      +DateTimeOffset OpenedAt
      +string DisplayLabel
    }
    class BankDepositAccountBook {
      -SimulationLedger ledger
      -Dictionary accounts
      -Dictionary ledgerAccounts
      -Dictionary operations
      +Register(account, operationId)
      +Get(id)
      +GetForInstitution(institutionId)
    }
    class SimulationLedger {
      +GetBalance(accountId)
      +ValidateAccountReference(accountId, owner, currencyId)
    }
    BankDepositAccountBook --> BankDepositAccount
    BankDepositAccount --> BankDepositAccountId
    BankDepositAccount --> BankInstitutionId
    BankDepositAccountBook --> SimulationLedger : validates canonical account
```

## Registration sequence

```mermaid
sequenceDiagram
    participant Host
    participant Book as BankDepositAccountBook
    participant Ledger as SimulationLedger
    Host->>Book: Register(metadata, operationId)
    Book->>Ledger: ValidateAccountReference(ledgerAccountId, owner, currencyId)
    Ledger-->>Book: account exists and owner/currency match
    Book->>Book: reject duplicate metadata or ledger-account reference
    Book-->>Host: registered deposit metadata
```

## Boundary

The deposit book is a process-local metadata registry. It references one canonical ledger account and never stores a balance, duplicates cash, executes deposits/withdrawals, models branches/signers/mandates, or persists statements. SimulationLedger remains the sole authority for spendable fictional cash.
