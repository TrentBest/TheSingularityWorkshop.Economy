# Fixed-term loan book UML and cash-allocation flow

## Type neighborhood

```mermaid
classDiagram
    class FixedTermLoanId
    class FixedTermLoanBook {
      -SimulationLedger ledger
      -Dictionary loans
      -Dictionary operations
      +OriginateAndDisburse(...)
      +MakeScheduledPayment(...)
      +Get(loanId)
    }
    class FixedTermLoanSnapshot {
      +FixedTermLoanId LoanId
      +EconomyEntityId Borrower
      +EconomyEntityId Lender
      +SimulatedAmount OriginalPrincipal
      +decimal OutstandingPrincipal
      +IReadOnlyList Schedule
      +IReadOnlyList Payments
      +bool IsPaidOff
    }
    class FixedTermLoanPayment {
      +Guid OperationId
      +int InstallmentNumber
      +SimulatedAmount Principal
      +SimulatedAmount Interest
      +SimulatedAmount Total
      +SimulationLedgerReceipt LedgerReceipt
    }
    class FixedTermLoanSchedule
    class SimulationLedger
    FixedTermLoanBook --> FixedTermLoanSnapshot
    FixedTermLoanBook --> FixedTermLoanPayment
    FixedTermLoanBook --> FixedTermLoanSchedule
    FixedTermLoanBook --> SimulationLedger
    FixedTermLoanSnapshot --> FixedTermLoanId
```

## Origination sequence

```mermaid
sequenceDiagram
    participant Host
    participant Book as FixedTermLoanBook
    participant Schedule as FixedTermLoanSchedule
    participant Ledger as SimulationLedger
    Host->>Book: OriginateAndDisburse(loan, parties, accounts, terms)
    Book->>Schedule: Create(principal, currency, rate, term, firstDueDate)
    Schedule-->>Book: immutable installment schedule
    Book->>Ledger: validate borrower owner and account currencies
    Book->>Ledger: Transfer(lender cash, borrower wallet, principal)
    Ledger-->>Book: canonical disbursement receipt
    Book-->>Host: loan snapshot with outstanding principal
```

## Repayment allocation sequence

```mermaid
sequenceDiagram
    participant Host
    participant Book as FixedTermLoanBook
    participant Ledger as SimulationLedger
    Host->>Book: MakeScheduledPayment(operationId, loanId, nextInstallment)
    Book->>Book: load exact scheduled principal + interest
    Book->>Ledger: Post(borrower -total, lender +principal, income +interest)
    Ledger-->>Book: one balanced ledger receipt
    Book->>Book: advance outstanding principal projection
    Book-->>Host: immutable payment allocation
```

## Failure and retry rules

- Origination calculates and validates terms before the disbursement transfer.
- The borrower wallet must belong to the supplied borrower identity; all cash accounts must use the loan currency.
- The ledger validates available funds and atomically commits the disbursement transfer.
- A scheduled payment can only target the next unpaid installment.
- The ledger's single balanced `Post` operation atomically applies the borrower's cash debit and lender principal/interest credits.
- Exact operation retries replay the original receipt; conflicting operation IDs and out-of-order installments are rejected.
- The loan obligation projection and ledger remain separate process-local components. This protocol is not a durable cross-component transaction or crash-recovery guarantee.
