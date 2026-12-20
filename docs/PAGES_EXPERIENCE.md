# Economy Pages experience

**Destination:** Exchange / Market Hall — the financial district of Singularity City.

**Status:** experience contract restored on `development`. The current branch has no Pages workflow and no immersive Pages artifact. This document is the implementation contract, not a claim that the destination is deployed or that every described institution is executable.

## The visitor should arrive somewhere

The Economy destination is a first-person, spatial Workshop Experience. It is not a conventional documentation site, a dashboard pretending to be a city, or a collection of unrelated browser games.

The visitor enters the Exchange District and can discover several places:

- **Singularity Exchange** — a trading hall with a market ticker, issuer/company displays, an order book, trade tape, holdings, portfolio view, price history, and explanations of matching and price formation. All companies, securities, prices, orders, and returns are fictional simulation data.
- **Singularity Casino** — an optional entertainment venue with a cashier, blackjack tables, and later independently defined slot, dice, shell, and other activities. A game can be played without wagering. Wagers use the canonical simulated ledger and wager lifecycle.
- **Singularity Bank** — a place to inspect fictional deposit relationships, account statements, transfers, credit and loan demonstrations as each capability is actually implemented. A bank facade must not imply that metadata alone is a complete banking lifecycle.
- **Personal Gold Vaults** — every visitor who establishes a trusted Workshop profile can receive a distinct personal vault, physically manifested as a walk-in treasure chamber. Its contents (coins, ingots, collectibles) are owned/custodied by the Economy domain; their physical motion and contact are supplied by Physics where supported. The vault is not a public profile page, and a ProfileId is never an access credential. Authentication, authorization, and durable storage remain host responsibilities. All treasure and value are fictional and non-redeemable.
- **Market Hall and businesses** — merchants, production, inventory, services, wages, and purchases that demonstrate how value moves through the same fictional economy.
- **SURPS Shop / tabletop destination** — a creator-friendly shop-building and browsing experience for SURPS books, tabletop materials, sets, and future domain-owned offerings. The visitor can inspect catalog identity, options, simulated prices, and availability; select items; bring selections to a tabletop; and see an honest simulation-only receipt where the actual purchase path exists.

These are destinations within one coherent economic district. A visitor should be able to understand how a business, bank, exchange, casino, and shop relate without being forced to visit them in a prescribed order.

## First useful visitor journey

1. Arrive at the Exchange District and learn that all displayed value is fictional and non-redeemable.
2. Inspect the shared currency and a source-backed market/commerce scenario.
3. Visit the Exchange to inspect a seeded issuer and understand how a simulated trade would be formed and settled.
4. Visit the Bank to inspect an account relationship and the underlying ledger evidence.
5. Visit the Casino to play blackjack or another available activity, with wagering clearly optional.
6. If the visitor has established a trusted profile, enter their own personal vault; inspect the distinction between ledger balance and individually held treasure, and move supported objects physically rather than treating the room as a balance display.
7. Visit a shop, inspect a canonical catalog item, and follow a simulated purchase only when the purchase contract is implemented.
8. Return to the district and inspect the receipts/economic evidence connecting the activities.

The first playable slice should be deliberately small: one coherent district arrival, one inspectable deterministic economic scenario, one actual interaction backed by Economy source behavior, and clear links into the next destination. Expand by vertical slices rather than fabricating a fully operational city at once.

## SURPS Shop and Singularity Bunnies collaboration

The shop is a shared Workshop journey with separate domain ownership:

- **Economy** owns reusable shop/product/variant/offer identity, simulated currency and pricing semantics, ledger-backed purchase/receipt behavior, and provider-neutral commerce contracts. It does not own the shop's visual environment, SURPS rules, or creator authentication.
- **SURPS** owns sourcebook identity and registration, tabletop/rulebook semantics, campaign composition, and the canonical immersive SURPS Shop and tabletop destination.
- **SingularityBunnies** owns rabbit simulation truth and the visitor's field-station experience. Its shop facade is a diegetic landmark and explicit portal threshold, not a second catalog or checkout implementation.
- **StoryBuilder** coordinates the field-station discovery, departure confirmation, shop arrival, and continuity.
- **Experiences / WebPage / host** own visitor journey, session and navigation policy, and browser-specific composition.
- **Renderer / Visualize / GUI** own spatial representation, rendering, and reusable presentation.

