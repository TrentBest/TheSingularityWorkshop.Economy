# Simulated bank deposit-account metadata

`BankDepositAccount` models the institution-facing relationship around an already registered `SimulationAccount`. It is deliberately metadata, not a second wallet or balance store.

## Implemented contract

- A deposit record has its own stable identity and institution identity.
- It references exactly one canonical `SimulationLedger` account.
- Registration validates that the referenced ledger account exists and that owner and typed currency match.
- One canonical ledger account can back only one deposit-account record in this first slice.
- `BankDepositAccountBook` is process-local, thread-safe, and idempotent by caller-supplied operation ID. Reusing an operation ID with a changed payload is rejected.
- Institution queries return immutable, deterministically ordered metadata snapshots.
- The book stores no cash amount, balance projection, posting, or journal. Read cash from `SimulationLedger.GetBalance` and history from `SimulationLedger.GetEntries`.

## Ownership boundary

Economy owns the identity and consistency of the simulated deposit relationship. The host or Experience still owns authentication, authorization, signers, account mandates, access policy, customer experience, and lifecycle decisions. This API does not connect to a bank, move money, create credit, persist state, or imply real-world banking capability.

## Example

```csharp
var ledger = new SimulationLedger();
var owner = EconomyEntityId.New();
var currency = new SimulatedCurrency(SimulatedCurrencyId.New(), "Workshop Credit", "WC");
var cash = new SimulationAccount(Guid.NewGuid(), owner, currency);
ledger.RegisterAccount(cash);

var institution = BankInstitutionId.New();
var deposit = new BankDepositAccount(
    BankDepositAccountId.New(), institution, cash.Id, owner, currency.Id,
    DateTimeOffset.UtcNow, "Everyday deposit");

var deposits = new BankDepositAccountBook(ledger);
deposits.Register(deposit, Guid.NewGuid());

// The ledger remains the sole balance authority.
var balance = ledger.GetBalance(cash.Id);
```

## Source and tests

- [Implementation](../../src/TheSingularityWorkshop.Economy/BankDepositAccounts.cs)
- [Canonical ledger validation](../../src/TheSingularityWorkshop.Economy/SimulationLedger.cs)
- [Tests](../../tests/TheSingularityWorkshop.Economy.Tests/BankDepositAccountsTests.cs)
- [Foundation audit and banking boundaries](../FOUNDATION_AUDIT_AND_BANKING_ACCOUNTING_BOUNDARIES.md)

## Next vertical slice

The separate fixed-term loan obligation slice now exists in `FixedTermLoanBook`: origination links principal disbursement to `SimulationLedger.Transfer`, scheduled repayments allocate principal and interest through one balanced `SimulationLedger.Post`, and `FixedTermLoanStatementBuilder` derives receipt-backed period projections. These remain fixed-rate, scheduled-only, process-local capabilities.

The next deposit-account work is institution/branch metadata, signer and mandate records (without treating them as authorization), lifecycle transitions, deposit/withdrawal instructions, and a statement projection over canonical ledger entries. Loan work should extend partial/early/late payment, fees/accrual, payoff, correction/reversal, and durable coverage as separate slices. No parallel balance store is permitted.
