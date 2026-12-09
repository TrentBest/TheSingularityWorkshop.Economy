# Fixed-term loan schedule neighborhood

## Contract scope

**Status: implemented schedule calculator only.**

This view is source-derived from FixedTermLoanSchedule.cs and behavior-tested by FixedTermLoanScheduleTests.cs. It deliberately excludes origination, cash movement, liability events, repayment collection, and statements.

## Type relationship

```mermaid
classDiagram
    class SimulatedCurrency {
        +SimulatedCurrencyId Id
        +string Name
        +string Symbol
        +int DecimalPlaces
    }
    class FixedTermLoanSchedule {
        +Create(principal, currency, annualNominalRate, termMonths, firstPaymentDate) IReadOnlyList
        -DecimalPower(value, exponent) decimal
    }
    class FixedTermLoanInstallment {
        +int Number
        +DateOnly DueDate
        +decimal OpeningPrincipal
        +decimal Principal
        +decimal Interest
        +decimal TotalPayment
        +decimal ClosingPrincipal
    }
    FixedTermLoanSchedule ..> SimulatedCurrency : precision policy
    FixedTermLoanSchedule --> FixedTermLoanInstallment : creates immutable schedule
```

## Calculation sequence

1. Validate positive principal, typed currency, precision, non-negative nominal annual rate, and term (1–600 months).
2. Divide nominal annual rate by twelve.
3. Calculate the rounded regular installment using decimal arithmetic; zero-rate loans use straight-line principal.
4. For each month, calculate rounded interest, allocate payment to principal, and produce opening/closing principal.
5. Adjust the final installment to the exact remaining principal and verify the closing balance is zero.

## Evidence and limitations

- Implementation: [FixedTermLoanSchedule.cs](../../src/TheSingularityWorkshop.Economy/FixedTermLoanSchedule.cs)
- Tests: [FixedTermLoanScheduleTests.cs](../../tests/TheSingularityWorkshop.Economy.Tests/FixedTermLoanScheduleTests.cs)
- API contract: [FixedTermLoanSchedule.md](../API/FixedTermLoanSchedule.md)

The schedule is an obligation calculation, not a ledger posting. The future loan event book must link cash disbursements and repayments to canonical SimulationLedger receipts without conflating cash with principal liability.
