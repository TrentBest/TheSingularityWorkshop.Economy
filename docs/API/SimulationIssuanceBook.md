# Simulation issuance API

**Status: implemented process-local issuance policy coordinator.** SimulationLedger remains the canonical balance and journal authority.

## Types

- SimulationIssuancePolicy: immutable policy identity/version, name, reason, destination account, currency, maximum per operation, optional cumulative maximum, and experimental marker.
- SimulationIssuanceBook: registers policies and issues value through SimulationLedger.Issue.
- SimulationIssuanceReceipt: policy-linked receipt containing policy identity/version, reason, amount, cumulative policy issuance, canonical ledger receipt, and replay state.

## Limits

MaximumPerOperation is always required and positive. MaximumTotalIssuance is also a required constructor argument:
- A positive value establishes a cumulative policy cap.
- Passing null explicitly declares an unbounded lifetime issuance policy.

An unbounded policy remains bounded per operation. For example, an experimental ATM can issue up to a configured amount per accepted operation without imposing a lifetime cap. This is intentional simulation issuance, not a bank deposit account or external financial rail.

## Idempotency and atomicity

Each issuance uses a caller-supplied operation ID. Exact retries replay the policy-linked receipt and do not increment the policy total or ledger balance twice. Reusing an operation ID for a different policy/version/amount/currency is rejected.

Policy validation and the canonical ledger issuance run under the book lock. A rejected policy request does not call the ledger. The book and policy totals are process-local and volatile; this is not durable crash recovery or distributed issuance coordination.

## Example

A laboratory ATM can register an experimental policy with:
- a stable policy ID and version;
- a reason such as an authorized laboratory simulation faucet;
- the destination visitor/experiment account;
- the relevant fictional currency;
- a maximum amount per operation;
- null for an intentionally unbounded lifetime maximum.

The host still owns the physical ATM, interaction, scene placement, and whether a visitor can use it.
