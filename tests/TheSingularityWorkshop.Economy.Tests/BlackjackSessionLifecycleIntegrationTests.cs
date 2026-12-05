using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

/// <summary>
/// Exercises the complete process-local player path across cashier, session, wager book,
/// and ledger. This is an integration contract, not evidence of a connected venue UI.
/// </summary>
public sealed class BlackjackSessionLifecycleIntegrationTests
{
    private static readonly DateTimeOffset Time =
        new(2026, 12, 5, 12, 0, 0, TimeSpan.Zero);

    private static BlackjackCard C(BlackjackRank rank, BlackjackSuit suit) => new(rank, suit);

    [Fact]
    public void PlayerCanBuyInPlaySettleClaimAndCashOutAgainstOneLedger()
    {
        var currency = new SimulatedCurrency(
            SimulatedCurrencyId.New(), "Singularity Denomination", "SD", 2);
        SimulationAccount Account() => new(Guid.NewGuid(), EconomyEntityId.New(), currency);

        var wallet = Account();
        var chips = Account();
        var house = Account();
        var escrow = Account();
        var payoutsOwed = Account();
        var ledger = new SimulationLedger();
        foreach (var account in new[] { wallet, chips, house, escrow, payoutsOwed })
            ledger.RegisterAccount(account);

        ledger.Issue(Guid.NewGuid(), wallet.Id,
            new SimulatedAmount(100m, currency.Id), Time);
        ledger.Issue(Guid.NewGuid(), house.Id,
            new SimulatedAmount(100m, currency.Id), Time);

        var cashier = new CasinoCashier(ledger);
        var wagers = new CasinoWagerBook(
            ledger, house.Id, escrow.Id, payoutsOwed.Id);

        cashier.BuyIn(Guid.NewGuid(), wallet.Id, chips.Id,
            new SimulatedAmount(30m, currency.Id), Time);

        var shoe = new BlackjackShoe(new[]
        {
            C(BlackjackRank.Ten, BlackjackSuit.Clubs),
            C(BlackjackRank.Ten, BlackjackSuit.Spades),
            C(BlackjackRank.Nine, BlackjackSuit.Diamonds),
            C(BlackjackRank.Six, BlackjackSuit.Hearts),
            C(BlackjackRank.Two, BlackjackSuit.Clubs),
            C(BlackjackRank.Three, BlackjackSuit.Hearts)
        });

        var session = BlackjackSession.Open(
            Guid.NewGuid(), shoe, wagers, Guid.NewGuid(), Guid.NewGuid(),
            chips.Id, new SimulatedAmount(10m, currency.Id), Time);

        Assert.Equal(20m, ledger.GetBalance(chips.Id));
        Assert.Equal(10m, ledger.GetBalance(escrow.Id));

        session.Stand();
        Assert.Equal(CasinoWagerOutcome.Win, session.Decision!.Outcome);

        var settled = session.Settle(Guid.NewGuid(), Time);
        Assert.Equal(CasinoWagerOutcome.Win, settled.Outcome);
        Assert.Equal(20m, ledger.GetBalance(payoutsOwed.Id));
        Assert.False(settled.IsPayoutClaimed);

        var claimed = session.ClaimPayout(Guid.NewGuid(), Time);
        Assert.True(claimed.IsPayoutClaimed);
        Assert.Equal(40m, ledger.GetBalance(chips.Id));
        Assert.Equal(0m, ledger.GetBalance(payoutsOwed.Id));

        cashier.CashOut(Guid.NewGuid(), chips.Id, wallet.Id,
            new SimulatedAmount(40m, currency.Id), Time);

        Assert.Equal(110m, ledger.GetBalance(wallet.Id));
        Assert.Equal(0m, ledger.GetBalance(chips.Id));
        Assert.Equal(90m, ledger.GetBalance(house.Id));
        Assert.Equal(0m, ledger.GetBalance(escrow.Id));
        Assert.Equal(0m, ledger.GetBalance(payoutsOwed.Id));
        Assert.Equal(200m,
            ledger.GetBalance(wallet.Id) +
            ledger.GetBalance(chips.Id) +
            ledger.GetBalance(house.Id) +
            ledger.GetBalance(escrow.Id) +
            ledger.GetBalance(payoutsOwed.Id));
    }
}
