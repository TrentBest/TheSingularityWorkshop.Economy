# Institution offering catalog API

## Purpose

`InstitutionOfferingCatalog` is a host- and renderer-neutral, data-only projection of Economy-owned institutions and venues. It gives a consumer such as Singularity City stable semantic offerings to discover without making City depend on Economy presentation, authentication, or runtime internals.

It does **not** describe a physical building, claim that a capability is host-executable, or authorize an economic operation.

## Core types

- `InstitutionOfferingId` — normalized stable semantic identity.
- `InstitutionOffering` — revisioned offering name, kind, maturity, source provenance, capability references, supported economic interaction intents, and authorization prerequisites.
- `InstitutionOfferingProvenance` — HTTPS source repository, source artifact path, and exact source revision.
- `InstitutionEconomicCapability` — a stable `CapabilityId`, its declared maturity, and evidence explaining the maturity.
- `InstitutionOfferingCatalog` — immutable snapshot, duplicate-identity rejection, deterministic identity ordering, and lookup.
- `InstitutionOfferingProvenance.SourceRevision` — normalized immutable Git commit SHA (40 hexadecimal characters); mutable branch names such as `development` are rejected.
- `EconomyInstitutionOfferings.CreateWorkshopDistrict()` — the six source-backed reference offerings for the Exchange, Casino, Bank, Market Hall, SURPS Shop, and Personal Gold Vaults.

## Example

```csharp
using TheSingularityWorkshop.Economy;

var offerings = EconomyInstitutionOfferings.CreateWorkshopDistrict();

if (offerings.TryGet(
        new InstitutionOfferingId("institution.casino"),
        out var casino))
{
    foreach (var capability in casino!.Capabilities)
    {
        Console.WriteLine($"{capability.CapabilityId}: {capability.Maturity}");
    }
}
```

The consumer may use the offering identity to place one or more City-owned building instances. The offering itself contains no parcel, footprint, entrance, geometry, staffing, schedule, inventory, price, account balance, or world-space placement data.

## Current reference maturity

| Offering | Maturity | Advertised intents | Important boundary |
|---|---|---|---|
| Singularity Exchange | Specified | Inspect offering | Exchange order book and trade settlement are not implemented by this projection. |
| Singularity Casino | Experimental | Inspect, play without wager, place simulated wager | Wager custody and blackjack foundations exist; this does not claim every game is wired end-to-end. |
| Singularity Bank | Experimental | Inspect, inspect account metadata | Deposit metadata and fixed-term loan models are not a complete bank lifecycle. |
| Market Hall | Specified | Inspect, browse catalog | Catalog and simulated purchase primitives do not imply fulfillment or a hosted marketplace. |
| SURPS Shop | Specified | Inspect, browse catalog | Economy exposes catalog semantics; SURPS owns rulebook identity and behavior. |
| Personal Gold Vaults | Specified | Inspect offering | Inspection only. Private entry and treasure custody are not advertised as implemented. |

Maturity describes the economic offering evidence, not the readiness of a City building, renderer, host, or deployment.

## Personal vault authorization

The Personal Gold Vault offering requires all of:

- An authenticated host principal.
- A trusted stable Profile identity.
- Host authorization for each protected operation.
- Durable host persistence.

A `ProfileId` is an identity reference, never an access credential. Economy does not authenticate visitors, authorize callers, or persist vault state. The current offering is inspection-only and must not be used as a private vault endpoint.

## Design constraints

- Stable offering identity is independent from any number of City building instances.
- Capability references describe economic ownership and maturity; they do not activate code.
- Supported intents are limited to those supported by current Economy contracts.
- Source provenance is explicit and revisioned.
- Provenance revisions are immutable commit SHAs, never branch labels; consumers can pin and audit the exact source state.
- No physical dimensions or architectural assumptions are fabricated.
- No City shadow ledger is permitted; economic operations continue through Economy's canonical ledger and receipts.
- All balances and transactions remain fictional and non-redeemable.

## Verification

The contract and reference catalog are covered by `InstitutionOfferingCatalogTests`. CI must pass on the exact commit before treating the implementation as verified.

## Versioned consumer export

City and other consumers should read the detached v1 export rather than deserialize Economy domain objects.

- Wire contract: `InstitutionOfferingCatalogExport`.
- Schema: [`schemas/institution-offerings.v1.schema.json`](../../schemas/institution-offerings.v1.schema.json).
- Canonical export snapshot: [`exports/institution-offerings.v1.json`](../../exports/institution-offerings.v1.json), pinned to the exact exporter/catalog commit in `providerRevision` and checked byte-for-byte against `ToJson()` in tests.
- `schemaVersion` is exactly `1`; consumers must reject unknown versions.
- `providerRevision` is the exact immutable commit that produced the export. The exporter supplies it because a Git commit cannot embed its own SHA without a self-reference.
- Each offering retains its own source-artifact provenance and pinned `sourceRevision`; that evidence revision is distinct from the export-producing commit.
- IDs and capability IDs are stable strings. Enum values and property names use camel case.
- Offerings, capabilities, supported intents, and authorization requirements are emitted in deterministic order.
- The export contains no balances, account identifiers, inventory, physical placement, visitor identity, or executable behavior.

Example:

```csharp
var catalog = EconomyInstitutionOfferings.CreateWorkshopDistrict();
var export = InstitutionOfferingCatalogExport.Create(catalog, providerCommitSha);
var json = export.ToJson();
```

The caller must pass the exact 40-character commit SHA corresponding to the source snapshot used to create the export. A mutable branch label is rejected.
