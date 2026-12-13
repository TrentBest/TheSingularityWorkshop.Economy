# MarketProductionScenario API

## Purpose

`MarketProductionScenario.Run()` executes a deterministic, closed fictional production-to-market fixture. It composes the existing `SimulationLedger`, `ProductionInventory`, and `SimulationPurchaseBook`; it does not introduce a second cash journal.

## Entry point

```csharp
public static class MarketProductionScenario
{
    public static MarketProductionScenarioResult Run();
}
```

## Result

`MarketProductionScenarioResult` exposes:

- `Currency`: the typed fictional MSU currency.
- `CashBalances`: immutable account-role balances read from `SimulationLedger`.
- `ResourceBalances`: immutable production-resource balances read from `ProductionInventory`.
- `CashEvents`: immutable ordered cash-event records, each linked to its canonical `SimulationLedgerReceipt`.
- `ProductionReceipt`: the four-batch `ProductionRunReceipt`, including inputs, capacity, yield, waste, and provenance.
- `PurchaseReceipt`: the successful stock-backed purchase result, including its canonical ledger receipt.
- `ListedStockRemaining`: remaining quantity in the separate `SimulationPurchaseBook` listing after the purchase.
- `TotalIssued`: the fixed fictional cash supply used by the fixture.

## Determinism and boundaries

Participant, currency, and operation identities and virtual timestamps are fixed. The fixture is process-local and deterministic. The production inventory balance is a snapshot; its output quantity is copied into a separately owned purchase listing. Purchase decrements listing stock, not the production inventory. Resource quantities are not automatically valued in currency. No physical fulfilment, durable inventory, distributed transaction, accrual accounting, lending, or real-money execution is implied.

## Related contracts

- [ProductionInventory](ProductionInventory.md)
- [SimulationPurchaseBook](SimulationPurchaseBook.md)
- [Scenario walkthrough](../MARKET_PRODUCTION_SCENARIO.md)
- [UML flow](../UML/MarketProductionScenarioUML.md)