The intended path is:

`Bunnies field station → explicit shop-threshold confirmation → canonical SURPS Shop → browse / inspect → tabletop selection → optional Economy-backed simulated checkout`

Bunnies must tell the visitor when they are leaving its experience and entering SURPS. Do not iframe or scrape the SURPS site, claim that the two sites share a runtime, or imply that a Bunnies simulation session continues into SURPS.

The same canonical Economy shop/catalog identities should be consumable by SURPS without SURPS copying the economic implementation. Purchase, ownership/entitlement, tabletop selection, and rule activation remain separate states. A selected sourcebook is not automatically purchased; a purchased sourcebook does not silently activate rules.

## Personal vaults: identity, economic truth, and physical treasure

A profile-backed visitor may have one private vault identity. The first implementation is a simulated-world feature, not a financial account at a real institution.

- **Profiles** supplies the stable opaque `ProfileId` semantics. It does not authenticate the visitor, authorize vault access, or persist vault contents.
- **The authenticated host** resolves the current authenticated principal to a trusted `ProfileId`, authorizes every vault read/write, isolates visitors from one another, and owns durable persistence/session lifecycle. Never accept a caller-supplied `ProfileId` as proof of ownership.
- **Economy** owns vault/custody identity, fictional asset quantities and value semantics, ledger-backed transfers/acquisitions, operation identity, idempotency, and receipts. Fungible currency balances and individually held treasure objects are distinct concepts. Any welcome endowment must be an explicit, bounded, auditable issuance policy—not silent minting on profile creation.
- **Physics** owns supported body shapes, mass/inertia, collision/contact, and deterministic physical state evolution. It does not determine who owns a gold bar or what it is worth.
- **Singularity City / Experience host** owns the room, entrance, placement, visitor journey, and integration adapters. **Renderer / Visualize** present achieved state and must not fake settling, collisions, or ownership.

