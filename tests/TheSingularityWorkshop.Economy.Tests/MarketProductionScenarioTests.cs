using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class MarketProductionScenarioTests
{
    [Fact]
    public void ScenarioConnectsProductionWagesCostsAndStockBackedSales()
    {
        var result = MarketProductionScenario.Run();

        Assert.Equal(1_000m, result.TotalIssued);
        Assert.Equal(result.TotalIssued, result.CashBalances.Values.Sum());
        Assert.Equal(0m, result.ResourceBalances["ore"]);
        Assert.Equal(6m, result.ResourceBalances["machine-hour"]);
        Assert.Equal(16m, result.ResourceBalances["ingot"]);
        Assert.Equal(13, result.ListedStockRemaining);
        Assert.Equal(4, result.ProductionReceipt.Batches);
        Assert.Equal(3, result.PurchaseReceipt.Quantity);
        Assert.Equal(15m, result.PurchaseReceipt.Total.Value);
        Assert.NotNull(result.PurchaseReceipt.LedgerReceipt);
        Assert.Equal(result.PurchaseReceipt.OperationId, result.PurchaseReceipt.LedgerReceipt!.OperationId);
        Assert.Equal(2, result.CashEvents.Count(item => item.Kind == "WagePaid"));
        Assert.Contains(result.CashEvents, item => item.Kind == "OperatingInputCost");
        Assert.Equal(80m, result.CashBalances[MarketProductionAccountRole.Employer]);
        Assert.Equal(20m, result.CashBalances[MarketProductionAccountRole.Producer]);
        Assert.Equal(35m, result.CashBalances[MarketProductionAccountRole.HouseholdOne]);
    }

    [Fact]
    public void ScenarioIsDeterministicAndEveryCashEventHasItsCanonicalReceipt()
    {
        var first = MarketProductionScenario.Run();
        var second = MarketProductionScenario.Run();

        Assert.Equal(first.CashBalances, second.CashBalances);
        Assert.Equal(first.ResourceBalances, second.ResourceBalances);
        Assert.Equal(first.CashEvents.Select(item => item.OperationId),
            second.CashEvents.Select(item => item.OperationId));
        Assert.All(first.CashEvents, item =>
            Assert.Equal(item.OperationId, item.LedgerReceipt.OperationId));
        Assert.False(first.PurchaseReceipt.IsReplay);
        Assert.False(first.PurchaseReceipt.LedgerReceipt!.IsReplay);
    }
}
