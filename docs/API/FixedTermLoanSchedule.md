# Fixed-term loan schedule API

FixedTermLoanSchedule calculates a deterministic obligation schedule for a fictional fixed-rate loan. It is an amortization calculator, not a loan origination system or cash-movement API.

## Implemented behavior

- Accepts positive principal, typed SimulatedCurrency, nominal annual decimal rate, term in months, and first payment date.
- Generates monthly due dates using DateOnly.AddMonths.
- Uses a nominal annual rate divided by twelve; zero rate produces straight-line principal installments.
- Rounds interest and regular payments to currency precision using midpoint-away-from-zero.
- Adjusts the final installment to clear remaining principal exactly.
- Rejects invalid terms, excess principal precision, and payments that would fail to reduce principal.

## Accounting boundary

The schedule is an obligation projection only. It does not issue loan proceeds, create a liability event, debit or credit SimulationLedger, allocate repayment receipts, accrue interest over time, or determine eligibility. A future loan book must keep principal liability and cash movements separate and link each disbursement/repayment to canonical ledger receipts.

## Example

    var schedule = FixedTermLoanSchedule.Create(
        principal: 10_000m,
        currency: currency,
        annualNominalRate: 0.12m,
        termMonths: 36,
        firstPaymentDate: new DateOnly(2027, 1, 15));

## Source and tests

- Implementation: ../../src/TheSingularityWorkshop.Economy/FixedTermLoanSchedule.cs
- Tests: ../../tests/TheSingularityWorkshop.Economy.Tests/FixedTermLoanScheduleTests.cs
- Banking roadmap: ../BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md

## Explicit limitations

No disbursement, payment collection, balance-sheet posting, variable-rate reset, fees, arrears, default, restructuring, persistence, or real-world credit capability is implemented.
