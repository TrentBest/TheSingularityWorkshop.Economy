# MarketProductionScenario UML / Event Flow

```mermaid
flowchart TD
    A[MarketProductionScenario.Run] --> B[SimulationLedger]
    A --> C[ProductionInventory]
    B --> D[Issue fictional cash to six roles]
    D --> E[Pay two household wages]
    E --> F[Producer pays supplier]
    C --> G[Execute four recipe batches]
    G --> H[Consume ore and machine-hours]
    G --> I[Yield ingots and record slag waste]
    I --> J[Copy produced quantity into listing]
    J --> K[SimulationPurchaseBook]
    K --> L[Household buys three ingots]
    L --> M[Canonical SimulationLedgerReceipt]
    B --> N[Ledger-derived cash balances]
    C --> O[Production inventory snapshot]
    K --> P[Remaining listing quantity]
```

## Ownership and consistency boundaries

- `SimulationLedger` is authoritative for simulated cash balances and cash receipts.
- `ProductionInventory` is authoritative for the production-resource balances and production provenance in this fixture.
- `SimulationPurchaseBook` owns its own process-local listing quantity and links successful purchases to the canonical cash-ledger receipt.
- The production-to-listing transfer is a quantity snapshot, not a shared mutable inventory, warehouse reservation, or atomic production/fulfilment transaction.
- StoryBuilder owns shared narrative continuity; it does not own or execute these domain transitions.

The fixture does not value production resources in currency, implement accrual accounting, or prove physical delivery.
