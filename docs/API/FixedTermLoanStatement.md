# Fixed-term loan statement API

The fixed-term loan statement builder creates an immutable, deterministic period projection from one FixedTermLoanSnapshot, its disbursement receipt, and its scheduled-payment receipts.

## Public surface

- FixedTermLoanStatementEntryKind: disbursement or scheduled repayment.
- FixedTermLoanStatementEntry: source operation ID, event time, signed principal/cash movement, interest component, currency, and canonical ledger receipt.
- FixedTermLoanStatement: borrower/lender, currency, inclusive period, as-of date, opening/closing principal, disbursement, principal repaid, interest paid, borrower cash in/out, and ordered source entries.
- FixedTermLoanStatementBuilder.Create(snapshot, periodStart, periodEnd, asOfDate): deterministic statement projection.

## Projection semantics

- Statement dates use the UTC calendar date of each canonical receipt/payment timestamp.
- Period start and end are inclusive. The period end cannot exceed the as-of date.
- Opening principal is derived from disbursement and principal-repayment events before the period start and within the as-of knowledge boundary.
- Period disbursement and repayment events are included only when their UTC event date is inside the requested period and not after the as-of date.
- A disbursement increases principal and borrower cash; a scheduled repayment decreases principal and borrower cash by the total installment, while recording interest separately.
- Closing principal is opening principal plus period disbursements minus period principal repayments.
- Entries preserve the exact canonical ledger receipts and operation IDs; ordering is event time, then operation ID.

## Boundaries

This is a derived projection over the current process-local loan snapshot. It is not persisted, does not establish completeness across a process restart, does not synthesize missing events, and is not a mutable balance authority. It does not include fees, accrual events, arrears/default, restructuring, corrections/reversals, or a complete statement delivery lifecycle. The underlying loan book remains volatile and fixed-rate/scheduled-payment only.

## Source and tests

- [Implementation](../../src/TheSingularityWorkshop.Economy/FixedTermLoanStatement.cs)
- [Tests](../../tests/TheSingularityWorkshop.Economy.Tests/FixedTermLoanBookTests.cs)
- [Loan book API](FixedTermLoanBook.md)
- [UML](../UML/FixedTermLoanStatementUML.md)
