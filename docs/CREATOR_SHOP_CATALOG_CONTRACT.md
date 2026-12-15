# Creator Shop Catalog Contract

**Status:** the canonical catalog types, immutable editor, and schema-v1 export/import are implemented on development. This document records the implemented local domain slice and the remaining creator-storefront boundary tracked by [Economy #36](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36); durable persistence, publication, renderer, and storefront host are not implemented.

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
- CreatorNetwork now has an optional typed discovery-reference consumer: [`ContentReference.ForCreatorShopCatalog`](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/blob/development/src/CreatorNetwork.Contracts/ContentReference.cs) carries the canonical Economy shop GUID, the Economy creator-shop-catalog v1 media type, and the creator-selected origin URI. The pointer is published through CreatorNetwork's own publication/rights/audience boundary; it does not copy or synchronize the catalog, verify shop ownership, or imply checkout, stock, payment, or fulfillment. The origin remains an untrusted location hint. Economy core has no dependency on CreatorNetwork, and CreatorNetwork remains optional rather than a mandatory host.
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

**Implemented domain slice:** the provider-neutral creator catalog now has canonical product, variant, shop, media-reference, and catalog-state types; immutable creator edit operations; and deterministic schema-v1 export/import. This is a useful local catalog domain, not a production storefront.

### Current source contract

- CommerceItem identifies the seller-owned product and retains the existing Money price field for compatibility. It also carries product kind, optional external/MicroBundle references, description, category, tags, media references, catalog state, and a snapshot of variants.
- CommerceVariant has stable identity separate from the optional seller SKU, parent product identity, and immutable option values. Product constructors validate ownership, duplicate variant IDs, duplicate SKUs, duplicate tags, and duplicate media-reference IDs.
- EconomyShop owns a validated immutable snapshot of a creator's products. Every product seller must match the shop owner.
- CreatorShopCatalogEditor supports add/replace/remove/rename product; focused description/category/tag/media/catalog-state edits; add/replace/remove variants; variant SKU/options edits; and shop rename. Each operation returns a new validated shop snapshot and leaves the supplied snapshot unchanged.
- CreatorShopCatalog exports schema identifier urn:the-singularity-workshop:economy:creator-shop-catalog, schema version 1. Products, variants, option keys, tags, and media references are serialized in deterministic order. Import reconstructs stable shop, owner, product, and variant identities; validates nested data; supports earlier version-one documents that omit optional fields; and rejects unsupported schema/version or conflicting content for an existing shop identity.
- The current schema includes shop metadata; product identity/seller/name; legacy Money amount and currency code; kind; external/MicroBundle references; variants/options; description/category/tags; media-reference metadata; and catalog state.

### Optional CreatorNetwork discovery consumer

CreatorNetwork's first consumer contract is deliberately a pointer, not a catalog mirror:

- Canonical identity is the existing `EconomyShop.Id` GUID. CreatorNetwork does not mint or replace shop, product, variant, or offer identities.
- The pointer declares the Economy creator-shop-catalog schema-v1 media type and the creator-selected canonical origin.
- CreatorNetwork's URI is an untrusted location hint and is not proof of ownership, authentication, authorization, stock, price, or permission to transact.
- No catalog bytes are copied, no provider identity map is persisted by CreatorNetwork, and no catalog synchronization or checkout is implied.
- Economy core remains independent of CreatorNetwork. A host may compose Economy catalog data with the optional CreatorNetwork publication reference without a dependency from Economy to publication/discovery.

The consumer-side contract and structural validation are implemented and tested in CreatorNetwork [commit f9a0ecb](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/commit/f9a0ecb044367c6efebc746ca6845c67df890b0b). Its exact-head CI [#49494822338](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822338), Sith [#49494822332](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822332), Pages artifact [#49494822680](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822680; deployment skipped), and CiAi [#49494822428](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/actions/runs/49494822428) all passed. This proves the pointer contract compiles and validates; it does not prove a live discovery directory, shop host, catalog fetch, or storefront.

### Still outside the implementation

- MarketplaceOffer is currently an immutable reference record (item, marketplace identity, creation time), not a listing lifecycle manager. There is no offer terms/validity/availability state, moderation, publish/withdraw, order, acceptance, or refund workflow.
- CommerceItem.Price remains product-level legacy Money metadata. It is not a contextual offer price and is not the typed SimulatedAmount used by SimulationPurchaseBook. Moving price into offer terms requires a separately designed additive migration; do not silently change current semantics.
- SimulationPurchaseBook provides a separate single-item process-local stock/ledger operation. It does not make the creator catalog durable, multi-item, distributed, or fulfill a digital/physical entitlement.
- There is no durable catalog persistence, synchronization, public storefront host, browser renderer, media upload/storage/delivery, MicroBundle resolution, payment integration, tax/shipping, or fulfillment.
- Unknown optional JSON properties are ignored by the current reader; no general forward-compatibility guarantee is made for unknown required semantics.
- The creator composition proof remains a test-owned fixture. It is not a production WebPage/Experience integration or storefront renderer.

### Evidence

- [Commerce and creator-shop API](API/CommerceAndShop.md)
- [Commerce and creator-shop UML](UML/CommerceAndShopUML.md)
- [Commerce source](../src/TheSingularityWorkshop.Economy/Commerce.cs)
- [Shop and editor source](../src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs)
- [Serialization source](../src/TheSingularityWorkshop.Economy/CreatorShopCatalog.cs)
- [Catalog and editor tests](../tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogTests.cs)
- [Variant tests](../tests/TheSingularityWorkshop.Economy.Tests/CommerceVariantTests.cs)
- [Purchase book API](API/SimulationPurchaseBook.md)

The NuGet package includes the dedicated API and UML pages; package-content validation is part of the .NET workflow. Exact-head verification is reported by the repository's current Actions runs, not by a stale historical run ID.
