# Economy architecture: simulated worlds and real commerce

> Status: design guide for the exploratory alpha. This document distinguishes existing code from proposed boundaries; it does not declare a payment system operational or compliant.

## The design goal

An Experience should be able to add Economy and describe economic activity without having to implement a new economic vocabulary for every world.

The same core should support:

- **Simulated economies** — RPG shops, rewards, crafting markets, fictional currencies, NPC merchants, player-to-player exchange, and economic experiments.
- **Creator commerce** — storefronts for physical goods, digital goods, services, subscriptions, tips, gifts, royalties, and marketplace offers.
- **Real-money connections** — future provider-backed operations, introduced only through explicit adapters and operational controls.

These are not three different economic models. They are different execution environments around shared domain concepts. A simulation must not need a payment provider; a real-money adapter must not redefine what a shop, item, offer, or intended exchange means.

## The boundary map

```mermaid
flowchart TB
    E["Experience<br/>RPG · creator shop · marketplace · simulation"]
    UI["Experience-owned presentation<br/>shopfront · cart · inventory · checkout UI"]
    C["Commerce vocabulary<br/>shop · item · offer · price · seller"]
    I["Economic intent<br/>purchase · gift · reward · refund"]
    P["Execution policy / capability selection"]
    S["Simulation adapter"]
    R["Real-provider adapter"]
    O["Observed outcome<br/>accepted · pending · completed · failed · reversed"]
    L["Authoritative records and reconciliation"]
    E --> UI
    UI --> C
    C --> I
    I --> P
    P --> S
    P --> R
    S --> O
    R --> O
    O --> L
```

The diagram is a **target architecture**, not a claim that these components all exist today. The current repository contains domain primitives, a provider interface, an explicit execution-observation value, a process-local simulated cash journal, a single-item purchase coordinator, project-finance records, production inventory execution, casino custody, organized-play primitives, and narrow banking/credit slices. `SimulationLedger` supports explicit fictional-currency issuance, account-to-account transfer, retirement, and balanced multi-account postings. `SimulationPurchaseBook` coordinates a single-item purchase's typed-currency posting with its private stock decrement and idempotent receipt. `BankDepositAccountBook` adds institution-facing metadata around canonical ledger accounts without duplicating balances. `FixedTermLoanSchedule`, `FixedTermLoanBook`, and `FixedTermLoanStatementBuilder` provide deterministic fixed-rate schedules, ledger-linked origination and scheduled principal/interest repayment, and receipt-backed period projections. These components remain process-local and volatile; none is a durable or distributed financial service.

## What exists today

The current public surface includes:

The foundational identity, amount, intent, execution-observation, provider, fee, and access-recording contracts are mapped in the [Core economic primitives API](API/CoreEconomicPrimitives.md) and [type neighborhood](UML/CoreEconomicPrimitivesUML.md). Creator catalog behavior is mapped in the [Commerce and creator-shop API](API/CommerceAndShop.md) and [UML neighborhood](UML/CommerceAndShopUML.md); fictional currency policy is mapped in the [Currency model API](API/CurrencyModel.md) and [UML neighborhood](UML/CurrencyModelUML.md). Banking and credit first slices are mapped in the [deposit-account API](API/BankDepositAccounts.md), [fixed-term loan book API](API/FixedTermLoanBook.md), [loan statement API](API/FixedTermLoanStatement.md), and [foundation audit](FOUNDATION_AUDIT_AND_BANKING_ACCOUNTING_BOUNDARIES.md). This is an explicit boundary map; it does not promote the provider seam into a working payment integration.

