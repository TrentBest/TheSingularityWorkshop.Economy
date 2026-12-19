using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class SimulationIssuanceBookTests
{
    private static readonly SimulatedCurrency Currency =
        new(new SimulatedCurrencyId(Guid.Parse("71000000-0000-0000-0000-000000000001")),
            "Experimental Singularity Credit", "ESC", 2);

    private static (SimulationLedger Ledger, SimulationIssuanceBook Book, Guid AccountId) Create()
    {
        var accountId = Guid.Parse("72000000-0000-0000-0000-000000000001");
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(new SimulationAccount(accountId,
            new EconomyEntityId(Guid.Parse("73000000-0000-0000-0000-000000000001")), Currency));
        return (ledger, new SimulationIssuanceBook(ledger), accountId);
    }

    private static SimulationIssuancePolicy Policy(Guid accountId, decimal perOperation = 100m,
        decimal? total = 500m) =>
        new(Guid.Parse("74000000-0000-0000-0000-000000000001"),
            "experimental-atm-v1", "Laboratory experimental ATM",
            "Authorized fictional simulation faucet for a laboratory experiment.",
            accountId, Currency.Id, perOperation, total, true);

    [Fact]
    public void IssuesValueThroughCanonicalLedgerWithPolicyProvenance()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId);
        book.RegisterPolicy(policy);

        var receipt = book.Issue(Guid.NewGuid(), policy.Id,
            new SimulatedAmount(25m, Currency.Id), DateTimeOffset.UnixEpoch);

        Assert.Equal(policy.Id, receipt.PolicyId);
        Assert.Equal(policy.Version, receipt.PolicyVersion);
        Assert.Equal("Authorized fictional simulation faucet for a laboratory experiment.", receipt.Reason);
        Assert.Equal(25m, receipt.CumulativePolicyIssuance);
        Assert.Equal(25m, ledger.GetBalance(accountId));
        Assert.Equal(25m, book.GetIssuedTotal(policy.Id));
        Assert.Equal(SimulationLedgerOperationKind.Issuance, receipt.LedgerReceipt.Kind);
    }

    [Fact]
    public void ExactRetryReplaysWithoutIssuingTwice()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId);
        book.RegisterPolicy(policy);
        var operationId = Guid.NewGuid();
        var amount = new SimulatedAmount(25m, Currency.Id);

        var first = book.Issue(operationId, policy.Id, amount, DateTimeOffset.UnixEpoch);
        var replay = book.Issue(operationId, policy.Id, amount, DateTimeOffset.UnixEpoch.AddMinutes(1));

        Assert.False(first.IsReplay);
        Assert.True(replay.IsReplay);
        Assert.True(replay.LedgerReceipt.IsReplay);
        Assert.Equal(25m, ledger.GetBalance(accountId));
        Assert.Equal(25m, book.GetIssuedTotal(policy.Id));
    }

    [Fact]
    public void ConflictingOperationReuseIsRejectedWithoutSideEffects()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId);
        book.RegisterPolicy(policy);
        var operationId = Guid.NewGuid();
        book.Issue(operationId, policy.Id, new SimulatedAmount(25m, Currency.Id), DateTimeOffset.UnixEpoch);

        Assert.Throws<InvalidOperationException>(() =>
            book.Issue(operationId, policy.Id, new SimulatedAmount(30m, Currency.Id), DateTimeOffset.UnixEpoch));

        Assert.Equal(25m, ledger.GetBalance(accountId));
        Assert.Equal(25m, book.GetIssuedTotal(policy.Id));
    }

    [Fact]
    public void PerOperationAndCumulativeLimitsRejectAtomically()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId, perOperation: 100m, total: 50m);
        book.RegisterPolicy(policy);

        book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(40m, Currency.Id), DateTimeOffset.UnixEpoch);
        Assert.Throws<InvalidOperationException>(() =>
            book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(101m, Currency.Id), DateTimeOffset.UnixEpoch));
        Assert.Throws<InvalidOperationException>(() =>
            book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(11m, Currency.Id), DateTimeOffset.UnixEpoch));

        Assert.Equal(40m, ledger.GetBalance(accountId));
        Assert.Equal(40m, book.GetIssuedTotal(policy.Id));
    }

    [Fact]
    public void NullLifetimeMaximumMustBeExplicitlyAcceptedAsUnbounded()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId, perOperation: 100m, total: null);
        book.RegisterPolicy(policy);

        book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(100m, Currency.Id), DateTimeOffset.UnixEpoch);
        book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(100m, Currency.Id), DateTimeOffset.UnixEpoch);

        Assert.True(policy.AllowsUnboundedLifetimeIssuance);
        Assert.Equal(200m, ledger.GetBalance(accountId));
        Assert.Equal(200m, book.GetIssuedTotal(policy.Id));
    }

    [Fact]
    public void CurrencyMismatchAndUnknownPolicyAreRejected()
    {
        var (ledger, book, accountId) = Create();
        var policy = Policy(accountId);
        book.RegisterPolicy(policy);
        var other = new SimulatedCurrency(SimulatedCurrencyId.New(), "Other", "OTH");

        Assert.Throws<InvalidOperationException>(() =>
            book.Issue(Guid.NewGuid(), policy.Id, new SimulatedAmount(1m, other.Id), DateTimeOffset.UnixEpoch));
        Assert.Throws<KeyNotFoundException>(() =>
            book.Issue(Guid.NewGuid(), Guid.NewGuid(), new SimulatedAmount(1m, Currency.Id), DateTimeOffset.UnixEpoch));

        Assert.Equal(0m, ledger.GetBalance(accountId));
        Assert.Equal(0m, book.GetIssuedTotal(policy.Id));
    }
}
