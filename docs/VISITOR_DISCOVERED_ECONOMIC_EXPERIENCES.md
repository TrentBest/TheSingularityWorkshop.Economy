# Visitor-discovered economic experiences

**Status: architectural direction.** This document records the Economy side of cross-experience composition. It does not claim a visitor-discovery service, placement runtime, experimental ATM, slot engine, heist system, or 3D deployment is implemented.

## 1. The encounter is ordinary scenery

A visitor may discover an experience, creature, machine, game, or activity in one repository and later encounter it in another repository's environment.

The encounter is **not visually ghosted**. It is an ordinary, believable part of the local scene:

- A slot machine or ATM can sit in a laboratory corner.
- Digiten technicians may observe, service, or experiment with it.
- A blackjack table may sit beside water cups in a marathon.
- Bunnies may run through a field in another FPS environment.
- An unexpected dragon may appear as part of a different experience's authored or randomized content.

The surprise comes from cross-experience selection and context, not from translucency, spectral effects, or an overlay.

Different visitors may encounter different content in the same place. The host may select content through authored scenario rules, visitor discovery history, seeded variation, or a combination. Selection should be stable enough not to reshuffle on every refresh. The host determines whether an encounter is ambient, NPC-operated, visitor-interactive, or unavailable.

### Current visitor-discovery maturity

