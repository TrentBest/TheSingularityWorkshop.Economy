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

The schedule is an obligation calculator only; it does not itself issue loan proceeds, mutate a loan book, debit or credit `SimulationLedger`, allocate receipts, accrue interest over time, or determine eligibility. The current `FixedTermLoanBook` composes this schedule with the canonical cash journal: origination transfers principal through `SimulationLedger.Transfer`, and each scheduled repayment uses one balanced `SimulationLedger.Post` to allocate principal to lender cash and interest to a separate income account. The loan book tracks outstanding principal as a separate process-local obligation projection.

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

This calculator does not perform disbursement or payment collection; those bounded operations are implemented by `FixedTermLoanBook`. Variable-rate resets, fees, accrual clocks, arrears, default, restructuring, partial/early/late payment, corrections/reversals, durable persistence/recovery, and real-world credit capability remain unimplemented.
