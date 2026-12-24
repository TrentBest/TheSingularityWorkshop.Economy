using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class EmploymentBookTests
{
    private static readonly SimulatedCurrency Currency =
        new(new SimulatedCurrencyId(Guid.Parse("81000000-0000-0000-0000-000000000001")),
            "Singularity Credits", "SUR", 2);

    private sealed record Fixture(SimulationLedger Ledger, EmploymentBook Employment,
        Guid EmployerAccount, Guid EmployeeAccount, Guid AgreementId);

    private static Fixture Create(decimal employerBalance = 500m)
    {
        var employer = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000001"));
        var employee = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000002"));
        var employerAccount = Guid.Parse("83000000-0000-0000-0000-000000000001");
        var employeeAccount = Guid.Parse("83000000-0000-0000-0000-000000000002");
        var agreementId = Guid.Parse("84000000-0000-0000-0000-000000000001");
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(new SimulationAccount(employerAccount, employer, Currency));
        ledger.RegisterAccount(new SimulationAccount(employeeAccount, employee, Currency));
        ledger.Issue(Guid.Parse("85000000-0000-0000-0000-000000000001"), employerAccount,
            new SimulatedAmount(employerBalance, Currency.Id), DateTimeOffset.UnixEpoch);
        var employment = new EmploymentBook(ledger);
        employment.RegisterAgreement(new EmploymentAgreement(
            agreementId, employer, employee, employerAccount, employeeAccount, Currency.Id,
            wagePerUnit: 12.5m, maximumUnitsPerSettlement: 8,
            startsAt: DateTimeOffset.UnixEpoch, endsAt: DateTimeOffset.UnixEpoch.AddDays(30)));
        return new Fixture(ledger, employment, employerAccount, employeeAccount, agreementId);
    }

    [Fact]
    public void CompletedWorkTransfersAgreedWageThroughCanonicalLedger()
    {
        var f = Create();
        var receipt = f.Employment.PayWage(Guid.Parse("86000000-0000-0000-0000-000000000001"),
            f.AgreementId, Guid.Parse("87000000-0000-0000-0000-000000000001"), 4,
            DateTimeOffset.UnixEpoch.AddDays(1));

        Assert.False(receipt.IsReplay);
        Assert.Equal(50m, receipt.GrossWage.Value);
        Assert.Equal(450m, f.Ledger.GetBalance(f.EmployerAccount));
        Assert.Equal(50m, f.Ledger.GetBalance(f.EmployeeAccount));
        Assert.Equal(SimulationLedgerOperationKind.Transfer, receipt.LedgerReceipt.Kind);
        Assert.Single(f.Employment.History);
    }

    [Fact]
    public void ExactRetryReplaysWithoutPayingTwice()
    {
        var f = Create();
        var operation = Guid.Parse("86000000-0000-0000-0000-000000000002");
        var work = Guid.Parse("87000000-0000-0000-0000-000000000002");
        var first = f.Employment.PayWage(operation, f.AgreementId, work, 2, DateTimeOffset.UnixEpoch.AddDays(1));
        var replay = f.Employment.PayWage(operation, f.AgreementId, work, 2, DateTimeOffset.UnixEpoch.AddDays(2));

        Assert.False(first.IsReplay);
        Assert.True(replay.IsReplay);
        Assert.True(replay.LedgerReceipt.IsReplay);
        Assert.Equal(25m, f.Ledger.GetBalance(f.EmployeeAccount));
        Assert.Single(f.Employment.History);
    }

    [Fact]
    public void WorkEventCannotBePaidAgainWithAnotherOperation()
    {
        var f = Create();
        var work = Guid.Parse("87000000-0000-0000-0000-000000000003");
        f.Employment.PayWage(Guid.Parse("86000000-0000-0000-0000-000000000003"),
            f.AgreementId, work, 1, DateTimeOffset.UnixEpoch.AddDays(1));

        Assert.Throws<InvalidOperationException>(() => f.Employment.PayWage(
            Guid.Parse("86000000-0000-0000-0000-000000000004"), f.AgreementId, work, 1,
            DateTimeOffset.UnixEpoch.AddDays(1)));
        Assert.Equal(12.5m, f.Ledger.GetBalance(f.EmployeeAccount));
    }

    [Fact]
    public void ConflictingOperationReuseIsRejected()
    {
        var f = Create();
        var operation = Guid.Parse("86000000-0000-0000-0000-000000000005");
        f.Employment.PayWage(operation, f.AgreementId, Guid.Parse("87000000-0000-0000-0000-000000000005"),
            1, DateTimeOffset.UnixEpoch.AddDays(1));

        Assert.Throws<InvalidOperationException>(() => f.Employment.PayWage(
            operation, f.AgreementId, Guid.Parse("87000000-0000-0000-0000-000000000006"),
            1, DateTimeOffset.UnixEpoch.AddDays(1)));
        Assert.Equal(12.5m, f.Ledger.GetBalance(f.EmployeeAccount));
    }

    [Fact]
    public void InsufficientEmployerFundsRejectWithoutPartialPayment()
    {
        var f = Create(employerBalance: 10m);
        Assert.Throws<InvalidOperationException>(() => f.Employment.PayWage(
            Guid.Parse("86000000-0000-0000-0000-000000000006"), f.AgreementId,
            Guid.Parse("87000000-0000-0000-0000-000000000007"), 1,
            DateTimeOffset.UnixEpoch.AddDays(1)));

        Assert.Equal(10m, f.Ledger.GetBalance(f.EmployerAccount));
        Assert.Equal(0m, f.Ledger.GetBalance(f.EmployeeAccount));
        Assert.Empty(f.Employment.History);
    }

    [Fact]
    public void RejectsWorkOutsideAgreementAndExcessiveSettlement()
    {
        var f = Create();
        Assert.Throws<InvalidOperationException>(() => f.Employment.PayWage(
            Guid.Parse("86000000-0000-0000-0000-000000000007"), f.AgreementId,
            Guid.Parse("87000000-0000-0000-0000-000000000008"), 1,
            DateTimeOffset.UnixEpoch.AddDays(31)));
        Assert.Throws<InvalidOperationException>(() => f.Employment.PayWage(
            Guid.Parse("86000000-0000-0000-0000-000000000008"), f.AgreementId,
            Guid.Parse("87000000-0000-0000-0000-000000000009"), 9,
            DateTimeOffset.UnixEpoch.AddDays(1)));
        Assert.Equal(0m, f.Ledger.GetBalance(f.EmployeeAccount));
    }

    [Fact]
    public void AgreementMustMatchRegisteredAccountOwners()
    {
        var f = Create();
        var wrongEmployee = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000099"));
        var agreement = new EmploymentAgreement(Guid.Parse("84000000-0000-0000-0000-000000000099"),
            new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000001")),
            wrongEmployee, f.EmployerAccount, f.EmployeeAccount, Currency.Id, 1m, 1,
            DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddDays(1));
        Assert.Throws<InvalidOperationException>(() => f.Employment.RegisterAgreement(agreement));
    }
}