| Existing type | Current responsibility | Important limit |
|---|---|---|
| `Money` | Decimal amount and normalized three-letter currency/unit code; same-code addition and subtraction | Not an exchange-rate service, tax calculator, or currency registry |
| `SimulatedCurrency` / `SimulatedAmount` | Typed fictional-currency identity and amount, independent of `Money`'s three-letter code | Simulation-only identity; no real-world denomination or redemption |
| `SimulationAccount` / `SimulationLedger` | Process-local account registry, explicit issuance/transfer/retirement journal, balanced multi-account postings, and balances derived from signed postings | In-memory only; no persistence, distributed atomicity, or real-money custody |
| `SimulationPurchaseBook` / `SimulationPurchaseReceipt` | Coordinates one listing's stock decrement with buyer debit/seller credit, typed simulated-currency settlement, and operation-ID replay | Process-local single-item purchase only; no multi-item cart, durable recovery, fulfillment, or distributed transaction |
| `BankDepositAccount` / `BankDepositAccountBook` | Institution-facing deposit metadata referencing one canonical `SimulationAccount`; validates ledger owner/currency and prevents duplicate deposit references | No separate balance store, branch/signers/mandates, deposit lifecycle, withdrawal instructions, deposit statements, or persistence |
| `FixedTermLoanSchedule` / `FixedTermLoanInstallment` | Deterministic monthly fixed-rate principal/interest amortization with currency-precision rounding and final residual clearance | Calculator only; no origination, cash movement, accrual clock, variable rate, fees, or eligibility |
| `FixedTermLoanBook` / `FixedTermLoanSnapshot` / `FixedTermLoanPayment` | Process-local loan obligation projection; links disbursement to `SimulationLedger.Transfer` and scheduled principal/interest repayment to one balanced `SimulationLedger.Post` | Fixed-rate scheduled payments only; no durable cross-component recovery, partial/early/late payment, fees, arrears/default, restructuring, corrections, or real lending |
| `FixedTermLoanStatementBuilder` / `FixedTermLoanStatement` | Deterministic inclusive UTC-date and as-of projection from loan snapshots and canonical disbursement/repayment receipts | Volatile snapshot projection only; no durable completeness, deposit statements, corrections/reversals, or delivery lifecycle |
| `CommerceItem` | Seller-owned product identity, Money price metadata, kind, variants, description/category/tags, media references, catalog state, and optional external/MicroBundle references | Price is not contextual offer terms; media is reference-only; no offer/availability/order/fulfillment lifecycle |
| `EconomyShop` | Owner, name, and immutable validated snapshot of canonical products | Not a hosted storefront, cart, inventory, or checkout |
| `MarketplaceOffer` | Item, marketplace identity, and creation timestamp | Immutable reference record only; not offer terms, listing lifecycle, order, acceptance, or settlement |
| `CreatorShopCatalogEditor` / `CreatorShopCatalog` | Immutable product/variant edits and deterministic schema-v1 catalog export/import | No durable persistence, synchronization, publication, storefront rendering, or fulfillment |
| `CurrencyModelDefinition` / `CurrencyModelRuntime` | Validated fictional-currency aspects and source/sink/authority identifiers; delegates issue/retire/transfer to SimulationLedger | Expiry is configuration-only; identifiers are not authentication; no separate event journal or external redemption |
| `EconomyTransfer` | Validated description of intended value movement | Not evidence that anything moved |
| `EconomyAccount` | Owner and currency boundary | Does not hold or calculate a balance |
| `FeePolicy` | Explicit platform-share calculation | Does not collect, distribute, or account for fees |
| `IFinancialProvider` | Early provider abstraction for connection and execution | Its current return type is an `EconomyTransfer`, so it cannot by itself express a reliable provider outcome |
| `EconomicExecutionResult` | Immutable observation linking an operation, transfer intent, reporting environment, status, timestamp, and optional external reference | A value contract only: it does not execute operations, enforce idempotency, verify provider messages, maintain balances, or establish settlement |
| Project-finance records and `ProjectFinanceBook` | Immutable project/budget/funding/cost/invoice/payment records; process-local coordination, append-only baseline history, operation-ID replay protection, cumulative invoice/payment limits, and a derived project snapshot | No payment execution or live-ledger verification, host spending-authority enforcement, cash-receipt/available-funding model, time-phased forecasting, durable persistence, debt-liability accounting, or closeout workflow |
| `Competitor` / `Team` / `Competition` | Game-neutral identities, immutable team rosters, registration capacity, and guarded competition lifecycle | Does not schedule or adjudicate activity matches |
| `SingleEliminationBracket` | Deterministic seeding, byes, immutable match slots, winner advancement, and optional result identity/timestamp/evidence-reference provenance | Does not verify match evidence, schedule matches, or coordinate live sessions |
| `CompetitionLadder` | Immutable Elo-style ratings and standings from ordered, host-adjudicated results; retains result IDs and evidence references | Does not verify evidence, schedule challenges, persist history, or authorize corrections |
| `RoundRobinSchedule` | Deterministic circle-method pairings, odd-field byes, immutable result provenance, and caller-configurable decimal scoring/aggregate tie-break policy (default 3/1/0) | Does not allocate dates/venues, validate activity evidence, implement activity-specific tie-break metrics, or persist schedules |
| `ProductionRecipe` / `ProductionInventory` | Immutable resource recipes and process-local, atomic inventory execution with operation-ID replay protection and resource provenance | No durable inventory, distributed coordination, scheduling, worker/machine assignment, variable-yield process, or physical measurement verification |

