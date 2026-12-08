# Economy documentation index

The README is the public front door. These guides have different jobs; use the one that matches your question.

| If you want to… | Read |
|---|---|
| Understand the concept without starting from code | [What is Economy?](docs/WHAT_IS_ECONOMY.md) |
| Build and run a first shop example | [Getting started](docs/GETTING_STARTED.md) |
| Study the economic concepts in a modular textbook path, including sports prediction, teams, leagues, tournaments, and organized play | [Economy theory index](docs/THEORY/README.md), [prediction markets chapter](docs/THEORY/02-PREDICTION-MARKETS-AND-WAGERING.md), and [teams/tournaments chapter](docs/THEORY/03-TEAMS-LEAGUES-AND-TOURNAMENTS.md) |
| Understand the economic ontology, composable currency aspects such as Simoleans, and the optional MicroBundle packaging boundary | [Economic ontology and composable models](docs/ECONOMIC_ONTOLOGY_AND_COMPOSABLE_MODELS.md) |
| Understand the toy-store catalog model, optional Experience composition, narrative economies, regional competition data, and optional society systems | [Experience Capability Catalog and Composition](docs/EXPERIENCE_CAPABILITY_CATALOG.md), [RPG kingdom and global score reference compositions](docs/EXPERIENCE_COMPOSITION_EXAMPLES.md), and [capability composition contracts](docs/UML/CapabilityCompositionUML.md) |
| Align Economy capability selections with portable Experience manifests, exact artifact identity, and the host configuration boundary | [Experience manifest boundary](docs/EXPERIENCE_MANIFEST_BOUNDARY.md), [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), and [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51) |
| See a source-backed example and its limits | [Gallery](docs/GALLERY.md) |
| Explore the casino, simulated stock exchange, business, auction, work, and supply-chain playground roadmap | [Markets and economic playgrounds](docs/MARKETS_AND_PLAYGROUNDS.md) |
| Explore simulated banking, loans, investment portfolios, corporate structures, shell/holding companies, provenance-backed financial statements, and city-scale population | [Banking, investment, and corporate economy](docs/BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md), [Economy #38](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/38) |
| Plan a capital project, distinguish funding from cash, control commitments and costs, forecast completion, and close out a project | [Project finance and capital planning](docs/PROJECT_FINANCE_AND_CAPITAL_PLANNING.md), [Project finance API](docs/API/ProjectFinance.md) |
| Integrate Economy with a deterministic construction/logistics game while preserving financial versus physical authority | [ConstructorBots consumer contract](docs/CONSTRUCTOR_BOTS_CONSUMER.md), [Economy #37](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/37), [ConstructorBots #16](https://github.com/TrentBest/ConstructorBots/issues/16) |
| Run or inspect the first deterministic multi-institution market-economy scenario | [Market-economy scenario](docs/MARKET_ECONOMY_SCENARIO.md), [scenario source](src/TheSingularityWorkshop.Economy/MarketEconomyScenario.cs), and [scenario tests](tests/TheSingularityWorkshop.Economy.Tests/MarketEconomyScenarioTests.cs) |
| Define Singularity currency, casino chips, buy-in/cash-out, house accounting, and the staged casino vertical slice | [Singularity currency and casino contract](docs/SINGULARITY_CURRENCY_AND_CASINO.md) |
| Define the proposed visitor-to-C# casino host boundary, API responsibilities, randomness, and public-host gates | [Casino visitor host boundary](docs/CASINO_HOST_BOUNDARY.md) |
| Explore casino back-of-house encounters, simulated security cameras, courtesy bankroll, free transit and paid driver roles, and multiplayer building construction | [Exploratory Economy Experiences](docs/EXPLORATORY_ECONOMY_EXPERIENCES.md) |
| Design the player-owned laboratory tycoon and spy-versus-spy competition in Singularity City | [Singularity City: Rival Laboratories](docs/SINGULARITY_CITY_LAB_RIVALRY.md) |
| Plan the Singularity City simulation, Digiten-scale measurements, reusable/reskinnable creator shops, adoption, and a first vertical slice | [Simulated economies and creator commerce](docs/SIMULATED_ECONOMIES_AND_CREATOR_COMMERCE.md) |
| Inspect the first test-owned proof of one canonical shop reused across two Experience placements with different skins | [Creator shop composition proof](docs/CREATOR_SHOP_COMPOSITION_PROOF.md) and [its tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCompositionTests.cs) |
| Build the creator-owned merch storefront direction, reusable catalog, independent hosting, and optional Creator Exchange discovery | [Economy #36 — Creator-owned merch shops](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/36), [Shop connectors](docs/SHOP_CONNECTORS.md), and [creator shop composition proof](docs/CREATOR_SHOP_COMPOSITION_PROOF.md) |
| Design the provider-neutral catalog contract for creator-owned physical/digital products, variants, SKUs, portability, hosting, and lifecycle authority | [Creator shop catalog contract](docs/CREATOR_SHOP_CATALOG_CONTRACT.md) |
| Model creator listing descriptions, categories, tags, media references, and draft/active/archive intent without implying publication | [Commerce listing metadata](src/TheSingularityWorkshop.Economy/Commerce.cs) and [metadata tests](tests/TheSingularityWorkshop.Economy.Tests/CommerceListingMetadataTests.cs) |
| Edit an immutable creator-owned catalog snapshot, including listing metadata and variant/SKU changes that preserve identity and price | [CreatorShopCatalogEditor](src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs), [core editor tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogEditorTests.cs), [listing edit tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogEditorListingTests.cs), and [variant edit tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogEditorVariantTests.cs) |
| See what exists now versus the intended architecture | [Economy architecture](docs/ARCHITECTURE.md) |
| Design reusable RPG weapon, magic, consumable, faction, and player-market stores | [Game store patterns](docs/GAME_STORE_PATTERNS.md) |
| Try the shortest source-checked shop example | [README: See it in a minute](README.md#-04-see-it-in-a-minute) |
| Inspect domain types, portable creator catalog JSON import/export, and immutable editing | [Commerce](src/TheSingularityWorkshop.Economy/Commerce.cs), [EconomyShop](src/TheSingularityWorkshop.Economy/EconomyShop.cs), [CreatorShopCatalog](src/TheSingularityWorkshop.Economy/CreatorShopCatalog.cs), [CreatorShopCatalog tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogTests.cs), [CreatorShopCatalogEditor](src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs), [editor tests](tests/TheSingularityWorkshop.Economy.Tests/CreatorShopCatalogEditorTests.cs), [Money](src/TheSingularityWorkshop.Economy/Money.cs), [Transfer](src/TheSingularityWorkshop.Economy/Transfer.cs), [Accounts](src/TheSingularityWorkshop.Economy/EconomyAccount.cs), [Fees](src/TheSingularityWorkshop.Economy/FeePolicy.cs), [Provider contract](src/TheSingularityWorkshop.Economy/FinancialProvider.cs), [Execution observation](src/TheSingularityWorkshop.Economy/EconomicExecutionResult.cs) |
| Inspect access/audit vocabulary | [Access ledger contracts](src/TheSingularityWorkshop.Economy/AccessLedger.cs) |
| Understand foundational economic identities, Money semantics, transfer intent, fees, execution observations, provider limitations, and access-recording boundaries | [Core economic primitives API](docs/API/CoreEconomicPrimitives.md) and [type neighborhood](docs/UML/CoreEconomicPrimitivesUML.md) |
| Inspect typed fictional currency and simulated custody | [Simulation ledger](src/TheSingularityWorkshop.Economy/SimulationLedger.cs) and [ledger invariant tests](tests/TheSingularityWorkshop.Economy.Tests/SimulationLedgerTests.cs) |
| Inspect project, budget, funding, cost, invoice, and simulated payment contracts | [Project finance API](docs/API/ProjectFinance.md), [project finance UML](docs/UML/ProjectFinanceUML.md), and [project finance tests](tests/TheSingularityWorkshop.Economy.Tests/ProjectFinanceTests.cs) |
| Understand the implemented team, competitor, and competition lifecycle primitives | [Competition/team UML](docs/UML/CompetitionUML.md), [single-elimination bracket UML](docs/UML/TournamentBracketUML.md), and [tests](tests/TheSingularityWorkshop.Economy.Tests/CompetitionTests.cs) |
| Browse public API type coverage | [API reference index](docs/API/README.md), [Commerce and creator-shop API](docs/API/CommerceAndShop.md), [Currency model API](docs/API/CurrencyModel.md) |
| Browse UML and evidence coverage | [UML inventory](docs/UML/README.md) |
| Read the ledger API and structural neighborhood | [SimulationLedger API](docs/API/SimulationLedger.md) and [SimulationLedger UML](docs/UML/SimulationLedgerUML.md) |
| Run tests and verify package contents | [Test project](tests/TheSingularityWorkshop.Economy.Tests/TheSingularityWorkshop.Economy.Tests.csproj) and [CI workflow](.github/workflows/dotnet-tests.yml) |
| Build and publish the Pages site on `development` pushes; validate without publishing on pull requests | [Pages publishing workflow](.github/workflows/pages-build.yml) |

## Status and authority

- Source and tests are authoritative for implemented behavior.
- The architecture guide distinguishes current code from proposed components.
- The creator shop composition fixture is consumer-owned test code; it proves a boundary contract, not a production editor, renderer, persistence service, or WebPage integration.
- A source-checked example is not the same as a separately built or run example.
- This package does not execute real payments or certify legal, tax, security, or compliance readiness.
- Publishing or enabling any operational financial capability remains a separate, explicitly authorized activity.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
