<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ✳️ 00 The Singularity Workshop — Economy

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![NuGet version](https://img.shields.io/nuget/v/TheSingularityWorkshop.Economy?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.Economy)
[![NuGet downloads](https://img.shields.io/nuget/dt/TheSingularityWorkshop.Economy?logo=nuget&style=flat-square)](https://www.nuget.org/packages/TheSingularityWorkshop.Economy)
[![Build and tests](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.Economy/dotnet-tests.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/dotnet-tests.yml)

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/sith-policy.yml)
<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Economy/development/docs/assets/economy-boundary.svg" alt="An Experience owns its presentation and policies; Economy provides shared commerce vocabulary, while simulation and any future real-provider execution remain distinct." width="100%">
</p>

**Economy is an exploratory, provider-neutral domain package for describing exchange in simulated worlds and creator commerce. It is not a financial service.**

## 🟦 01 What

Economy gives an Experience shared concepts for money-like values, products, shops, offers, transfer intent, a typed fictional-currency identity, and a process-local simulation ledger with derived balances. An RPG, simulation, creator storefront, or marketplace can reuse this vocabulary without handing over its UI, inventory, or world rules.

The first major proving ground is **Singularity City**: a simulated economy populated by Digitens, with businesses and creator-owned shops that can eventually be reused, reskinned, and composed into different Experiences. In-world economic behavior must be testable without a real-money provider.

ConstructionBots is the first downstream game-economy consumer. Its `ConstructionTreasury` adapter consumes Economy's actual typed fictional-currency ledger and project-finance records while retaining authority over physical inventory, logistics, construction and game policy. Economy's first process-local `ProjectFinanceBook` coordinates project baselines, funding commitments, recognized costs, invoices, and partial payments linked to existing transfer receipts. The new `tools/ProjectFinanceScenario` generator exercises that coordinator alongside a separate `SimulationLedger` transfer, asserts the resulting snapshot, and emits a deterministic versioned JSON artifact; the Exchange Hall's Project Control Desk consumes that artifact and displays its source revision and operation evidence. The funding commitment remains distinct from cash issuance, and the book records rather than verifies the ledger receipt. The exact-head Pages run is still being validated; a successful artifact build will not imply deployment. Integration is tracked in [Economy #37](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/37) and [ConstructorBots #16](https://github.com/TrentBest/ConstructorBots/issues/16). No NuGet package publication is claimed.

Economy also supplies game-neutral organized-play primitives: immutable competitor/team/competition registration, deterministic single-elimination brackets, circle-method round-robin schedules with configurable scoring and aggregate tie-break policies, and an Elo-style competition ladder. These primitives do not schedule game sessions or adjudicate game rules; a host validates match evidence and submits results.

The broader product direction is a **discoverable catalog of optional capabilities**. Developers should be able to browse the possibilities, experiment with examples, and compose only what their Experience needs—rather than adopting one giant economy. See the [Experience Capability Catalog and Composition](docs/EXPERIENCE_CAPABILITY_CATALOG.md) design.

## 🟣 02 Why

Each application can invent its own shop and offer models, but those models are harder to reuse together. Economy explores a small shared language so an Experience can describe an economic concept once and retain control over its own rules and presentation.

## 🩵 03 How

Keep four things distinct: **offer, intent, execution, and outcome**. A shop is not a checkout; a transfer intent is not a payment; a reported outcome is not automatically proof of settlement.

Simulation is intended to work without a payment provider. Real-money execution is a separate future capability requiring explicit policy, provider-specific integration, secure operations, reconciliation, and professional review. See the [architecture guide](docs/ARCHITECTURE.md) for what exists now and what remains proposed.

## 🟢 04 See it in a minute

Install the package into a compatible .NET project:

```bash
dotnet add package TheSingularityWorkshop.Economy
```

This source-checked example models a shop using fictional in-world currency `GLD`; it does not execute a payment or move money.

```csharp
using System;
using TheSingularityWorkshop.Economy;

var owner = EconomyEntityId.New();

var sword = new CommerceItem(
    CommerceItemId.New(), owner, "Iron Sword", new Money(50m, "GLD"));
var potion = new CommerceItem(
    CommerceItemId.New(), owner, "Healing Potion", new Money(10m, "GLD"));

var shop = EconomyShop.Create(owner, "The Adventurer's Supply", new[] { sword, potion });
Console.WriteLine($"{shop.Name}: {shop.Products.Count} items");
```

Expected output:

```text
The Adventurer's Supply: 2 items
```

The example follows the shop/product composition covered by the [domain tests](tests/TheSingularityWorkshop.Economy.Tests/EconomyTests.cs). It has been checked against current source but has not been independently compiled or run as a standalone sample.

## 🟪 05 Available documentation and theory

- [Teams, leagues, tournaments, and organized play](docs/THEORY/03-TEAMS-LEAGUES-AND-TOURNAMENTS.md) — implemented bracket, round-robin schedule and basic standings, and rating-ladder foundations, plus explicit advanced-policy gaps.
- [Experience Capability Catalog and Composition](docs/EXPERIENCE_CAPABILITY_CATALOG.md) — the toy-store model, optional capability selection, narrative economies, shared transaction workflows, and regional competition data.
- [Markets and economic playgrounds](docs/MARKETS_AND_PLAYGROUNDS.md) — casino, simulated stock exchange, businesses, auctions, jobs, and supply-chain experiments.
- [Banking, investment, and corporate economy](docs/BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md) — proposed simulated banking, loans, portfolios, corporate structures, provenance-backed financial records, and city-scale population; tracked in [Economy #38](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/38).
- [Project finance and capital planning](docs/PROJECT_FINANCE_AND_CAPITAL_PLANNING.md) — funding plans, capital structure, budgets, commitments, cost control, forecasting, and project closeout.
- [Deterministic market-economy scenario](docs/MARKET_ECONOMY_SCENARIO.md) — first source-implemented multi-institution scenario, its ledger-backed event trail, expected balances, and explicit limits.
- [Simulated economies and creator commerce](docs/SIMULATED_ECONOMIES_AND_CREATOR_COMMERCE.md) — Singularity City, Digiten-scale measurement, reusable/reskinnable creator shops, adoption, and the first vertical slice.
- [Singularity currency and casino contract](docs/SINGULARITY_CURRENCY_AND_CASINO.md) — non-redeemable in-world currency, casino chip custody, wager lifecycle, house accounting, and the first authoritative simulation slice.
- [Exploratory Economy Experiences](docs/EXPLORATORY_ECONOMY_EXPERIENCES.md) — casino back-of-house encounters, simulated camera feeds, courtesy bankroll, free transit and paid driver roles, and multiplayer building construction.
- [What is Economy?](docs/WHAT_IS_ECONOMY.md) — build the conceptual model and understand the intended boundary without starting from API details.
- [Economy architecture](docs/ARCHITECTURE.md) — inspect current types, ownership boundaries, and the proposed path from simulation to any future provider-backed operations.
- [Shop connectors](docs/SHOP_CONNECTORS.md) — optional provider adapters, stable imported identities, declared capabilities, and current limits.
- [Production API](docs/API/Production.md) and [production contract/UML](docs/UML/ProductionUML.md) — recipe-driven, process-local resource conversion with atomic inventory updates, idempotent operation replay, and provenance receipts.
- [Project Finance API](docs/API/ProjectFinance.md), [coordinator source](src/TheSingularityWorkshop.Economy/ProjectFinanceBook.cs), [UML](docs/UML/ProjectFinanceUML.md), and [aggregate tests](tests/TheSingularityWorkshop.Economy.Tests/ProjectFinanceBookTests.cs) — process-local project/baseline coordination, funding commitments, cost/invoice reconciliation, partial payment references, replay protection, and explicit projection limits.
- [Simulation Purchase Book API](docs/API/SimulationPurchaseBook.md) — process-local single-item simulated purchase coordinating stock decrement and typed-currency settlement.
- [Commerce and creator-shop API](docs/API/CommerceAndShop.md) and [UML](docs/UML/CommerceAndShopUML.md) — canonical catalog, variants, immutable editing, schema-v1 import/export, and explicit storefront/fulfillment gaps.
- [Currency model API](docs/API/CurrencyModel.md) and [UML](docs/UML/CurrencyModelUML.md) — selected fictional-currency policy aspects delegated to the process-local ledger.
- [Economic ontology and composable models](docs/ECONOMIC_ONTOLOGY_AND_COMPOSABLE_MODELS.md) — the theory/ontology/policy/execution distinction, composable currency aspects, Simoleans example, and optional MicroBundle boundary.
- [SURPS sourcebook catalogue](docs/books/index.md) and [participation manifest](.surps/participation.json) — Economy's six declared domain books, with proposed roadmaps clearly distinguished from draft contracts.
- [Game store patterns](docs/GAME_STORE_PATTERNS.md) — current API examples and Experience-owned store rules.
- [Pages experience and deployment contract](docs/PAGES_EXPERIENCE.md) — Economy's Exchange / Market Hall role, StoryBuilder coordination, Jazz Hands contract, and the gated CiAi artifact path.
- [Getting started](docs/GETTING_STARTED.md) — create a first shop and understand exactly what the current API does and does not do.
- [Economy theory learning path](docs/THEORY/README.md) — study value, scarcity, exchange, incentives, and the limits of economic models.
- [Economic ontology and composable models](docs/ECONOMIC_ONTOLOGY_AND_COMPOSABLE_MODELS.md) — understand the economic vocabulary and how creators can select coherent model aspects.
- [Gallery](docs/GALLERY.md) — inspect the source-backed creator-shop composition proof and its boundaries.
- [API reference index](docs/API/README.md) and [UML coverage index](docs/UML/README.md) — navigate the public type inventory and structural evidence.
- [Documentation index](DOCUMENTATION_INDEX.md) — navigate the source, tests, and workflow by task.
- [Domain tests](tests/TheSingularityWorkshop.Economy.Tests/EconomyTests.cs) and [execution-result tests](tests/TheSingularityWorkshop.Economy.Tests/EconomicExecutionResultTests.cs) — inspect the invariants currently exercised.
- [Build and test workflow](.github/workflows/dotnet-tests.yml) — see the automated restore, build, test, and package-content verification.
- [Pages publishing workflow](.github/workflows/pages-build.yml) — build and publish the documentation site on pushes to `development`; pull requests build without deploying.

## Ecosystem fit and status

Economy should remain independently useful. Workshop experiences may compose it with other contracts, but no Workshop package is required just to describe a shop or an economic concept. The Experience owns its UI, inventory, gameplay rules, and execution policy.

**Current status: exploratory alpha.** The package does not provide a production storefront, cart, inventory system, durable or distributed ledger, payment processor, wallet, settlement service, live provider adapter, or compliance determination. The current SimulationLedger is an in-memory, process-local journal for explicit fictional-currency issuance, transfers, and retirement; it is not persistent casino custody or a production transaction service. Creator catalog primitives, immutable product/variant editing, and schema-v1 export/import are implemented; a production storefront, durable catalog hosting, offer/order lifecycle, and fulfillment are not. Near-term revenue models remain hypotheses to validate, not promises of income. Real-money integration is deliberately separate from proving the simulated economy.

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy">Economy source</a>
  ·
  <a href="https://github.com/TrentBest">The Singularity Workshop on GitHub</a>
</p>

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