The production contract is documented in [Production API](API/Production.md), with [UML neighborhood](UML/ProductionUML.md) and [invariant tests](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/tests/TheSingularityWorkshop.Economy.Tests/ProductionTests.cs). It records declared resource flows in an in-memory simulation; it is not a durable manufacturing or scheduling service.

The project-finance vocabulary and first process-local coordinator are documented in [ProjectFinance.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/ProjectFinance.cs), with [API reference](API/ProjectFinance.md), [UML neighborhood](UML/ProjectFinanceUML.md), and [invariant tests](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/tests/TheSingularityWorkshop.Economy.Tests/ProjectFinanceTests.cs). It records domain facts; it is not yet a complete project-finance execution engine.

See the implementations in [SimulationPurchaseBook.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/SimulationPurchaseBook.cs), [SimulationLedger.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/SimulationLedger.cs), [Commerce.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/Commerce.cs), [EconomyShop.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/EconomyShop.cs), [CreatorShopCatalogEditor.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/CreatorShopCatalogEditor.cs), [CreatorShopCatalog.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/CreatorShopCatalog.cs), [CurrencyModelDefinition.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/CurrencyModelDefinition.cs), [CurrencyModelRuntime.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/CurrencyModelRuntime.cs), [Money.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/Money.cs), [Transfer.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/Transfer.cs), [EconomyAccount.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/EconomyAccount.cs), [FeePolicy.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/FeePolicy.cs), [FinancialProvider.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/FinancialProvider.cs), [EconomicExecutionResult.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/EconomicExecutionResult.cs), and [AccessLedger.cs](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/src/TheSingularityWorkshop.Economy/AccessLedger.cs).

## The four words we must not collapse

A safe design keeps these meanings distinct:

1. **Offer** — what a seller makes available, under stated terms.
2. **Intent** — what a participant requests or agrees should happen.
3. **Execution** — an adapter or simulation attempts the requested operation.
4. **Outcome / record** — what the system can substantiate after execution and reconciliation.

Creating a `CommerceItem`, `MarketplaceOffer`, or `EconomyTransfer` must never imply that a buyer has paid, that a seller has been paid, that stock was reserved, or that a provider accepted the operation.

A provider response saying “accepted” is not automatically “settled.” A network timeout is not proof of failure: the provider may have completed the operation while the response was lost. That is why real execution needs stable operation identity, idempotency, explicit states, and reconciliation rather than a method that simply returns the original intent.

## Simulation is a first-class execution environment

A simulated economy should be useful without accounts at a bank, payment credentials, network access, or a real-money provider.

An Experience should be able to define its own:
- currencies or value units, such as fictional `GLD`;
- rules for earning, spending, gifting, trading, or rewarding;
- shop inventory and price changes;
- limits, taxes, fees, crafting costs, or scarcity;
- deterministic test scenarios and resettable world state.

These rules belong to the Experience or its chosen economic policy, not to hard-coded assumptions in the shared core. The shared package supplies interoperable concepts; it should not dictate the economy of every game or marketplace.

The process-local `SimulationLedger` is an initial simulated custody primitive, not a complete simulation adapter. Its currency identity and journal entries remain distinct from the external-provider observation contract. Future adapters must explicitly identify their environment and must not masquerade as real-provider results. Tests should verify that simulated balances and completion never imply real payment.

## Real-money readiness is a separate capability, not a global switch

Do not make “Economy enabled” mean “real money enabled.” Adding the package to an Experience should be safe for a purely fictional shop.

A future integration should require deliberate configuration of a specific provider and permitted capabilities. A provider connection should not silently grant authority to initiate every possible operation. The Experience and its operator need to decide which actions are allowed, for whom, in what environment, and with what limits.

Before any real provider adapter is described as ready, its contract and tests need to address at least:

