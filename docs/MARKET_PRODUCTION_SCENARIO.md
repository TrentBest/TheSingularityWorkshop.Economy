# Production and Market Scenario

**Maturity: source-implemented, deterministic, process-local.** `MarketProductionScenario.Run()` extends the first institutional cash-flow example with two household roles, two business roles, a production recipe, operating input cost, wage transfers, and a stock-backed sale.

## Executed model

- Six participant accounts receive a fixed total fictional issuance of 1,000 MSU.
- An employer pays wages to two household accounts.
- A producer pays a supplier for an operating input cost.
- `ProductionInventory` consumes 20 ore and 4 machine-hours over four batches, yields 16 ingots, and records four units of slag as waste (not recoverable stock).
- The produced ingot quantity is snapshotted into a `SimulationPurchaseBook` listing, which owns its own process-local available quantity and settles a three-unit household purchase at 5 MSU each. The result reports both the production inventory balance (16 ingots) and listing remainder (13). The purchase receipt exposes the canonical cash-ledger receipt. This is an explicit handoff by quantity, not a shared mutable inventory or atomic production-to-fulfilment transaction.
- Cash balances are derived from `SimulationLedger`; material balances are derived from `ProductionInventory`.

## Boundaries

This is a deterministic teaching fixture, not a complete market or accounting system. The production recipe is declared domain policy, not an engineering validation. The listing stock is a quantity snapshot copied from production output; `ProductionInventory` is not mutated by later purchases, and no warehouse reservation or physical transfer is implied. The cash movement labeled operating input cost is a transfer to a supplier account; it is not a full accrual expense ledger or inventory valuation. Production quantities are not automatically valued in currency. No physical delivery, logistics, durable persistence, distributed transaction, tax, credit, price discovery, or real-money provider is implemented.

## References

- [API contract](API/MarketProductionScenario.md)
- [UML / event flow](UML/MarketProductionScenarioUML.md)

- Source: [MarketProductionScenario.cs](../src/TheSingularityWorkshop.Economy/MarketProductionScenario.cs)
- Tests: [MarketProductionScenarioTests.cs](../tests/TheSingularityWorkshop.Economy.Tests/MarketProductionScenarioTests.cs)
- Existing [ProductionInventory API](API/ProductionInventory.md), [SimulationPurchaseBook API](API/SimulationPurchaseBook.md), and [Market Economy Scenario](MARKET_ECONOMY_SCENARIO.md)
- Tracking: [Economy issue #30](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/30)
