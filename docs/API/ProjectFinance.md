# Project finance API

**Status: experimental domain vocabulary.** These types describe project financial records. They do not provide persistence, host authorization, accounting certification, payment execution, or a full project-control workflow.

Domain records: [ProjectFinance.cs](../../src/TheSingularityWorkshop.Economy/ProjectFinance.cs)  
Coordinator: [ProjectFinanceBook.cs](../../src/TheSingularityWorkshop.Economy/ProjectFinanceBook.cs)  
Pages scenario generator: [ProjectFinanceScenario](../../tools/ProjectFinanceScenario/Program.cs)  
Visitor projection: [Project Control Desk](../project-finance-desk.html)  
Record tests: [ProjectFinanceTests.cs](../../tests/TheSingularityWorkshop.Economy.Tests/ProjectFinanceTests.cs)  
Coordinator tests: [ProjectFinanceBookTests.cs](../../tests/TheSingularityWorkshop.Economy.Tests/ProjectFinanceBookTests.cs)  
Concept and boundaries: [Project finance and capital planning](../PROJECT_FINANCE_AND_CAPITAL_PLANNING.md)

## Identity and classification

- `CapitalProjectId`, `ProjectCostLineId`, `ProjectFundingSourceId`, `ProjectFundingCommitmentId`, `ProjectCostRecordId`, `ProjectInvoiceId`, and `ProjectPaymentId` provide distinct stable identity types.
- `CapitalProject` records sponsor reference, name, scope, creation time, and an initial proposed status.
- `ProjectCostCategory`, `ProjectFundingSourceKind`, `CapitalProjectStatus`, and `ProjectInvoiceStatus` classify records without imposing Experience-specific business policy.

## Budget

- `ProjectBudgetLine` records one category, typed fictional amount, and estimate basis.
- `ProjectBudgetBaseline.Propose` creates an immutable versioned snapshot.
- A baseline requires at least one line, unique line identities, and one simulated currency.
- `Total` is derived from line amounts.
- `Approve` returns a new snapshot with an approval timestamp and opaque approval reference. It does not authorize the caller or enforce spending permissions.
- A revised baseline should be created with a new version; prior versions should remain available to the host.

## Funding

- `ProjectFundingSource` identifies a source kind, currency, and optional restriction.
- `ProjectFundingCommitment` records a promise/allocation and optional condition/expected date.
- A commitment is not a receipt, cash balance, or ledger posting. The source currency must match the commitment amount.

## Cost, invoice, and payment

- `ProjectCostRecord` records recognized cost with a budget-line reference and evidence reference. It is not a cash movement.
- `ProjectInvoice` records a supplier claim linked to a cost record and its validation status. It is not proof of payment.
- `ProjectPayment` links a payment record to a `SimulationLedgerReceipt`. The receipt must describe a transfer and match the payment amount exactly.

## Project coordinator

`ProjectFinanceBook` is the first process-local aggregate over the records above.

- `RegisterProject` atomically registers a project and its version-one baseline.
- `AddBaseline` appends the next sequential revision; project currency cannot change and prior snapshots remain inspectable.
- `RegisterFunding` aggregates typed commitments, retaining conditional commitments separately from unconditional commitments.
- `RecordCost` requires a budget-line identity found in the project's baseline history and preserves the evidence reference.
- `RegisterInvoice` requires a recognized cost in the same project/currency; cumulative active invoices cannot exceed that cost.
- `RecordPayment` requires a validated invoice, an existing transfer receipt, matching currency, and cumulative payments no greater than the invoice. A ledger receipt can be linked to only one payment.
- Every mutating method requires a stable operation ID. Exact retries are no-ops; reuse with a different request fingerprint is rejected.
- `GetSnapshot` returns immutable record collections and derived budget, unconditional funding commitment, incurred-cost, validated-invoice, paid, remaining-budget, and outstanding-payable totals.

The book records and reconciles references; it does **not** call `SimulationLedger.Transfer`, verify the receipt against a live ledger instance, infer host authorization, or provide durable/concurrent multi-process transactions. Funding commitments are not receipts, and the snapshot does not claim cash received or available cash. Actual ledger transfer must be performed by the host/Experience before recording a payment.

## Current limitations

The current coordinator aggregates commitments, recognized costs, invoices, and partial payment references and derives a bounded financial snapshot. It does not enforce project-level spending authority, calculate time-phased forecasts, manage change requests, or close projects. They do not model debt liabilities, equity rights, tax, interest schedules, or accounting statements. Those are subsequent capabilities and must not be inferred from these records.

All amounts in this initial vertical are typed fictional-currency amounts. Real-money execution is excluded.

## Executable Pages scenario

`tools/ProjectFinanceScenario` is a deterministic executable example, not part of the runtime library. It registers a project and approved baseline, records a funding commitment and recognized cost, validates an invoice, issues fictional currency to a sponsor account, executes a separate simulated-ledger transfer, and links that transfer receipt to a project payment. It asserts the resulting snapshot and ledger balances before serializing `economy.project-finance-scenario.v1`. The Pages workflow runs the generator twice with the same source SHA and compares the JSON byte-for-byte. The browser desk consumes that generated JSON; it does not synthesize or mutate economic records. The funding commitment remains distinct from the cash issuance, and the project book records but does not verify the ledger receipt.
