# Simulation Purchase Book API

## 01 — What

`SimulationPurchaseBook` is a process-local coordinator for a single-item simulated purchase. It joins two state changes that must agree:

- a typed fictional-currency debit/credit through the existing `SimulationLedger`;
- a private available-stock decrement owned by the purchase book.

The buyer, seller, and their accounts must already exist in the supplied ledger. A listing is registered with a canonical `CommerceItem`, seller account, typed `SimulatedAmount` quote, and opening stock quantity.

## 02 — Why

A balanced ledger transfer alone does not make a purchase atomic with inventory. Performing `ledger.Transfer(...)` and then independently decrementing an inventory object can leave a buyer charged without receiving the item if the second operation rejects.

The purchase book owns its stock and coordinates it with the ledger under one in-process lock. Listing registration verifies that the supplied seller account belongs to the canonical `CommerceItem.Seller`; purchase execution validates the buyer/seller distinction, quantity, available stock, checked total, currency identity, precision, and buyer funds before reducing stock. The ledger remains authoritative for monetary postings and its own operation-ID rules.

## 03 — How

```csharp
var purchases = new SimulationPurchaseBook(ledger);
purchases.RegisterListing(
    rulebook,
    sellerAccountId,
    new SimulatedAmount(12m, singularityCurrency.Id),
    openingQuantity: 8);

var receipt = purchases.Purchase(
    operationId: Guid.NewGuid(),
    itemId: rulebook.Id,
    buyerAccountId: buyerAccountId,
    quantity: 1,
    occurredAt: DateTimeOffset.UtcNow);
```

The typed simulated quote is authoritative for settlement. `CommerceItem.Price` remains catalog vocabulary using the legacy three-letter `Money` unit; it is not used to infer a `SimulatedCurrencyId` or an exchange rate.

### Guarantees exercised by tests

- Buyer debit and seller credit are one balanced `SimulationLedger.Post`.
- Stock decrements only after the ledger accepts the operation.
- Insufficient funds, unavailable stock, invalid currency precision, total overflow, and buyer/seller account collision leave stock and purchase history unchanged.
- Exact retry with the same operation ID and request returns the original receipt marked as a replay, without a second debit, credit, or stock decrement.
- Reusing an operation ID for a different purchase is rejected.
- An operation ID already consumed by another ledger operation cannot be reused to consume stock.
- The book serializes its own purchases and does not expose mutable stock objects.

## 04 — Boundaries

- **Process-local only:** stock, purchase receipts, and the ledger are in memory. Restart recovery and durable persistence are not implemented.
- **Not distributed:** no cross-process lock, database transaction, or distributed transaction protocol is provided.
- **Single listing per operation:** this is not a multi-line cart or basket checkout coordinator.
- **No fulfillment:** a successful receipt records the simulated exchange; the Experience still owns granting/attaching the purchased entitlement or asset.
- **No external money:** the quote is fictional, typed simulation currency. No payment provider, bank, real card, cash-out, or redeemable value is involved.
- **No automatic rule activation:** buying a SURPS book or set does not select a campaign or activate its rules.

For a durable or multi-item checkout, the next design should move the stock and ledger journal behind one authoritative persistence/commit boundary rather than composing independently committed stores.

## 05 — Evidence

- [Purchase book source](../../src/TheSingularityWorkshop.Economy/SimulationPurchaseBook.cs)
- [Purchase book tests](../../tests/TheSingularityWorkshop.Economy.Tests/SimulationPurchaseBookTests.cs)
- [Simulation ledger source](../../src/TheSingularityWorkshop.Economy/SimulationLedger.cs)
- [Economy architecture](../ARCHITECTURE.md)
