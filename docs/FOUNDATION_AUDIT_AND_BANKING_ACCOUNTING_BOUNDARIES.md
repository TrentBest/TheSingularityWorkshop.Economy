# Foundation audit: cash journal, project finance, and banking boundaries

**Status: source audit and architecture decision record.** This document records the current `development` implementation and establishes the boundary for the first banking/credit vertical slice. It does not claim that banking, lending, double-entry financial statements, or durable records are implemented.

## Audit scope and source checkpoints

Reviewed on 2026-12-08:

- `src/TheSingularityWorkshop.Economy/SimulationLedger.cs`
- `src/TheSingularityWorkshop.Economy/ProjectFinanceBook.cs`
- `src/TheSingularityWorkshop.Economy/ProjectFinance.cs`
- `src/TheSingularityWorkshop.Economy/AccessLedger.cs`
- `tests/TheSingularityWorkshop.Economy.Tests/SimulationLedgerTests.cs`
- `docs/API/SimulationLedger.md`
- `docs/ARCHITECTURE.md`

## What the implementation actually guarantees

### SimulationLedger is the canonical simulated-cash journal

- `SimulationAccount` binds an account ID to an `EconomyEntityId` owner and one typed `SimulatedCurrency`.
- `Issue` and `Retire` explicitly create and remove simulated value as one-sided journal operations. They are not ordinary balanced transfers.
- `Transfer` moves value between two registered accounts of the same currency.
- `Post` applies a balanced, same-currency posting set across two or more accounts. It rejects duplicate account IDs, currency mismatch, precision violations, unbalanced totals, negative resulting account balances, and checked arithmetic overflow before committing.
- Posting fingerprints are normalized by account ordering. Exact operation retries return the original receipt; conflicting reuse of an operation ID is rejected.
- Mutations are serialized by one process-local lock. The journal, receipts, operation fingerprints, and balance projection are volatile in-memory state.
- The implementation maintains a balance projection alongside the journal. Tests assert that the projection agrees with journal sums; callers should treat the journal as the evidence and the balance as its current projection.

**Important boundary:** every registered ledger account is constrained to a non-negative balance. This makes the existing ledger appropriate for simulated cash custody, but not by itself a general accounting ledger in which liability/equity accounts may have credit-normal or negative balances.

### ProjectFinanceBook is a coordinator, not an accounting ledger

It coordinates project identity, versioned budget baselines, funding commitments, recognized costs, invoices, and payment records. It has operation-ID replay protection and cumulative invoice/payment checks.

It does not execute a transfer, prove that a supplied ledger receipt exists in a particular `SimulationLedger`, reconcile the supplied payment amount against an independently queried journal, create a loan liability, accrue interest, or maintain a balance sheet. A funding commitment remains distinct from cash received.

### AccessLedger is an event-recording seam, not authorization

`IEconomyAccessRecorder` accepts an `EconomyAccessRecord` with owner, observer, kind, timestamp, and optional resource reference. It does not decide whether access is permitted, authenticate either party, enforce a policy, or itself persist an audit trail. The host/Experience remains the authorization authority.

### Provenance and historical queries remain incomplete

Ledger entries have an operation ID and event timestamp, but no separate recording timestamp, source revision, correction/reversal relationship, or native statement-period abstraction. `GetEntries` returns an immutable account snapshot; historical statement generation can filter known event timestamps for a deterministic fixture, but true bitemporal history, corrected source events, and durable reproducibility are not yet provided.

## Architecture decision: keep cash and obligations distinct

The first banking slice must reuse the existing cash journal and must not create a second wallet, deposit-balance counter, or parallel cash ledger.

