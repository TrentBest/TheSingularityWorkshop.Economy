# Currency model definition and runtime API

## 01 — What

The currency-model surface composes explicit policy choices around an existing SimulatedCurrency identity and applies selected operations through SimulationLedger.

Public declarations:
- CurrencyModelAspect — Issuance, EarningSources, Sinks, PeerTransfers, and Expiry.
- CurrencyModelIssue — a validation code/message.
- CurrencyModelDefinition — versioned, immutable configuration for a fictional currency.
- CurrencyModelEventKind and CurrencyModelEvent — returned evidence describing an issued, transferred, or retired operation.
- CurrencyModelRuntime — validates the model and delegates balance-changing work to the existing ledger.

## 02 — Why

Different simulated worlds need different currency rules. One may allow issuance by a treasury and earnings from jobs/quests; another may permit peer transfers but not new issuance. These choices should be inspectable and validated without embedding every Experience's policy in the ledger.

## 03 — How

### Define and validate a model

    var currency = new SimulatedCurrency(
        SimulatedCurrencyId.New(),
        "Simoleans",
        "§",
        decimalPlaces: 0);

    var definition = new CurrencyModelDefinition(
        modelId: "cartoon-town.simoleans",
        schemaVersion: 1,
        currency: currency,
        aspects: new[]
        {
            CurrencyModelAspect.Issuance,
            CurrencyModelAspect.EarningSources,
            CurrencyModelAspect.Sinks,
            CurrencyModelAspect.PeerTransfers
        },
        issuanceAuthority: "town-treasury",
        earningSources: new[] { "employment.wages", "quest.rewards" },
        sinks: new[] { "shops.purchases", "public-services.fees" });

    var issues = definition.Validate();
    if (issues.Count != 0)
        throw new InvalidOperationException("The currency model is incomplete.");

    var runtime = new CurrencyModelRuntime(definition, ledger);

The model validates its stable ID, positive schema version, selected enum values, unique aspects, unique bounded earning-source/sink identifiers, and expiry duration. Selecting Issuance requires an authority identifier; EarningSources requires at least one source; Sinks requires at least one sink; Expiry requires a positive day count. Supplying an expiry duration without selecting Expiry is also reported.

AllowsExternalRedemption is always false. A model definition is not a ledger and does not itself issue, transfer, redeem, or retire value.

### Execute selected operations

- Issue requires both Issuance and EarningSources. The supplied authority must exactly match the model's authority identifier, and the earning-source identifier must be in the declared list. It delegates to SimulationLedger.Issue.
- Retire requires Sinks and a declared sink identifier. It delegates to SimulationLedger.Retire.
- Transfer requires PeerTransfers. It delegates to SimulationLedger.Transfer.

Each successful call returns a CurrencyModelEvent containing the model ID, ledger operation ID, event kind, amount, occurrence time, optional policy identifier, and the authoritative SimulationLedgerReceipt.

The runtime does not create a second balance store. Ledger validation, atomic posting, account/currency checks, and operation-ID idempotency remain the ledger's responsibility.

## 04 — Boundaries

- These are fictional-currency policies only; external redemption is always disabled.
- Authority/source/sink strings are identifiers, not authentication credentials or proof of host authorization.
- The host/Experience remains responsible for authenticating the caller and deciding whether the caller may invoke an otherwise model-permitted operation.
- Expiry is currently a validated configuration aspect only. CurrencyModelRuntime does not schedule expiry, scan balances, retire expired funds, or enforce elapsed-time expiration.
- The runtime returns an event projection for each successful call; it does not persist a separate currency-model event journal.
- No real-money custody, bank, payment processor, exchange-rate service, or cash-out path is implemented.

## 05 — Evidence

- [Currency model definition source](../../src/TheSingularityWorkshop.Economy/CurrencyModelDefinition.cs)
- [Currency model runtime source](../../src/TheSingularityWorkshop.Economy/CurrencyModelRuntime.cs)
- [Definition validation tests](../../tests/TheSingularityWorkshop.Economy.Tests/CurrencyModelDefinitionTests.cs)
- [Runtime policy/ledger tests](../../tests/TheSingularityWorkshop.Economy.Tests/CurrencyModelRuntimeTests.cs)
- [SimulationLedger API](SimulationLedger.md)
- [Singularity currency and casino boundary](../SINGULARITY_CURRENCY_AND_CASINO.md)
