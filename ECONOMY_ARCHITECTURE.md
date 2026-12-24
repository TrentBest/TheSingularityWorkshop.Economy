# Economy architecture

## Mission
Economy models how value is defined, issued, held, exchanged, spent, invested, and evidenced inside simulated and creator-operated economies. It is provider-neutral and reusable by many hosts.

Economy is not a web application, renderer, visitor identity provider, world simulator, or payment processor.

## Core domain boundaries

### Economy owns
- Typed currency identity, amount precision, and currency model definitions.
- Account identity and simulated balance semantics.
- Explicit issuance, transfer, retirement, balanced settlement, journal entries, and immutable receipts.
- Economic game rules and wager lifecycle.
- Employment agreement economics and ledger-backed wage settlement; it does not decide who is hired or verify work.
- Commerce, simulated purchases, production-economic relationships, project finance, banking/loan models, and market concepts.
- Clear maturity/provenance for implemented, illustrative, and planned capabilities.

### Experience hosts own
- Visitor identity, session state, discovery history, access policy, and persistence.
- Vacancies, applications, hiring decisions, employer presentation, and work-completion evidence.
- Scene composition, placement, local interaction, NPC behavior, physics, and consequences.
- Whether an economic activity is visible, playable, or merely ambient in a given experience.
- Collection of physical or world-space rewards after an Economy operation has resolved.

### Sibling ownership
- Singularity City owns civic geography, places, residents, districts, job boards, employer locations, and city-level quests.
- StoryBuilder owns scene identity, authored beats, visitor journey, and narrative continuity.
- SingularityBunnies owns rabbit simulation truth and behavior.
- Model Railway Experience owns railway/shop/layout-bay work tasks and the physical Hobby Shop journey.
- Renderer / Visualize own 3D representation and rendering pipeline.
- Host/runtime repositories own execution, visitor policy, and cross-experience persistence.

## Implemented foundations

| Capability | Source-backed foundation | Important limitation |
|---|---|---|
| Fictional currency | SimulatedCurrency, SimulatedAmount, SimulatedCurrencyId | No real-world denomination or conversion |
| Ledger | SimulationLedger | Process-local and volatile; no crash recovery or distributed atomicity |
| Issuance policy | SimulationIssuancePolicy, SimulationIssuanceBook | Process-local policy registry; null lifetime maximum explicitly permits unbounded issuance subject to per-operation cap |
| Employment wages | EmploymentAgreement, EmploymentBook, EmploymentWageReceipt | Process-local; host must authorize employment and verify work; employer must fund payroll |
| Atomic settlement | SimulationLedger.Post | Balanced postings only; aggregate receipt amount is decimal-bounded |
| Casino accounting | CasinoCashier, CasinoWagerBook | Host orchestration and persistent custody are outside scope |
| Blackjack | BlackjackRules, BlackjackRound, BlackjackShoe, BlackjackSession | Process-local session; not a multiplayer or durable shoe service |
| Dice | DiceRoller, DiceRuleEvaluator | Independent of wagers; a full wagering game is separate work |
| Slot machine | SlotMachineDefinition, SlotMachineRules, SlotMachineEngine | Deterministic payout engine with injected random source; wager/ledger orchestration and host presentation remain separate |
| Purchases | SimulationPurchaseBook | Local simulation; no external checkout or durable fulfillment |
| Finance and production | Existing loan, project-finance, production, and scenario primitives | Not a complete securities exchange, title registry, or production ERP |

## The Workshop economy
The same visitor may use fictional value in different experiences, but the host must preserve currency identity. There is no implicit conversion between currencies. A purchase, rental, wage, investment, or property transaction must use the relevant Economy contract and produce the appropriate evidence.

A currency can have purchasing power inside a game's internal rules while having no real-world value. No real-money deposit, withdrawal, redemption, cash-out, external exchange rate, or paid bankroll top-up is part of this domain.

## Employment-to-wealth loop
The first employment slice makes work an optional earning path:
1. A host publishes vacancies and chooses whether to hire a player.
2. The host registers an immutable Economy employment agreement against employer and employee ledger accounts.
3. The host verifies a shift/task/contract completion and supplies a unique work-event ID.
4. Economy computes the agreed wage and transfers it from the employer's funded account to the player's account.
5. The player can use the same canonical simulated balance in shop purchases and other supported experiences.
6. City and railway hosts provide the physical job board, work task, Hobby Shop, shelves, layout bays, and owned-world presentation.

The ledger is canonical; employment is not a second wallet. Wages do not mint value. This first slice is process-local and is not a durable payroll service.

## Visitor-discovered activities
A discovered machine, table, or creature can be selected by another host and placed as an ordinary scene element. Economy provides the activity identity, rule contract, optional wager, and economic result. The host decides placement, NPC activity, discovery gates, physical interaction, and local consequences.

See [Visitor-discovered economic experiences](docs/VISITOR_DISCOVERED_ECONOMIC_EXPERIENCES.md).

## Explicit gaps
- Durable ledger persistence, crash recovery, and distributed settlement.
- Durable employment/agreement persistence and host-side work verification.
- Production-ready visitor/account identity and cross-repository discovery integration.
- General cross-game activity abstraction, wager orchestration for the new slot engine, and a deterministic shell-game engine.
- Durable issuance-policy registry, crash recovery, and cross-process coordination.
- Securities order book/matching engine and share registry.
- Real-estate title/lease registry.
- Full city crime/quest execution and physical custody.
- Renderer/Experience host integration and deployed immersive Pages proof.

Do not describe these gaps as implemented. Track missing capabilities in their owning repositories rather than copying them into Economy.
