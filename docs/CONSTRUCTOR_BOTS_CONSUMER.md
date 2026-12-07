# ConstructorBots consumer contract

**Status:** First downstream game consumer implemented at source level · exact-SHA Simulation #75 passed · Pages #161 passed the deterministic scenario, source-derived financial projection, and artifact upload · five operation receipts include two exact idempotent replays · artifact not deployed  
**Owner:** ConstructorBots owns the game simulation; [TheSingularityWorkshop.Economy](https://github.com/TrentBest/TheSingularityWorkshop.Economy) owns reusable financial-domain primitives.

## What / why

The selected first downstream consumer, ConstructorBots, needs a finite, inspectable economic layer: starting capital, treasury balances, project funding, construction expenditure, and eventually marketplace exchange. Economy is the reusable financial domain for those concerns. This supersedes the earlier open question in [issue #2](https://github.com/TrentBest/ConstructorBots/issues/2).

The dependency must not turn Economy into the game engine. ConstructionBots remains authoritative for world state, game rules, physical resource quantities, factories, logistics, construction work, and fulfilment.

## Ownership contract

| Concern | Owner | Rule |
|---|---|---|
| Currency identity and typed amounts | Economy | Currency mismatch is rejected by the ledger |
| Treasury accounts and balances | Economy | Balances derive from journal entries |
| Issuance, transfer, retirement and operation receipts | Economy | Unique operation identity; exact replay is idempotent |
| Project budget/funding/cost/invoice/payment vocabulary | Economy | Records do not themselves grant game authorization |
| Spending authority and game rules | ConstructorBots | Economy approval references are not host authorization |
| Physical inventory and material ownership/location | ConstructorBots | Money movement never creates stock |
| Routes, vehicles, production and construction | ConstructorBots | A financial receipt never bypasses delivery or site requirements |
| Market policy and game-specific pricing | ConstructorBots, using future Economy primitives | No reusable dynamic market engine is claimed today |

## First vertical slice

The first consumer now includes a deterministic headless treasury adapter and fixture with finite initial capital:

1. Define one fixture-owned fictional currency and one or more player/treasury accounts using Economy types.
2. Issue the fixture's starting capital once through Economy's ledger; do not create passive income.
3. Define a capital project and versioned budget baseline using Economy project-finance records.
4. Authorize an expenditure in ConstructorBots policy, then transfer value through Economy using a stable operation ID.
5. Record the ledger receipt and correlate it with a separate ConstructionBots order/material-delivery/consumption trace.
6. Require physical stock to exist and be delivered through the existing logistics network before construction can consume it.
7. Verify exact retry, conflicting operation-ID reuse, insufficient funds, currency mismatch, and balance conservation.
8. Verify that financial settlement cannot mint physical inventory and physical logistics cannot mint or destroy currency.

A successful transfer and a successful delivery are two different facts. If delivery is blocked, the scenario must retain that state explicitly; it must not silently roll back or rewrite the financial ledger. Any refund/compensation is a new, separately identified economic operation governed by scenario policy.

## Existing Economy capabilities

The current Economy development source provides:

- `SimulatedCurrency`, `SimulatedCurrencyId`, and `SimulatedAmount`;
- `EconomyEntityId` and `SimulationAccount`;
- process-local, thread-safe `SimulationLedger` with issuance, transfer, retirement, journal entries, derived balances, receipts, and exact-request idempotent replay;
- optional `CurrencyModelDefinition` / `CurrencyModelRuntime` policy for issuance authority, earning sources, sinks and peer transfers;
- project-finance records including `CapitalProject`, `ProjectBudgetLine`, `ProjectBudgetBaseline`, `ProjectFundingSource`, `ProjectFundingCommitment`, `ProjectCostRecord`, `ProjectInvoice`, and `ProjectPayment`.

These are process-local simulation primitives. They are not durable financial infrastructure, a bank, real-money custody, or a marketplace service.

## Known gaps before full project-finance use

The current project-finance types are independent records. They do not yet provide a coordinating book that aggregates funding commitments, cumulative recognized costs, partial invoice payments, outstanding payables, forecast-to-complete, budget variance, or closeout. A budget approval reference does not enforce ConstructorBots spending authority. `ProjectPayment` validates a supplied ledger transfer receipt but does not initiate or authorize payment.

The first reusable coordinator is tracked by [Economy #31](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/31), with ConstructorBots as its first consumer in [Economy #37](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/37).

## Dependency and release strategy

The Economy project currently declares package version `0.1.0-alpha.1`; that declaration is not proof the package exists on NuGet. No package publication is authorized or implied.

ConstructorBots consumes Economy through a Git submodule at `dependencies/TheSingularityWorkshop.Economy`. The `.gitmodules` entry tracks `development`; the gitlink pins the exact source SHA `f4acb70313e5092b31d37d98c49624483b1ee03c`. ConstructorBots simulation and Pages workflows initialize submodules recursively. Update the dependency deliberately, review the new Economy commit, run both repositories' tests, and commit the changed gitlink. Do not substitute an unverified NuGet package or stale `master` source.

The initial integration is incomplete until:
- both repositories can build reproducibly against the same exact Economy commit (ConstructorBots has passed the adapter test and financial projection workflows against pinned Economy SHA f4acb70313e5092b31d37d98c49624483b1ee03c);
- local developer instructions and CI use the same dependency path;
- tests exercise actual Economy types through ConstructionTreasury, not copied stand-ins;
- both repositories' documentation and Pages evidence distinguish financial and physical facts.

## Explicit non-goals

This first integration does not add real-money payments, external banking, debt/liability modeling, a live supply/demand marketplace, multiplayer, durable persistence, distributed transactions, networking, or a public financial service.
