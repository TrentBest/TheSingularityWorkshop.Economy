---
layout: null
title: Economy Exchange / Market Hall
permalink: /index.html
---
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="theme-color" content="#0b1420">
  <meta name="description" content="Enter the Economy Exchange / Market Hall. Inspect accounts, value, production, and exchange through source-backed instruments.">
  <title>Exchange / Market Hall · The Singularity Workshop</title>
  <link rel="stylesheet" href="{{ '/assets/exchange-hall.css' | relative_url }}">
</head>
<body class="exchange-hall">
  <section id="exchange-arrival" class="exchange-arrival" aria-label="Exchange Hall arrival" hidden>
    <div class="arrival-card">
      <p class="hall-kicker">THE SINGULARITY WORKSHOP · ECONOMY</p>
      <p id="arrival-label" class="arrival-label">01 / ARRIVAL · EXCHANGE HALL</p>
      <h2 id="arrival-title" aria-live="polite">Welcome to the Exchange.</h2>
      <p id="arrival-caption" aria-live="polite">Enter the Market Hall: a place to inspect how value, resources, and obligations move through explicit economic operations.</p>
      <p id="arrival-counter" class="arrival-counter">01 / 05</p>
      <div id="arrival-progress-track" class="arrival-progress" role="progressbar" aria-label="Arrival sequence progress" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0"><span id="arrival-progress"></span></div>
      <div class="arrival-actions">
        <button id="skip-arrival" class="hall-button" type="button">Skip / Explore now →</button>
        <small>25-second silent introduction · no autoplay audio</small>
      </div>
    </div>
  </section>
  <header class="hall-topbar">
    <a class="hall-brand" href="#exchange" aria-label="Economy Exchange Hall home">
      <span class="hall-brand-mark" aria-hidden="true">✳</span>
      <span>THE SINGULARITY WORKSHOP<small>ECONOMY · EXCHANGE / MARKET HALL</small></span>
    </a>
    <nav class="hall-nav" aria-label="Destination navigation">
      <button type="button" data-view-target="floor" aria-pressed="true">Exchange Floor</button>
      <button type="button" data-view-target="proof" aria-pressed="false">Proof Desk</button>
      <button type="button" data-view-target="instruments" aria-pressed="false">Instruments</button>
      <button type="button" data-view-target="boundaries" aria-pressed="false">Authority</button>
      <a href="https://trentbest.github.io/StoryBuilder/">Workshop Archive ↗</a>
      <a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy">Source ↗</a>
    </nav>
  </header>
  <main id="exchange-main" class="hall-shell" tabindex="-1">
    <section class="hall-hero hall-view hall-view-floor" data-view="floor" aria-labelledby="exchange-title" tabindex="-1">
      <div>
        <p class="hall-kicker">A provider-neutral economic domain</p>
        <h1 id="exchange-title">Value has a <em>structure.</em></h1>
        <p class="hall-lede">Welcome to the Exchange / Market Hall. Here, accounts, resource flows, production, and market activity are explicit domain objects—not hidden side effects. Follow a transaction, inspect its receipt, and trace every claim to its owning source and tests.</p>
        <div class="hall-meta" aria-label="Domain principles"><span>EXPLICIT OPERATIONS</span><span>FICTIONAL VALUE</span><span>EVIDENCE FIRST</span></div>
        <div class="hall-status-strip" aria-label="Live development workflow status">
          <a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/dotnet-tests.yml"><span>.NET BUILD + TESTS</span><img src="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/dotnet-tests.yml/badge.svg?branch=development" alt=".NET build and test workflow status"></a>
          <a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/pages-build.yml"><span>PAGES ARTIFACT</span><img src="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/pages-build.yml/badge.svg?branch=development" alt="Pages artifact workflow status"></a>
          <a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/sith-policy.yml"><span>SITH BRANCH POLICY</span><img src="https://github.com/TrentBest/TheSingularityWorkshop.Economy/actions/workflows/sith-policy.yml/badge.svg?branch=development" alt="Sith branch policy workflow status"></a>
        </div>
      </div>
      <figure class="hall-art" aria-label="Conceptual Market Hall architecture illustration">
        <svg viewBox="0 0 720 420" role="img" aria-labelledby="hall-art-title hall-art-desc">
          <title id="hall-art-title">The Exchange instrument floor</title>
          <desc id="hall-art-desc">A conceptual architectural view of connected account, production, and exchange stations around a central value ledger.</desc>
          <defs><linearGradient id="hall-gold" x1="0" x2="1"><stop offset="0" stop-color="#9b6d2c"/><stop offset=".5" stop-color="#f1d18b"/><stop offset="1" stop-color="#9b6d2c"/></linearGradient><radialGradient id="hall-core"><stop stop-color="#72d9d2" stop-opacity=".42"/><stop offset="1" stop-color="#72d9d2" stop-opacity="0"/></radialGradient></defs>
          <ellipse cx="360" cy="215" rx="250" ry="170" fill="url(#hall-core)"/>
          <path d="M70 320 L360 82 L650 320 M120 340 L360 145 L600 340 M180 360 L360 210 L540 360" fill="none" stroke="#72d9d2" stroke-opacity=".45" stroke-width="2"/>
          <path d="M100 330 H620 M155 280 H565 M220 230 H500 M280 180 H440" fill="none" stroke="#e4b95f" stroke-opacity=".38"/>
          <g fill="#0c1c29" stroke="url(#hall-gold)" stroke-width="2"><rect x="65" y="105" width="150" height="74" rx="10"/><rect x="285" y="42" width="150" height="74" rx="10"/><rect x="505" y="105" width="150" height="74" rx="10"/><rect x="285" y="285" width="150" height="74" rx="10"/></g>
          <g fill="#f1d18b" font-family="ui-monospace,monospace" font-size="15" text-anchor="middle"><text x="140" y="148">ACCOUNTS</text><text x="360" y="85">PRODUCTION</text><text x="580" y="148">MARKETS</text><text x="360" y="328">LEDGER</text></g>
          <g fill="none" stroke="#72d9d2" stroke-width="3"><path d="M215 142 H280 M435 80 L505 142 M580 180 L435 285 M285 322 L140 180"/><circle cx="360" cy="215" r="48" stroke="#e4b95f"/><path d="M340 215 H380 M360 195 V235"/></g>
          <circle cx="360" cy="215" r="9" fill="#f1d18b"/>
        </svg>
        <figcaption class="hall-art-caption">CONCEPTUAL DOMAIN MAP · NOT LIVE TRANSACTION TELEMETRY</figcaption>
      </figure>
    </section>
    <section class="hall-dashboard hall-view hall-view-proof" id="proof" data-view="proof" aria-label="Economic proof instrument" tabindex="-1" hidden>
      <article class="hall-panel">
        <div class="hall-panel-heading"><div><p class="hall-kicker">Inspectable lifecycle</p><h2>Follow the wager.</h2></div><span class="hall-status">C# DOMAIN CONTRACT</span></div>
        <p>Choose a branch of the tested wager lifecycle. This is a source-backed explanation of the C# contract, not a transaction being executed by this page.</p>
        <div class="hall-flow" role="group" aria-label="Wager lifecycle paths">
          <button type="button" data-proof-path="settle" aria-pressed="true"><span>PATH A</span>Place → Resolve → Claim</button>
          <button type="button" data-proof-path="cancel" aria-pressed="false"><span>PATH B</span>Place → Cancel</button>
          <button type="button" data-proof-path="escrow" aria-pressed="false"><span>INVARIANT</span>Escrow custody</button>
          <button type="button" data-proof-path="identity" aria-pressed="false"><span>INVARIANT</span>Operation identity</button>
        </div>
        <div id="proof-detail" class="hall-detail" aria-live="polite"><strong>Settlement and claim</strong><p>A wager is placed into escrow, resolved against a declared outcome, and any amount owed is claimed through a separate operation.</p></div>
        <p class="hall-proof-note">Browser instrument: explanatory only. It does not load the C# assembly, mutate the SimulationLedger, or connect to a hosted casino service.</p>
      </article>
      <aside class="hall-panel">
        <p class="hall-kicker">Evidence drawer</p><h2>Receipts over rhetoric.</h2>
        <p>The wager book's tests cover stake custody, exact-retry replay, conflicting operation identities, resolution, payout claim, and cancellation of unresolved wagers.</p>
        <ul>
          <li><a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/CasinoWagerBook.cs">CasinoWagerBook source</a></li>
          <li><a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/tests/TheSingularityWorkshop.Economy.Tests/CasinoWagerBookTests.cs">Wager lifecycle tests</a></li>
          <li><a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/docs/API/SimulationLedger.md">SimulationLedger contract</a></li>
          <li><a href="build.json">This artifact's source/run provenance</a></li>
        </ul>
        <span class="hall-tag">PROCESS-LOCAL · VOLATILE</span>
      </aside>
    </section>
    <section id="instruments" class="hall-view hall-view-instruments" data-view="instruments" aria-label="Exchange instruments" tabindex="-1" hidden>
      <p class="hall-kicker">Choose your next instrument</p>
      <div class="hall-doors">
        <a class="hall-door" href="API/Production.html"><strong>Production Foundry ↗</strong><span>Compose recipes from inputs, capacity, yield, waste, and by-products. Inspect atomic inventory changes and provenance receipts.</span></a>
        <a class="hall-door" href="project-finance-desk.html"><strong>Project Control Desk ↗</strong><span>Inspect a deterministic capital-project lifecycle generated by ProjectFinanceBook and SimulationLedger, with budget, commitments, costs, invoices, payment receipts, and source provenance.</span></a>
        <a class="hall-door" href="credit-desk/"><strong>Private Credit Desk ↗</strong><span>Inspect a source-generated fixed-term loan, 36 scheduled installments, principal-versus-interest allocation, and a reproducible statement backed by canonical ledger receipts.</span></a>
        <a class="hall-door" href="market-economy/"><strong>Market Economy Observatory ↗</strong><span>Trace a deterministic six-account institutional economy: currency issuance, business capitalization, wage clearing, bank reserves, household spending, and seven canonical ledger receipts.</span></a>
        <a class="hall-door" href="casino/"><strong>Singularity Casino ↗</strong><span>Try the local-only blackjack visitor prototype. Fictional browser credits are not connected to the C# domain or a server.</span></a>
        <a class="hall-door" href="API/CommerceAndShop.html"><strong>Creator Commerce Catalog ↗</strong><span>Inspect product identity, variants, immutable shop edits, catalog serialization, and the separate purchase boundary.</span></a>
        <a class="hall-door" href="API/CurrencyModel.html"><strong>Currency Model Lab ↗</strong><span>Compose fictional issuance, earning-source, sink, and peer-transfer policies around the existing simulation ledger.</span></a>
      </div>
    </section>
    <section class="hall-panel hall-view hall-view-boundaries" data-view="boundaries" aria-label="Domain boundaries" tabindex="-1" hidden>
      <div class="hall-panel-heading"><div><p class="hall-kicker">Authority boundaries</p><h2>Economic capability is not execution authority.</h2></div><span class="hall-status">FAIL CLOSED</span></div>
      <p>Economy owns the economic vocabulary and deterministic operations. The host or Experience decides whether an operation is permitted. The current simulation objects are in-memory and process-local; they do not provide durable recovery, distributed coordination, real-money custody, or payment processing.</p>
      <p><a href="ARCHITECTURE.html">Architecture</a> · <a href="EXPERIENCE_CAPABILITY_CATALOG.html">Capability catalog</a> · <a href="CASINO_HOST_BOUNDARY.html">Future host boundary</a> · <a href="DOCUMENTATION_INDEX.html">Documentation and evidence index</a></p>
    </section>
    <footer class="hall-footer">
      <span>ECONOMY · EXCHANGE / MARKET HALL · SOURCE-OWNED DOMAIN</span>
      <div class="hall-footer-links"><button id="replay-arrival" class="hall-button secondary" type="button">Replay arrival ↻</button><a href="https://trentbest.github.io/StoryBuilder/">Return to Workshop Archive ↗</a><a href="https://github.com/TrentBest/TheSingularityWorkshop.Economy">Repository ↗</a></div>
    </footer>
  </main>
  <script type="module" src="{{ '/assets/exchange-arrival.js' | relative_url }}"></script>
</body>
</html>
