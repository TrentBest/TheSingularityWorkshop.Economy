# Experience Capability Catalog and Composition

**Status: declarative capability composition, creator catalog/editor/schema-v1 serialization, fictional currency policy adapter, and narrow process-local banking/credit slices implemented; experimental process-local production execution implemented with a narrow independent RTS affordability-preview consumer; broader product architecture and runtime plan.** The current library provides in-memory descriptors and composition validation. It does not provide a production capability browser, manifest resolver, editor, MicroBundle loader, or runtime activation service.

## The toy-store principle

Economy should feel like walking into an old toy store: the developer can see what is possible, inspect it, try a small example, combine it with something else, and imagine a world that does not exist yet.

The catalog is not a mandatory bundle of features. It is a shelf of independently useful capabilities. An Experience chooses only the capabilities it needs. One world might use a treasury, shops, crafting, and taxation; another might use shipyards, fuel, cargo, and trade; a third might use tournaments and score aggregation without adopting shops or banking.

**Discover broadly; compose selectively.** The catalog should encourage imagination without making every developer pay the complexity cost of every feature.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Capability identity, reusable economic contracts, transaction invariants, simulation value accounting | Economy |
| Which capabilities are selected, their configuration, activation order, and world-specific policy | Experience / host |
| NPCs, world state, narrative, gameplay, spatial context, and player interaction | Experience |
| Visual editor, cards, maps, globe, color overlays, animation, and rendering | Experience / Visualize |
| Activity rules and adjudication (poker, blackjack, sports, gladiators, creator challenges) | Activity-specific adapter |
| Durable storage, distributed coordination, and production operations | Explicit infrastructure adapters; not implied by in-memory domain contracts |

An Experience must remain valid when an optional capability is absent. A base Experience should not acquire a hidden dependency on Economy merely because another Experience uses a market, tournament, or treasury.

## Capability descriptor

A future catalog entry should describe at least:

- Stable capability ID and version.
- Human-readable name, purpose, category, and discoverable examples.
- Maturity: concept, experimental, preview, or stable.
- Required and optional dependencies, conflicts, and compatible versions.
- Configuration schema, defaults, validation rules, and safe limits.
- Contracts exposed and events emitted/consumed.
- Extension points and policy hooks.
- Required persistence, scheduling, authority, or external services.
- Explicit exclusions and known limitations.
- Documentation, UML, tests, and sample Experience references.

The current `CapabilityDescriptor` implements stable ID, name/category/description, descriptor version, maturity, direct dependencies/conflicts, typed configuration-field metadata, and a documentation reference. Optional dependencies, compatible implementation versions, declared events/contracts, extension points, persistence requirements, defaults, and safe operational limits remain future metadata work.

The catalog is descriptive metadata, not permission to execute. Activation belongs to the host and must validate dependencies and authority before the capability participates in an Experience.

## MicroBundle packaging boundary

The current Economy contract is a declarative capability catalog and domain API, not a MicroBundle loader or publisher. Keep these responsibilities separate:

- **Economy** owns stable semantic capability IDs, domain contracts, configuration metadata, validation rules, and the standalone NuGet developer API.
- **Experience manifests** own the selected capability IDs, descriptor/schema versions, and world-specific configuration.
- **MicroBundles** are the future packaging/distribution unit for executable Experience capabilities. A manifest may reference an immutable, content-addressed bundle that implements a selected capability; bundle identity and packaging metadata must be defined by the Workshop bundle contract, not invented as an Economy-specific package format.
- **FSM_COS / host** owns bundle resolution, composition, activation order, authorization, runtime lifecycle, and failure handling.

The Economy package must not depend on FSM_COS, a bundle store, cloud storage, or a particular Experience runtime. A `CapabilityDescriptor` is metadata; its `Version` is not proof that a matching executable MicroBundle exists. The current code does not resolve bundle references, verify bundle hashes, activate implementations, or upload artifacts. Local tests and composition validation remain in-memory and must not publish bundles.

## Composition model

The intended composition flow is:

1. Browse the catalog and inspect a capability's behavior, dependencies, maturity, and examples.
2. Select zero or more capabilities for an Experience.
3. Configure each selected capability with Experience-owned policy and scenario data.
4. Validate the composition: required dependencies, incompatible combinations, duplicate providers, missing authority, and unsupported persistence guarantees.
5. Activate the validated set in a host-controlled lifecycle.
6. Observe emitted events and economic outcomes through the Experience's own presentation.
7. Remove or replace optional capabilities without corrupting unrelated world state.

A capability must not silently install every dependency, create accounts, issue value, start a game, or initiate an external operation merely because it was selected. Side effects require explicit host policy and operation calls.

## One transaction kernel, many economic verbs

The shared economic foundation should make different operations understandable and auditable without teaching the ledger the rules of every game.

