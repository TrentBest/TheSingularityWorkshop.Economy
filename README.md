# The Singularity Workshop — Economy

Economy provides reusable, provider-neutral economic domain contracts for simulated worlds, commerce, production, finance, games, and creator offerings.

It is the economic authority for fictional value in Workshop experiences. It does **not** own the 3D renderer, visitor identity, scene placement, NPC behavior, or host runtime.

## What exists

- Typed fictional currencies and amounts.
- A process-local SimulationLedger with explicit issuance, transfers, retirement, journal entries, receipts, and atomic balanced multi-account postings.
- Policy-governed simulated issuance through SimulationIssuanceBook, including explicit experimental faucets and per-operation/cumulative caps.
- Simulated purchases, creator shop/catalog primitives, production inventory, project finance, bank-deposit metadata, fixed-term loan models, and market-production scenarios.
- Casino cashier and wager custody/settlement, deterministic blackjack rules and sessions, independent dice-roll and dice-rule primitives, and a deterministic slot-machine payout engine with injected randomness.
- Competition, tournament, and capability-composition vocabulary.

These are domain primitives and simulation components. Their persistence, host integration, multiplayer behavior, and production readiness vary; see the architecture and capability catalogue before making claims.

## Build

The library targets **.NET 10**.

    dotnet build TheSingularityWorkshop.Economy.csproj

A .NET 10 test project and CI workflow now exercise the library, tests, and package documentation. Check the exact commit's workflow result before claiming verification. A package build or static fixture does not prove a host-backed economic experience.

## Start here

- [Documentation index](DOCUMENTATION_INDEX.md)
- [Economy Pages experience](docs/PAGES_EXPERIENCE.md) — the Exchange District, visitor journey, SURPS Shop collaboration, and publication boundaries.
- [Economy architecture and ownership](ECONOMY_ARCHITECTURE.md)
- [Visitor-discovered economic experiences](docs/VISITOR_DISCOVERED_ECONOMIC_EXPERIENCES.md)
- [Creator shop catalog contract](docs/CREATOR_SHOP_CATALOG_CONTRACT.md)
- [Production and market scenario](docs/MARKET_PRODUCTION_SCENARIO.md)

## Economic truth

All SimulationLedger value is fictional and in-simulation. It has no real-world denomination, redemption, cash-out, external exchange rate, or payment-rail integration. Issuance is explicit and appears in ledger evidence. A host may give a fictional currency useful in-world purchasing power without implying real-world monetary value.

## Engineering boundaries

- Economy owns economic meaning, rules, balances, settlement, and receipts.
- Experience hosts own visitor policy, sessions, physical interactions, placement, NPCs, and local consequences.
- Singularity City owns city geography, places, residents, and city-level quests.
- StoryBuilder owns authored scenes, beats, and narrative continuity.
- Renderer / Visualize own 3D representation.
- Specialist repositories own their domain simulation (for example, SingularityBunnies owns rabbit simulation truth).

Work on development. Keep master immutable. Do not publish NuGet packages or merge branches without explicit owner direction.
