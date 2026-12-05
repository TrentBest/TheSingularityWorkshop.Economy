# Simulated Economies, Creator Shops, and Adoption

**Sourcebook ID:** `economy.domain.simulated-economies-and-creator-commerce`  
**Edition:** `0.1.0`  


**Status: direction and proof plan for the exploratory Economy alpha.** This document clarifies the intended product path. It does not claim that the full city simulation, creator storefront builder, reskinning pipeline, scale test, or real-money integration is already implemented.


## How to read this book

- **Player path:** follow the Digiten's day: work, earn a fictional wage, choose a need, travel to a shop, inspect an offer, and complete or fail a purchase. Focus on visible choices and consequences; no knowledge of ledger internals is required.
- **Game Master / Workshop path:** inspect actor and account identity, currency definition, offer and seller ownership, stock observations, operation IDs, ledger postings, replay behavior, and the evidence behind each state change. Use the source and tests linked below when authoring a scenario.
- **Builder / developer path:** start with the domain ownership map, then the implemented transaction boundary and its limits. Do not infer a hosted storefront, durable inventory, or provider checkout from the simulation API.

## Behavior ownership and adapter status

Economy is authoritative for simulated currency/account identities, ledger postings, purchase receipts, seller-account ownership validation, and the process-local stock mutation coordinated by `SimulationPurchaseBook`. The Experience or world host owns citizen identity, needs, policy, inventory meaning outside the purchase listing, authorization, trip intent, and presentation. City owns civic places and resident context; transportation and Physics own route and physical movement; FSM_Execution owns workflow lifecycle. CreatorNetwork discovery is optional and does not own a shop's canonical identity.

| View | Status | What is actually supported |
|---|---|---|
| Authoritative economic behavior | **Implemented, process-local** | `SimulationLedger` and `SimulationPurchaseBook` enforce typed fictional-currency postings, seller ownership, stock checks, operation identity, and exact replay for a single-item purchase |
| Digital adapter | **Implemented narrowly** | .NET callers can execute the purchase against current ledger/listing state; tests exercise success, insufficient funds, unavailable stock, overflow, precision rejection, replay, and conflicting operation IDs |
| Tabletop adapter | **Not yet calibrated** | No dice procedure or calibrated paper adapter is claimed. A GM may manually inspect the same declared inputs and arithmetic as a teaching aid, but that is not a separately validated rules adapter |
| Compiled SURPS behavior package | **Planned** | No shared compiled behavior artifact, provider-binding cache, or SURPS runtime integration is claimed |
| Hosted creator storefront / external checkout | **Not implemented** | Hosting, carts, durable orders, payment, fulfillment, shipping, refunds, and provider execution remain outside this slice |

The digital implementation is not a second economic truth: it is the current executable form of the purchase invariant. A future tabletop procedure must be derived from that same behavior during Workshop calibration, with its assumptions and validation evidence recorded. Never turn a die roll into authority for a balance or stock mutation.

## Worked mechanic: one simulated shop purchase

This example is grounded in `SimulationPurchaseBookTests`; it is a narrow executable transaction, not a complete Digiten day or storefront.

**Before:** a buyer account has 100 units of one typed fictional currency. A seller account belongs to the same `EconomyEntityId` named as the item's seller. The listing offers one item at 12 units each and has 5 units of process-local stock.

**Intent:** the Experience asks to buy quantity 2 and supplies a unique operation ID. The Experience does not debit a balance or remove stock itself.

**Evaluation and commit:** Economy revalidates the listing, seller ownership, buyer/seller distinction, quantity, stock, currency precision, and operation identity. It calculates a total of 24 and posts a balanced buyer debit / seller credit to the simulation ledger. Only after the ledger accepts the posting does the purchase book reduce its private stock count and retain the receipt.

**Successful outcome:**

| Evidence | Before | After |
|---|---:|---:|
| Buyer balance | 100 | 76 |
| Seller balance | 0 | 24 |
| Listing stock | 5 | 3 |
| Purchase history | 0 receipts | 1 receipt |

An exact retry with the same operation ID and request returns the original outcome marked as a replay; it does not debit, credit, decrement stock, or append another receipt. Reusing that ID for a different request is rejected.

