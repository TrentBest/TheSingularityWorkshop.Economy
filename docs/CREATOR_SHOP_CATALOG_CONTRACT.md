# Creator Shop Catalog Contract

**Status:** design contract for the creator-owned storefront workstream tracked by [Economy #36](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36). This document describes the next domain boundary; it is not a claim that the types, editor, persistence, renderer, or storefront host already exist.

## The creator owns the shop

A creator must be able to establish a shop once, keep its identity, and choose where and how it is presented. Hosting and presentation are replaceable. The canonical catalog is portable data under the creator's control; a marketplace listing is only one optional route to discovery.

The first implementation target is a **local, creator-operated shop**. It must work without CreatorNetwork, an external marketplace, payment credentials, or a live payment provider.

## Separate the domain objects

| Object | Meaning | Identity rule |
|---|---|---|
| Shop | Creator-owned catalog boundary and shop metadata | Stable across hosts and presentations |
| Product | Creator's conceptual item, such as a particular shirt design or print | Stable when title, description, media, or price changes |
| Variant | A selectable configuration, such as size, color, edition, or material | Stable within its product; not a new product or shop |
| Offer | A seller's current terms for making a product/variant available in a context | May change independently of product identity |
| Availability observation | A timestamped statement from a source about availability or quantity | Observation only; not a reservation or inventory mutation |
| Order | A buyer's request for specific offer/variant quantities | Created only by an explicitly authorized order workflow |
| Fulfillment instruction | How an accepted order is expected to be delivered | Provider/creator-owned execution contract, not presentation metadata |

The current `CommerceItem` and `EconomyShop` are useful starting vocabulary. Do not overload a product's identity with a SKU, provider URL, Experience skin, or host-specific record. The current connector's in-memory identity map is suitable for tests and ephemeral hosts, not durable creator ownership.

## Product and variant contract

The first catalog model should be provider-neutral and support:

- **Product identity:** stable creator-scoped ID, name, description, category/tags, media references, and active/archived state.
- **Product kind:** physical good, digital good, service/commission, or bundle. This classifies the offer; it does not itself cause delivery.
- **Variants:** zero or more named option sets (for example size and color), each with its own stable variant ID and optional seller SKU.
- **Offer terms:** currency and amount, optional compare-at amount, availability statement, and validity/effective timestamps. Price belongs to an offer/context rather than being treated as immutable product identity.
- **Fulfillment declaration:** creator-fulfilled, digital delivery, print-on-demand, external fulfillment, pickup, or inquiry/service. A declaration describes the selected path; it is not evidence that a provider accepted or completed it.
- **External references:** optional provider and URI provenance. A URL must never be interpreted as proof of provider capability, ownership, stock, payment, or delivery.

A product without variants is valid. A physical shirt with size/color choices is one product with multiple variants, not a separate product per size/color combination. SKU values are seller-defined identifiers and must not replace stable Workshop IDs.

## Portable catalog boundary

The intended portable catalog contract needs deterministic export/import with these properties. The first implemented schema currently covers only the fields listed in the implementation status below; the remaining conceptual fields are future work:

1. Export includes a schema identifier and one initial schema version, shop identity, creator/owner identity, products, variants, offers, media references, and declared fulfillment metadata.
2. IDs survive a round trip unchanged. Importing the same catalog twice is idempotent when the canonical IDs and content agree.
3. Conflicting content for an existing ID is reported as a conflict; it is not silently overwritten.
4. Unknown optional metadata can be preserved or safely ignored according to an explicit compatibility rule. Unknown required semantics fail closed.
5. Secrets, payment credentials, provider access tokens, private webhook material, and buyer personal data are never part of a public catalog export.
6. Export does not imply that the destination host has authority to transact, fulfill, or publish the catalog.

Use one initial schema version. Evolve compatible optional fields within it; do not create speculative parallel version shapes before a stable first release.

## Hosting and composition

- The creator host owns persistence, editing, access policy, storefront rendering, and operational choices.
- Economy owns shared domain identities and provider-neutral commerce vocabulary.
- Experiences own context, placement, interaction policy, and presentation.
- WebPage / AnyApp may host or render the creator-selected storefront experience; they do not become the canonical owner of the catalog.
- CreatorNetwork may later publish a creator-selected discovery pointer with provenance and revocation semantics. It is optional and is not a mandatory host.
- Provider adapters own provider-specific catalog, order, payment, stock, and fulfillment protocols. Capabilities must be declared independently.

The same canonical shop must be embeddable in two distinct Experience presentations without cloning its catalog or changing its IDs. A skin is not a shop.

## Lifecycle and authority boundaries

Keep these facts distinct and evidence-backed:

- Catalog entry is not an offer.
- Offer is not an order.
- Order request is not provider acceptance.
- Payment authorization is not settlement.
- Availability observation is not stock reservation.
- Fulfillment request is not shipment.
- Tracking metadata is not proof of delivery.
- Cancellation request is not a completed cancellation.
- Refund request is not a completed refund.

Any future execution path must define actor authority, idempotency keys, signed provider events, retry behavior, reconciliation, audit evidence, and failure/compensation semantics. Never infer success from a browser redirect or an unverified callback.

## First acceptance slice

The first useful implementation is intentionally modest:

1. A creator can create and edit a local catalog with at least one physical product and one digital/service example.
2. A physical product can have size/color variants with stable variant IDs and seller SKUs.
3. The creator can export and re-import the catalog without changing shop, product, or variant IDs.
4. Conflicting imports fail visibly and do not partially mutate the catalog.
5. The same catalog can be rendered through two distinct Experience presentations.
6. The creator host can operate without CreatorNetwork and without a third-party commerce account.
7. Tests prove that catalog operations do not perform checkout, reserve inventory, charge money, or claim fulfillment.

After this slice, choose one fulfillment adapter based on an actual creator need and its documented capabilities. Do not build several speculative provider integrations at once.

## Explicitly out of scope for this slice

No live checkout, payment processing, payout, tax calculation/remittance, shipping-label purchase, inventory reservation, refund execution, buyer-account system, public hosting activation, or provider credential setup. Each requires a separately selected provider, explicit owner authorization, security/operational design, and qualified legal/tax review.

## Current evidence

- [Commerce types](../src/TheSingularityWorkshop.Economy/Commerce.cs)
- [Canonical shop](../src/TheSingularityWorkshop.Economy/EconomyShop.cs)
- [Shop connector contract](SHOP_CONNECTORS.md)
- [Current composition proof and its limitations](CREATOR_SHOP_COMPOSITION_PROOF.md)
- [Implementation workstream and acceptance tracking](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36)


## Implementation status

The first domain increment is now present on `development`:

- `CommerceProductKind` distinguishes physical, digital, service, and bundle products. `Unspecified` remains available for compatibility with existing items whose kind has not been classified.
- `CommerceVariant` provides a stable variant identity, parent product identity, optional seller SKU, and immutable option values.
- `CommerceItem` snapshots variants and validates product ownership, duplicate variant IDs, duplicate seller SKUs, and malformed option sets.
- Focused tests cover the new contracts and legacy construction behavior.

This does **not** yet implement the complete portable catalog contract. In particular, deterministic export/import, schema compatibility, conflict-safe persistence, offer/availability separation, and storefront rendering remain open work. A first immutable creator editing API is now implemented; it returns new snapshots rather than mutating a catalog in place. The existing `CommerceItem.Price` is retained for compatibility; moving pricing into contextual offers requires a separately designed additive migration rather than silently changing existing semantics.

The next local implementation increment now adds `CreatorShopCatalog`:

- A versioned schema identifier and initial schema version are explicit in every export.
- Export ordering is deterministic across products, variants, and variant option keys.
- Shop, owner, product, and variant IDs round-trip unchanged.
- Import reconstructs the current shop/product/variant domain model without performing persistence, publication, checkout, stock reservation, payment, or fulfillment.
- Re-importing identical canonical content into the same shop returns the existing shop unchanged. Different content under the same shop ID, or a different shop ID, is rejected rather than overwritten.
- Unknown schema identifiers and unsupported schema versions fail closed.

This first schema deliberately serializes only data represented by the current domain model: shop metadata, products, current `CommerceItem.Price`, product kind, external/MicroBundle references, and variants/options. Offers, media collections, availability observations, fulfillment declarations, and durable conflict-safe storage are not yet implemented. Unknown optional JSON properties are ignored by the current reader; no forward-compatibility guarantee is made for unknown required semantics.

Latest verified source increment: `c80225dbaa5fa5ec5f4bf110c25470b7cb583ee5`. The focused catalog tests cover deterministic ordering, identity round trips, same-content idempotency, shop identity/content conflicts, unsupported schemas, seller/owner mismatch, and malformed documents. .NET Tests run [47288273459](https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/runs/47288273459) passed all 208 tests and both package-documentation checks. Pages build [47288274279](https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/runs/47288274279) passed; its deployment job was skipped. Sith Policy run [47288273710](https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/runs/47288273710) remains blocked by the extra `feature/production-capability` branch. Pages deployment remains manually gated.


### Immutable creator editing API

The next increment adds [CreatorShopCatalogEditor](../src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs) with explicit snapshot operations:

- Add a product only when its stable product ID is not already present.
- Replace a product only when that same stable ID already exists; replacement cannot silently become an add or identity change.
- Remove a product by stable ID; an unknown ID is reported rather than treated as a successful no-op.
- Rename a shop while preserving its shop ID, owner, and product identities.
- Every operation returns a new validated `EconomyShop` snapshot. The prior snapshot and its product collection remain unchanged.

The editor has no persistence, concurrency control, storefront renderer, publication, checkout, inventory, payment, or fulfillment behavior. It is a domain editing primitive, not a complete creator application. Tests cover add/replace/remove/rename, stable identity, validation failures, snapshot immutability, and export/import after an edit.


### Creator listing metadata (additive schema version 1)

The next increment extends each product with optional description, category, tags, media references, and a local catalog-entry state. These fields describe creator-authored listing content; they do not change product identity.

- CommerceMediaReference is a stable media pointer (ID, URI, optional media type, optional alternative text). It does not upload, own, validate, or store the referenced bytes.
- Tags and media references are snapshotted; duplicate tag values (case-insensitive) and duplicate media IDs within one product are rejected.
- CommerceCatalogEntryState distinguishes unspecified, draft, active, and archived catalog intent. Active means eligible for a creator-selected presentation only; it does not assert public hosting, publication, stock, or purchasability.
- Description, category, tags, media, and state are serialized deterministically in the existing schema version 1. Existing version-1 documents that omit newer optional fields—including earlier documents without variants—remain importable and default those collections to empty and state to unspecified.
- This remains metadata and portable references only. There is no binary media storage, media upload, storefront renderer, persistence, offer lifecycle, inventory, checkout, payment, or fulfillment implementation.

### Focused immutable listing edits

The editor now also exposes focused product-listing operations: `RenameProduct`, `SetDescription`, `SetCategory`, `SetTags`, `SetMedia`, and `SetCatalogState`. Each operation identifies the product by its stable `CommerceItemId` and returns a new shop snapshot. The operations preserve the product ID, seller, price, external/MicroBundle references, product kind, and variants; they change only the named listing field. Passing null to description/category clears that optional value, and passing null to tags/media clears the corresponding collection. Invalid values and unknown product IDs fail rather than silently succeeding.

These are domain-level edit primitives, not a creator-facing UI, persistence layer, concurrency-control mechanism, publication workflow, or commerce execution path. Tests cover preservation of canonical identity and price, immutable prior snapshots, collection replacement/clearing, and invalid or missing targets.

### Focused immutable variant edits

The editor now supports variant-level operations: `AddVariant`, `ReplaceVariant`, `RemoveVariant`, `SetVariantSku`, and `SetVariantOptions`. Every operation is scoped by the stable parent `CommerceItemId`; variant replacement must retain the target variant's stable ID and parent product ID. SKU and option edits preserve variant identity, while the `CommerceItem` constructor continues to enforce unique variant IDs, unique non-empty SKUs (case-insensitive), and valid immutable option snapshots.

All operations return a new shop/product snapshot and leave earlier snapshots unchanged. Unknown product or variant IDs fail explicitly. A SKU may be cleared with null; malformed SKU values and collisions with another variant are rejected. This does not create inventory records or imply that SKU values are globally unique across sellers or shops.

Focused tests cover add/replace/remove, SKU and option edits, stable identity and parent ownership, duplicate IDs/SKUs, unknown variants, and preservation of product identity/pricing. The catalog schema remains version 1; no parallel versioned product shape is introduced.
