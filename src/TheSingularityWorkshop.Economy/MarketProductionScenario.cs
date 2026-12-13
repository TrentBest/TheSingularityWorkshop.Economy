namespace TheSingularityWorkshop.Economy;

/// <summary>Economic participants in the deterministic production-market expansion.</summary>
public enum MarketProductionAccountRole
{
    CentralTreasury,
    Employer,
    HouseholdOne,
    HouseholdTwo,
    Producer,
    Supplier
}

/// <summary>One ledger-backed cash movement in the production-market scenario.</summary>
public sealed record MarketProductionCashEvent(
    Guid OperationId,
    string Kind,
    SimulatedAmount Amount,
    SimulationLedgerReceipt LedgerReceipt);

/// <summary>
/// Closed scenario result combining ledger-derived cash, production inventory provenance,
/// and a stock-backed purchase receipt. All state is process-local and fictional.
/// </summary>
public sealed record MarketProductionScenarioResult(
    SimulatedCurrency Currency,
    IReadOnlyDictionary<MarketProductionAccountRole, decimal> CashBalances,
    IReadOnlyDictionary<string, decimal> ResourceBalances,
    IReadOnlyList<MarketProductionCashEvent> CashEvents,
    ProductionRunReceipt ProductionReceipt,
    SimulationPurchaseReceipt PurchaseReceipt,
    int ListedStockRemaining,
    decimal TotalIssued);

/// <summary>
/// Runs a deterministic two-household, two-business production and commerce slice.
/// Production consumes resource inventory; wages, supplier costs and sales move fictional
/// currency through SimulationLedger. This is not physical fulfillment, durable stock,
/// distributed checkout, or a complete macroeconomic model.
/// </summary>
public static class MarketProductionScenario
{
    private static readonly DateTimeOffset Time = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly Guid CurrencyId = Guid.Parse("51000000-0000-0000-0000-000000000001");

    private static Guid Id(string value) => Guid.Parse(value);

    public static MarketProductionScenarioResult Run()
    {
        var currency = new SimulatedCurrency(new SimulatedCurrencyId(CurrencyId),
            "Market Simulation Unit", "MSU", 2);
        var accountIds = new Dictionary<MarketProductionAccountRole, Guid>
        {
            [MarketProductionAccountRole.CentralTreasury] = Id("52000000-0000-0000-0000-000000000001"),
            [MarketProductionAccountRole.Employer] = Id("52000000-0000-0000-0000-000000000002"),
            [MarketProductionAccountRole.HouseholdOne] = Id("52000000-0000-0000-0000-000000000003"),
            [MarketProductionAccountRole.HouseholdTwo] = Id("52000000-0000-0000-0000-000000000004"),
            [MarketProductionAccountRole.Producer] = Id("52000000-0000-0000-0000-000000000005"),
            [MarketProductionAccountRole.Supplier] = Id("52000000-0000-0000-0000-000000000006")
        };
        var ownerIds = Enum.GetValues<MarketProductionAccountRole>()
            .ToDictionary(role => role, role => new EconomyEntityId(Id(
                $"53000000-0000-0000-0000-{(int)role + 1:000000000000}")));
        var ledger = new SimulationLedger();
        foreach (var role in Enum.GetValues<MarketProductionAccountRole>())
            ledger.RegisterAccount(new SimulationAccount(accountIds[role], ownerIds[role], currency));

        var events = new List<MarketProductionCashEvent>();
        var allocations = new Dictionary<MarketProductionAccountRole, decimal>
        {
            [MarketProductionAccountRole.CentralTreasury] = 800m,
            [MarketProductionAccountRole.Employer] = 100m,
            [MarketProductionAccountRole.HouseholdOne] = 40m,
            [MarketProductionAccountRole.HouseholdTwo] = 40m,
            [MarketProductionAccountRole.Producer] = 10m,
            [MarketProductionAccountRole.Supplier] = 10m
        };
        foreach (var role in Enum.GetValues<MarketProductionAccountRole>())
        {
            var operationId = Id($"54000000-0000-0000-0000-{(int)role + 1:000000000000}");
            var amount = new SimulatedAmount(allocations[role], currency.Id);
            var receipt = ledger.Issue(operationId, accountIds[role], amount, Time);
            events.Add(new MarketProductionCashEvent(operationId, "InitialAllocation", amount, receipt));
        }

        void Transfer(string id, MarketProductionAccountRole from, MarketProductionAccountRole to,
            decimal value, string kind)
        {
            var operationId = Guid.Parse(id);
            var amount = new SimulatedAmount(value, currency.Id);
            var receipt = ledger.Transfer(operationId, accountIds[from], accountIds[to], amount, Time);
            events.Add(new MarketProductionCashEvent(operationId, kind, amount, receipt));
        }

        Transfer("55000000-0000-0000-0000-000000000001", MarketProductionAccountRole.Employer,
            MarketProductionAccountRole.HouseholdOne, 10m, "WagePaid");
        Transfer("55000000-0000-0000-0000-000000000002", MarketProductionAccountRole.Employer,
            MarketProductionAccountRole.HouseholdTwo, 10m, "WagePaid");
        Transfer("55000000-0000-0000-0000-000000000003", MarketProductionAccountRole.Producer,
            MarketProductionAccountRole.Supplier, 5m, "OperatingInputCost");

        var ore = new ProductionResourceId("ore");
        var machineHour = new ProductionResourceId("machine-hour");
        var ingot = new ProductionResourceId("ingot");
        var inventory = new ProductionInventory(new[]
        {
            new ProductionResourceQuantity(ore, 20m),
            new ProductionResourceQuantity(machineHour, 10m)
        });
        var recipe = new ProductionRecipe("smelt-ingot", "1",
            new[] { new ProductionResourceQuantity(ore, 5m) },
            new[] { new ProductionResourceQuantity(machineHour, 1m) },
            new[] { new ProductionResourceQuantity(ingot, 4m) },
            waste: new[] { new ProductionResourceQuantity(new ProductionResourceId("slag"), 1m) });
        var production = inventory.Execute(
            Id("56000000-0000-0000-0000-000000000001"), recipe, 4, Time);

        var item = new CommerceItem(new CommerceItemId(Id("57000000-0000-0000-0000-000000000001")),
            ownerIds[MarketProductionAccountRole.Producer], "Refined ingot",
            new Money(5m, "MSU"));
        var purchases = new SimulationPurchaseBook(ledger);
        purchases.RegisterListing(item, accountIds[MarketProductionAccountRole.Producer],
            new SimulatedAmount(5m, currency.Id), (int)inventory.GetBalance(ingot));
        var purchase = purchases.Purchase(
            Id("58000000-0000-0000-0000-000000000001"), item.Id,
            accountIds[MarketProductionAccountRole.HouseholdOne], 3, Time);

        var cashBalances = Enum.GetValues<MarketProductionAccountRole>()
            .ToDictionary(role => role, role => ledger.GetBalance(accountIds[role]));
        var resourceBalances = new Dictionary<string, decimal>
        {
            [ore.Value] = inventory.GetBalance(ore),
            [machineHour.Value] = inventory.GetBalance(machineHour),
            [ingot.Value] = inventory.GetBalance(ingot)
        };
        return new MarketProductionScenarioResult(currency,
            new System.Collections.ObjectModel.ReadOnlyDictionary<MarketProductionAccountRole, decimal>(cashBalances),
            new System.Collections.ObjectModel.ReadOnlyDictionary<string, decimal>(resourceBalances),
            Array.AsReadOnly(events.ToArray()), production, purchase,
            purchases.GetAvailableQuantity(item.Id), allocations.Values.Sum());
    }
}
