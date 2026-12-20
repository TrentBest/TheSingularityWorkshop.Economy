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
