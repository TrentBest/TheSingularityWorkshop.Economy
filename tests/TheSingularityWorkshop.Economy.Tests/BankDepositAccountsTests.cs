using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class BankDepositAccountsTests
{
    private static readonly DateTimeOffset Time =
        new(2026, 12, 8, 12, 0, 0, TimeSpan.Zero);

    private static SimulatedCurrency Currency() =>
        new(SimulatedCurrencyId.New(), "Workshop Credit", "WC");

    private static (SimulationLedger Ledger, SimulationAccount Account, SimulatedCurrency Currency) CreateLedgerAccount()
    {
        var currency = Currency();
        var account = new SimulationAccount(Guid.NewGuid(), EconomyEntityId.New(), currency);
        var ledger = new SimulationLedger();
        ledger.RegisterAccount(account);
        return (ledger, account, currency);
    }

    private static BankDepositAccount Deposit(SimulationAccount account, SimulatedCurrency currency) =>
        new(BankDepositAccountId.New(), BankInstitutionId.New(), account.Id,
            account.Owner, currency.Id, Time, "Everyday deposit");

    [Fact]
    public void RegistersMetadataAgainstCanonicalAccountWithoutCreatingAnotherBalance()
    {
        var (ledger, account, currency) = CreateLedgerAccount();
        ledger.Issue(Guid.NewGuid(), account.Id, new SimulatedAmount(125m, currency.Id), Time);
        var book = new BankDepositAccountBook(ledger);
        var deposit = Deposit(account, currency);

        var registered = book.Register(deposit, Guid.NewGuid());

        Assert.Equal(deposit, registered);
        Assert.Equal(125m, ledger.GetBalance(account.Id));
        Assert.Equal(account.Id, book.Get(deposit.Id).LedgerAccountId);
        Assert.Single(book.GetForInstitution(deposit.InstitutionId));
    }

    [Fact]
    public void RejectsUnknownLedgerAccountAndMismatchedOwnerOrCurrency()
    {
        var (ledger, account, currency) = CreateLedgerAccount();
        var book = new BankDepositAccountBook(ledger);
        var valid = Deposit(account, currency);

        var unknown = new BankDepositAccount(BankDepositAccountId.New(), valid.InstitutionId,
            Guid.NewGuid(), account.Owner, currency.Id, Time, "Unknown");
        var wrongOwner = new BankDepositAccount(BankDepositAccountId.New(), valid.InstitutionId,
            account.Id, EconomyEntityId.New(), currency.Id, Time, "Wrong owner");
        var wrongCurrency = new BankDepositAccount(BankDepositAccountId.New(), valid.InstitutionId,
            account.Id, account.Owner, SimulatedCurrencyId.New(), Time, "Wrong currency");

        Assert.Throws<KeyNotFoundException>(() => book.Register(unknown, Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(() => book.Register(wrongOwner, Guid.NewGuid()));
        Assert.Throws<InvalidOperationException>(() => book.Register(wrongCurrency, Guid.NewGuid()));
        Assert.Empty(book.GetForInstitution(valid.InstitutionId));
        Assert.Equal(0m, ledger.GetBalance(account.Id));
    }

    [Fact]
    public void ExactRegistrationRetryIsIdempotentAndConflictingRetryIsRejected()
    {
        var (ledger, account, currency) = CreateLedgerAccount();
        var book = new BankDepositAccountBook(ledger);
        var deposit = Deposit(account, currency);
        var operationId = Guid.NewGuid();

        Assert.Equal(deposit, book.Register(deposit, operationId));
        Assert.Equal(deposit, book.Register(deposit, operationId));

        var changed = new BankDepositAccount(deposit.Id, deposit.InstitutionId,
            deposit.LedgerAccountId, deposit.Owner, deposit.CurrencyId,
            deposit.OpenedAt, "Changed label");
        Assert.Throws<InvalidOperationException>(() => book.Register(changed, operationId));
        Assert.Single(book.GetForInstitution(deposit.InstitutionId));
    }

    [Fact]
    public void ACanonicalLedgerAccountCannotBeRegisteredTwiceAsDifferentDeposits()
    {
        var (ledger, account, currency) = CreateLedgerAccount();
        var book = new BankDepositAccountBook(ledger);
        var first = Deposit(account, currency);
        var second = new BankDepositAccount(BankDepositAccountId.New(), first.InstitutionId,
            account.Id, account.Owner, currency.Id, Time.AddDays(1), "Second label");

        book.Register(first, Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() => book.Register(second, Guid.NewGuid()));
        Assert.Single(book.GetForInstitution(first.InstitutionId));
    }

    [Fact]
    public void DepositMetadataValidatesItsOwnIdentityAndLabel()
    {
        var (ledger, account, currency) = CreateLedgerAccount();
        Assert.Throws<ArgumentException>(() => new BankDepositAccount(default,
            BankInstitutionId.New(), account.Id, account.Owner, currency.Id, Time, "Account"));
        Assert.Throws<ArgumentException>(() => new BankDepositAccount(BankDepositAccountId.New(),
            default, account.Id, account.Owner, currency.Id, Time, "Account"));
        Assert.Throws<ArgumentException>(() => new BankDepositAccount(BankDepositAccountId.New(),
            BankInstitutionId.New(), account.Id, account.Owner, currency.Id, Time, " "));
    }
}
