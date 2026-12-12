# Market economy scenario API

`MarketEconomyScenario` is a deterministic, closed reference composition over the canonical `SimulationLedger`. It demonstrates a small fictional multi-institution cash economy; it is not a configurable market engine or a financial service.

## Public surface

- `MarketEconomyAccountRole` identifies the six scenario accounts: central-bank treasury, commercial-bank clearing, commercial-bank reserves, employer treasury, household deposit, and merchant treasury.
- `MarketEconomyEventKind` classifies the seven ordered operations: issuance, business capitalization, household endowment, wage clearing acceptance, wage settlement, bank fee, and purchase settlement.
- `MarketEconomyScenarioEvent` records one operation identity, kind, simulated amount, fixed timestamp, and the corresponding `SimulationLedgerReceipt`.
- `MarketEconomyScenarioResult` returns the typed currency, read-only account-balance projection, read-only event sequence, and explicitly issued total.
- `MarketEconomyScenario.Run()` executes the fixed reference scenario and returns a fresh result.

There are no input parameters, runtime providers, host callbacks, external data feeds, or caller-selected policy settings. Stable account, owner, currency, and operation identities plus a fixed virtual timestamp make independent runs reproducible.

## Execution contract

1. Register six accounts in one `SimulationLedger`, each owned by a stable fictional entity and denominated in one `SimulatedCurrency`.
2. Issue 10,000 Market Simulation Units to the central-bank treasury.
3. Capitalize the employer and endow the household from that treasury.
4. Represent wage clearing acceptance and final household credit as two distinct ledger transfers with separate operation identities.
5. Post the employer's bank fee to the commercial-bank reserves account.
6. Settle the household purchase to the merchant.
7. Read all final balances back from `SimulationLedger.GetBalance`; do not maintain a second balance store.

The returned balance dictionary is wrapped in a read-only collection and the event list is returned as a read-only array. Every event retains its ledger receipt, including the receipt operation identity.

## Invariants and evidence

- Final balances sum to the explicitly issued 10,000 units.
- The six expected balances are asserted by the scenario evidence generator and the .NET test suite.
- Seven events have unique, stable operation IDs and matching ledger receipt IDs.
- Wage clearing acceptance is distinct from final settlement.
- Independent runs produce the same currency, balances, event sequence, timestamps, and receipts.

The CI evidence generator writes a revision-stamped JSON projection for the Exchange Hall Observatory. The browser instrument reads that evidence; it does not execute this C# scenario or become an authority for balances.

## Dependencies and ownership

`MarketEconomyScenario` composes `SimulatedCurrency`, `SimulatedAmount`, `SimulationAccount`, `EconomyEntityId`, `SimulationLedger`, and `SimulationLedgerReceipt`. The ledger remains the sole cash-journal authority. The scenario owns only the deterministic reference composition and its role/event vocabulary.

## Explicit limitations

This is a closed, process-local scenario. It does not implement a real central bank or commercial bank, assets/liabilities or balance sheets, deposit creation, monetary policy, lending, underwriting, securities, share ownership, an order book, price discovery, external payments, durable persistence, distributed transactions, or real-money settlement. It must not be described as a completed banking or stock-exchange domain.

## Source and tests

- [Scenario implementation](../../src/TheSingularityWorkshop.Economy/MarketEconomyScenario.cs)
- [Ledger implementation](../../src/TheSingularityWorkshop.Economy/SimulationLedger.cs)
- [Scenario tests](../../tests/TheSingularityWorkshop.Economy.Tests/MarketEconomyScenarioTests.cs)
- [Deterministic evidence generator](../../tools/MarketEconomyScenario/Program.cs)
- [Scenario overview and expected balances](../MARKET_ECONOMY_SCENARIO.md)
- [UML and event flow](../UML/MarketEconomyScenarioUML.md)
- [Market Economy Observatory](../market-economy/)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
