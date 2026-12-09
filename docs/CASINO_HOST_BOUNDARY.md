# Casino visitor-to-domain host boundary

**Status:** proposed integration contract; not an implemented HTTP API or hosted service.

This document defines the seam between the static Economy visitor experience and the C# casino domain. It is intentionally a host contract, not a claim that GitHub Pages can execute Economy code.

## 01 — The three distinct runtime surfaces

| Surface | Owns | Does not own |
|---|---|---|
| Economy Pages visitor prototype | Diegetic presentation, local interactions, explanatory links, prototype-only local credits | Authoritative balances, wager outcomes, identity, server state, durable history |
| Casino host / AnyApp host (future) | Visitor/session identity, request validation, table orchestration, random shoe construction, API transport, host policy | Economic rules that belong to Economy, or claims of durability it has not implemented |
| Economy domain library | Typed simulated currency, account transfers, wager escrow, payout obligations, blackjack rules/round/session lifecycle, fixed-term loan schedule and ledger-linked loan book | HTTP, browser identity, venue UI, durable persistence, distributed transactions |

The current Pages blackjack table is a self-contained browser prototype. Its local balance and card sequence are not authoritative and are not connected to `SimulationLedger`, `CasinoCashier`, `CasinoWagerBook`, or `BlackjackSession`. The VIP credit concierge is likewise not connected to `FixedTermLoanBook`; the C# loan book can disburse fictional proceeds and collect scheduled principal/interest through canonical ledger receipts, but the static page cannot invoke it. The C# integration tests prove in-process domain lifecycles, not a browser-to-server connection.

GitHub Pages is a static host. It cannot run the Economy .NET library as a backend. A visitor's browser also cannot safely assume that a service on that visitor's own `localhost` exists. A real connected visitor experience therefore needs a separately hosted, explicitly configured service or an AnyApp-hosted experience with a reachable host boundary.

## 02 — Authority rules

The host must enforce these rules regardless of the transport:

1. The server creates and owns participant, wallet, chip, session, wager, and operation identities. The browser may receive opaque references but cannot choose another participant's account.
2. The server reads balances from `SimulationLedger`; the client never submits an authoritative balance or balance delta.
3. The server creates the shoe and controls the draw sequence. The client requests `hit` or `stand`; it never submits cards, a decision, an outcome, or a payout.
4. The server calls `BlackjackSession` for player actions, settlement, and payout claims. It does not accept arbitrary client-provided `CasinoWagerOutcome` or `GrossPayout`.
5. Every economic transition gets a fresh, server-generated operation ID. A retry reuses the same ID for the same logical operation; a conflicting request must fail closed.
6. A table session is bound to one participant and one wager. Session ownership is checked on every request.
7. All values remain typed fictional-currency amounts. No external payment, cash redemption, real-money prize, or financial-provider capability is implied.

The browser is an untrusted presentation client. A hidden button, disabled control, or JavaScript validation is not an authorization boundary.

## 03 — Proposed visitor API shape

The route names below are illustrative. They are not implemented endpoints and must not be wired into the Pages prototype until a host exists and its contract is tested.

| Request | Host responsibility | Response projection |
|---|---|---|
| `GET /visitor` | Establish or resume a visitor identity and initialize a bounded demo account under host policy | Opaque visitor/session token, display-only wallet/chip balances, currency label, limits |
| `POST /visitor/buy-in` | Validate amount and available wallet balance; call `CasinoCashier.BuyIn` | Updated display balances and operation receipt reference |
| `POST /blackjack/sessions` | Validate table/stake; construct a dedicated shoe; call `BlackjackSession.Open` | Session ID, player cards, permitted dealer up-card, stake, lifecycle state |
| `POST /blackjack/sessions/{id}/hit` | Verify ownership and active state; call `BlackjackSession.Hit` | Updated player cards and state |
| `POST /blackjack/sessions/{id}/stand` | Verify ownership and active state; call `BlackjackSession.Stand` | Completed round projection, including revealed dealer cards |
| `POST /blackjack/sessions/{id}/settle` | Settle only the decision already produced by the bound session | Outcome, gross fictional payout, ledger receipt reference |
| `POST /blackjack/sessions/{id}/claim` | Claim a positive payout through the bound session | Updated chip balance and claim receipt reference |
| `POST /visitor/cash-out` | Validate available chips; call `CasinoCashier.CashOut` | Updated display balances and operation receipt reference |
| `POST /visitor/credit/loans` | Apply host-owned VIP policy, then call `FixedTermLoanBook.OriginateAndDisburse` with server-owned identities/accounts and explicit fixed-rate terms | Loan ID, schedule, outstanding principal, disbursement receipt reference |\n| `POST /visitor/credit/loans/{id}/installments/{number}` | Verify visitor/session ownership and next-installment state; call `FixedTermLoanBook.MakeScheduledPayment` | Principal/interest allocation, updated outstanding principal, ledger receipt reference |

The API projection must be a deliberate DTO. Do not serialize internal mutable objects, account ownership details, hidden dealer cards, or ledger internals merely because they are available in memory.

## 04 — Randomness and game integrity

`BlackjackShoe` currently accepts a caller-supplied ordered sequence and rejects duplicate physical cards. `BlackjackRound` is deterministic: it consumes that sequence and applies the documented rules. This is intentional because deterministic tests need reproducible inputs.

The Pages prototype separately shuffles a browser-local deck for entertainment. That browser shuffle is not a trusted source of randomness and is not the C# shoe implementation.

A connected host must own shoe creation and draw order. Before a public multiplayer or competitive venue is offered, define the random source, seed handling, auditability, replay policy, and threat model. Do not expose a future fairness scheme as implemented until it has tests and evidence.

## 05 — Hosting and operational gates

A process-local host can demonstrate the end-to-end integration, but it is a single-process demonstration only. The current ledger, wager book, and blackjack session are volatile. Restarting the host loses state; multiple host instances do not share custody; there is no durable recovery or distributed transaction.

Before a public shared host is considered, require at minimum:

- durable journal and session recovery with explicit crash-point tests;
- participant authentication or a deliberately bounded anonymous identity model;
- authorization binding each session and account to its owner;
- request size limits, rate limits, origin/CSRF protections where cookie authentication is used, and abuse controls;
- idempotent request handling and reconciliation for every value-moving operation;
- concurrency tests for duplicate, reordered, and simultaneous requests;
- explicit retention, privacy, observability, and operational reset policies;
- a separate deployment and publication decision.

A prototype host may be useful for local AnyApp development once its lifecycle and failure behavior are tested. It must be visibly labeled process-local and must not be exposed as a public-money service. No deployment, credentials, payment provider, or real-money integration is authorized by this document.

## 06 — Evidence required to call the bridge implemented

The bridge is not complete until the same visitor journey is exercised through the real host and C# domain:

1. Create/resume visitor and obtain server-owned wallet/chip accounts.
2. Buy in and verify both ledger balances and journal receipts.
3. Open a session and verify the exact stake moved to escrow.
4. Hit/stand and prove the client cannot choose cards or outcome.
5. Settle and claim; verify the wager book and ledger agree.
6. Cash out and verify conservation across wallet, chips, house, escrow, and payouts owed.
7. Retry every value-moving request and prove idempotency; send conflicting retries and prove rejection.
8. Restart the host and verify either correct recovery or an explicit, safe refusal—never a silently invented balance.
9. Capture automated tests, exact source SHA, and a Pages/host provenance link separately.

Until this evidence exists, the Pages casino remains a client-only visitor prototype and the C# lifecycle remains an independently tested process-local domain integration.