**Rejected outcome:** if the buyer has only 10 units, the 12-unit purchase fails. Buyer and seller balances, stock, purchase history, and ledger operation history remain unchanged. Insufficient stock, invalid seller ownership, precision rejection, and overflowing totals likewise fail without a partial purchase.

**World consequence:** the Experience may now grant the purchased entitlement or update its own inventory according to its policy. That follow-on effect is not automatic in Economy and must not be described as delivered merely because a purchase receipt exists. A trip arriving at a shop is also not proof of purchase.

**Implementation evidence:** [SimulationPurchaseBook source](../src/TheSingularityWorkshop.Economy/SimulationPurchaseBook.cs), [purchase invariant tests](../tests/TheSingularityWorkshop.Economy.Tests/SimulationPurchaseBookTests.cs), and [API contract](API/SimulationPurchaseBook.md). The primitive is process-local and single-item; it is not durable, distributed, multi-item, or a real-money checkout.

## The first economy is a world that works

Economy is first about **simulated economies**: worlds in which entities have identities, work, needs, shops, goods, offers, and money-like values. Singularity City is the reference world. Digitens are its digital citizens; the interesting scale question is how many can participate in a persistent, observable economy while the simulation remains useful and responsive.

That means in-world money is not a placeholder for a payment processor. It is a real part of the simulation domain: users should be able to observe economic activity, create businesses, offer goods, and see the consequences inside the world without connecting a bank account or moving real money.

The same contracts should also be useful outside the city simulation. A creator should be able to build a shop once, present it in a digital storefront, reskin its presentation, and compose that storefront into different Experiences. A market fair, game hub, gallery, RPG, or community world may all present a shop differently while retaining its creator-defined catalog and the host Experience's rules.

## Digitens are the economic actors—and their movement creates traffic

Digitens must not be decorative population counters. They are the everyday participants that make the simulated city function: they hold jobs, earn wages, buy necessities and discretionary goods, sell products or services, operate businesses, pay rent and operating costs, travel between places, and respond to changing availability and demand. The user's economy is experienced through these people and the businesses they keep alive.

The first useful simulation does not need maximal individual intelligence. It needs a small, deterministic, inspectable loop whose causes and consequences are visible:

```text
home / needs / schedule
        |
        v
workplace <---- jobs, wages, operating costs
        |
        v
earned balance / household budget
        |
        v
shopping intent -----> travel destination
        |                     |
        v                     v
seller inventory <--- street / transit traffic
        |
        v
purchase or failed attempt
        |
        +----> buyer balance and carried goods
        +----> seller revenue and inventory
        +----> business demand / restocking signal
        +----> follow-up travel, work, or return home
```

Treat the diagram as the intended causal model, not as implemented behavior. The first vertical slice should make at least one complete cycle observable and testable: a Digiten travels to work, earns a simulated wage, visits a shop, purchases an available item, and the seller's balance/inventory and the buyer's balance/inventory change consistently. An unavailable item, insufficient funds, closed business, or interrupted trip must produce a defined outcome rather than silently creating goods or value.

### Traffic is a consequence of intent, not a separate crowd animation

City traffic should emerge from meaningful trips. Digitens travel between homes, workplaces, shops, schools, services, transit stops, recreation, and events. Each trip has an origin, destination, purpose, departure/arrival lifecycle, and optional transport mode. When enough independent journeys share roads, paths, stations, or corridors, congestion and crowding become observable consequences of the economy and daily life.

Keep the first model bounded and deterministic:
- Represent trip intent and trip lifecycle independently from visual agents.
- Give destinations reasons to change: work schedules, available offers, prices, needs, stock, opening state, events, and transit options.
- Separate a citizen's decision/update cadence from high-frequency movement and collision work.
- Aggregate distant or inactive citizens when detailed movement is not useful, while preserving counts and economic effects.
- Do not let a visual vehicle or walking animation claim a completed trip; trip completion must be recorded by the owning simulation.
- Keep physical movement and contact in the Physics domain, route/service policy in transportation capabilities, and purchases/wages/inventory effects in the appropriate economy/simulation boundary.

### A small economy should close its books

Every first-slice transaction should identify buyer, seller, item, quantity, unit price, and the simulation operation that caused it. Successful purchases update both sides exactly once. Failed and duplicate attempts have no economic side effect. Explicit issuance (such as a documented starter grant), wages, production, fees, rent, refunds, and destruction are named flows—not unexplained balance changes. This provides conservation checks while still allowing a world to create value through explicitly modeled production or issuance.