- **Operation identity and idempotency:** retries must not create duplicate charges or payouts.
- **Outcome states:** distinguish created, submitted, pending, succeeded, failed, cancelled, expired, and reversed where relevant; provider-specific states may need mapping without losing source detail.
- **External references:** preserve provider operation IDs and correlation IDs without treating them as secrets.
- **Asynchronous events:** validate provider webhooks/events, handle duplicate and out-of-order delivery, and reconcile against provider records.
- **Refunds, disputes, chargebacks, and reversals:** represent later changes instead of rewriting history as if the first result never happened.
- **Amounts and rounding:** define precision, minor units, rounding policy, and provider constraints explicitly. A generic decimal alone is not enough to encode every provider's rules.
- **Authorization and consent:** keep account connection, permission to read, permission to initiate, and permission to pay out distinct.
- **Secrets and personal data:** credentials belong in a secure integration boundary, never in domain objects, manifests, examples, or source control.
- **Auditability:** distinguish a request, provider response, verified event, and reconciled record.
- **Operational safeguards:** sandbox/live environment separation, limits, monitoring, incident handling, and professional review appropriate to the actual product and jurisdictions.

This is an engineering checklist, not a determination of legal, tax, licensing, or compliance requirements. Those must be assessed by qualified professionals and the selected providers before real operation.

## A sensible layering

Keep the shared domain provider-neutral and let Experiences compose capabilities around it.

| Layer | Owns | Should not own |
|---|---|---|
| Economic vocabulary | IDs, amounts, offers, intent types, domain constraints | UI, provider credentials, HTTP calls |
| Experience policy | Game rules, shop rules, access policy, allowed actions | Hidden global assumptions about every Experience |
| Simulation adapter | Deterministic simulated execution and simulation records | Claims about real payment |
| Provider adapter | Provider-specific requests, authentication, external IDs, event mapping | Redefinition of shared domain vocabulary |
| Transaction orchestration | Idempotency, lifecycle, retries, outcome mapping, reconciliation coordination | Treating an unverified response as final settlement |
| Experience presentation | Storefront, cart, inventory visuals, checkout flow | Claiming an operation succeeded without authoritative outcome |

The architecture can evolve incrementally. It does not require adding every layer to the alpha package immediately. In particular, keep provider SDKs out of the core dependency graph.

## Suggested implementation sequence

The domain vocabulary and first result value contract now exist. The remaining steps are proposed work, not existing capabilities.

1. **Lock down the domain vocabulary.** Continue documenting what each current type guarantees and what it deliberately does not guarantee. Keep tests focused on those invariants.
2. **Define the lifecycle and idempotency boundary.** Decide who creates operation IDs, who owns retry safety, and how uncertain outcomes are recovered. The current result's operation ID is descriptive; it does not implement idempotency.
3. **Extend the simulation ledger.** The first process-local journal now exercises explicit issuance, transfer, retirement, typed currency isolation, insufficient-funds rejection, and idempotent retries. Add casino custody and wager operations only as separately tested domain transitions.
4. **Add durable records and reconciliation.** The current journal is in-memory and process-local. Define persistence, recovery, immutable corrections, and reconciliation before describing it as durable or operational.
5. **Add one sandbox provider adapter only after the lifecycle contract is stable.** Keep provider implementation in a separate package/repository boundary where practical. Use the provider's test environment and test credentials, not live money.
6. **Add operational and professional review before live use.** Security review, provider approval, jurisdiction-specific advice, monitoring, incident procedures, and explicit launch authorization remain outside what a domain library can certify.

## Example: one storefront, two execution environments

The same Experience-owned catalog can be rendered as a fantasy merchant or as a creator's storefront:

```text
Experience
  └─ Economy shop
      ├─ Owner: creator / guild / seller
      ├─ Item: "Iron Sword" or "Handmade Ceramic Cup"
      ├─ Price: 50 GLD or 35 USD
      └─ Offer
          ├─ Simulation policy → update simulated world records
          └─ Real provider policy → request a provider operation
                                  → verify outcome
                                  → reconcile records
```

The example describes the intended composition, not a current checkout API. An Experience owns its product details and presentation. Economy gives it shared economic vocabulary. The selected execution environment determines whether value is fictional or real, and the system must preserve that distinction in its records and user-facing language.

## Readiness statement

The repository is an exploratory alpha. Its current models are useful foundations for shared vocabulary, creator-defined shop composition, and provider-neutral design. They are **not yet a production commerce platform or real-money integration**.

The right goal is not to rush a payment SDK into the core. It is to make the boundary between economic meaning, execution, and verifiable outcome so clear that simulated economies remain lightweight and real-money integrations can be added deliberately without corrupting the shared model.
