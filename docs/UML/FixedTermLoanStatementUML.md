# Fixed-term loan statement UML

## Type neighborhood

```mermaid
classDiagram
    class FixedTermLoanStatementBuilder {
      +Create(snapshot, periodStart, periodEnd, asOfDate)
    }
    class FixedTermLoanStatement {
      +FixedTermLoanId LoanId
      +EconomyEntityId Borrower
      +EconomyEntityId Lender
      +DateOnly PeriodStart
      +DateOnly PeriodEnd
      +DateOnly AsOfDate
      +SimulatedAmount OpeningPrincipal
      +SimulatedAmount PrincipalRepaid
      +SimulatedAmount InterestPaid
      +SimulatedAmount ClosingPrincipal
      +IReadOnlyList Entries
    }
    class FixedTermLoanStatementEntry {
      +FixedTermLoanStatementEntryKind Kind
      +Guid OperationId
      +DateTimeOffset OccurredAt
      +decimal PrincipalChange
      +decimal Interest
      +decimal BorrowerCashChange
      +SimulationLedgerReceipt LedgerReceipt
    }
    class FixedTermLoanSnapshot
    FixedTermLoanStatementBuilder --> FixedTermLoanSnapshot
    FixedTermLoanStatementBuilder --> FixedTermLoanStatement
    FixedTermLoanStatement --> FixedTermLoanStatementEntry
    FixedTermLoanStatementEntry --> SimulationLedgerReceipt
```

## Projection sequence

```mermaid
sequenceDiagram
    participant Host
    participant Builder as FixedTermLoanStatementBuilder
    participant Snapshot as FixedTermLoanSnapshot
    Host->>Builder: Create(snapshot, periodStart, periodEnd, asOfDate)
    Builder->>Builder: validate inclusive period and as-of boundary
    Builder->>Snapshot: read disbursement and scheduled-payment receipts
    Snapshot-->>Builder: immutable loan and receipt history
    Builder->>Builder: derive opening, period movements, and closing principal
    Builder-->>Host: immutable statement with canonical receipt provenance
```

## Boundary

The statement is a deterministic projection over available process-local loan events. It is not persisted and cannot prove completeness beyond the supplied snapshot.