Start with fictional, non-redeemable currency and deterministic rules. No bank connection or real-money provider is needed. The purpose is to prove that people, travel, businesses, and exchange form a coherent living world before adding complexity.

## Keep the layers separate

| Layer | Responsibility |
|---|---|
| **World simulation** | Digitens, ownership, jobs, homes, businesses, production, needs, demand, local rules, and simulated value movement |
| **Economy vocabulary** | Shared identities and descriptions for products, shops, offers, money-like values, transfer intent, and execution results |
| **Creator shop** | Creator's catalog and shop configuration, with stable identity that can be reused across presentations |
| **Experience** | Context, access, inventory/availability policy, interactions, presentation choices, and world-specific consequences |
| **Presentation / skin** | Layout, visual theme, branding, display format, and how the same shop is embedded in an Experience |
| **Future real-money adapter** | Separately authorized provider operations, reconciliation, security, and required professional/legal review |

Economy should not own the entire city simulation, a universal UI, or the rules of every game. The simulation and Experience can use Economy's shared language without making every world behavior an Economy primitive.

## Reskinning and composition are core adoption features

A creator-facing workflow should eventually look like this:

1. Create a shop and give it a stable creator/shop identity.
2. Add creator-defined product entries and optional in-world prices.
3. Choose a presentation skin: kiosk, storefront, stall, terminal, fantasy merchant, gallery counter, or another Experience-owned presentation.
4. Insert the shop into one or more Experiences through composition rather than copying the canonical shop definition.
5. Let each Experience apply its own context: local inventory, opening state, permitted interactions, reputation, or simulated supply and demand.
6. Inspect the shop in the running world, revise it, and reuse the same recipe elsewhere.

The reusable object is the shop/catalog definition; the skin is a presentation choice; the Experience supplies context and policy. Do not treat a skin as a second shop database or let presentation alone authorize an exchange.

This is a target workflow, not a claim that a visual shop editor, persistent creator catalog, or arbitrary cross-Experience insertion exists today. Prove it in small slices: first a source-defined shop, then a reskinned view, then composition into two Experiences, then creator editing and persistence.

## Prove scale by measuring useful behavior

The Digiten goal is not a headline count alone. Increase population in controlled steps and measure both simulation work and meaningful economic behavior.

Useful first measurements include:

- Digitens represented and active per simulation step;
- businesses, shops, offers, and simulated exchanges represented;
- tick/update cost and allocation rate as population grows;
- how work is distributed across update rates or process groups;
- time to create, reskin, compose, and inspect a shop;
- whether the world continues to behave correctly when optional commerce capabilities are absent.

Keep the workload reproducible. Separate the number of represented citizens from the number actively making decisions in a given tick. Record what the test actually simulates; do not infer full social or economic behavior from entity count alone.

## Adoption and near-term monetization

The immediate goal is to prove a compelling creator workflow and give users a reason to adopt it. A practical sequence is:

1. **Demonstrable reference world:** show Digitens and businesses participating in a visible simulated economy.
2. **Creator recipe:** let a user inspect, copy, modify, and compose a working shop into an Experience.
3. **Portable presentation:** show the same shop in different skins or environments without duplicating its identity and catalog.
4. **Creator value:** enable useful customization and reusable creations, then validate what creators and hosts actually want.
5. **Early revenue experiments:** prioritize near-term, transparent ways to charge for software, hosting, creator tools, premium presentation, or other clearly delivered digital capabilities. These are business hypotheses to validate, not existing product features or guaranteed income.
6. **Real-money commerce later:** only when the product need is proven, define a separate execution boundary and obtain appropriate provider, security, tax, consumer-protection, and legal guidance.

Do not make a real-money connection a prerequisite for testing the simulated economy or creator workflow. Do not represent in-world balances or a modeled transfer as redeemable cash, payment settlement, or legal/compliance approval.

## What the current package does and does not prove

The current Economy API includes shared concepts such as `Money`, `CommerceItem`, `EconomyShop`, `MarketplaceOffer`, `EconomyTransfer`, and `EconomicExecutionResult`. These are useful vocabulary and composition building blocks, but the presence of a type does not mean a complete service exists.

