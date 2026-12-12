# Market economy scenario UML and event flow

## Type neighborhood

```mermaid
classDiagram
    class MarketEconomyScenario {
      +Run() MarketEconomyScenarioResult
      -AddIssue(...)
      -AddTransfer(...)
    }
    class MarketEconomyScenarioResult {
      +SimulatedCurrency Currency
      +IReadOnlyDictionary Balances
      +IReadOnlyList Events
      +decimal TotalIssued
    }
    class MarketEconomyScenarioEvent {
      +Guid OperationId
      +MarketEconomyEventKind Kind
      +SimulatedAmount Amount
      +DateTimeOffset OccurredAt
      +SimulationLedgerReceipt LedgerReceipt
    }
    class MarketEconomyAccountRole {
      <<enumeration>>
      CentralBankTreasury
      CommercialBankClearing
      CommercialBankReserves
      EmployerTreasury
      HouseholdDeposit
      MerchantTreasury
    }
    class MarketEconomyEventKind {
      <<enumeration>>
      CurrencyIssued
      BusinessCapitalized
      HouseholdEndowed
      WageAcceptedForClearing
      WageSettled
      BankFeePosted
      PurchaseSettled
    }
    class SimulationLedger
    class SimulationLedgerReceipt
    class SimulatedCurrency
    class SimulatedAmount
    MarketEconomyScenario --> MarketEconomyScenarioResult
    MarketEconomyScenario --> MarketEconomyAccountRole
    MarketEconomyScenario --> MarketEconomyEventKind
    MarketEconomyScenarioResult --> MarketEconomyScenarioEvent
    MarketEconomyScenarioResult --> SimulatedCurrency
    MarketEconomyScenarioEvent --> SimulationLedgerReceipt
    MarketEconomyScenarioEvent --> SimulatedAmount
    MarketEconomyScenario ..> SimulationLedger : registers accounts and posts operations
    SimulationLedger --> SimulationLedgerReceipt
```

## Scenario sequence

```mermaid
sequenceDiagram
    participant Caller
    participant Scenario as MarketEconomyScenario
    participant Ledger as SimulationLedger
    Caller->>Scenario: Run()
    Scenario->>Ledger: Register six owned accounts
    Scenario->>Ledger: Issue 10,000 MSU
    Ledger-->>Scenario: issuance receipt
    Scenario->>Ledger: Transfer 500 to employer
    Ledger-->>Scenario: capitalization receipt
    Scenario->>Ledger: Transfer 100 to household
    Ledger-->>Scenario: endowment receipt
    Scenario->>Ledger: Transfer 40 employer to clearing
    Ledger-->>Scenario: wage acceptance receipt
    Scenario->>Ledger: Transfer 40 clearing to household
    Ledger-->>Scenario: wage settlement receipt
    Scenario->>Ledger: Transfer 2 employer to bank reserves
    Ledger-->>Scenario: fee receipt
    Scenario->>Ledger: Transfer 25 household to merchant
    Ledger-->>Scenario: purchase receipt
    Scenario->>Ledger: GetBalance for each account
    Ledger-->>Scenario: six ledger-derived balances
    Scenario-->>Caller: immutable result projection
```

## Evidence and boundaries

- The seven operations have fixed identities and virtual timestamps; no random source or external provider is involved.
- Each event links to the receipt returned by the ledger operation.
- The scenario tests verify deterministic independent runs, receipt identity, wage clearing separation, expected balances, and conservation.
- The generator adds a source revision and checks the expected account balances and event count before emitting the Pages evidence file.
- The scenario is not a long-running institution simulator. There are no concurrent actors, liabilities, lending, securities, market matching, durable storage, or external settlement.

## Provenance

- **Source-derived:** the type neighborhood and calls to `SimulationLedger` are visible in the scenario implementation.
- **Test-supported:** deterministic results, seven events, receipt linkage, and balance conservation are exercised by `MarketEconomyScenarioTests`.
- **Runtime-captured:** the CI generator emits the source-revision-stamped JSON artifact; the Observatory only renders that generated evidence.
- **Conceptual / not implemented:** full bank balance sheets, deposit creation, lending, custody, securities, and exchange mechanics are intentionally outside this scenario.