1. **Bank deposit account:** model the institution/customer relationship and account product as domain metadata around one canonical `SimulationAccount` ID. The customer's spendable simulated deposit balance is read from `SimulationLedger`; it is not copied into a separately mutable balance.
2. **Bank institution and mandates:** model institution identity, branch/channel metadata, account ownership, authorized signers, and mandates as domain records. The host/Experience supplies authorization decisions; an account ID is not proof of permission.
3. **Loan obligation subledger:** introduce explicit loan identity, borrower/lender parties, original principal, principal outstanding, rate assumptions, schedule, due dates, accrual/repayment events, and lifecycle state. Principal outstanding is derived from loan events and is not a cash balance.
4. **Disbursement:** a loan disbursement is a cash-journal transfer from the lender's reserve account to the borrower's deposit account, paired atomically at the orchestration boundary with creation of the loan receivable/borrower obligation. If the process cannot commit both records, the operation must not be reported as successful; design a single coordinator/commit protocol rather than pretending two independent in-memory writes are transactional.
5. **Repayment:** cash movement and obligation reduction are separate but linked legs. Principal reduces outstanding principal; interest and fees are separately recognized. A payment of 25 against 20 principal and 5 interest must never be reported as 25 principal repayment.
6. **Statements:** a deposit statement is a deterministic projection of the canonical cash-journal entries for an account and period. A loan statement projects the loan event history and schedule. Both carry source IDs, period/as-of boundary, currency, generation revision, and explicit completeness. Statements are outputs, never mutable balance sources.
7. **Accounting expansion:** if a full chart-of-accounts/general-ledger capability is later required, design it as a balanced financial-position journal with explicit debit/credit normality and cross-links to cash journal operation IDs. Do not weaken the non-negative cash-account invariant or smuggle liability balances into `SimulationLedger`.

## Implementation progress

The first narrow deposit-metadata slice is now implemented on `development`:

- `BankDepositAccount` identifies institution metadata and references an existing `SimulationAccount`.
- `BankDepositAccountBook` validates the canonical ledger account's existence, owner, and typed currency before registration.
- One canonical ledger account backs at most one deposit record in this initial model.
- Registration is process-local and idempotent by caller-supplied operation ID; conflicting reuse is rejected.
- The deposit book stores no cash amount or balance. `SimulationLedger` remains the only spendable-cash authority.
- Tests cover successful registration without duplicate balances, unknown accounts, owner/currency mismatch, exact/conflicting retries, duplicate ledger references, and invalid metadata.

This slice does not yet model institution branches, signers, mandates, deposit lifecycle transitions, deposits/withdrawals as domain events, or statements.

A second narrow slice now implements `FixedTermLoanSchedule` and `FixedTermLoanInstallment`. It produces deterministic monthly principal/interest installments for a fictional fixed-rate loan, uses the typed currency precision and a documented midpoint-away-from-zero rounding rule, and adjusts the final payment to clear principal. Tests cover zero-rate and interest-bearing schedules, determinism, final residual clearance, invalid terms, excess precision, and negative amortization. This is a schedule calculator only: it does not originate a loan, create a liability, disburse cash, collect repayment, or post to `SimulationLedger`.

## Remaining implementation slice and tests

Next implement, in separate testable increments:

- Loan contract and event book for origination, linked disbursement, accrual, repayment allocation, payoff, arrears, default, and correction/reversal.
- Loan event book for origination, linked disbursement, accrual, repayment allocation, payoff, arrears, default, and correction/reversal.
- Deposit statement projection from canonical ledger entries and loan statement projection from loan events.
- A coordinator that validates linked cash and loan legs, enforces exact retry/conflicting retry semantics, and does not report a half-applied successful operation.

Required tests include:

- Disbursement links to one exact cash-ledger receipt and creates principal exactly once.
- Exact retry returns the original result; conflicting reuse is rejected without side effects.
- Repayment allocation separates principal, interest, and fees; partial, early, late, overpayment, and payoff behavior is explicit.
- A failed cash leg or failed loan leg cannot leave a successful half-operation.
- Schedule generation and statement projection are deterministic for fixed inputs and rounding rules.
- Statements preserve event IDs and source revision and disclose missing/partial coverage.
- Concurrency, overflow, currency mismatch, invalid transitions, correction/reversal, and no-side-effect failure cases are covered.

## Explicit non-goals

No live bank/provider connection, real deposits or withdrawals, credit-bureau lookup, real lending, securities brokerage, legal company registration, external currency redemption, durable/distributed guarantees, or claim of regulatory/compliance readiness. All balances and obligations remain fictional simulation data.

## Related work

- [Banking, investment, and corporate economy roadmap](BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md)
- [SimulationLedger API](API/SimulationLedger.md)
- [Project finance API](API/ProjectFinance.md)
- [Economy #38 — domain expansion](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/38)
- [PR #29 — experimental production capability](https://github.com/TrentBest/TheSingularityWorkshop.Economy/pull/29) (separate workstream; not merged)
