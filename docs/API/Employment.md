# Employment and wage settlement API

**Status: implemented process-local agreement and wage coordinator.** It uses the canonical `SimulationLedger`; it does not create a second wallet or balance.

## Ownership boundary

Economy owns immutable employment agreement terms, wage arithmetic, account-party/currency validation, once-only work-event settlement, and auditable wage receipts.

The Experience/host owns the vacancy and application journey, hiring decision, authenticated player identity, authorization, and evidence that a shift/task/contract was completed. The host must validate that evidence before calling `PayWage`. An agreement ID or work-event ID is not an authentication credential.

Singularity City supplies the civic context (employer, venue, job board, route/shift context). The Model Railway Experience may provide station, yard, shop, loading, dispatch, and layout-bay jobs. Those experiences must not implement their own currency or payroll counter.

## Contract

- `EmploymentAgreement` identifies employer and employee entities, their registered ledger accounts, currency, wage per completed unit, per-settlement unit ceiling, and active time interval.
- `EmploymentBook.RegisterAgreement` verifies both account owners and currency against the canonical ledger.
- `EmploymentBook.PayWage` accepts a caller-supplied operation ID and unique work-event ID, computes the wage, and transfers it from employer to employee through `SimulationLedger.Transfer`.
- `EmploymentWageReceipt` links the agreement, parties, work event, units, gross wage, and canonical ledger receipt.
- Exact operation retries replay the receipt. Reusing an operation ID with different terms or settling one work event under another operation is rejected.

## Example

```csharp
var employment = new EmploymentBook(ledger);
employment.RegisterAgreement(new EmploymentAgreement(
    agreementId, employer, employee, employerAccountId, employeeAccountId,
    currency.Id, wagePerUnit: 12.5m, maximumUnitsPerSettlement: 8,
    startsAt: shiftStart, endsAt: contractEnd));

// Only after the host authorizes the employee and verifies completed work:
var receipt = employment.PayWage(
    operationId, agreementId, verifiedWorkEventId, units: 4, completedAt: completedAt);
```

## Invariants and limitations

- Wages are transfers, not silent issuance. The employer must already hold sufficient simulated funds.
- Currency identity and decimal precision are enforced by the canonical ledger.
- Both account identities are checked against the declared employer/employee entities.
- Operation IDs and work-event IDs prevent duplicate settlement within this book's process lifetime.
- A failed ledger transfer produces no wage receipt and no partial balance movement.
- The agreement book and receipts are process-local and volatile. This is not durable payroll, distributed coordination, a job-board service, a time clock, or proof of employment authorization.
- Currency is fictional and non-redeemable. No real-money payment rails or cash-out are involved.
