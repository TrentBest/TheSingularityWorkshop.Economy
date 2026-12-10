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

ConstructionBots is the first downstream game-economy consumer. Its `ConstructionTreasury` adapter consumes Economy's actual typed fictional-currency ledger and project-finance records while retaining authority over physical inventory, logistics, construction and game policy. Economy's first process-local `ProjectFinanceBook` coordinates project baselines, funding commitments, recognized costs, invoices, and partial payments linked to existing transfer receipts. The new `tools/ProjectFinanceScenario` generator exercises that coordinator alongside a separate `SimulationLedger` transfer, asserts the resulting snapshot, and emits a deterministic versioned JSON artifact; the Exchange Hall's Project Control Desk consumes that artifact and displays its source revision and operation evidence. The funding commitment remains distinct from cash issuance, and the book records rather than verifies the ledger receipt. The latest Pages build has validated and uploaded the `github-pages` artifact with source-derived Project Finance and VIP Credit evidence. The deploy job remains gated behind an explicit workflow dispatch, so a successful artifact build does not imply a live Pages update. Integration is tracked in [Economy #37](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/37) and [ConstructorBots #16](https://github.com/TrentBest/ConstructorBots/issues/16). No NuGet package publication is claimed.

The banking/credit vertical now includes a deterministic fixed-term schedule calculator and a process-local `FixedTermLoanBook`: origination transfers proceeds from lender cash to the borrower's canonical wallet, while each scheduled repayment is one balanced `SimulationLedger.Post` allocating principal back to lender cash and interest to a separate income account. Outstanding principal is an obligation projection, never a duplicate cash balance. A deterministic loan statement builder derives period opening/closing principal, disbursement, principal/interest paid, borrower cash movement, and original ledger receipt references from the loan snapshot. This is fictional, fixed-rate scheduled credit only; there is no underwriting, arrears/default lifecycle, durable recovery, or real lending. See the [loan book API](docs/API/FixedTermLoanBook.md), [statement API](docs/API/FixedTermLoanStatement.md), and [tests](tests/TheSingularityWorkshop.Economy.Tests/FixedTermLoanBookTests.cs). The [Private Credit Desk](docs/credit-desk.html) renders a source-generated 36-installment scenario with disbursement and repayment receipt provenance.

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
- [Banking, investment, and corporate economy](docs/BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md) — roadmap for banking, credit, portfolios, corporate structures, provenance-backed financial records, and city-scale population. Implemented first slices include canonical-ledger deposit metadata, fixed-term loan origination/scheduled repayment, and receipt-backed loan statements; broader lifecycle and institutional capabilities remain future work. Tracked in [Economy #38](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/38).
- [Foundation audit and banking accounting boundaries](docs/FOUNDATION_AUDIT_AND_BANKING_ACCOUNTING_BOUNDARIES.md) — source-verified cash-journal and project-finance limits, loan-liability boundaries, and the staged banking implementation.
- [Bank deposit-account API](docs/API/BankDepositAccounts.md) — institution metadata bound to canonical simulated cash accounts, with no duplicate balance store.
- [Fixed-term loan schedule API](docs/API/FixedTermLoanSchedule.md) — deterministic monthly principal/interest schedule with explicit rounding; no disbursement, liability posting, or real lending.
- [Project finance and capital planning](docs/PROJECT_FINANCE_AND_CAPITAL_PLANNING.md) — funding plans, capital structure, budgets, commitments, cost control, forecasting, and project closeout.
- [Deterministic market-economy scenario](docs/MARKET_ECONOMY_SCENARIO.md) — first source-implemented multi-institution scenario, its ledger-backed event trail, expected balances, and explicit limits.
- [Simulated economies and creator commerce](docs/SIMULATED_ECONOMIES_AND_CREATOR_COMMERCE.md) — Singularity City, Digiten-scale measurement, reusable/reskinnable creator shops, adoption, and the first vertical slice.
- [Singularity currency and casino contract](docs/SINGULARITY_CURRENCY_AND_CASINO.md) — non-redeemable in-world currency, casino chip custody, wager lifecycle, house accounting, and the first authoritative simulation slice.
- [Exploratory Economy Experiences](docs/EXPLORATORY_ECONOMY_EXPERIENCES.md) — casino back-of-house encounters, simulated security cameras, courtesy bankroll, free transit and paid driver roles, and multiplayer building construction.
- [What is Economy?](docs/WHAT_IS_ECONOMY.md) — build the conceptual model and understand the intended boundary without starting from API details.
- [Economy architecture](docs/ARCHITECTURE.md) — inspect current types, ownership boundaries, and the proposed path from simulation to any future provider-backed operations.
