# Informal and shadow-market domain slice

This document records the first data contract for informal and shadow-market networks. It is deliberately not a second ledger.

## Two initial archetypes

- **Community exchange** — residents and mutual-aid groups publish offers for barter, favors, labor, repair, and reciprocal help. An obligation can exist without any currency changing hands.
- **Shadow market** — fictional brokers, buyers, suppliers, and legitimate fronts participate in discreet or contested exchanges. Provenance, rumor, exposure, and dispute are explicit data rather than assumed facts.

The initial C# contract is `InformalMarketNetwork`. It snapshots participants, offers, non-currency obligations, and evidence. Stable IDs connect those records. The aggregate rejects duplicate identities and references to participants that do not exist in the network.

## Important distinctions

- `MarketVisibility` describes presentation/discovery only. It is **not** authorization, authentication, secrecy, or a security boundary.
- `MarketEvidenceStatus` keeps rumor, reported claims, corroboration, and verified evidence distinct.
- `MarketExposureLevel` describes fictional world risk, not a real-world risk score.
- `MarketObligation` represents non-currency reciprocity. If an exchange uses fictional currency, settlement and receipts remain owned by `SimulationLedger`; this model must not maintain balances.
- City owns geography, civic response, and placement. Economy owns economic identities and obligations. SURPS owns sourcebook ontology and play procedures. StoryBuilder owns continuity. Hosts own identity, authorization, persistence, and execution.

All examples are fictional. No real-money rails, redemption, cash-out, or real-world criminal facilitation are supported. Restricted visibility does not grant or imply access.

## Maturity

The contract is an experimental domain model. It does not yet provide persistence, matching, settlement orchestration, NPC behavior, or a deployed City scene. Those must be built and tested in their owning layers.
