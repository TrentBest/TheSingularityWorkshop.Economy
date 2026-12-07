# Commerce catalog and creator-shop API

## 01 — What

The commerce surface describes creator-owned products, variants, catalog metadata, media references, marketplace offers, and immutable shop snapshots. It is a catalog/composition layer—not a storefront host, payment processor, stock ledger, or fulfillment service.

Public types include CommerceItemId, CommerceProductKind, CommerceCatalogEntryState, CommerceMediaReference, CommerceVariant, CommerceItem, MarketplaceOffer, EconomyShop, CreatorShopCatalogEditor, and CreatorShopCatalog.

## 02 — Why

An Experience should describe what a creator offers without forcing Economy to own storefront presentation, content delivery, licensing policy, inventory meaning, or fulfillment. The catalog is the canonical structured description; the Experience decides how it is presented and what a purchase means.

## 03 — How

### Define a canonical item

    var seller = EconomyEntityId.New();
    var itemId = CommerceItemId.New();

    var standard = new CommerceVariant(
        Guid.NewGuid(),
        itemId,
        sellerSku: "BOOK-HARDBACK",
        options: new Dictionary<string, string>
        {
            ["format"] = "hardback",
            ["language"] = "en"
        });

    var item = new CommerceItem(
        itemId,
        seller,
        "A Field Guide",
        new Money(18m, "USD"),
        kind: CommerceProductKind.Physical,
        variants: new[] { standard },
        description: "A creator-authored reference.",
        category: "books",
        tags: new[] { "field-guide", "reference" },
        catalogState: CommerceCatalogEntryState.Draft);

    var shop = EconomyShop.Create(seller, "Workshop Press", new[] { item });

The item carries identity, seller, descriptive metadata, a legacy Money price label, optional external/MicroBundle references, variant identities, tags, and media references. A media reference stores a URI and optional media type/alt text; it does not store or deliver the referenced bytes.

Active means eligible for a creator-selected presentation. It does not mean publicly hosted, published, in stock, authorized, or purchasable.

### Variants and identity

A variant has an identity independent of its optional seller SKU. Options are copied into an immutable, deterministically ordered snapshot; option names must be unique regardless of casing. Product variants must belong to their parent product, variant IDs must be unique within the product, and seller SKUs must be unique within that product regardless of casing.

Product tags and media-reference IDs are also checked for duplicates. CommerceItem validates seller identity, product kind/catalog-state enum values, non-negative catalog price, and its nested snapshots.

### Edit without mutating the prior snapshot

CreatorShopCatalogEditor returns a new EconomyShop for each edit. It supports:
- Add, replace, rename, and remove products.
- Set or clear product description/category; replace tags/media; change catalog state.
- Add, replace, remove, and edit variant SKU/options.
- Rename the shop while retaining its identity and owner.

The supplied shop snapshot remains unchanged. Product replacement must preserve product identity and seller; variant replacement must preserve variant identity and parent product.

### Export and import

    var json = CreatorShopCatalog.Export(shop);
    var reconstructed = CreatorShopCatalog.Import(json);

The current document schema is urn:the-singularity-workshop:economy:creator-shop-catalog, version 1. Export sorts products by stable product identity before serialization. Import rejects missing/unsupported schema identity or version, malformed documents, invalid nested identities, and seller/owner mismatches. Import supports earlier version-one documents that omit optional variant and listing metadata.

When an existing shop with the same identity is supplied, identical canonical content can be reused; conflicting content for that identity is rejected rather than silently replacing it.

### Marketplace offers

MarketplaceOffer is an immutable record that associates one canonical CommerceItem with a marketplace identity and creation timestamp. It is a description of an offer, not a listing lifecycle manager: no publish, withdraw, moderation, reservation, stock, acceptance, or settlement operations are provided by this type.

### The purchase boundary

SimulationPurchaseBook is a separate process-local coordinator. It registers a canonical item with a seller account, typed SimulatedAmount quote, and opening stock. Purchase execution coordinates buyer debit, seller credit, and stock decrement with an idempotent operation receipt.

CommerceItem.Price uses the legacy Money value and three-letter currency code. It is not converted into a SimulatedCurrencyId, exchange rate, or purchase quote. The purchase book requires a separate typed simulated-currency amount.

## 04 — Boundaries

- Catalogs and editor operations are in-memory immutable snapshots; no database or durable catalog persistence is included.
- Export/import is a versioned serialization boundary, not a publication or synchronization service.
- Media references do not upload, cache, transform, license, or deliver media bytes.
- A MicroBundle reference is metadata only; this repository does not resolve or activate bundles.
- MarketplaceOffer does not provide marketplace lifecycle behavior.
- EconomyShop and its editor do not provide a browser storefront, authorization, public hosting, tax/shipping, or fulfillment.
- SimulationPurchaseBook is single-item, process-local, and non-distributed. It does not grant the buyer a digital entitlement or attach an asset after purchase.
- No external payment provider, bank, card processing, real-money balance, or cash-out is implied.

## 05 — Evidence

- [Commerce source](../../src/TheSingularityWorkshop.Economy/Commerce.cs)
- [EconomyShop source](../../src/TheSingularityWorkshop.Economy/EconomyShop.cs)
- [Catalog editor source](../../src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs)
- [Catalog serialization source](../../src/TheSingularityWorkshop.Economy/CreatorShopCatalog.cs)
- [Commerce integrity tests](../../tests/TheSingularityWorkshop.Economy.Tests/CommerceIntegrityTests.cs)
- [Variant tests](../../tests/TheSingularityWorkshop.Economy.Tests/CommerceVariantTests.cs)
- [Catalog/editor tests](../../tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogTests.cs)
- [Purchase book API](SimulationPurchaseBook.md)
- [Creator shop catalog contract](../CREATOR_SHOP_CATALOG_CONTRACT.md)
- [Creator shop composition proof](../CREATOR_SHOP_COMPOSITION_PROOF.md)