The canonical [Experiences visitor passport contract (#87)](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/87) is currently a **browser-local v1**. Bunnies records a semantic visit stamp in localStorage; GitHub Pages paths on the same trentbest.github.io origin can share it. It is not authentication, entitlement, a server-side profile, or a trusted security signal. It does not automatically follow a visitor across devices, browsers, private contexts, custom domains, or storage partitions. The host must preserve the complete baseline experience when the passport is empty or paused. Profiles-backed cross-device continuity is a future, explicitly consented step.

## 2. Economy is not the placement runtime

Economy owns:

- Stable economic activity and currency identities.
- Game rules and authoritative outcome evaluation.
- Optional wager intent, escrow, settlement, payout claims, and receipts.
- Explicit simulated issuance, transfers, and retirement.
- Provenance linking an economic result to the rule/policy that produced it.

The Experience host owns:

- Host-specific visitor storage, consent, synchronization, access policy, and session lifecycle. Experiences owns the canonical visitor-passport schema and visit vocabulary; each source Experience owns the semantic visit stamp; each destination owns whether/how a trace manifests.
- Selection, placement, frequency, contextual dressing, and local randomness.
- Whether Digiten/NPCs observe, service, play, guard, or ignore an object.
- Physical interaction, animation, sound, enemy pressure, inventory pickup, and local consequences.
- Cross-repository persistence and runtime coordination.

StoryBuilder owns narrative meaning and continuity. Renderer / Visualize own 3D representation. Specialist domains own their simulation truth.

A host must not ask Economy to render a slot machine or decide whether it belongs next to a marathon water station. Economy must not implement a second visitor database or ghost/placement engine.

## 3. Activity identity and execution

The slot-machine foundation now includes SlotMachineDefinition, SlotMachineRules, and SlotMachineEngine. The definition owns a versioned symbol set and pair/three-of-a-kind gross payout tables; an optional guaranteed gross multiplier applies to every spin. The pure rule evaluator accepts the resolved symbols and returns an immutable decision. The engine uses an injected random source to resolve three reels. It does not animate, place a wager, issue value, or mutate the ledger. Dice remains a separate non-wagering roll/rule primitive. A general cross-game activity contract is still future work.

The broader intended reusable boundary is a host-neutral activity definition with:

- Stable activity identity and version.
- Declared rules/configuration and currency requirements.
- Maturity and provenance (implemented, illustrative, planned).
- An outcome record independent of visual animation.
- Optional wager integration through the existing CasinoWagerBook / SimulationLedger path.
- Explicit funding/issuance semantics where the activity creates value.

An activity can be encountered without wagering. Dice rolling, watching a machine, or observing an NPC at a table need not move money. A wager is an optional economic operation, never an implied side effect of looking at or touching scenery.

The visual animation must not decide the outcome. A machine may animate a jackpot only after the authoritative result exists.

## 4. Experimental slot machine and ATM

An experimental machine may produce an extraordinary amount of fictional value. The economic source must be explicit.

### Avoid ambiguous "100% payout"

These are different policies and must not be conflated:

1. **100% win frequency:** every eligible play is a win.
2. **100% gross return:** the gross payout equals the stake; the player gets their stake back but makes no net gain.
3. **100% net profit:** the player receives the stake plus winnings equal to the stake.
4. **Uncanny jackpot / issuance:** the machine creates a declared amount of fictional value under an explicit simulation issuance policy.

A machine can combine a guaranteed win frequency with a very large jackpot, but the configured policy must state the exact gross payout, net gain, funding source, and whether value is transferred from a reserve or explicitly issued. Do not label a return-of-stake as a profit.

The current ledger exposes explicit SimulationLedger.Issue and Transfer operations. A machine that creates value must use an issuance path with unique operation identity and auditable receipt; it must not increment a browser counter or silently inflate a balance. A machine funded by a house reserve should use transfers/settlement rather than issuance.

An experimental ATM is not a bank deposit account. If it replenishes a visitor's balance, it is a named simulation faucet/issuance experiment with explicit policy identity, issuance reason, limits or declared unbounded behavior, and receipts. It must not be represented as an external financial rail.

Slot-machine payout rules and a process-local issuance policy coordinator are now implemented. SimulationIssuancePolicy declares policy identity/version, reason, destination account, currency, maximum per operation, optional cumulative maximum, and experimental status. SimulationIssuanceBook routes approved requests through SimulationLedger.Issue and returns policy-linked receipts. A null lifetime maximum explicitly permits unbounded cumulative issuance while the per-operation maximum still applies. The policy registry and totals are volatile and not crash-safe; durable authorization, policy persistence, and cross-process coordination remain future work.

## 5. Hostile-environment loot loop

A laboratory machine placed in enemy territory is a good example of cross-domain composition:

1. The host places an ordinary experimental machine in a hostile scene.
2. The visitor operates it using the host's local interaction controls.
3. Economy resolves the machine's configured activity and records any issuance/transfer or wager settlement.
4. The host turns the economic entitlement into a world-space loot/collection objective.
5. Enemies, health, ammunition, reloads, movement, and survival remain host-owned.
6. Collection is recorded only when the host's inventory/entitlement boundary confirms it.

A large payout does not make the player invulnerable or teleport loot into inventory. The host can make collection difficult, funny, dangerous, or interrupted. Economy records value; the host determines whether and when the player can physically claim it.

## 6. Fictional currencies and tabletop play

Workshop currencies can have meaningful purchasing power inside their declared simulations. A visitor may spend a currency on implemented offerings such as:

- Tabletop miniatures and accessories.
- Temporary rental of miniatures, environments, or play spaces.
- Digital sourcebooks, content, or other digital goods.
- Property, buildings, business interests, production inputs, and services.
- Wages, quests, and other simulated economic participation.

The currency remains fictional and non-redeemable. Different currency identities do not automatically convert into each other. A product or rental is only purchasable when its actual Economy commerce/entitlement path is implemented; a catalogue description alone is not fulfillment.

The long-term goal is to make participation and play unlock more of the Workshop's world and offerings through in-world earning and spending, not through real-money purchases or paid bankroll top-ups.

## 7. City crime, heists, and economic evidence

Singularity City may host GTA-inspired quests: planning a heist, robbing a bank, pursuing a gang, arresting participants, recovering stolen assets, or facing consequences.

The ownership split is:

- City / Experience: crime scene, actors, police, pursuit, arrest, physical custody, quest state, and consequences.
- Economy: accounts, balances, economic transfers, loss/recovery events, business/property flows, rewards, and receipts.
- StoryBuilder: authored beats and narrative continuity.

A robbery must not silently mutate balances. A host should represent the relevant value movement through traceable simulated transfers and custody accounts, or through a separately designed loss/claim record. Recovery and seizure must also be explicit. The ledger must never imply that the physical crime or arrest happened merely because an account transfer occurred.

## 8. First implementation sequence

1. Audit and reuse the existing blackjack, dice, ledger, and purchase foundations.
2. Define the minimal reusable activity identity, rule/configuration, outcome provenance, maturity, and optional wager contract.
3. Implement a deterministic slot-machine rules slice or shell-game rules slice, independently testable from animation.
4. Define explicit experimental issuance policy identity and receipt provenance for extraordinary machines/ATMs.
5. Keep visitor discovery, placement, NPC behavior, and world-space loot collection in the owning host repositories.
6. Coordinate cross-experience narrative with StoryBuilder and the host placement contract with Singularity City.
7. Add a tested purchase/rental vertical slice connecting fictional currency to a Workshop offering.
8. Build the immersive Pages proof only through the Workshop's own Renderer / Visualize / host stack.

## Related work

- [Economy #14 — authoritative currency and casino simulation](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/14)
- [Economy #22 — composable capability catalog](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/22)
- [Economy #26 — dice activity](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/26)
- [Economy #40 — composable casino activities and visitor-discovered economy](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/40)
- [Singularity City #15 — visitor-discovered cross-experience content](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/15)
- [StoryBuilder #67 — unexpected cross-experience encounters](https://github.com/TrentBest/StoryBuilder/issues/67)
