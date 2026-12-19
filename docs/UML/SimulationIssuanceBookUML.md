# Simulation issuance UML

```mermaid
classDiagram
    class SimulationIssuancePolicy {
      +Guid Id
      +string Version
      +string Name
      +string Reason
      +Guid DestinationAccountId
      +SimulatedCurrencyId CurrencyId
      +decimal MaximumPerOperation
      +decimal? MaximumTotalIssuance
      +bool AllowsUnboundedLifetimeIssuance
      +bool IsExperimental
    }
    class SimulationIssuanceBook {
      -SimulationLedger ledger
      +RegisterPolicy(policy)
      +Issue(operationId, policyId, amount, occurredAt) SimulationIssuanceReceipt
      +GetIssuedTotal(policyId) decimal
    }
    class SimulationIssuanceReceipt {
      +Guid PolicyId
      +string PolicyVersion
      +string PolicyName
      +string Reason
      +SimulatedAmount Amount
      +decimal CumulativePolicyIssuance
      +SimulationLedgerReceipt LedgerReceipt
      +bool IsReplay
    }
    SimulationIssuanceBook --> SimulationIssuancePolicy
    SimulationIssuanceBook --> SimulationLedger
    SimulationIssuanceBook --> SimulationIssuanceReceipt
    SimulationIssuanceReceipt --> SimulationLedgerReceipt
```

## Flow

```mermaid
flowchart TD
    A[Host requests issuance] --> B[Find registered policy]
    B --> C[Validate currency and per-operation cap]
    C --> D[Validate cumulative cap or explicit unbounded mode]
    D --> E[SimulationLedger.Issue]
    E --> F[Policy-linked immutable receipt]
    F --> G[Host may expose resulting value in its world]
```

The policy book records process-local policy provenance. SimulationLedger remains authoritative for balances and journal entries.
