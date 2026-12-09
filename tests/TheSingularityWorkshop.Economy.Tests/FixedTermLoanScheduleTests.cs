using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class FixedTermLoanScheduleTests
{
    private static readonly SimulatedCurrency Currency =
        new(SimulatedCurrencyId.New(), "Workshop Credit", "WC", 2);

    [Fact]
    public void ZeroRateScheduleAmortizesPrincipalAcrossMonthlyInstallments()
    {
        var schedule = FixedTermLoanSchedule.Create(1200m, Currency, 0m, 12, new DateOnly(2027, 1, 15));
        Assert.Equal(12, schedule.Count);
        Assert.Equal(new DateOnly(2027, 1, 15), schedule[0].DueDate);
        Assert.Equal(new DateOnly(2027, 12, 15), schedule[^1].DueDate);
        Assert.Equal(0m, schedule.Sum(item => item.Interest));
        Assert.Equal(1200m, schedule.Sum(item => item.Principal));
        Assert.Equal(0m, schedule[^1].ClosingPrincipal);
    }

    [Fact]
    public void InterestBearingScheduleIsDeterministicAndClearsBalance()
    {
        var schedule = FixedTermLoanSchedule.Create(10000m, Currency, 0.12m, 12, new DateOnly(2027, 1, 31));
        Assert.Equal(12, schedule.Count);
        Assert.All(schedule, item =>
        {
            Assert.Equal(item.OpeningPrincipal - item.Principal, item.ClosingPrincipal);
            Assert.Equal(item.Principal + item.Interest, item.TotalPayment);
            Assert.Equal(item.TotalPayment, decimal.Round(item.TotalPayment, 2));
        });
        Assert.Equal(10000m, schedule.Sum(item => item.Principal));
        Assert.True(schedule.Sum(item => item.Interest) > 0m);
        Assert.Equal(0m, schedule[^1].ClosingPrincipal);
        Assert.Equal(schedule, FixedTermLoanSchedule.Create(10000m, Currency, 0.12m, 12, new DateOnly(2027, 1, 31)));
    }

    [Fact]
    public void FinalInstallmentClearsRoundingResidual()
    {
        var schedule = FixedTermLoanSchedule.Create(1000m, Currency, 0.075m, 17, new DateOnly(2027, 2, 28));
        Assert.Equal(0m, schedule[^1].ClosingPrincipal);
        Assert.Equal(schedule[^1].OpeningPrincipal, schedule[^1].Principal);
    }

    [Fact]
    public void RejectsInvalidTermsAndNegativeAmortization()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedTermLoanSchedule.Create(0m, Currency, 0.1m, 12, new DateOnly(2027, 1, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedTermLoanSchedule.Create(100m, Currency, -0.1m, 12, new DateOnly(2027, 1, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedTermLoanSchedule.Create(100m, Currency, 0.1m, 0, new DateOnly(2027, 1, 1)));
        Assert.Throws<InvalidOperationException>(() => FixedTermLoanSchedule.Create(100m, Currency, 120m, 12, new DateOnly(2027, 1, 1)));
    }

    [Fact]
    public void RejectsPrincipalBeyondCurrencyPrecision()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FixedTermLoanSchedule.Create(10.001m, Currency, 0m, 1, new DateOnly(2027, 1, 1)));
    }
}
