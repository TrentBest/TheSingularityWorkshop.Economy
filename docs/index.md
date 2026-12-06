---
layout: default
title: Economy Learning Center
---

<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Economy — exchange made explainable

**Enter the Exchange / Market Hall:** inspect how value, accounts, production, and exchange are modeled—then trace each claim to its source and tests. [Return to the StoryBuilder Archive](https://trentbest.github.io/StoryBuilder/) · [Pages experience and deployment evidence](PAGES_EXPERIENCE.md).

**Enter the [Singularity Casino](casino/) for a playable, local-only blackjack visitor prototype. Its fictional credits are not connected to the C# ledger; the prototype boundary is explained at the table.**\n\n**Economy is an exploratory, provider-neutral domain for describing economic activity in simulated worlds and creator commerce.** It is not a bank, payment service, or production financial system.

<p align="center">
  <img src="assets/economy-boundary.svg" alt="An Experience owns presentation and policy; Economy provides shared commerce vocabulary, while simulation and any future external-provider execution remain distinct." width="100%" />
</p>

## Start learning

- [Getting started](GETTING_STARTED.md) — create a shop with the current public API and understand its limits.
- [Theory learning path](THEORY/README.md) — study value, scarcity, exchange, incentives, currency, markets, labor, and simulation.
- [What is Economy?](WHAT_IS_ECONOMY.md) — understand the domain without starting from code.
- [Architecture](ARCHITECTURE.md) — see what exists, what is proposed, and where responsibilities belong.

## Explore the implementation

- [API reference index](API/README.md) — public type inventory and per-type documentation coverage.
- [Core economic primitives](API/CoreEconomicPrimitives.md) — identity, money, transfer intent, fee, provider, execution-observation, and access-recording boundaries.
- [Core primitives type neighborhood](UML/CoreEconomicPrimitivesUML.md) — source-derived relationships and the intent-to-observation seam.
- [UML coverage index](UML/README.md) — structural and behavioral view inventory.
- [SimulationLedger API](API/SimulationLedger.md) — typed fictional currency, issuance, transfer, retirement, and derived balances.
- [SimulationLedger UML](UML/SimulationLedgerUML.md) — target-centered type neighborhood and use cases.
- [Gallery](GALLERY.md) — inspect the creator-shop composition proof and reproduce its tests.
- [Game store patterns](GAME_STORE_PATTERNS.md) — compose RPG, magic, consumable, crafting, and player markets without moving game rules into Economy.

## Explore the experiences

- [Markets and economic playgrounds](MARKETS_AND_PLAYGROUNDS.md) — casino, simulated stock exchange, businesses, auctions, jobs, and supply-chain experiments.
- [Singularity currency and casino contract](SINGULARITY_CURRENCY_AND_CASINO.md) — the staged casino custody and wager model.
- [Casino visitor host boundary](CASINO_HOST_BOUNDARY.md) — the proposed bridge from the visitor prototype to a server-authoritative C# casino.
- [Simulated economies and creator commerce](SIMULATED_ECONOMIES_AND_CREATOR_COMMERCE.md) — the Singularity City direction and first Digiten loop.
- [Project finance and capital planning](PROJECT_FINANCE_AND_CAPITAL_PLANNING.md) — fund, authorize, track, forecast, and close simulated projects.

## Verify claims

- [Documentation index](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/DOCUMENTATION_INDEX.md) — map guides to source, tests, and workflows.
- [Domain tests](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/tests/TheSingularityWorkshop.Economy.Tests/EconomyTests.cs).
- [Simulation ledger tests](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/tests/TheSingularityWorkshop.Economy.Tests/SimulationLedgerTests.cs).
- [CI workflow](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/.github/workflows/dotnet-tests.yml).
- [Pages publishing workflow](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/.github/workflows/pages-build.yml) (publishes on `development` pushes; pull requests build without deploying).

## Current maturity

The package is an exploratory alpha. Its process-local simulation ledger is useful for deterministic tests and in-process fictional-currency scenarios, but it is not durable, distributed, or a casino accounting system. The stock exchange and other playgrounds are design-stage capabilities. Real-money operations remain a separate future capability requiring professional review and explicit authorization.

**Evidence rule:** implementation claims must point to source and tests; conceptual diagrams and future roadmaps are not proof that a capability is implemented.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
