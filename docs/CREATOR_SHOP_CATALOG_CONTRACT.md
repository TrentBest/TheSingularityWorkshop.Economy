# Creator Shop Catalog Contract

**Status:** local canonical shop/catalog primitives and schema-v1 export/import are implemented. This document records the source-backed Economy domain and the optional CreatorNetwork discovery consumer. It is not a production storefront or transaction system. See [Economy #36](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36).

## Ownership

Economy owns canonical shop, product, variant, offer-description, and simulated-commerce semantics.

- **Economy** owns shop and product identities, catalog snapshots, variants/options, catalog editing, and the separate fictional-currency simulation primitives.
- **CreatorNetwork** may publish an optional discovery pointer to a creator-selected shop origin. It does not own or mirror the shop catalog.
- **Experiences and hosts** own storefront presentation, interaction, persistence, authentication, authorization, and runtime policy.
- **Provider integrations** own provider-specific catalog synchronization, checkout, order, stock, fulfillment, refunds, webhooks, and reconciliation when those capabilities are separately selected and implemented.

Economy core must not depend on CreatorNetwork, Experiences, WebPage, host UI, provider credentials, or provider SDKs. A creator must be able to operate a shop without CreatorNetwork.

## Canonical domain model

| Type | Meaning | Identity / boundary |
|---|---|---|
| `EconomyShop` | Creator-owned catalog boundary and immutable product snapshot | Stable `Guid` shop ID and Economy owner identity |
| `CommerceItem` | Seller-owned product/service description | Stable `CommerceItemId`; not a provider SKU or Experience placement |
| `CommerceVariant` | Selectable configuration such as size/color/edition | Stable variant `Guid` within its parent product |
| `CommerceMediaReference` | Pointer to creator-supplied media | Metadata only; does not store or deliver bytes |
| `MarketplaceOffer` | Immutable reference connecting a canonical item to a marketplace identity and creation time | Descriptive record, not an offer lifecycle |
| `CommerceOffer` | Seller's offer snapshot for a product or one of its variants | Independent offer ID, optional positive quote, explicit offer state; does not own stock or settlement |

`CommerceOffer` is the first explicit offer-lifecycle primitive. Its optional `Money` quote distinguishes “not configured” from a zero-price offer. Only an `Available` offer with a positive quote reports `IsPurchasable`; this is seller intent, not a stock guarantee or completed transaction. Variant selection is validated against the referenced product. Stock, reservations, purchase settlement, receipts, and custody remain separate authorities. The current schema-v1 `CreatorShopCatalog` export does not yet serialize `CommerceOffer` records, so this addition does not silently change the existing catalog wire format.
| `CreatorShopCatalog` | Deterministic schema-v1 catalog serialization | Export/import preserves canonical IDs; conflicting content for an existing shop ID is rejected |

Sources: [Commerce.cs](../Commerce.cs), [EconomyShop.cs](../EconomyShop.cs), [CreatorShopCatalog.cs](../CreatorShopCatalog.cs), and [CreatorShopCatalogEditor.cs](../CreatorShopCatalogEditor.cs).

## Implemented local behavior

- `CommerceItem` validates seller identity, non-negative legacy `Money` metadata, product kind/catalog state, variants, seller SKUs, tags, and media-reference IDs.
- `EconomyShop` validates the shop GUID, owner, product snapshot, seller/shop ownership equality, and duplicate product IDs.
- `CreatorShopCatalogEditor` returns new validated shop snapshots for product and variant edits; it does not mutate the supplied snapshot.
- `CreatorShopCatalog` exports schema `urn:the-singularity-workshop:economy:creator-shop-catalog`, version `1`, with deterministic product/variant/option/tag/media ordering. Import validates the schema and nested identities, supports the implemented optional-field compatibility, and rejects conflicting content for an existing shop identity.
- The current export contains shop metadata, product identity/seller/name, legacy Money amount/currency, product kind, external/MicroBundle references, variants/options, description/category/tags, media-reference metadata, and catalog state.

This is local in-memory domain data plus portable serialization. It is not durable catalog persistence, a hosted shop, a live marketplace adapter, or a storefront renderer.

## Price and transaction boundaries

`CommerceItem.Price` is legacy product-level `Money` metadata. It is not automatically an offer price, an exchange rate, or a purchase instruction.

The separate `SimulationLedger` uses typed `SimulatedCurrencyId` and `SimulatedAmount`; it is process-local and fictional. `SimulationPurchaseBook` coordinates one-item simulated buyer debit, seller credit, private stock decrement, and idempotent operation receipts. It does not provide durable/distributed transactions, multi-item carts, external payment, public checkout, order fulfillment, refunds, or digital entitlements.

Sources: [SimulationLedger.cs](../SimulationLedger.cs) and [SimulationPurchaseBook.cs](../SimulationPurchaseBook.cs).

## Optional CreatorNetwork discovery pointer

CreatorNetwork's consumer contract is [`ContentReference.ForCreatorShopCatalog`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/blob/development/src/CreatorNetwork.Contracts/ContentReference.cs).

It carries only:
- The canonical `EconomyShop.Id` GUID, rendered as its canonical `D` string.
- The Economy creator-shop-catalog v1 media type.
- The creator-selected canonical origin URI.

CreatorNetwork's validator checks the shop identity, expected media type, and required origin. The URI remains an untrusted location hint. The pointer does not copy the catalog, synchronize products, establish shop ownership, authenticate the publisher, assert stock or price, or grant checkout/payment/fulfillment capability.

The consumer-side contract and structural validation are implemented on CreatorNetwork [commit f9a0ecb](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f9a0ecb044367c6efebc746ca6845c67df890b0b). Exact-head CreatorNetwork CI [#49494822338](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822338) passed 99 contract/authoring/Node tests and 8 Profiles integration tests; Sith [#49494822332](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822332), Pages artifact [#49494822680](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822680; deployment skipped), and CiAi [#49494822428](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822428) also passed.

This verifies the consumer-side pointer contract only. It does not prove a live Creator Exchange directory, catalog retrieval, durable shop hosting, or an executable storefront.

## Still unimplemented

- Durable catalog persistence and cross-process synchronization.
- Durable provider-to-shop/product identity mapping.
- A live provider adapter and verified provider account/permission setup.
- Offer lifecycle, availability reservations, orders, provider acceptance, checkout, payment, refunds, payouts, tax/shipping, fulfillment, and reconciliation.
- A hosted creator storefront and production access policy.
- Catalog retrieval or synchronization through the CreatorNetwork discovery pointer.

No real-money or external provider operation is authorized by these domain types. Do not add a second ledger or wallet; reuse the existing `SimulationLedger` for fictional simulated-currency operations.
