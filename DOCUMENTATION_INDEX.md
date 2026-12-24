# Economy documentation index

This index distinguishes source-backed capabilities from architectural direction. A planned experience is not an implemented economic engine.

## Repository orientation

- [README](README.md) — purpose, build target, and entry points.
- [Economy architecture](ECONOMY_ARCHITECTURE.md) — domain ownership, implemented foundations, and gaps.
- [Visitor-discovered economic experiences](docs/VISITOR_DISCOVERED_ECONOMIC_EXPERIENCES.md) — cross-experience activity composition, experimental issuance, and economic integrity.
- [Employment and wage settlement API](docs/API/Employment.md) — host-authorized work completion settled through the canonical simulated ledger.
- [Visitor collectible market API](docs/API/VisitorCollectibleMarket.md) — host-validated collectible provenance and one-time sale through the canonical simulated ledger.
- [Pages experience contract](docs/PAGES_EXPERIENCE.md) — Exchange, Bank, Casino, Market Hall, SURPS Shop, visitor journey, and publication boundaries.
- [Pages experience brief](docs/PAGES_EXPERIENCE_BRIEF.md) — the immersive Exchange District and casino destination.
- [Slot machine API](docs/API/SlotMachineRules.md) and [UML](docs/UML/SlotMachineRulesUML.md).
- [Simulation issuance API](docs/API/SimulationIssuanceBook.md) and [UML](docs/UML/SimulationIssuanceBookUML.md).
- [Institution offering catalog API](docs/API/InstitutionOfferingCatalog.md) and [UML](docs/UML/InstitutionOfferingCatalogUML.md) — source-backed Exchange, Casino, Bank, Market Hall, SURPS Shop, and Personal Vault projections for City consumers. The v1 consumer wire contract is defined by [the JSON Schema](schemas/institution-offerings.v1.schema.json) and [canonical export snapshot](exports/institution-offerings.v1.json).
- [Informal and shadow-market domain slice](docs/INFORMAL_AND_SHADOW_MARKETS.md) — community barter, reciprocal obligations, shadow-market participants, evidence confidence, visibility, and fictional exposure; no second ledger.
- [Creator shop catalog contract](docs/CREATOR_SHOP_CATALOG_CONTRACT.md) — canonical shop/product catalog and consumer boundaries.
- [Production and market scenario](docs/MARKET_PRODUCTION_SCENARIO.md) — deterministic production-to-purchase teaching scenario.

## API documentation

- [Employment and wage settlement](docs/API/Employment.md)
- [Market production scenario API](docs/API/MarketProductionScenario.md)
- [Slot machine rules](docs/API/SlotMachineRules.md)
- [Simulation issuance](docs/API/SimulationIssuanceBook.md)
- [Visitor collectible market](docs/API/VisitorCollectibleMarket.md)

## UML

- [Market production scenario UML](docs/UML/MarketProductionScenarioUML.md)
- [Slot machine rules UML](docs/UML/SlotMachineRulesUML.md)
- [Simulation issuance UML](docs/UML/SimulationIssuanceBookUML.md)

## Important source entry points

| Domain | Source |
|---|---|
| Simulated currency and ledger | SimulationLedger.cs |
| Employment agreements and wage settlement | Employment.cs |
| Casino cashier and wager settlement | CasinoWagerBook.cs |
| Blackjack rules and session | BlackjackRules.cs, BlackjackSession.cs |
| Dice generation and rules | Dice.cs, DiceRules.cs |
| Slot-machine outcomes | SlotMachineRules.cs — deterministic payout rules; wager orchestration and visual host integration remain separate |
| Policy-governed issuance | SimulationIssuanceBook.cs — explicit policy identity, per-operation and optional cumulative caps, idempotent ledger issuance |
| Simulated purchases | SimulationPurchaseBook.cs |
| Visitor collectible sales | VisitorCollectibleMarket.cs — host-validated provenance, one-item listing, idempotent market buyback |
| Currency model definitions/runtime | CurrencyModelDefinition.cs, CurrencyModelRuntime.cs |
| Production | Production.cs |
| Project finance | ProjectFinance.cs, ProjectFinanceBook.cs |
| Creator shop/catalog | EconomyShop.cs, CreatorShopCatalog.cs, CreatorShopCatalogEditor.cs |
| Capability composition | CapabilityComposition.cs |

## Tracked expansion

- [#14 — authoritative Singularity currency and casino simulation](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/14)
- [#22 — composable capability catalog](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/22)
- [#23 — employment, property ownership, and the shared City progression loop](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/23)
- [#26 — dice activity](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/26)
- [#40 — composable casino activities and visitor-discovered economy](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/40)
- [#43 — City-consumable institution and venue offerings](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/43)
- [#44 — visitor-earned collectible to market sale to City spending](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/44)
- [#42 — profile-owned personal vaults and auditable treasure custody](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/42)

## Pages maturity

The Pages experience contract is a design and ownership boundary, not a deployed site. It now includes profile-gated personal gold vaults; implementation and host-security gaps remain tracked in #42. The current `development` branch must have a verified Workshop-native host integration and a CiAi-governed Pages artifact/deployment workflow before the Exchange District can be presented as live.

## Evidence caveat

The repository now contains a .NET 10 test project and a CI workflow that builds, tests, packs without publishing, and verifies packaged documentation. Use exact-commit Actions evidence for every verification claim. No immersive Pages workflow or deployment is currently claimed; that experience depends on the Workshop-native renderer and host path. The library project targets .NET 10.
