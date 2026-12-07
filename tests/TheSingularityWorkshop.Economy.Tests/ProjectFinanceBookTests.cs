using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class ProjectFinanceBookTests
{
    private static readonly DateTimeOffset Time = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
    private static SimulatedCurrency Currency() => new(SimulatedCurrencyId.New(), "Project Credit", "PC");
    private static SimulatedAmount Amount(decimal value, SimulatedCurrency currency) => new(value, currency.Id);

    private static (ProjectFinanceBook Book, CapitalProject Project, SimulatedCurrency Currency,
        ProjectBudgetLine Line, ProjectInvoice Invoice) CreateValidatedInvoice(decimal cost = 100m, decimal invoice = 100m)
    {
        var currency = Currency();
        var project = new CapitalProject(CapitalProjectId.New(), EconomyEntityId.New(),
            "Community Workshop", "Build a shared workshop.", Time);
        var line = new ProjectBudgetLine(ProjectCostLineId.New(), "Materials",
            ProjectCostCategory.Materials, Amount(200m, currency), "10 units × 20 PC");
        var baseline = ProjectBudgetBaseline.Propose(project.Id, 1, new[] { line }).Approve(Time, Guid.NewGuid());
        var book = new ProjectFinanceBook();
        book.RegisterProject(project, baseline, Guid.NewGuid());
        var costRecord = new ProjectCostRecord(ProjectCostRecordId.New(), project.Id, line.Id,
            Amount(cost, currency), Time, "delivery:DN-1");
        book.RecordCost(costRecord, Guid.NewGuid());
        var invoiceRecord = new ProjectInvoice(ProjectInvoiceId.New(), project.Id, costRecord.Id,
            Amount(invoice, currency), "supplier:INV-1", Time, ProjectInvoiceStatus.Validated);
        book.RegisterInvoice(invoiceRecord, Guid.NewGuid());
        return (book, project, currency, line, invoiceRecord);
    }

    private static ProjectPayment Payment(CapitalProject project, ProjectInvoice invoice,
        SimulatedCurrency currency, decimal amount, Guid? ledgerOperation = null) =>
        new(ProjectPaymentId.New(), project.Id, invoice.Id, Amount(amount, currency), Time,
            new SimulationLedgerReceipt(ledgerOperation ?? Guid.NewGuid(),
                SimulationLedgerOperationKind.Transfer, Guid.NewGuid(), Guid.NewGuid(), Amount(amount, currency), Time));

    [Fact]
    public void CoordinatesBaselineFundingCostInvoiceAndPartialPaymentProjection()
    {
        var (book, project, currency, _, invoice) = CreateValidatedInvoice();
        var source = new ProjectFundingSource(ProjectFundingSourceId.New(), "City allocation",
            ProjectFundingSourceKind.PublicAllocation, currency.Id);
        book.RegisterFunding(new ProjectFundingCommitment(ProjectFundingCommitmentId.New(),
            project.Id, source, Amount(150m, currency), Time), Guid.NewGuid());
        book.RegisterFunding(new ProjectFundingCommitment(ProjectFundingCommitmentId.New(),
            project.Id, source, Amount(50m, currency), Time, isConditional: true), Guid.NewGuid());

        book.RecordPayment(Payment(project, invoice, currency, 35m), Guid.NewGuid());
        book.RecordPayment(Payment(project, invoice, currency, 25m), Guid.NewGuid());
        var snapshot = book.GetSnapshot(project.Id);

        Assert.Equal(200m, snapshot.CurrentBudget);
        Assert.Equal(150m, snapshot.UnconditionalFundingCommitted);
        Assert.Equal(100m, snapshot.IncurredCost);
        Assert.Equal(100m, snapshot.ValidatedInvoiceAmount);
        Assert.Equal(60m, snapshot.PaidAmount);
        Assert.Equal(100m, snapshot.BudgetRemainingAfterIncurredCost);
        Assert.Equal(40m, snapshot.ValidatedPayablesRemaining);
        Assert.Equal(2, snapshot.Payments.Count);
    }

    [Fact]
    public void ExactOperationRetryIsIdempotentAndChangedPayloadIsRejected()
    {
        var (book, project, currency, _, _) = CreateValidatedInvoice();
        var source = new ProjectFundingSource(ProjectFundingSourceId.New(), "Sponsor",
            ProjectFundingSourceKind.SponsorContribution, currency.Id);
        var commitment = new ProjectFundingCommitment(ProjectFundingCommitmentId.New(),
            project.Id, source, Amount(50m, currency), Time);
        var operationId = Guid.NewGuid();

        book.RegisterFunding(commitment, operationId);
        book.RegisterFunding(commitment, operationId);

        Assert.Single(book.GetSnapshot(project.Id).FundingCommitments);
        var changed = new ProjectFundingCommitment(ProjectFundingCommitmentId.New(),
            project.Id, source, Amount(75m, currency), Time);
        Assert.Throws<InvalidOperationException>(() => book.RegisterFunding(changed, operationId));
        Assert.Single(book.GetSnapshot(project.Id).FundingCommitments);
    }

    [Fact]
    public void RejectsPaymentOverrunWithoutChangingProjection()
    {
        var (book, project, currency, _, invoice) = CreateValidatedInvoice(invoice: 80m);
        book.RecordPayment(Payment(project, invoice, currency, 50m), Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() =>
            book.RecordPayment(Payment(project, invoice, currency, 31m), Guid.NewGuid()));

        var snapshot = book.GetSnapshot(project.Id);
        Assert.Single(snapshot.Payments);
        Assert.Equal(50m, snapshot.PaidAmount);
        Assert.Equal(30m, snapshot.ValidatedPayablesRemaining);
    }

    [Fact]
    public void RejectsInvoiceWithoutRecognizedCostAndCostWithoutProjectLine()
    {
        var currency = Currency();
        var project = new CapitalProject(CapitalProjectId.New(), EconomyEntityId.New(),
            "Workshop", "Scope", Time);
        var line = new ProjectBudgetLine(ProjectCostLineId.New(), "Materials",
            ProjectCostCategory.Materials, Amount(100m, currency), "Estimate");
        var baseline = ProjectBudgetBaseline.Propose(project.Id, 1, new[] { line });
        var book = new ProjectFinanceBook();
        book.RegisterProject(project, baseline, Guid.NewGuid());
        var unknownCost = new ProjectCostRecord(ProjectCostRecordId.New(), project.Id,
            ProjectCostLineId.New(), Amount(10m, currency), Time, "evidence");
        Assert.Throws<InvalidOperationException>(() => book.RecordCost(unknownCost, Guid.NewGuid()));
        Assert.Empty(book.GetSnapshot(project.Id).Costs);

        var invoice = new ProjectInvoice(ProjectInvoiceId.New(), project.Id,
            ProjectCostRecordId.New(), Amount(10m, currency), "supplier:INV-X", Time,
            ProjectInvoiceStatus.Validated);
        Assert.Throws<InvalidOperationException>(() => book.RegisterInvoice(invoice, Guid.NewGuid()));
        Assert.Empty(book.GetSnapshot(project.Id).Invoices);
    }

    [Fact]
    public void BaselineHistoryIsAppendOnlyAndCurrencyCannotChange()
    {
        var (book, project, currency, _, _) = CreateValidatedInvoice();
        var revision = ProjectBudgetBaseline.Propose(project.Id, 2, new[]
        {
            new ProjectBudgetLine(ProjectCostLineId.New(), "Revised materials",
                ProjectCostCategory.Materials, Amount(250m, currency), "Approved scope revision")
        }).Approve(Time.AddDays(1), Guid.NewGuid());
        book.AddBaseline(revision, Guid.NewGuid());

        Assert.Equal(new[] { 1, 2 }, book.GetSnapshot(project.Id).Baselines.Select(x => x.Version));
        Assert.Equal(250m, book.GetSnapshot(project.Id).CurrentBudget);
        var wrongCurrency = Currency();
        var invalid = ProjectBudgetBaseline.Propose(project.Id, 3, new[]
        {
            new ProjectBudgetLine(ProjectCostLineId.New(), "Wrong currency",
                ProjectCostCategory.Materials, Amount(1m, wrongCurrency), "Invalid")
        });
        Assert.Throws<InvalidOperationException>(() => book.AddBaseline(invalid, Guid.NewGuid()));
        Assert.Equal(2, book.GetSnapshot(project.Id).Baselines.Count);
    }

    [Fact]
    public void SnapshotPreservesNegativeBudgetVarianceInsteadOfHidingOverrun()
    {
        var (book, project, _, _, _) = CreateValidatedInvoice(cost: 250m, invoice: 100m);
        var snapshot = book.GetSnapshot(project.Id);
        Assert.Equal(-50m, snapshot.BudgetRemainingAfterIncurredCost);
        Assert.Equal(250m, snapshot.IncurredCost);
    }

    [Fact]
    public void OneLedgerReceiptCannotSettleTwoProjectPayments()
    {
        var (book, project, currency, _, invoice) = CreateValidatedInvoice();
        var receiptId = Guid.NewGuid();
        book.RecordPayment(Payment(project, invoice, currency, 10m, receiptId), Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() =>
            book.RecordPayment(Payment(project, invoice, currency, 10m, receiptId), Guid.NewGuid()));
        Assert.Single(book.GetSnapshot(project.Id).Payments);
    }
}
