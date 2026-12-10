## Goal

Expand Economy from commerce and project-finance primitives into a composable, simulation-first model of institutional and personal economic life: banking, credit, investment, company formation and ownership, corporate groups, and inspectable financial records.

This is a domain roadmap, not a claim that Economy is a bank, broker, registrar, accounting service, or production financial platform. The current API now includes narrow simulated deposit-account metadata, a deterministic fixed-term amortization calculator, and a process-local fixed-term loan book that links disbursement and scheduled principal/interest repayments to canonical cash-ledger receipts. It does not yet provide a complete banking model, underwriting, variable/arrears/default lifecycle, durable financial records, securities/portfolio, or company-registry domain. `IFinancialProvider` remains an early provider connection/execution seam, not a bank model. `SimulationLedger` is process-local fictional-currency custody, and `ProjectFinanceBook` coordinates project records but does not create loan liabilities or verify live receipts.

Design guide: [Banking, Investment, and Corporate Economies](https://github.com/TrentBest/TheSingularityWorkshop.Economy/blob/development/docs/BANKING_INVESTMENT_AND_CORPORATE_ECONOMY.md).

## Current implementation checkpoint

- [Bank deposit-account metadata](API/BankDepositAccounts.md) references one canonical `SimulationLedger` account without duplicating cash.
- [Fixed-term loan schedule](API/FixedTermLoanSchedule.md) calculates deterministic monthly principal/interest obligations.
- [Fixed-term loan book](API/FixedTermLoanBook.md) records a volatile principal-obligation projection, disburses proceeds through `SimulationLedger.Transfer`, and allocates scheduled principal/interest repayment through one balanced `SimulationLedger.Post`.
- [Fixed-term loan statement](API/FixedTermLoanStatement.md) derives an inclusive UTC-date period and as-of projection from disbursement/payment receipts; it is not persisted and does not claim durable completeness.
- These slices remain fictional, process-local, and incomplete; the broader banking and credit roadmap below remains aspirational.

## Domain scope

### Banking and credit
- Institutional identity, branches/channels, customers/members, account ownership, authorized signers, mandates, and account status.
- Deposit and withdrawal instructions, internal transfers, holds, reservations, fees, interest policies, statements, and reconciliation against the simulation journal.
- Loan products and configurable eligibility/underwriting policies; applications, offers, acceptance, disbursement, principal liability, rate assumptions, fees, amortization schedules, repayments, arrears, delinquency, default, restructuring, collateral/guarantees, and payoff.
- Explicit distinction between cash movement, balance-sheet liability, interest expense/income, commitment, available credit, and credit decision.
- Simulation-only execution by default. No provider credentials, live deposits, real lending, credit-bureau access, or claims of regulated readiness.

### Investment and capital markets
- Issuers, legal/economic securities, share classes, issued/authorized/outstanding shares, ownership positions, and cap tables.
- Investor accounts, portfolios, orders, fills, cancellations, settlement, dividends/distributions, splits, corporate actions, valuation snapshots, and performance attribution.
- Extend the existing proposed stock-exchange playground with deterministic matching, auditable cash and security legs, and clear separation of quotes, trades, holdings, and valuations.
- Model bonds/debt instruments and funds only as separately scoped capabilities with explicit assumptions; never imply guaranteed returns or real investment advice.

### Companies and corporate structures
- Formation/incorporation as a scenario event with jurisdiction/rule-set supplied by the Experience; registration, names, purpose, status, officers/directors, registered agents, filings, annual events, dissolution, and reinstatement.
- Ownership interests, share issuance/transfers, beneficial-owner declarations, parent/subsidiary relationships, control, related parties, and versioned cap tables.
- Shell/holding companies may be represented as ordinary legal-entity structures with limited operations, layered ownership, nominees, and opaque or undisclosed beneficial ownership **as simulated facts or allegations**. The model must support both legitimate structures and suspicious patterns without labelling every holding company as criminal.
- The Experience controls whether a player may form, control, investigate, subpoena, or access records. Economy records the modeled facts and provenance; it does not confer legal authority or jurisdictional validity.

### Financial records as evidence
- Statements, transaction histories, loan files, account-opening records, corporate filings, ownership registers, invoices, and audit extracts are generated from canonical source events/snapshots—not manually typed display counters.
- Each record carries stable identity, subject/account/entity, reporting period or as-of time, source revision, generation time, provenance references, and explicit completeness/coverage.
- Preserve event time vs recording time, corrections/reversals, missing periods, pending items, and redaction/access history.
- A detective's clue can be a derived observation: e.g. a payment from a shell entity to a victim, a loan secured by a property shortly before a murder, or a beneficial-owner link hidden behind subsidiaries. The investigator's deduction and progression remain Experience-owned; the record itself must be reproducible from the economic facts.
- Access is permissioned by the host/Experience. Record access should itself be auditable where the scenario requires it.

### City-scale population
- Support many households, businesses, institutions, accounts, and relationships without requiring every entity to run an expensive bespoke loop.
- Separate canonical economic events from derived projections (balances, statements, portfolios, credit status, city dashboards).
- Define deterministic simulation ticks, batch/aggregate policies, lazy materialization, snapshots, and bounded history/retention as host-selectable strategies.
- Do not put city simulation, NPC cognition, persistence, scheduling, or rendering into the Economy package. Economy supplies contracts and deterministic domain transitions; the city host schedules and scales them.

## Architectural invariants

1. One typed fictional-currency identity and a single authoritative simulated cash journal per simulation boundary; no parallel wallet counters.
2. Loans create liabilities and repayment obligations. Loan proceeds are not income; principal repayment is not an expense; interest and fees are separate recognized components.
3. Ownership, control, custody, authorization, and beneficial ownership are distinct relationships.
4. Company registration does not imply a bank account, operating activity, legal validity in the real world, or authority to transact.
5. Securities are not cash. A trade has independently auditable cash and asset legs; portfolio value is a valuation observation, not a balance.
6. A commitment or approved credit limit is not cash received or available balance.
7. Statements are generated evidence with provenance and an as-of boundary; they are not mutable sources of truth.
8. Idempotency, atomicity, currency isolation, deterministic replay, and explicit correction/reversal semantics apply to every economic mutation.
9. Experience policy owns eligibility, authorization, law/jurisdiction, narrative consequences, and record access. Economy owns reusable economic semantics.
10. Fictional balances, securities, credit, and returns have no external denomination, redemption, or real-world value.

## Recommended implementation sequence

1. **Foundation audit:** map existing `SimulationLedger`, `ProjectFinanceBook`, identity, access-recording, and event provenance seams; specify journal posting and liability/accounting boundaries before adding overlapping account abstractions.
2. **Banking and credit expansion:** first slices now implement canonical-ledger deposit metadata, deterministic fixed-term schedules, ledger-linked loan origination and scheduled principal/interest repayment, and receipt-backed loan statement projections. Continue with institution branches/mandates and deposit lifecycle/statements, then add partial/early/late repayment, fee/accrual policy, payoff/default, corrections/reversals, durable statement coverage, and restart recovery as separately tested increments.
3. **Corporate registry:** form a fictional company, issue ownership interests, record transfers and beneficial-owner chains, and generate a filing/register extract. Test parent/subsidiary cycles, identity continuity, dilution, control, and historical as-of queries.
4. **Investment slice:** one fictional issuer/share class, deterministic limit-order matching, cash-and-share settlement, positions, corporate actions, and portfolio statements.
5. **Evidence scenario:** build a deterministic mystery case whose bank statement and corporate filing reveal a traceable relationship; verify clue source IDs and that changing source events changes the derived record.
6. **City scale:** run many institutions and households through a deterministic scenario harness; benchmark event throughput, projections, memory, and snapshot/replay behavior before choosing persistence or optimization strategy.

## Acceptance criteria

- API inventory and docs distinguish implemented code, tested behavior, design contracts, and future work.
- No duplicate balance system is introduced alongside `SimulationLedger`.
- Loan principal/liability and interest/fee accounting reconcile independently from cash movements.
- Corporate ownership chains and statements can be queried as-of a historical point with provenance.
- Financial records are generated from source events and can be reproduced byte-for-byte for deterministic fixtures.
- Experience authorization and access controls are never inferred from possession of an entity ID.
- Tests cover exact retries, conflicting idempotency keys, concurrency, overflow, invalid transitions, currency mismatch, reversals/corrections, and failed-operation no-side-effects.
- A city-scale deterministic fixture demonstrates population without coupling Economy to a renderer, WebPage, or game loop.
- No real-money execution, external banking, credit checks, securities brokerage, legal filings, real company creation, or deployment is included in this work.

## Non-goals

- Becoming a bank, lender, broker-dealer, corporate service provider, or accounting/tax authority.
- Connecting live financial institutions or executing real credit, investment, deposit, or withdrawal operations.
- Providing legal, tax, credit, investment, or compliance determinations.
- Building the mystery narrative, detective UI, NPC AI, or Singularity City renderer inside Economy.

## Coordination

- StoryBuilder owns the shared narrative destination and continuity; Economy owns source-backed economic records and its Exchange Hall visitor experience.
- Singularity City owns population scheduling, NPC behavior, spatial placement, and player-facing interactions.
- ConstructorBots and other consumers own game-specific authorization, physical inventory, logistics, and fulfilment.
- Any real-world financial capability remains separately gated behind explicit authorization, an established operating entity, qualified professional review, security controls, and provider approval.
