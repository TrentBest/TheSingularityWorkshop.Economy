# Core economic primitives — API and contract

## 01 — What

This page documents the foundational vocabulary that surrounds the richer domain subsystems: participant identity, account identity, monetary values, transfer intent, fee calculation, execution observations, provider boundaries, and access-event recording.

These types deliberately describe domain facts and boundaries. They do not collectively form a payment processor, bank ledger, identity service, or durable audit platform.

## 02 — Type inventory

| Type | Responsibility | What it does not do |
|---|---|---|
| `EconomyEntityId` / `EconomyEntityKind` | Identify a participant and classify its broad kind | Store a participant profile, permissions, or legal identity |
| `EconomyAccount` | Bind a new account identity to an owner and normalized three-letter currency code | Hold funds, calculate balances, or post transactions |
| `Money` | Represent a decimal amount paired with a normalized three-character currency/unit code | Validate against an ISO registry, convert currencies, enforce precision, or store balances |
| `TransferKind` / `EconomyTransfer` | Describe a non-negative, same-currency intended movement between two account identities | Execute, authorize, reserve, settle, or prove a movement |
| `FeePolicy` | Calculate a platform-share amount from a gross `Money` amount | Collect the fee, split a settlement, apply rounding policy, or post journal entries |
| `EconomicExecutionEnvironment` / `EconomicExecutionStatus` / `EconomicExecutionResult` | Record a caller-reported observation associated with an operation and transfer intent | Execute the operation, verify the reporter, enforce idempotency, reconcile, or establish settlement |
| `FinancialProviderId` / `ExternalFinancialConnection` / `IFinancialProvider` | Identify an adapter/provider boundary and a returned external account reference | Supply an actual provider implementation, secure credential storage, or a reliable settlement protocol |
| `EconomyAccessKind` / `EconomyAccessRecord` / `IEconomyAccessRecorder` | Describe an owner/observer access event and the recording seam | Persist events, authenticate observers, enforce authorization, or provide tamper-evident audit storage |

## 03 — Value and identity semantics

### Participant and account identities

`EconomyEntityId.New()` generates a GUID-backed identity. The record struct itself can also be constructed directly, including with an empty GUID; domain constructors that require a real participant validate that invariant themselves.

`EconomyAccount` generates its own account GUID and retains the supplied owner identity. It normalizes its currency through `Money`, which trims whitespace and uppercases the code. The account is an identity boundary only. It has no balance property and is not connected to `SimulationLedger` automatically.

### Money

`Money` uses `decimal` and requires a non-empty currency string whose trimmed, upper-case representation is exactly three characters. Addition and subtraction require matching normalized currency codes. Multiplication preserves the code.

The three-character check is syntactic, not a currency registry. The type does not define decimal precision, exchange rates, rounding, tax treatment, or whether a code represents a real or fictional unit. Negative values can be represented by `Money`; operations that require a non-negative amount validate that constraint at their own boundary.

The newer `SimulatedCurrencyId` / `SimulatedAmount` model in [SimulationLedger](SimulationLedger.md) is intentionally distinct: it provides typed fictional-currency identity and configured precision rather than treating a display code as a globally unique currency identity.

## 04 — Intent is not execution

`EconomyTransfer` is an immutable intent record. Its constructor requires non-null source and destination accounts, a non-negative amount, and exact currency-code agreement across both accounts and the amount. It records a caller-supplied transfer ID, classification, optional reference, and optional creation time. `Timestamp` is the effective timestamp: the supplied time or UTC now when omitted. The nullable `CreatedAt` property preserves whether the caller supplied a time.

Creating a transfer does not move value. The repository's `SimulationLedger` is a separate, explicit in-process journal for typed simulated currency; it does not silently reinterpret or settle this legacy `Money`-based intent type.

`EconomicExecutionResult` records an observation for a non-empty operation ID and transfer ID. It validates enum values, normalizes a blank external reference to null, and retains the observation timestamp. Status values distinguish accepted, pending, completed, failed, cancelled, expired, unknown, and reversed. In particular, accepted/pending are not completion, and a reported completed status is not independent proof of provider settlement, reconciliation, or legal finality.

## 05 — Fees, providers, and access events

`FeePolicy` accepts a platform share from zero through one inclusive and multiplies a supplied gross amount by that share. It does not round the result or allocate the remainder. The caller owns any currency-specific precision and settlement policy.

`IFinancialProvider` is currently an early adapter seam. `ConnectAsync` returns an `ExternalFinancialConnection`; `ExecuteAsync` currently returns an `EconomyTransfer`, not an `EconomicExecutionResult`. Therefore this interface alone cannot express a trustworthy provider outcome. There is no concrete live financial provider in this contract, and no credential, webhook verification, retry, idempotency, reconciliation, or settlement protocol is supplied by these types.

`IEconomyAccessRecorder` is a recording interface only. The current repository defines the access record and event categories but does not provide a durable recorder or an authorization engine. A consumer must not treat the existence of an access record as proof that the access was permitted.

## 06 — Tests and evidence

- [Foundational economy tests](../../tests/TheSingularityWorkshop.Economy.Tests/EconomyTests.cs) exercise mixed-currency rejection, fee calculation, transfer intent validation, timestamps, provider-boundary identity, and shop composition.
- [Commerce integrity tests](../../tests/TheSingularityWorkshop.Economy.Tests/CommerceIntegrityTests.cs) exercise product and marketplace-offer identity/validation.
- [Execution observation tests](../../tests/TheSingularityWorkshop.Economy.Tests/EconomicExecutionResultTests.cs) exercise identifiers, enum validation, external-reference normalization, and the distinction between pending/unknown and completed.
- [SimulationLedger API](SimulationLedger.md) documents the separate typed fictional-currency journal and its process-local guarantees.

## 07 — Maturity boundary

These primitives are useful domain vocabulary, not an end-to-end financial execution stack. A future provider-backed implementation needs an explicit operation lifecycle, provider request/response mapping, authentication and credential handling, idempotency, signed webhook verification, reconciliation, failure recovery, and durable audit records. Those capabilities must be implemented and tested before the architecture or Pages experience presents them as available.