Examples of named operations include:

- **Production:** consume materials and capacity; credit declared yield and recoverable by-products; record non-recoverable waste/loss and provenance without making that loss available as stock.
- **Project finance:** define funding sources, budget baselines, spending authority, commitments, incurred costs, invoices, forecasts, and closeout without treating every record as a cash movement.
- **Training:** consume currency, materials, time, or capacity; advance a unit's declared training state.
- **Purchase:** quote, reserve availability, accept an order, post value movement, and record fulfillment separately.
- **Upkeep:** charge recurring costs for units, buildings, fleets, equipment, or services.
- **Construction:** reserve budget/materials, consume labor and resources over stages, and produce an accepted asset.
- **Legislation:** model proposal, review, enactment, and explicit administrative/economic costs.
- **Wager or contest entry:** reserve fictional value under declared rules; accept an activity result; settle or void under a stated policy.
- **Reward or grant:** issue fictional value through a named, authorized source with a reason and operation identity.

These are policies and workflows over shared typed parties, accounts, value units, resources, quotes, reservations, postings, and event records. The ledger remains responsible for accounting invariants; it should not know what a blacksmith, barracks, shipyard, city council, or poker table means.

Do not collapse offer, intent, authorization, execution, and outcome into one method or status. Production may create value because an explicitly modeled process created goods; that is not permission to fabricate account balances. Every source and use must be named and traceable.

## Society capabilities: work, property, crime, and governance

A world may also select civic and social systems independently. These are not one mandatory "society" package:

| Capability family | Example contracts and behavior |
|---|---|
| Work and livelihoods | Occupations, skills, vacancies, hiring, employment agreements, wages, shifts, training, promotion, unemployment, and labor disputes |
| Property and title | Asset identity, parcels, ownership interests, title/deed provenance, leases, liens, transfers, inheritance, easements, zoning, and competing claims |
| Theft and fraud | Incident reports, alleged unauthorized taking, burglary, embezzlement, forgery, scams, stolen-goods provenance, recovery, and restitution |
| Corruption and integrity | Bribery, conflicts of interest, favoritism, procurement fraud, abuse of office, oversight, exposure, findings, and sanctions |
| Justice and enforcement | Investigations, evidence references, hearings, findings, appeals, penalties, restitution, rehabilitation, and case closure |
| Civic administration | Registries, permits, public works, district rules, legislation, and administrative decisions |

Keep **incident, evidence, finding, and consequence** separate. An allegation is not a conviction; evidence is not adjudication. Likewise, a deed is a provenance record, not automatic proof that a transfer was authorized. Employment agreements define obligations, but wage payment remains an explicit ledger operation.

The ledger should not disguise theft as a valid authorized transfer or silently rewrite title history. Record an incident and its provenance separately, then represent recovery, restitution, or correction as an explicit, authorized operation. Corruption may distort a simulated decision, but it must not mutate accounting history behind the scenes.

These capabilities are optional and Experience-configured. A feudal kingdom might use hereditary title conventions, guild labor, a corrupt court, and weak enforcement. A modern city might use employment contracts, a parcel registry, permits, independent oversight, and formal appeals. A whimsical arcade world may use none of them. Economy provides fictional simulation contracts, not real-world legal registries, employment services, law enforcement, or legal advice.

## Narrative economies are explicit scenario policy

A story may need an economy that was prosperous and is now under strain. The framework should make that easy to author without falsifying its records.

Scenario configuration may set:
- opening treasuries, inventories, debts, obligations, and productive capacity;
- tax, tariff, wage, price, fee, and upkeep policies;
- resource abundance, scarcity, spoilage, and supply constraints;
- demand, trade access, embargoes, routes, and market rules;
- shocks such as drought, war, disaster, discovery, migration, or technological change;
- recovery rules and policy choices available to players or NPC governments.

A scenario preset should explain its initial conditions and causal levers. A famine should emerge from declared scarcity, damaged production, disrupted trade, or policy—not from unexplained negative balances. A kingdom can be intentionally distorted for storytelling while its ledger remains internally coherent.

Keep scenario definitions separate from runtime events. The host can replay, compare, reset, or branch a scenario when the underlying simulation supports those operations.

## The catalog should contain demonstrations, not just API names

A capability is easier to understand when the developer can see it in context. Provide small inspectable reference Experiences, each composed from a deliberately small subset:

