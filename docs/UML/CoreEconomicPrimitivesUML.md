# Core economic primitives — type neighborhood and sequence

## 01 — Type neighborhood

This is a source-derived relationship view of the foundational types. It shows the intended semantic links, not runtime dependency injection or a deployed provider.

```mermaid
classDiagram
    class EconomyEntityId {
        +Guid Value
        +New() EconomyEntityId
    }
    class EconomyAccount {
        +Guid Id
        +EconomyEntityId Owner
        +string Currency
    }
    class Money {
        +decimal Amount
        +string Currency
        +Add(Money) Money
        +Subtract(Money) Money
        +Multiply(decimal) Money
    }
    class EconomyTransfer {
        +Guid Id
        +EconomyAccount From
        +EconomyAccount To
        +Money Amount
        +TransferKind Kind
        +DateTimeOffset Timestamp
    }
    class FeePolicy {
        +decimal PlatformShare
        +Calculate(Money) Money
    }
    class EconomicExecutionResult {
        +Guid OperationId
        +Guid TransferId
        +EconomicExecutionEnvironment Environment
        +EconomicExecutionStatus Status
        +DateTimeOffset ObservedAt
    }
    class IFinancialProvider {
        <<interface>>
        +ConnectAsync(owner) ExternalFinancialConnection
        +ExecuteAsync(transfer) EconomyTransfer
    }
    class IEconomyAccessRecorder {
        <<interface>>
        +Record(access) void
    }
    class EconomyAccessRecord {
        +EconomyEntityId Owner
        +EconomyEntityId Observer
        +EconomyAccessKind Kind
        +DateTimeOffset AccessedAt
        +string ResourceReference
    }
    EconomyAccount --> EconomyEntityId : owner
    EconomyTransfer --> EconomyAccount : source and destination
    EconomyTransfer --> Money : intended amount
    FeePolicy ..> Money : calculates share
    EconomicExecutionResult ..> EconomyTransfer : identifies by TransferId
    IFinancialProvider ..> EconomyTransfer : current request/return contract
    IEconomyAccessRecorder ..> EconomyAccessRecord : records
```

## 02 — Intent-to-observation sequence

```mermaid
sequenceDiagram
    participant Caller
    participant Domain as Economy domain
    participant Adapter as Provider/simulation adapter
    participant Observer as Execution observer

    Caller->>Domain: Create EconomyTransfer intent
    Note over Domain: Constructor validates account and currency agreement; no value moves
    Caller->>Adapter: Request execution (adapter contract is incomplete)
    Adapter-->>Caller: Current IFinancialProvider returns EconomyTransfer
    Caller->>Observer: Construct EconomicExecutionResult
    Note over Observer: A reported status is an observation, not independent settlement proof
```

The sequence is intentionally diagnostic: the current `IFinancialProvider.ExecuteAsync` return type is `EconomyTransfer`, so it does not itself return the observation value shown in the final step. An orchestrator would have to create that observation separately; no such orchestrator is implemented here.

## 03 — Access recording boundary

```mermaid
flowchart LR
    Requester[Consumer / host] --> Policy[Consumer-owned authorization policy]
    Policy -->|if allowed| Domain[Economy domain operation]
    Domain --> Recorder[IEconomyAccessRecorder]
    Recorder --> Record[EconomyAccessRecord]
    Recorder -.-> Store[(No concrete durable store in this repository)]
```

The authorization policy and storage are external responsibilities. The interface provides a seam for recording; it does not enforce access or make records tamper-evident.

## 04 — Evidence and limits

- Source: [core domain primitives](../../src/TheSingularityWorkshop.Economy/).
- Tests: [EconomyTests](../../tests/TheSingularityWorkshop.Economy.Tests/EconomyTests.cs) and [EconomicExecutionResultTests](../../tests/TheSingularityWorkshop.Economy.Tests/EconomicExecutionResultTests.cs).
- Contract: [Core economic primitives API](../API/CoreEconomicPrimitives.md).
- The diagram is manually maintained. No generated UML or source-to-diagram drift gate is claimed.
