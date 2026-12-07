# Currency model UML

## 01 — What

This view shows the relationship between a versioned fictional-currency policy definition, its operation adapter, and the existing SimulationLedger.

## 02 — Why

The currency model selects which operation categories and policy identifiers are permitted. It must not become a second ledger or imply authentication.

## 03 — How

### Type neighborhood

```mermaid
classDiagram
    class CurrencyModelDefinition {
        string ModelId
        int SchemaVersion
        SimulatedCurrency Currency
        CurrencyModelAspect[] Aspects
        string IssuanceAuthority
        string[] EarningSources
        string[] Sinks
        int ExpiryAfterDays
        AllowsExternalRedemption = false
        Validate()
    }
    class CurrencyModelRuntime {
        Issue()
        Retire()
        Transfer()
    }
    class CurrencyModelEvent {
        string ModelId
        Guid OperationId
        CurrencyModelEventKind Kind
        SimulatedAmount Amount
        string PolicyIdentifier
        SimulationLedgerReceipt LedgerReceipt
    }
    class SimulationLedger {
        Issue()
        Retire()
        Transfer()
    }
    CurrencyModelRuntime --> CurrencyModelDefinition : validated policy
    CurrencyModelRuntime --> SimulationLedger : delegates all balances
    CurrencyModelEvent --> SimulationLedgerReceipt : authoritative receipt
    CurrencyModelDefinition --> SimulatedCurrency : uses identity
```

### Issue sequence

```mermaid
sequenceDiagram
    participant Host as Host / Experience
    participant Runtime as CurrencyModelRuntime
    participant Ledger as SimulationLedger
    Host->>Runtime: Issue(operationId, account, amount, authority, source)
    Runtime->>Runtime: Require Issuance + EarningSources
    Runtime->>Runtime: Match authority and declared earning source
    Runtime->>Ledger: Issue(operationId, account, amount, time)
    Ledger-->>Runtime: SimulationLedgerReceipt
    Runtime-->>Host: CurrencyModelEvent(receipt)
```

### Retire and transfer

Retirement requires the Sinks aspect and a declared sink identifier before calling the ledger. Peer transfer requires the PeerTransfers aspect. The ledger remains responsible for account/currency validity, balance changes, and operation identity.

## 04 — Boundaries

- Expiry configuration is validated but not enforced by a scheduler or runtime expiration operation.
- Policy identifiers do not authenticate callers or grant host authority.
- The event is a returned projection; no separate durable event journal exists.
- External redemption is disabled.

## 05 — Evidence

- [Currency model definition source](../../src/TheSingularityWorkshop.Economy/CurrencyModelDefinition.cs)
- [Currency model runtime source](../../src/TheSingularityWorkshop.Economy/CurrencyModelRuntime.cs)
- [Definition tests](../../tests/TheSingularityWorkshop.Economy.Tests/CurrencyModelDefinitionTests.cs)
- [Runtime tests](../../tests/TheSingularityWorkshop.Economy.Tests/CurrencyModelRuntimeTests.cs)
