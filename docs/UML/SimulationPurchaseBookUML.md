# Simulation Purchase Book UML and settlement flow

## Type neighborhood

```mermaid
classDiagram
    class SimulationPurchaseBook {
      -SimulationLedger ledger
      -Dictionary listings
      -Dictionary operations
      -List history
      +RegisterListing(item, sellerAccountId, unitPrice, openingQuantity)
      +GetAvailableQuantity(itemId) int
      +Purchase(operationId, itemId, buyerAccountId, quantity, occurredAt) SimulationPurchaseReceipt
      +History IReadOnlyList
    }
    class SimulationPurchaseReceipt {
      +Guid OperationId
      +CommerceItemId ItemId
      +Guid BuyerAccountId
      +Guid SellerAccountId
      +int Quantity
      +SimulatedAmount UnitPrice
      +SimulatedAmount Total
      +DateTimeOffset OccurredAt
      +bool IsReplay
      +SimulationLedgerReceipt LedgerReceipt
    }
    class SimulationLedger {
      +Post(operationId, postings, occurredAt)
      +GetReceipt(operationId)
      +GetBalance(accountId)
    }
    class SimulationLedgerReceipt
    class CommerceItem
    class SimulatedAmount
    SimulationPurchaseBook --> CommerceItem : listing definition
    SimulationPurchaseBook --> SimulationPurchaseReceipt : records
    SimulationPurchaseBook --> SimulationLedger : posts balanced cash legs
    SimulationPurchaseReceipt --> SimulationLedgerReceipt : canonical cash evidence
    SimulationPurchaseReceipt --> SimulatedAmount
```

## Purchase sequence

```mermaid
sequenceDiagram
    participant Host
    participant Book as SimulationPurchaseBook
    participant Ledger as SimulationLedger
    Host->>Book: Purchase(operationId, item, buyer, quantity)
    Book->>Book: validate listing, stock, buyer, total, and operation identity
    Book->>Ledger: reject an already-used ledger operation ID
    Book->>Ledger: Post(buyer debit, seller credit)
    Ledger-->>Book: canonical SimulationLedgerReceipt
    Book->>Book: attach ledger receipt to purchase receipt
    Book->>Book: decrement private listing stock
    Book-->>Host: SimulationPurchaseReceipt + ledger evidence
```

## Retry and failure behavior

- A successful purchase retains both a purchase receipt and its canonical ledger receipt with the same operation ID.
- An exact retry returns the original purchase facts with the purchase-level and nested ledger-level replay flags set. It does not post again or decrement stock again.
- A changed payload under the same operation ID is rejected.
- Insufficient funds, unavailable stock, currency precision rejection, arithmetic overflow, seller/buyer collision, and operation-ID collision leave stock and purchase history unchanged.
- The book serializes its own operations with one process-local lock; the ledger remains the authority for cash balances and postings.

## Provenance and boundaries

- **Source-derived:** the purchase book owns listing stock and posts the buyer debit/seller credit through `SimulationLedger.Post`.
- **Test-supported:** exact receipt linkage, matching operation identity, replay flags, balance changes, stock decrement, and no-side-effect rejection cases are tested in `SimulationPurchaseBookTests`.
- **Process-local only:** the stock and purchase-book history are volatile; this is not a durable inventory/ledger transaction or distributed checkout.
- **Host-owned:** authorization, fulfillment, entitlement granting, and physical delivery remain Experience/consumer responsibilities.
