using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class FixedTermLoanBookTests
{
    private sealed class Fixture
    {
        public SimulatedCurrency Currency { get; } = new(SimulatedCurrencyId.New(), "Workshop Credit", "WC", 2);
        public EconomyEntityId Borrower { get; } = EconomyEntityId.New();
        public EconomyEntityId Lender { get; } = EconomyEntityId.New();
        public Guid BorrowerWallet { get; } = Guid.NewGuid();
        public Guid LenderCash { get; } = Guid.NewGuid();
        public Guid InterestIncome { get; } = Guid.NewGuid();
        public SimulationLedger Ledger { get; } = new();
        public FixedTermLoanBook Book { get; }

        public Fixture(decimal lenderOpeningBalance = 50_000m)
        {
            Ledger.RegisterAccount(new SimulationAccount(BorrowerWallet, Borrower, Currency));
            Ledger.RegisterAccount(new SimulationAccount(LenderCash, Lender, Currency));
            Ledger.RegisterAccount(new SimulationAccount(InterestIncome, Lender, Currency));
            Ledger.Issue(Guid.NewGuid(), LenderCash,
                new SimulatedAmount(lenderOpeningBalance, Currency.Id), DateTimeOffset.UnixEpoch);
            Book = new FixedTermLoanBook(Ledger);
        }

        public FixedTermLoanSnapshot Originate(
            decimal principal = 12_000m,
            decimal rate = 0.12m,
            int months = 12,
            Guid? loanId = null,
            Guid? operationId = null) =>
            Book.OriginateAndDisburse(
                new FixedTermLoanId(loanId ?? Guid.NewGuid()),
                operationId ?? Guid.NewGuid(),
                Borrower, Lender, BorrowerWallet, LenderCash, InterestIncome,
                new SimulatedAmount(principal, Currency.Id), rate, months,
                new DateOnly(2027, 1, 15), DateTimeOffset.UnixEpoch.AddDays(1));
    }

    [Fact]
    public void OriginationTransfersCashAndCreatesSeparatePrincipalObligationProjection()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();

        Assert.Equal(12_000m, fixture.Ledger.GetBalance(fixture.BorrowerWallet));
        Assert.Equal(38_000m, fixture.Ledger.GetBalance(fixture.LenderCash));
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.InterestIncome));
        Assert.Equal(fixture.Borrower, loan.Borrower);
        Assert.Equal(fixture.Lender, loan.Lender);
        Assert.Equal(12_000m, loan.OutstandingPrincipal);
        Assert.Empty(loan.Payments);
        Assert.False(loan.IsPaidOff);
        Assert.Equal(loan.DisbursementOperationId, loan.DisbursementReceipt.OperationId);
    }

    [Fact]
    public void ScheduledPaymentAtomicallyAllocatesPrincipalAndInterestCashPostings()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();
        var installment = loan.Schedule[0];
        var operationId = Guid.NewGuid();

        var payment = fixture.Book.MakeScheduledPayment(
            operationId, loan.LoanId, 1, DateTimeOffset.UnixEpoch.AddDays(30));
        var updated = fixture.Book.Get(loan.LoanId);

        Assert.Equal(installment.Principal, payment.Principal.Value);
        Assert.Equal(installment.Interest, payment.Interest.Value);
        Assert.Equal(installment.TotalPayment, payment.Total.Value);
        Assert.Equal(3, payment.LedgerReceipt.Postings!.Count);
        Assert.Equal(installment.ClosingPrincipal, updated.OutstandingPrincipal);
        Assert.Equal(12_000m - installment.TotalPayment, fixture.Ledger.GetBalance(fixture.BorrowerWallet));
        Assert.Equal(38_000m + installment.Principal, fixture.Ledger.GetBalance(fixture.LenderCash));
        Assert.Equal(installment.Interest, fixture.Ledger.GetBalance(fixture.InterestIncome));
        Assert.Single(updated.Payments);
    }

    [Fact]
    public void ExactPaymentRetryReplaysReceiptWithoutMovingCashTwice()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();
        var operationId = Guid.NewGuid();
        var paidAt = DateTimeOffset.UnixEpoch.AddDays(30);

        var first = fixture.Book.MakeScheduledPayment(operationId, loan.LoanId, 1, paidAt);
        var balances = new[]
        {
            fixture.Ledger.GetBalance(fixture.BorrowerWallet),
            fixture.Ledger.GetBalance(fixture.LenderCash),
            fixture.Ledger.GetBalance(fixture.InterestIncome)
        };
        var replay = fixture.Book.MakeScheduledPayment(operationId, loan.LoanId, 1, paidAt);

        Assert.True(replay.LedgerReceipt.IsReplay);
        Assert.Equal(first.Total, replay.Total);
        Assert.Equal(balances[0], fixture.Ledger.GetBalance(fixture.BorrowerWallet));
        Assert.Equal(balances[1], fixture.Ledger.GetBalance(fixture.LenderCash));
        Assert.Equal(balances[2], fixture.Ledger.GetBalance(fixture.InterestIncome));
        Assert.Single(fixture.Book.Get(loan.LoanId).Payments);
    }

    [Fact]
    public void ZeroRatePaymentUsesOnlyPrincipalCashLegs()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate(principal: 1200m, rate: 0m, months: 12);
        var payment = fixture.Book.MakeScheduledPayment(
            Guid.NewGuid(), loan.LoanId, 1, DateTimeOffset.UnixEpoch.AddDays(30));

        Assert.Equal(2, payment.LedgerReceipt.Postings!.Count);
        Assert.Equal(0m, payment.Interest.Value);
        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.InterestIncome));
    }

    [Fact]
    public void RejectsOutOfOrderPaymentsAndConflictingOperationReuse()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();
        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.MakeScheduledPayment(Guid.NewGuid(), loan.LoanId, 2, DateTimeOffset.UnixEpoch));

        var operationId = Guid.NewGuid();
        fixture.Book.MakeScheduledPayment(operationId, loan.LoanId, 1, DateTimeOffset.UnixEpoch);
        Assert.Throws<InvalidOperationException>(() =>
            fixture.Book.MakeScheduledPayment(operationId, loan.LoanId, 2, DateTimeOffset.UnixEpoch));
    }

    [Fact]
    public void InsufficientFundsLeavesLoanProjectionAndLedgerUnchanged()
    {
        var fixture = new Fixture(lenderOpeningBalance: 100m);
        var loanId = new FixedTermLoanId(Guid.NewGuid());
        var operationId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() => fixture.Book.OriginateAndDisburse(
            loanId, operationId, fixture.Borrower, fixture.Lender, fixture.BorrowerWallet,
            fixture.LenderCash, fixture.InterestIncome,
            new SimulatedAmount(1000m, fixture.Currency.Id), 0.12m, 12,
            new DateOnly(2027, 1, 15), DateTimeOffset.UnixEpoch));

        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.BorrowerWallet));
        Assert.Equal(100m, fixture.Ledger.GetBalance(fixture.LenderCash));
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
        Assert.Throws<KeyNotFoundException>(() => fixture.Book.Get(loanId));
    }

    [Fact]
    public void RejectsBorrowerAccountOwnedByAnotherEntity()
    {
        var fixture = new Fixture();
        var otherOwner = EconomyEntityId.New();
        var otherWallet = Guid.NewGuid();
        fixture.Ledger.RegisterAccount(new SimulationAccount(otherWallet, otherOwner, fixture.Currency));

        Assert.Throws<InvalidOperationException>(() => fixture.Book.OriginateAndDisburse(
            FixedTermLoanId.New(), Guid.NewGuid(), fixture.Borrower, fixture.Lender, otherWallet,
            fixture.LenderCash, fixture.InterestIncome,
            new SimulatedAmount(1000m, fixture.Currency.Id), 0.12m, 12,
            new DateOnly(2027, 1, 15), DateTimeOffset.UnixEpoch));
    }

    [Fact]
    public void FullSchedulePaysOffPrincipalAndPreservesInterestAsSeparateCashLeg()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();
        fixture.Ledger.Issue(Guid.NewGuid(), fixture.BorrowerWallet,
            new SimulatedAmount(1000m, fixture.Currency.Id), DateTimeOffset.UnixEpoch.AddDays(2));

        foreach (var installment in loan.Schedule)
            fixture.Book.MakeScheduledPayment(Guid.NewGuid(), loan.LoanId,
                installment.Number, DateTimeOffset.UnixEpoch.AddDays(installment.Number * 30));

        var paidOff = fixture.Book.Get(loan.LoanId);
        Assert.True(paidOff.IsPaidOff);
        Assert.Equal(0m, paidOff.OutstandingPrincipal);
        Assert.Equal(loan.OriginalPrincipal.Value, paidOff.Payments.Sum(payment => payment.Principal.Value));
        Assert.Equal(loan.Schedule.Sum(item => item.Interest), paidOff.Payments.Sum(payment => payment.Interest.Value));
        Assert.Equal(loan.TermMonths, paidOff.Payments.Count);
    }

    [Fact]
    public void RejectsInterestIncomeAccountWithDifferentCurrencyBeforeDisbursement()
    {
        var fixture = new Fixture();
        var foreignCurrency = new SimulatedCurrency(SimulatedCurrencyId.New(), "Foreign Credit", "FC", 2);
        var foreignIncome = Guid.NewGuid();
        fixture.Ledger.RegisterAccount(new SimulationAccount(foreignIncome, fixture.Lender, foreignCurrency));
        var operationId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() => fixture.Book.OriginateAndDisburse(
            FixedTermLoanId.New(), operationId, fixture.Borrower, fixture.Lender,
            fixture.BorrowerWallet, fixture.LenderCash, foreignIncome,
            new SimulatedAmount(1000m, fixture.Currency.Id), 0.12m, 12,
            new DateOnly(2027, 1, 15), DateTimeOffset.UnixEpoch));

        Assert.Equal(0m, fixture.Ledger.GetBalance(fixture.BorrowerWallet));
        Assert.Null(fixture.Ledger.GetReceipt(operationId));
    }

    [Fact]
    public void StatementProjectsDisbursementAndRepaymentWithCanonicalReceiptProvenance()
    {
        var fixture = new Fixture();
        var disbursedAt = new DateTimeOffset(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var loan = fixture.Book.OriginateAndDisburse(
            FixedTermLoanId.New(), Guid.NewGuid(), fixture.Borrower, fixture.Lender,
            fixture.BorrowerWallet, fixture.LenderCash, fixture.InterestIncome,
            new SimulatedAmount(12_000m, fixture.Currency.Id), 0.12m, 12,
            new DateOnly(2027, 1, 15), disbursedAt);
        var installment = loan.Schedule[0];
        var payment = fixture.Book.MakeScheduledPayment(
            Guid.NewGuid(), loan.LoanId, 1,
            new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero));
        var snapshot = fixture.Book.Get(loan.LoanId);

        var statement = FixedTermLoanStatementBuilder.Create(
            snapshot, new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31), new DateOnly(2027, 1, 31));

        Assert.Equal(0m, statement.OpeningPrincipal.Value);
        Assert.Equal(12_000m, statement.DisbursedPrincipal.Value);
        Assert.Equal(installment.Principal, statement.PrincipalRepaid.Value);
        Assert.Equal(installment.Interest, statement.InterestPaid.Value);
        Assert.Equal(installment.ClosingPrincipal, statement.ClosingPrincipal.Value);
        Assert.Equal(12_000m, statement.BorrowerCashIn.Value);
        Assert.Equal(installment.TotalPayment, statement.BorrowerCashOut.Value);
        Assert.Equal(2, statement.Entries.Count);
        Assert.Contains(statement.Entries, entry => entry.OperationId == loan.DisbursementOperationId &&
            entry.LedgerReceipt.Kind == SimulationLedgerOperationKind.Transfer);
        Assert.Contains(statement.Entries, entry => entry.OperationId == payment.OperationId &&
            entry.LedgerReceipt.OperationId == payment.LedgerReceipt.OperationId);
    }

    [Fact]
    public void StatementUsesPeriodEndAndAsOfBoundaryWithoutIncludingLaterRepayment()
    {
        var fixture = new Fixture();
        var loan = fixture.Book.OriginateAndDisburse(
            FixedTermLoanId.New(), Guid.NewGuid(), fixture.Borrower, fixture.Lender,
            fixture.BorrowerWallet, fixture.LenderCash, fixture.InterestIncome,
            new SimulatedAmount(12_000m, fixture.Currency.Id), 0.12m, 12,
            new DateOnly(2027, 1, 15),
            new DateTimeOffset(2027, 1, 1, 12, 0, 0, TimeSpan.Zero));
        fixture.Book.MakeScheduledPayment(
            Guid.NewGuid(), loan.LoanId, 1,
            new DateTimeOffset(2027, 2, 15, 12, 0, 0, TimeSpan.Zero));

        var january = FixedTermLoanStatementBuilder.Create(
            fixture.Book.Get(loan.LoanId), new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 31), new DateOnly(2027, 2, 28));
        var february = FixedTermLoanStatementBuilder.Create(
            fixture.Book.Get(loan.LoanId), new DateOnly(2027, 2, 1),
            new DateOnly(2027, 2, 28), new DateOnly(2027, 2, 28));

        Assert.Equal(12_000m, january.DisbursedPrincipal.Value);
        Assert.Equal(12_000m, january.ClosingPrincipal.Value);
        Assert.DoesNotContain(january.Entries, entry => entry.Kind == FixedTermLoanStatementEntryKind.ScheduledRepayment);
        Assert.Equal(12_000m, february.OpeningPrincipal.Value);
        Assert.Equal(loan.Schedule[0].Principal, february.PrincipalRepaid.Value);
        Assert.Equal(loan.Schedule[0].ClosingPrincipal, february.ClosingPrincipal.Value);
    }

    [Fact]
    public void StatementIsDeterministicAndRejectsInvalidReportingBoundaries()
    {
        var fixture = new Fixture();
        var loan = fixture.Originate();
        var snapshot = fixture.Book.Get(loan.LoanId);
        var start = new DateOnly(2027, 1, 1);
        var end = new DateOnly(2027, 1, 31);
        var asOf = new DateOnly(2027, 2, 1);

        var first = FixedTermLoanStatementBuilder.Create(snapshot, start, end, asOf);
        var second = FixedTermLoanStatementBuilder.Create(snapshot, start, end, asOf);

        Assert.Equal(first.LoanId, second.LoanId);
        Assert.Equal(first.ClosingPrincipal, second.ClosingPrincipal);
        Assert.Equal(first.Entries, second.Entries);
        Assert.Throws<ArgumentException>(() =>
            FixedTermLoanStatementBuilder.Create(snapshot, end, start, asOf));
        Assert.Throws<ArgumentException>(() =>
            FixedTermLoanStatementBuilder.Create(snapshot, start, asOf, end));
    }

    [Fact]
    public void DisbursementRetryReturnsReplayWithoutIssuingAdditionalCash()
    {
        var fixture = new Fixture();
        var loanId = FixedTermLoanId.New();
        var operationId = Guid.NewGuid();
        var first = fixture.Originate(loanId: loanId.Value, operationId: operationId);
        var replay = fixture.Originate(loanId: loanId.Value, operationId: operationId);

        Assert.True(replay.DisbursementReceipt.IsReplay);
        Assert.Equal(first.OriginalPrincipal, replay.OriginalPrincipal);
        Assert.Equal(12_000m, fixture.Ledger.GetBalance(fixture.BorrowerWallet));
    }
}
