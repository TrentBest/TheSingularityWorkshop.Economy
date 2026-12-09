# Fixed-term loan book API

The fixed-term loan book is the first process-local obligation/event slice above the canonical simulated cash journal. It supports a fixed-rate monthly schedule, origination/disbursement, and exact scheduled installment collection.

## Public surface

- `FixedTermLoanId`: stable identity for a fictional loan.
- `FixedTermLoanBook`: process-local coordinator for loan obligations and cash receipts.
- `FixedTermLoanSnapshot`: immutable projection of terms, schedule, outstanding principal, and payment history.
- `FixedTermLoanPayment`: immutable allocation of one scheduled installment into principal and interest.

### Originate and disburse

`OriginateAndDisburse(...)` validates the borrower wallet owner, both lender-account owners, and all three accounts' currency identity, calculates the schedule before moving cash, then transfers principal from lender cash to borrower wallet through `SimulationLedger.Transfer`.

Loan proceeds are not income. The snapshot records original principal and outstanding principal as an obligation projection; it does not create a negative cash balance or a liability account inside the non-negative cash ledger.

### Collect a scheduled installment

`MakeScheduledPayment(operationId, loanId, installmentNumber, paidAt)` accepts only the next unpaid installment. It derives the amount from the stored schedule; callers cannot choose a principal/interest split.

One `SimulationLedger.Post` moves the scheduled total out of the borrower wallet, credits the principal portion to lender cash, and credits the interest portion to the lender's interest-income account. Zero-interest installments omit the zero-value interest posting. The cash legs are balanced and atomic within the ledger.

Exact operation retries return the original payment projection with a replay-marked ledger receipt. Conflicting operation reuse, out-of-order installments, insufficient funds, mismatched owners, and currency mismatches fail closed.

## Accounting and runtime boundaries

- The loan book's outstanding principal is a volatile projection updated from scheduled principal allocations; it is not cash.
- The ledger remains the sole authority for spendable simulated cash and all disbursement/repayment cash legs.
- The loan book and ledger are separate in-memory components. A process crash loses both; there is no durable recovery, cross-component transaction, or distributed coordination.
- Only fixed-rate monthly scheduled installments are supported. No applications, eligibility/underwriting, offers/acceptance, fees, variable rates, accrual clock, arrears, delinquency, default, restructuring, collateral, partial payments, early payoff, statements, or persistence.
- The API is fictional simulation infrastructure, not a real lending, banking, credit-check, or regulated financial capability.

## Example

```csharp
var loan = loanBook.OriginateAndDisburse(
    FixedTermLoanId.New(), Guid.NewGuid(), borrower, lender,
    borrowerWalletAccountId, lenderCashAccountId, interestIncomeAccountId,
    new SimulatedAmount(10_000m, currency.Id), 0.12m, 36,
    new DateOnly(2027, 1, 15), clock);

var firstPayment = loanBook.MakeScheduledPayment(
    Guid.NewGuid(), loan.LoanId, 1, clock.AddMonths(1));
```

## Source and tests

- [Implementation](../../src/TheSingularityWorkshop.Economy/FixedTermLoanBook.cs)
- [Tests](../../tests/TheSingularityWorkshop.Economy.Tests/FixedTermLoanBookTests.cs)
- [Schedule calculator](FixedTermLoanSchedule.md)
- [UML](../UML/FixedTermLoanBookUML.md)
- [Banking and credit roadmap](../BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md)