| Reference Experience | Example selected capabilities |
|---|---|
| RPG kingdom | treasury, taxation, trade, production, training, upkeep, blacksmith shop |
| Spacefaring economy | shipyard, vessel ownership, fuel, cargo, maintenance, interplanetary trade |
| City simulator | budgets, construction, materials, labor, zoning/districting proposal costs |
| Cantina / casino | cashier, fictional chips, blackjack, poker adapter, tournament administration |
| Arena | competitor registration, match rules adapter, validated results, bracket, fictional rewards |
| Creator challenge | competition registration, score submissions, anti-cheat/provenance adapter, leaderboard |
| Feudal kingdom | property/title, incidents, justice, institutional integrity, guild work (optional) |
| Modern city | employment, property/title, civic registry, incidents, justice, institutional integrity |

These are composition examples and roadmap scenarios, not a declaration that all listed capabilities exist.

A lively cantina or casino is a useful first demonstration because people immediately recognize the activities and economic exchanges. It is an invitation to understand the machinery—not the definition of Economy and not a requirement imposed on other Experiences.

## Regional competition and globe visualization

A score competition can define geographic regions, accept validated score records, and aggregate a chosen metric for each region. The Experience may then colorize the regions and wrap that data onto a globe, showing each region's leading score and allowing drill-down to the competition and result evidence.

The responsibilities should remain distinct:

- Competition/result contracts provide participant identity, metric, score, event time, provenance, validation state, and correction history.
- A region-assignment policy maps an eligible participant or submission to a region under explicit privacy and anti-cheat rules.
- Aggregation computes a declared statistic such as regional best score, top-N average, or participation count.
- Experience/Visualize owns geographic boundaries, globe projection, surface texture generation, color mapping, labels, interaction, and rendering.

Do not put a globe renderer in Economy. Do not infer a player's precise location from unrelated data. Region assignment should be opt-in or otherwise explicitly authorized, and public displays should expose only the identity/detail level the Experience has chosen to publish.

## Current proof versus intended platform

Already implemented in the repository are reusable shop and commerce primitives, an immutable creator catalog editor and deterministic schema-v1 catalog import/export, a validated fictional currency-model definition/runtime that delegates issuance/retirement/transfers to the process-local typed ledger, creator-shop composition contract tests, a process-local production recipe/inventory executor with atomic updates and idempotent receipts, and a separate SingularityBot RTS affordability-preview adapter that consumes this production contract using authoritative SC2 observation snapshots. Casino wager accounting and deterministic blackjack lifecycle, plus generic competitor/team/competition foundations, deterministic single-elimination progression, and an immutable Elo-style competition ladder are also implemented. Banking and credit now have additional bounded implementations: `BankDepositAccountBook` binds institution metadata to one canonical `SimulationLedger` account without storing a second balance; `FixedTermLoanSchedule` calculates deterministic fixed-rate installments; `FixedTermLoanBook` links origination to a canonical cash transfer and scheduled principal/interest repayment to a balanced ledger posting; and `FixedTermLoanStatementBuilder` derives a deterministic period/as-of projection from the loan snapshot and its original receipts. These are fictional, process-local first slices—not a complete bank, loan lifecycle, or durable financial-record service.

The creator-shop composition proof remains a test-owned consumer fixture, not a production storefront or WebPage integration. The production catalog/editor and schema-v1 serialization now exist, but they do not provide persistence, marketplace offer lifecycle, availability observations, orders, storefront rendering, or fulfillment. The currency model runtime enforces selected issuance/earning-source/sink/peer-transfer aspects by delegating to SimulationLedger; expiry is validated configuration only, not scheduled or enforced. The RTS consumer validates bounded resource/capacity affordability only; it does not provide durable inventory, queue lifecycle, command authority, or observed-progress reconciliation. The ladder is a rating/progression primitive, not matchmaking; hosts must validate referenced evidence. Tournament brackets are not yet a full tournament administration service. Poker, fantasy roster policy, durable production inventory, production scheduling within Economy, training workflows, scenario presets, capability discovery/activation, regional aggregation, globe visualization, and the society capability families are not implemented by this document. The society entries in the reference composition tests are metadata fixtures only.

## Implementation sequence

1. Finish tournament administration and validated result provenance under issue #21.
2. Define capability descriptor and Experience composition contracts without building a universal editor.
3. Prove optional composition with two sharply different reference Experiences.
4. Keep the narrow SingularityBot affordability-preview integration as second-consumer evidence for the generic production contract. Retain experimental status until longer-lived production state, queue lifecycle, and host-side execution/reconciliation boundaries are independently validated; then design training as a separate capability.
5. Add explicit scenario configuration and event history for narrative economic distortion.
6. Add region assignment and aggregation to competition results; leave globe rendering to the Experience/Visualize layer.
7. Add activity adapters (poker, sports, gladiators, creator challenges) independently of the shared transaction core.
8. Build society vertical slices under [issue #23](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/23), beginning with title provenance and employment agreements before incident/adjudication workflows.

All simulation value remains fictional and non-redeemable. This architecture does not authorize real-money wagering, prizes, payments, redemption, or donation-to-game-credit conversion.