The intended fantasy is a walk-in treasure chamber—piles of coins, stacked ingots, and objects that respond to gravity and contact. The experience must remain honest about the current Physics fidelity: the existing dynamic CPU reference stepper is sphere-only and rejects simultaneous multi-contact; a coin/ingot-shaped body solver is a separate implementation gate tracked in [Physics #82](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/82). Economy's custody and ledger contract is tracked in [Economy #42](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/42). Until the host supplies trusted authentication, authorization, and persistence, any Pages-only vault must be clearly labelled as a local demonstration and must not imply a secure private account or cross-device persistence.

Relevant contracts:
- Economy [#36 — creator-owned merch shops](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36).
- SURPS [#18 — immersive shop and tabletop destination](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/issues/18).
- Economy [#33 — SURPS living books and dual adapters](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/33).
- Bunnies [visitor journey and cross-experience handoff](https://github.com/TrentBest/SingularityBunnies/blob/development/docs/VISITOR_JOURNEY_AND_CROSS_EXPERIENCE_HANDOFF.md).

## City-consumable institution offering projection

Economy now exposes `InstitutionOfferingCatalog` and `EconomyInstitutionOfferings.CreateWorkshopDistrict()` as a source-backed, data-only projection for City consumers. The reference catalog contains stable semantic offerings for the Exchange, Casino, Bank, Market Hall, SURPS Shop, and Personal Gold Vaults.

Each offering carries a revision, kind, maturity, source repository/artifact/revision provenance, economic capability references with evidence, supported interaction intents, and explicit authorization prerequisites. The projection intentionally contains no physical dimensions, parcel, footprint, entrance, staffing, operating hours, inventory, prices, balances, or City placement data. City authors those physical facts.

The Personal Gold Vault offering is inspection-only and requires a trusted authenticated host principal, stable Profile identity, host authorization, and durable host persistence before any private vault operation. A ProfileId is not a credential. The projection does not implement vault custody or claim a secure vault runtime.

See [Institution offering catalog API](API/InstitutionOfferingCatalog.md), [UML](UML/InstitutionOfferingCatalogUML.md), and [Economy #43](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/43). City integration is tracked in [Singularity City #16](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/16).

## Economic truth and evidence

Every visitor-facing value must be sourced from an actual Economy model or explicitly labelled as illustrative.

- Use one canonical `SimulationLedger` per simulation boundary. Do not create browser-only balances or separate wallets for the bank, casino, shop, and exchange.
- Keep currency identity explicit. Fictional balances have no real-world denomination, exchange rate, redemption, or cash-out.
- Economic mutations require stable operation identity, validation, idempotency, and receipts.
- A rejected operation must have no economic side effect.
- A market quote, last trade, bid, ask, holding, and portfolio valuation are different facts.
- An account metadata record is not proof of a complete bank lifecycle.
- A catalog listing is not proof of stock reservation, checkout, payment, shipment, or fulfillment.
- A game animation never determines the economic outcome.
- Distinguish implemented, tested, illustrative, specified, planned, and unavailable features at the point where the visitor encounters them.

No real-money gambling, deposits, withdrawals, securities, brokerage, payment rails, live bank connections, credit checks, external fulfillment, or cash-out are authorized by this Experience.

## Implementation ownership and sequence

### Economy domain work

1. Preserve and exercise the typed fictional currency, ledger, casino wager, blackjack, dice, slot-rule, purchase, and shop/catalog foundations.
2. Implement the deterministic stock-exchange domain as its own capability: issuer/share-class identities, issued-share limits, price-time order matching, partial fills/cancellation, atomic cash-and-share settlement, positions, and auditable trade receipts. Track this in [#20](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/20).
3. Expand bank lifecycle and financial evidence only against the canonical ledger; track the broader banking/investment/corporate scope in [#38](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/38).
4. Extend shop lifecycle only where the provider-neutral contracts and tests justify it. Keep hosting, authentication, provider credentials, fulfillment, and presentation outside Economy.
5. Keep casino activity outcomes independent from animation and connect optional wagers through the existing wager/ledger path.
6. Define profile-owned vault identity and treasure custody separately from fungible balances; track this in [#42](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/42).

### Experience and Pages work

1. Consume the Economy domain through a declared, versioned Workshop Experience/capability boundary; do not copy domain rules into the host.
2. Compose the destination using the Workshop's own manifest, FSM_COS, Renderer, Visualize, GUI, and host path. Do not introduce Three.js, Unity, or a parallel renderer.
3. Keep the visitor in a navigable first-person environment with keyboard/mouse and supported touch controls.
4. Make the Exchange, Bank, Casino, Market Hall, SURPS Shop, and profile-gated Personal Gold Vault recognizable physical destinations with inspectable diegetic instruments.
5. Add visible source revision, scenario identity, and evidence links. Do not display fabricated live telemetry.
6. Build and validate Pages artifacts from `development`; delegate deployment through CiAi's immutable reusable workflow. A successful artifact build is not a live deployment, and a live deployment is not proof that every economic integration works.

## Current source-backed maturity

| Area | Current evidence | What the Pages experience must not claim |
|---|---|---|
| Ledger/currency | Typed fictional currency and process-local ledger | Durable, distributed, or real-money banking |
| Casino | Cashier/wager foundation, blackjack sessions, dice rules, slot payout rules | Complete casino floor or every game wired to settlement |
| Bank | Deposit-account metadata and fixed-term loan foundations | Complete bank, live deposits, or external lending |
| Exchange | Design and tracked implementation work | A functioning securities order book or brokerage |
| Shops | Canonical shop/catalog editing and schema-v1 export/import | Hosted storefront, complete checkout, stock fulfillment, or live payments |
| Personal vaults | Design/coordination tracked in [#42](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/42) | Profile authentication, private access enforcement, durable persistence, or implemented treasure custody |
| Immersive Pages | Experience brief and this contract | A deployed 3D destination |

## Publication and governance

- Active source is `development`; `master` remains immutable.
- Permanent branch policy is exactly `development` and `master`. The currently observed extra branch `feature/production-capability` is a policy violation to be reported to the owner, not silently deleted.
- NuGet publication, package release, tagging, and promotion to `master` remain separately gated.
- Pages deployment uses CiAi's pinned reusable deployment boundary and exact-source evidence. Do not bypass CiAi or claim publication from an uploaded artifact alone.
- The live destination `https://trentbest.github.io/TheSingularityWorkshop.Economy/` remains unverified until a successful authorized deployment and a real browser inspection.
