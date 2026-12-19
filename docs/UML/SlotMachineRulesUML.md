# Slot machine rules UML

```mermaid
classDiagram
    class SlotMachineDefinition {
      +Guid Id
      +string Version
      +SimulatedCurrency Currency
      +IReadOnlyList Symbols
      +IReadOnlyDictionary PairGrossMultipliers
      +IReadOnlyDictionary ThreeOfAKindGrossMultipliers
      +decimal? GuaranteedGrossMultiplier
    }
    class ISlotMachineRandomSource {
      <<interface>>
      +Next(minimumInclusive, maximumExclusive) int
    }
    class SlotMachineEngine {
      -SlotMachineDefinition definition
      -ISlotMachineRandomSource random
      +Spin(spinId, stake) SlotMachineDecision
    }
    class SlotMachineRules {
      <<static>>
      +Resolve(definition, spinId, stake, resolvedSymbols) SlotMachineDecision
    }
    class SlotMachineDecision {
      +Guid SpinId
      +Guid ActivityId
      +string RuleVersion
      +IReadOnlyList Symbols
      +SlotMachineOutcomeKind Outcome
      +SimulatedAmount Stake
      +SimulatedAmount GrossPayout
      +decimal GrossPayoutMultiplier
      +decimal NetChange
    }
    SlotMachineEngine --> SlotMachineDefinition
    SlotMachineEngine --> ISlotMachineRandomSource
    SlotMachineEngine --> SlotMachineRules
    SlotMachineRules --> SlotMachineDefinition
    SlotMachineRules --> SlotMachineDecision
```

## Flow

```mermaid
flowchart TD
    A[Host requests spin] --> B[Injected random source selects three symbols]
    B --> C[Pure SlotMachineRules evaluation]
    C --> D[Immutable decision with gross payout and net change]
    D --> E[Host presents animation]
    D --> F[Optional wager settlement through CasinoWagerBook]
    D --> G[Explicit issuance policy only if value is created]
```

The engine does not own host animation or economic settlement.
