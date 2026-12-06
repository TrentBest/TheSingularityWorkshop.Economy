# Economy Pages experience and deployment contract

**Destination:** Exchange / Market Hall  
**Canonical candidate route:** https://trentbest.github.io/TheSingularityWorkshop.Economy/  
**Narrative coordinator:** [StoryBuilder](https://github.com/TrentBest/StoryBuilder)  
**Shared destination map:** [StoryBuilder destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json)  
**Coordination:** [StoryBuilder #21 — unified Workshop universe](https://github.com/TrentBest/StoryBuilder/issues/21), [StoryBuilder #26 — shared diegetic Pages language](https://github.com/TrentBest/StoryBuilder/issues/26), [Economy #35 — public experience](https://github.com/TrentBest/TheSingularityWorkshop.Economy/issues/35)

## Role in the shared Workshop

Economy is the Workshop's Exchange / Market Hall: the domain-owned place to inspect provider-neutral economic vocabulary and deterministic, fictional-economy examples. It owns economic semantics and invariants such as currency identity, accounts, offers, transfer intent, production/resource conversion, and bounded market scenarios.

StoryBuilder owns narrative continuity and the shared destination map. Economy does not depend on StoryBuilder at runtime and does not transfer its domain authority to it. Experiences retain their own gameplay rules, authorization, inventory meaning, participant journey, and presentation. City owns civic identity and physical place. A navigation link is not a package dependency or proof of runtime integration.

The visitor should arrive from the Workshop/StoryBuilder journey, enter the Exchange, and be invited into the [Singularity Casino](casino/) as a flagship venue—not left reading a documentation index. The casino entry offers a local blackjack table, a cashier-style fictional-credit display, and clearly marked future stations. It is a client-side visitor prototype only: no browser state is connected to the C# SimulationLedger, CasinoCashier, CasinoWagerBook, or BlackjackSession. Credits reset with the tab and have no real-world value. The visitor can then follow evidence links to the owning source, tests, documentation, and CI. The site must distinguish implemented, partial, planned, and unverified capabilities. It is not a bank, payment service, production ledger, or real-money casino.

The next integration boundary is specified in [Casino visitor-to-domain host boundary](CASINO_HOST_BOUNDARY.md). That document is a proposed contract, not a running service: Pages is static and cannot host the C# library, while the current ledger, wager book, and session are process-local. A future connected table needs a separately hosted or AnyApp-hosted service, server-owned identity and balances, host-controlled shoe generation, and explicit persistence/recovery gates before public use.

## Shared visual contract

The site adopts StoryBuilder's [Jazz Hands Visual Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/JAZZ_HANDS_VISUAL_CONTRACT.md):

- Every generated HTML page visibly displays the 👐 **JAZZ HANDS** signature.
- The signature links back to the StoryBuilder Archive.
- The warm-gold/dark treatment remains compact, responsive, accessible, and above page content.
- Motion is subtle and disabled when `prefers-reduced-motion` is enabled.
- Pages artifact assembly validates the marker and StoryBuilder return link in every HTML document.

The signature is a shared navigation/design convention, not evidence of an Economy capability.

## Artifact build and publication

The repository owns the Jekyll build from `docs/`, HTML stamping, validation, and artifact provenance. The workflow is `.github/workflows/pages-build.yml`.

1. Pushes to `development` and pull requests targeting `development` build the site.
2. The build writes `build.json` with repository, ref, exact source SHA, workflow, run ID, attempt, run URL, and the number of HTML documents validated.
3. Every generated HTML page is checked for the Jazz Hands signature and StoryBuilder return route.
4. The validated artifact is uploaded as a Pages artifact.
5. Publication is a separate job that calls CiAi's reusable `deploy-pages.yml`, pinned to immutable CiAi commit `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.
6. The deploy job can run only from a manual `workflow_dispatch` on `development` with `deploy: true`. Pull requests and ordinary pushes never deploy.

The reusable CiAi workflow owns only the final deployment of the caller's already-built artifact. It does not build Economy's site, decide whether Economy is ready, or grant authority to publish packages or perform other privileged actions.

A successful Pages build proves that a static artifact was assembled and validated. It does not prove that the artifact was deployed or that the public route is live. The destination remains **unverified** until a separately authorized deployment succeeds and the resulting route is checked. The current workflow's build evidence and any future deployment evidence must be reported separately.

## Local preview

The site source is `docs/` and is built with the same Jekyll Pages action used in CI. Preview it locally with Jekyll or inspect the source Markdown and linked assets. The static site is a learning and evidence surface; it is not a hosted transaction backend.
