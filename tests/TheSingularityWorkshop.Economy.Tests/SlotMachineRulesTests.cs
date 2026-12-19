using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class SlotMachineRulesTests
{
    private static readonly SimulatedCurrency Currency =
        new(new SimulatedCurrencyId(Guid.Parse("61000000-0000-0000-0000-000000000001")),
            "Test Singularity Unit", "TSU", 2);

    private static SlotMachineDefinition Machine(decimal? guaranteed = null) =>
        new(
            Guid.Parse("62000000-0000-0000-0000-000000000001"),
            "experimental-v1",
            Currency,
            new[] { "crown", "star", "gear" },
            new Dictionary<string, decimal> { ["crown"] = 2m, ["star"] = 1.5m },
            new Dictionary<string, decimal> { ["crown"] = 25m, ["star"] = 10m },
            guaranteed);

    [Fact]
    public void ThreeOfAKindUsesDeclaredGrossMultiplier()
    {
        var decision = SlotMachineRules.Resolve(Machine(), Guid.NewGuid(),
            new SimulatedAmount(2m, Currency.Id), new[] { "crown", "crown", "crown" });

        Assert.Equal(SlotMachineOutcomeKind.ThreeOfAKind, decision.Outcome);
        Assert.Equal(50m, decision.GrossPayout.Value);
        Assert.Equal(48m, decision.NetChange);
        Assert.Equal(25m, decision.GrossPayoutMultiplier);
    }

    [Fact]
    public void PairUsesPairPaytable()
    {
        var decision = SlotMachineRules.Resolve(Machine(), Guid.NewGuid(),
            new SimulatedAmount(10m, Currency.Id), new[] { "star", "gear", "star" });

        Assert.Equal(SlotMachineOutcomeKind.Pair, decision.Outcome);
        Assert.Equal(15m, decision.GrossPayout.Value);
        Assert.Equal(5m, decision.NetChange);
    }

    [Fact]
    public void NoMatchLosesStakeWhenNoGuaranteeIsConfigured()
    {
        var decision = SlotMachineRules.Resolve(Machine(), Guid.NewGuid(),
            new SimulatedAmount(10m, Currency.Id), new[] { "crown", "star", "gear" });

        Assert.Equal(SlotMachineOutcomeKind.NoWin, decision.Outcome);
        Assert.Equal(0m, decision.GrossPayout.Value);
        Assert.Equal(-10m, decision.NetChange);
    }

    [Fact]
    public void OneHundredPercentGrossReturnGuaranteesStakeBackButNoProfit()
    {
        var decision = SlotMachineRules.Resolve(Machine(1m), Guid.NewGuid(),
            new SimulatedAmount(10m, Currency.Id), new[] { "crown", "star", "gear" });

        Assert.Equal(SlotMachineOutcomeKind.GuaranteedReturn, decision.Outcome);
        Assert.Equal(10m, decision.GrossPayout.Value);
        Assert.Equal(0m, decision.NetChange);
    }

    [Fact]
    public void LargeJackpotOverridesGuaranteedReturn()
    {
        var decision = SlotMachineRules.Resolve(Machine(1m), Guid.NewGuid(),
            new SimulatedAmount(10m, Currency.Id), new[] { "crown", "crown", "crown" });

        Assert.Equal(SlotMachineOutcomeKind.ThreeOfAKind, decision.Outcome);
        Assert.Equal(250m, decision.GrossPayout.Value);
        Assert.Equal(240m, decision.NetChange);
    }

    [Fact]
    public void EngineUsesInjectedRandomSourceAndReturnsResolvedSymbols()
    {
        var random = new SequenceRandomSource(0, 0, 0);
        var engine = new SlotMachineEngine(Machine(), random);

        var decision = engine.Spin(Guid.NewGuid(), new SimulatedAmount(1m, Currency.Id));

        Assert.Equal(new[] { "crown", "crown", "crown" }, decision.Symbols);
        Assert.Equal(SlotMachineOutcomeKind.ThreeOfAKind, decision.Outcome);
        Assert.Equal(25m, decision.GrossPayout.Value);
        Assert.Equal(3, random.Calls);
    }

    [Fact]
    public void RejectsCurrencyMismatchAndInvalidReelCount()
    {
        var otherCurrency = new SimulatedCurrency(SimulatedCurrencyId.New(), "Other", "OTH");
        Assert.Throws<InvalidOperationException>(() =>
            SlotMachineRules.Resolve(Machine(), Guid.NewGuid(),
                new SimulatedAmount(1m, otherCurrency.Id), new[] { "crown", "crown", "crown" }));
        Assert.Throws<ArgumentException>(() =>
            SlotMachineRules.Resolve(Machine(), Guid.NewGuid(),
                new SimulatedAmount(1m, Currency.Id), new[] { "crown", "star" }));
    }

    private sealed class SequenceRandomSource(params int[] values) : ISlotMachineRandomSource
    {
        private int _index;
        public int Calls => _index;

        public int Next(int minimumInclusive, int maximumExclusive)
        {
            if (_index >= values.Length) throw new InvalidOperationException("No scripted random value remains.");
            var value = values[_index++];
            if (value < minimumInclusive || value >= maximumExclusive)
                throw new InvalidOperationException("Scripted random value is out of range.");
            return value;
        }
    }
}
