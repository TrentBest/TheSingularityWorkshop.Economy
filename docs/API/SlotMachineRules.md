# Slot machine rules API

**Status: implemented deterministic rule engine.** This API does not own scene presentation, visitor discovery, wager placement, or ledger settlement.

## Types

- SlotMachineDefinition: stable activity ID/version, typed simulated currency, symbol set, pair and three-of-a-kind gross payout tables, optional guaranteed gross multiplier.
- ISlotMachineRandomSource: injected source of reel indices.
- SystemSlotMachineRandomSource: platform random source; explicitly non-cryptographic.
- SlotMachineRules.Resolve: pure evaluation of three already-resolved symbols.
- SlotMachineEngine.Spin: obtains three reel indices through the injected random source and delegates to the pure rule evaluator.
- SlotMachineDecision: immutable outcome containing spin ID, activity ID, rule version, symbols, outcome kind, stake, gross payout, gross multiplier, and net change.

## Payout semantics

All multipliers are **gross payout** multiples and include any returned stake.

- 0x means no payout; the stake is lost.
- 1x means the stake is returned; net change is zero.
- 2x means the stake is returned plus winnings equal to the stake.
- 25x on a 2-unit stake returns 50 units, for a net gain of 48.

An optional guaranteed gross multiplier applies to every spin. A matching paytable entry can exceed that guarantee. The rule evaluator rounds the gross payout to the configured currency decimal places using MidpointRounding.AwayFromZero.

## Boundaries

The engine does not move value. A host must explicitly coordinate any wager through CasinoWagerBook and SimulationLedger. If a machine creates value rather than paying from a reserve, use a declared SimulationIssuancePolicy and SimulationIssuanceBook. Animation must display an already-resolved decision, never decide the outcome.

The random source is injected so tests can be deterministic. SystemSlotMachineRandomSource is not a cryptographic or externally audited randomness service.
