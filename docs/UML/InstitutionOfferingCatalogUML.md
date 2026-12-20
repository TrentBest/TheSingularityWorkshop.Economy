# Institution offering catalog UML

```mermaid
classDiagram
    class InstitutionOfferingId {
        +string Value
    }
    class InstitutionOfferingCatalog {
        +IReadOnlyCollection~InstitutionOffering~ Offerings
        +TryGet(id, out offering) bool
    }
    class InstitutionOffering {
        +InstitutionOfferingId Id
        +int Revision
        +string Name
        +InstitutionOfferingKind Kind
        +InstitutionOfferingMaturity Maturity
        +InstitutionOfferingProvenance Provenance
        +IReadOnlyList~InstitutionEconomicCapability~ Capabilities
        +IReadOnlyList~InstitutionInteractionIntent~ SupportedIntents
        +IReadOnlyList~InstitutionAuthorizationRequirement~ AuthorizationRequirements
    }
    class InstitutionOfferingProvenance {
        +Uri SourceRepository
        +string SourceArtifact
        +string SourceRevision
    }
    class InstitutionEconomicCapability {
        +CapabilityId CapabilityId
        +CapabilityMaturity Maturity
        +string Evidence
    }

    class InstitutionOfferingCatalogExport {
        +int SchemaVersion
        +string Provider
        +string ProviderRevision
        +IReadOnlyList~InstitutionOfferingExport~ Offerings
        +Create(catalog, providerRevision) InstitutionOfferingCatalogExport
        +ToJson() string
    }
    class InstitutionOfferingExport {
        +string Id
        +int Revision
        +string Name
        +string Kind
        +string Maturity
        +InstitutionOfferingProvenanceExport Provenance
        +IReadOnlyList~InstitutionEconomicCapabilityExport~ Capabilities
        +IReadOnlyList~string~ SupportedIntents
        +IReadOnlyList~string~ AuthorizationRequirements
    }
    InstitutionOfferingCatalogExport "1" o-- "*" InstitutionOfferingExport : detached wire snapshot
    InstitutionOfferingCatalogExport ..> InstitutionOfferingCatalog : exports

    class EconomyInstitutionOfferings {
        +CreateWorkshopDistrict() InstitutionOfferingCatalog
    }
    InstitutionOfferingCatalog "1" o-- "*" InstitutionOffering
    InstitutionOffering --> InstitutionOfferingId
    InstitutionOffering --> InstitutionOfferingProvenance
    InstitutionOffering "1" o-- "*" InstitutionEconomicCapability
    EconomyInstitutionOfferings ..> InstitutionOfferingCatalog : creates reference snapshot
```

## Ownership

- **Economy** defines the semantic offering, economic capability references, maturity, provenance, and authorization prerequisites.
- **Singularity City** owns parcels, physical building instances, footprints, entrances, circulation, and placement.
- **Experiences / host** own visitor identity, discovery, session state, authorization, and execution.
- **StoryBuilder** owns authored journey and narrative continuity.
- **Renderer / Visualize** own spatial manifestation.

The projection is descriptive data. It does not grant access, execute a capability, move value, or imply that a physical building exists.

## Consumer wire contract

The v1 JSON Schema lives at `schemas/institution-offerings.v1.schema.json`. The export is detached from the domain object model, uses camel-case property and enum tokens, and carries both the producing provider revision and each offering's historical evidence revision. Consumers must reject unsupported schema versions.
