# Commerce catalog and creator-shop UML

## 01 — What

This view documents the immutable catalog, product/variant composition, creator edit snapshots, serialization boundary, and the separate purchase coordinator.

## 02 — Why

A product description, a marketplace offer, an inventory listing, and a completed purchase are different concepts. The model keeps catalog identity and presentation metadata separate from simulated stock and ledger settlement.

## 03 — How

### Type neighborhood

```mermaid
classDiagram
    class CommerceItem {
        CommerceItemId Id
        EconomyEntityId Seller
        Money Price
        CommerceProductKind Kind
        CommerceCatalogEntryState CatalogState
        CommerceVariant[] Variants
        CommerceMediaReference[] Media
    }
    class CommerceVariant {
        Guid Id
        CommerceItemId ProductId
        string SellerSku
        options
    }
    class EconomyShop {
        Guid Id
        EconomyEntityId Owner
        CommerceItem[] Products
        Create()
    }
    class CreatorShopCatalogEditor {
        AddProduct()
        ReplaceProduct()
        RemoveProduct()
        AddVariant()
        ReplaceVariant()
        RemoveVariant()
        RenameShop()
    }
    class CreatorShopCatalog {
        Export()
        Import()
        SchemaId
        CurrentSchemaVersion
    }
    class MarketplaceOffer {
        Guid Id
        CommerceItem Item
        EconomyEntityId Marketplace
        DateTimeOffset CreatedAt
    }
    class SimulationPurchaseBook {
        RegisterListing()
        Purchase()
        GetAvailableQuantity()
        History
    }
    EconomyShop "1" o-- "*" CommerceItem
    CommerceItem "1" o-- "*" CommerceVariant
    CommerceItem "1" o-- "*" CommerceMediaReference
    CreatorShopCatalogEditor ..> EconomyShop : returns new snapshot
    CreatorShopCatalog ..> EconomyShop : serializes/reconstructs
    MarketplaceOffer --> CommerceItem : immutable reference
    SimulationPurchaseBook --> CommerceItem : listing identity
    SimulationPurchaseBook --> SimulationLedger : typed settlement
```

### Catalog edit sequence

```mermaid
sequenceDiagram
    participant Host as Experience / host
    participant Editor as CreatorShopCatalogEditor
    participant Old as Existing EconomyShop
    participant New as Returned EconomyShop
    Host->>Editor: AddProduct / ReplaceProduct / SetMetadata
    Editor->>Old: Validate owner and stable identities
    Editor->>Editor: Copy product and catalog collections
    Editor-->>New: Return immutable snapshot
    Note over Old,New: Original snapshot remains unchanged
```

### Purchase boundary

```mermaid
sequenceDiagram
    participant Host as Experience / host
    participant Book as SimulationPurchaseBook
    participant Ledger as SimulationLedger
    Host->>Book: Purchase(operationId, itemId, buyer, quantity)
    Book->>Book: Validate listing, buyer, stock, quote, operation identity
    Book->>Ledger: Post(buyer debit, seller credit)
    Ledger-->>Book: Balanced ledger receipt
    Book->>Book: Decrement private stock and retain purchase receipt
    Book-->>Host: SimulationPurchaseReceipt
    Note over Book,Ledger: Coordinated in-process operation; no durable/distributed transaction
```

## 04 — Boundaries

- CommerceItem.Price is catalog Money metadata, not the typed SimulatedAmount used by SimulationPurchaseBook.
- MarketplaceOffer has no listing lifecycle manager.
- CreatorShopCatalog serialization is schema v1 and does not publish or synchronize.
- SimulationPurchaseBook is process-local, single-item, and non-distributed; it does not fulfill entitlements.

## 05 — Evidence

- [Commerce source](../../src/TheSingularityWorkshop.Economy/Commerce.cs)
- [Creator shop editor source](../../src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs)
- [Purchase book tests](../../tests/TheSingularityWorkshop.Economy.Tests/SimulationPurchaseBookTests.cs)
