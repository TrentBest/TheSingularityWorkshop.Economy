namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Source-backed reference offerings for the Economy district.
/// These are economic capability projections, not a claim that City buildings or host workflows exist.
/// </summary>
public static class EconomyInstitutionOfferings
{
    private static readonly Uri Repository =
        new("https://github.com/TrentBest/TheSingularityWorkshop.Economy");
    private const string EvidenceRevision = "b57e447aa8f9df270b149a1d7a3519fc27a0e900";

    /// <summary>Creates the six canonical institution offerings described by the Economy Pages contract.</summary>
    public static InstitutionOfferingCatalog CreateWorkshopDistrict()
    {
        var ledger = Capability("ledger.simulation", CapabilityMaturity.Stable,
            "SimulationLedger.cs — typed fictional balances, balanced postings, receipts; process-local only.");
        var cashier = Capability("casino.cashier", CapabilityMaturity.Experimental,
            "CasinoWagerBook.cs — process-local cashier transfers and wager custody/settlement.");
        var blackjack = Capability("casino.blackjack", CapabilityMaturity.Experimental,
            "BlackjackRules.cs and BlackjackSession.cs — deterministic rules and process-local sessions.");
        var bankMetadata = Capability("bank.deposit-metadata", CapabilityMaturity.Experimental,
            "BankDepositAccounts.cs — deposit relationship metadata, not a complete bank lifecycle.");
        var loans = Capability("bank.fixed-term-loans", CapabilityMaturity.Experimental,
            "FixedTermLoanBook.cs — simulated fixed-term loan models and schedules.");
        var catalog = Capability("commerce.shop-catalog", CapabilityMaturity.Experimental,
            "CreatorShopCatalog.cs — canonical shop/catalog identity and schema-v1 export/import.");
        var purchases = Capability("commerce.simulated-purchases", CapabilityMaturity.Experimental,
            "SimulationPurchaseBook.cs — process-local simulated purchase operations.");
        var vaultSpecification = Capability("vault.personal-custody", CapabilityMaturity.Concept,
            "docs/PAGES_EXPERIENCE.md and Economy #42 — private vault/custody is specified; implementation is not claimed.");

        return new InstitutionOfferingCatalog(new[]
        {
            Offering("institution.exchange", "Singularity Exchange", InstitutionOfferingKind.Exchange,
                InstitutionOfferingMaturity.Specified, "docs/PAGES_EXPERIENCE.md",
                new[] { ledger, Capability("market.exchange", CapabilityMaturity.Concept,
                    "Economy #20 — deterministic simulated exchange is tracked; order book and trade settlement are not claimed.") },
                new[] { InstitutionInteractionIntent.InspectOffering }),

            Offering("institution.casino", "Singularity Casino", InstitutionOfferingKind.Casino,
                InstitutionOfferingMaturity.Experimental, "CasinoWagerBook.cs",
                new[] { ledger, cashier, blackjack,
                    Capability("casino.slot-rules", CapabilityMaturity.Experimental,
                        "SlotMachineRules.cs — deterministic payout rules with injected randomness; no wager orchestration.") },
                new[]
                {
                    InstitutionInteractionIntent.InspectOffering,
                    InstitutionInteractionIntent.PlayWithoutWager,
                    InstitutionInteractionIntent.PlaceSimulatedWager
                }),

            Offering("institution.bank", "Singularity Bank", InstitutionOfferingKind.Bank,
                InstitutionOfferingMaturity.Experimental, "BankDepositAccounts.cs",
                new[] { ledger, bankMetadata, loans },
                new[]
                {
                    InstitutionInteractionIntent.InspectOffering,
                    InstitutionInteractionIntent.InspectAccountMetadata
                }),

            Offering("institution.market-hall", "Market Hall", InstitutionOfferingKind.MarketHall,
                InstitutionOfferingMaturity.Specified, "docs/CREATOR_SHOP_CATALOG_CONTRACT.md",
                new[] { ledger, catalog, purchases },
                new[] { InstitutionInteractionIntent.InspectOffering, InstitutionInteractionIntent.BrowseCatalog }),

            Offering("institution.surps-shop", "SURPS Shop", InstitutionOfferingKind.TabletopShop,
                InstitutionOfferingMaturity.Specified, "docs/PAGES_EXPERIENCE.md",
                new[] { catalog, purchases,
                    Capability("surps.book-semantics", CapabilityMaturity.Concept,
                        "SURPS #18 and Economy #33 — living-book consumer collaboration is specified; Economy does not own SURPS rules.") },
                new[] { InstitutionInteractionIntent.InspectOffering, InstitutionInteractionIntent.BrowseCatalog }),

            Offering("institution.personal-vault", "Personal Gold Vaults", InstitutionOfferingKind.PersonalVault,
                InstitutionOfferingMaturity.Specified, "docs/PAGES_EXPERIENCE.md",
                new[] { ledger, vaultSpecification },
                new[] { InstitutionInteractionIntent.InspectOffering },
                new[]
                {
                    InstitutionAuthorizationRequirement.AuthenticatedHostPrincipal,
                    InstitutionAuthorizationRequirement.TrustedProfileIdentity,
                    InstitutionAuthorizationRequirement.HostAuthorization,
                    InstitutionAuthorizationRequirement.DurableHostPersistence
                })
        });
    }

    private static InstitutionEconomicCapability Capability(
        string id, CapabilityMaturity maturity, string evidence) =>
        new(new CapabilityId(id), maturity, evidence);

    private static InstitutionOffering Offering(
        string id,
        string name,
        InstitutionOfferingKind kind,
        InstitutionOfferingMaturity maturity,
        string artifact,
        IEnumerable<InstitutionEconomicCapability> capabilities,
        IEnumerable<InstitutionInteractionIntent> intents,
        IEnumerable<InstitutionAuthorizationRequirement>? authorization = null) =>
        new(new InstitutionOfferingId(id), 1, name, kind, maturity,
            new InstitutionOfferingProvenance(Repository, artifact, EvidenceRevision),
            capabilities, intents, authorization);
}
