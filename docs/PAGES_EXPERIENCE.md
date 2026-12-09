# Economy Pages experience and deployment contract

**Destination:** Exchange / Market Hall  
**Canonical candidate route:** https://trentbest.github.io/TheSingularityWorkshop.Economy/  
**Narrative coordinator:** [StoryBuilder](https://github.com/TrentBest/StoryBuilder)  
**Shared destination map:** [StoryBuilder destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json)  
**Coordination:** [StoryBuilder #21 — unified Workshop universe](https://github.com/TrentBest/StoryBuilder/issues/21), [StoryBuilder #26 — shared diegetic Pages language](https://github.com/TrentBest/StoryBuilder/issues/26), [Economy #35 — public experience](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/35)

## Role in the shared Workshop

Economy is the Workshop's Exchange / Market Hall: the domain-owned place to inspect provider-neutral economic vocabulary and deterministic, fictional-economy examples. It owns economic semantics and invariants such as currency identity, accounts, offers, transfer intent, production/resource conversion, and bounded market scenarios.

StoryBuilder owns narrative continuity and the shared destination map. Economy does not depend on StoryBuilder at runtime and does not transfer its domain authority to it. Experiences retain their own gameplay rules, authorization, inventory meaning, participant journey, and presentation. City owns civic identity and physical place. A navigation link is not a package dependency or proof of runtime integration.

The visitor enters a repository-owned Exchange Hall rather than landing in a conventional documentation index. The silent five-beat introduction establishes place, purpose, Workshop composition, one source-backed wager lifecycle, and a handoff into five domain instruments. The page's lifecycle selector explains settlement/claim, cancellation, escrow custody, and operation identity; it does not invoke the C# library or execute transactions.

The Singularity Casino remains a separate local-only browser blackjack prototype. Its cinematic arrival presents the exterior, approaches the entrance, and stages a staff-led VIP welcome. Accepting the welcome initializes one million fictional browser-local credits. Its credits and outcomes are not connected to the C# SimulationLedger, CasinoCashier, CasinoWagerBook, or BlackjackSession; they reset with the tab and have no real-world value. The private credit concierge distinguishes the implemented fixed-term schedule and process-local loan book (including ledger-linked disbursement and scheduled principal/interest repayment) from the still-unimplemented browser-to-host bridge; no loan advance is offered or minted by the page. A future connected table requires a separately hosted or AnyApp-hosted service and explicit persistence, recovery, identity, authorization, idempotency, and operational controls.

## Shared visitor grammar

The Economy destination implements StoryBuilder's proposed five-beat sequence:

1. **Arrival:** enter the Exchange / Market Hall.
2. **Purpose:** value moves through explicit, inspectable economic operations.
3. **Composition:** Experiences, Economy, Physics, and StoryBuilder retain separate responsibilities.
4. **Proof:** inspect the C# wager lifecycle, including escrow, settlement/claim, and explicit cancellation of an unresolved wager.
5. **Handoff:** choose the production, project-finance, or local casino instrument, or return to the StoryBuilder Archive.

The opening targets 25 seconds and provides Skip / Explore now, Replay, accessible text captions and progress, keyboard focus handoff, session-level first-visit behavior, and reduced-motion styling. It is intentionally silent. The destination is a four-view, single-stage instrument floor (Exchange Floor, Proof Desk, Instruments, Authority) with live workflow badges; desktop navigation switches views without turning the destination into a long scrolling index, while narrow screens retain natural document flow. The browser proof selector is explanatory UI; it is not a backend, a C# consumer, or a live ledger.

The five visitor instruments cover production recipes, the project-finance control desk, creator commerce catalogs, fictional-currency policy, and the local-only casino prototype. The project control desk is rendered from `assets/project-finance-scenario.json`, generated during the Pages build by `tools/ProjectFinanceScenario` through the actual C# `ProjectFinanceBook` and `SimulationLedger`. The generator uses fixed identities and timestamps, asserts the domain projection, and the workflow runs it twice and byte-compares the outputs before Jekyll assembles the site. The page displays the generated source revision and operation receipts; it does not hand-author the financial totals. The machine-readable arrival declaration is [exchange-destination.json](exchange-destination.json). The Pages build stamps its source revision with the exact workflow SHA and validates the five-beat declaration against the browser sequence and landing page. The Node conformance test checks beat identity/order, timing boundaries, and invalid elapsed-time rejection.

## Domain proof and boundaries

- CasinoWagerBook owns wager placement into escrow, resolution, payout claim, and cancellation of unresolved wagers.
- Cancellation returns the full simulated stake from escrow to the player's chip account and records the operation ID, reason, and receipt.
- Exact retries replay the original receipt; conflicting identities and invalid lifecycle transitions are rejected.
- Cancellation is an economic reversal. It does not decide whether the Experience or host authorizes that cancellation.
- ProductionInventory validates a recipe's complete resource changes before committing balances, receipt, or history; insufficient stock/capacity leaves the inventory unchanged.
- The process-local `ProjectFinanceBook` coordinates project/baseline registration, funding commitments, recognized costs, invoices, and partial payments linked to existing transfer receipts. Its snapshot separates budget, unconditional funding commitments, incurred costs, validated invoices, paid amounts, remaining budget/variance, and outstanding validated payables. The Pages scenario generator exercises this coordinator and a separate `SimulationLedger` transfer, then serializes the resulting snapshot and receipt references. It does not make the book execute or independently verify transfers, enforce host spending authority, record funding cash receipts/available cash, provide time-phased forecasts, persist state, or close projects.

All simulation ledger, casino cashier, wager book, and blackjack session state remains process-local and volatile. There is no durable persistence/recovery, distributed coordination, public casino host, real-money operation, bank, or payment provider integration.

## Shared visual contract

The site adopts StoryBuilder's [Jazz Hands Visual Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/JAZZ_HANDS_VISUAL_CONTRACT.md):

- Every generated HTML page visibly displays the 👐 **JAZZ HANDS** signature.
- The signature links back to the StoryBuilder Archive.
- The warm-gold/dark treatment remains compact, responsive, accessible, and above page content.
- Motion is subtle and disabled when prefers-reduced-motion is enabled.
- Pages artifact assembly validates the marker and StoryBuilder return link in every HTML document.

The signature is a shared navigation/design convention, not evidence of an Economy capability.

## Artifact build and publication

The repository owns the Jekyll build from docs/, HTML stamping, validation, and artifact provenance. The workflow is .github/workflows/pages-build.yml.

1. Pushes to development and pull requests targeting development build the site.
2. The build writes build.json with repository, ref, exact source SHA, workflow, run ID, attempt, run URL, and the number of HTML documents validated.
3. Every generated HTML page is checked for the Jazz Hands signature and StoryBuilder return route.
4. The build validates the Exchange Hall declaration, five-beat order, visitor controls, and browser conformance tests; the declaration is stamped with the exact source SHA.
5. The validated artifact is uploaded as a Pages artifact.
6. Publication is a separate job that calls CiAi's reusable deploy-pages.yml, pinned to immutable CiAi commit 1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf.
7. The deploy job can run only from a manual workflow_dispatch on development with deploy: true. Pull requests and ordinary pushes never deploy.

The reusable CiAi workflow owns only the final deployment of the caller's already-built artifact. It does not build Economy's site, decide whether Economy is ready, or grant authority to publish packages or perform other privileged actions.

A successful Pages build proves that a static artifact was assembled and validated. It does not prove that the artifact was deployed or that the public route is live. The destination remains **unverified** until a separately authorized deployment succeeds and the resulting route is checked.

## Local preview

The site source is docs/ and is built with the same Jekyll Pages action used in CI. Preview it locally with Jekyll or inspect the source Markdown and linked assets. The static site is a learning and evidence surface; it is not a hosted transaction backend.