The current package does **not** by itself provide a persistent city simulation, Digitens behavior, production/inventory, creator editing UI, a reskinning engine, storefront hosting, durable balances/ledger persistence, purchase orchestration, or a real payment adapter. It now includes a process-local typed simulation ledger for explicit fictional-currency issuance, transfers, retirement, and derived account balances; that is a foundational primitive, not the complete Digiten or casino economy. Those should be implemented and proven in the appropriate owning layers.

## First vertical slice to prove

Use one tiny, end-to-end slice before widening the model:

- A small set of simulated Digitens and one creator-owned business;
- a shop with a few in-world product entries;
- a stable shop identity independent of its skin;
- two different presentation skins;
- composition of that same shop into two distinct Experience contexts;
- deterministic tests proving that changing the skin does not change the canonical shop identity/catalog;
- a repeatable benchmark that grows the represented Digiten population and reports update cost;
- a demo that works with no real-money provider connected.

This slice demonstrates the adoption story and tests the right seams. Expand only when its behavior is visible and measurable.

## Related documentation

- [Game store patterns](GAME_STORE_PATTERNS.md) — current API examples and Experience-owned boundaries.
- [Economy architecture](ARCHITECTURE.md) — current contracts and future boundaries.
- [What is Economy?](WHAT_IS_ECONOMY.md) — plain-language conceptual model.
- [WebPage Experience catalog](https://github.com/TrentBest/WebPage/blob/work/digiten-world-slice/docs/EXPERIENCE_CATALOG.md) — current composition direction on a review branch.


## Creator-owned merch storefronts

A creator shop should be able to sell physical merchandise as well as digital creations and services. Think shirts, prints, stickers, books, signed editions, commissioned work, downloadable assets, music, and bundles. This is a creator-operated storefront capability—not a requirement to join one centrally hosted marketplace.

The creator should be able to:

1. Create one canonical shop and catalog, with stable shop and product identities.
2. Describe physical products with variants/options (such as size, color, edition), seller-defined SKU identity, media, price, and availability observations. Variants are purchasable configurations, not new creator/shop identities.
3. Choose a fulfillment model per offer: creator-fulfilled, print-on-demand, external merchant/fulfillment provider, digital delivery, or inquiry/service workflow. The chosen provider's actual capabilities must be declared rather than inferred from a product URL.
4. Host the shop on creator-operated infrastructure, use a selected third-party shop provider, or present the same canonical catalog through more than one compatible host.
5. Reuse the catalog in different Experience skins and optionally publish a discoverable pointer through Creator Exchange. Discovery must not transfer ownership of the shop or make CreatorNetwork a mandatory host.
6. Export the catalog and stable identities so the creator can move hosts without rebuilding their products from scratch.

Keep the lifecycle explicit. A catalog item or offer is not an order; an order request is not a payment; provider acceptance is not settlement; stock observation is not reservation; and a tracking URL is not proof of delivery. Order, payment, inventory reservation, fulfillment, shipment, cancellation, refund, and dispute are separate facts with their own evidence and authority. Provider webhooks and retries require signature verification, idempotency, and reconciliation before an outcome is treated as authoritative.

The domain boundary remains intentionally small:

- Economy supplies provider-neutral shop/product/offer identity and economic intent vocabulary. It does not become a database, web server, universal cart, payment processor, shipping engine, or fulfillment operator.
- The creator's host owns durable catalog storage, storefront presentation, access policy, and the creator's operational choices.
- Provider adapters declare catalog, checkout, order, stock, fulfillment, refund, and payout capabilities independently. A provider that lacks a capability cannot silently satisfy it.
- CreatorNetwork is an optional publication/discovery layer for creator-selected origins, rights/provenance declarations, audience policy, and revocation/takedown—not the source of truth for provider orders or creator inventory.
- Experiences, WebPage, and AnyApp decide how a shop is presented and hosted; a visual skin never creates a second canonical shop.

The first useful proof is deliberately not live checkout. It is a local creator-owned host that can create/edit a catalog, export/import it with stable IDs, and render the same shop in two different Experience presentations. A second proof can adapt one selected provider's catalog and declared fulfillment capabilities. Live payment, payout, tax, shipping-label purchase, or refund execution requires a separately selected provider, explicit owner authorization, secure credentials, operational controls, and qualified legal/tax review. No such execution is implied by the domain model.

The tracked implementation sequence and acceptance criteria live in [Economy #36 — Creator-owned merch shops](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36).
