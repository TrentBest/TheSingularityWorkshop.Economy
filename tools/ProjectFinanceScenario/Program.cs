using System.Text.Json;
using System.Text.Json.Serialization;
using TheSingularityWorkshop.Economy;

var outputPath = args.Length > 0 ? args[0] : "project-finance-scenario.json";
var at = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
static Guid Id(string value) => Guid.Parse(value);
static SimulatedAmount Amount(decimal value, SimulatedCurrency currency) => new(value, currency.Id);

var currency = new SimulatedCurrency(new SimulatedCurrencyId(Id("10000000-0000-0000-0000-000000000001")),
    "Project Credit", "PC", 2);
var sponsor = new EconomyEntityId(Id("20000000-0000-0000-0000-000000000001"));
var supplier = new EconomyEntityId(Id("20000000-0000-0000-0000-000000000002"));
var project = new CapitalProject(new CapitalProjectId(Id("30000000-0000-0000-0000-000000000001")),
    sponsor, "Exchange Hall Demonstrator", "A fictional, inspectable capital-project lifecycle.", at);
var line = new ProjectBudgetLine(new ProjectCostLineId(Id("40000000-0000-0000-0000-000000000001")),
    "Hall construction", ProjectCostCategory.ConstructionAndInstallation,
    Amount(500m, currency), "Illustrative fixed baseline");
var baseline = ProjectBudgetBaseline.Propose(project.Id, 1, [line])
    .Approve(at, Id("50000000-0000-0000-0000-000000000001"));
var book = new ProjectFinanceBook();
book.RegisterProject(project, baseline, Id("60000000-0000-0000-0000-000000000001"));

var fundingSource = new ProjectFundingSource(
    new ProjectFundingSourceId(Id("70000000-0000-0000-0000-000000000001")),
    "Workshop sponsor allocation", ProjectFundingSourceKind.SponsorContribution, currency.Id);
book.RegisterFunding(new ProjectFundingCommitment(
    new ProjectFundingCommitmentId(Id("80000000-0000-0000-0000-000000000001")),
    project.Id, fundingSource, Amount(400m, currency), at), Id("60000000-0000-0000-0000-000000000002"));

var cost = new ProjectCostRecord(new ProjectCostRecordId(Id("90000000-0000-0000-0000-000000000001")),
    project.Id, line.Id, Amount(200m, currency), at.AddDays(2), "fictional-evidence:delivery-001");
book.RecordCost(cost, Id("60000000-0000-0000-0000-000000000003"));
var invoice = new ProjectInvoice(new ProjectInvoiceId(Id("a0000000-0000-0000-0000-000000000001")),
    project.Id, cost.Id, Amount(150m, currency), "fictional-supplier:invoice-001",
    at.AddDays(3), ProjectInvoiceStatus.Validated);
book.RegisterInvoice(invoice, Id("60000000-0000-0000-0000-000000000004"));

var ledger = new SimulationLedger();
var sponsorAccount = Id("b0000000-0000-0000-0000-000000000001");
var supplierAccount = Id("b0000000-0000-0000-0000-000000000002");
ledger.RegisterAccount(new SimulationAccount(sponsorAccount, sponsor, currency));
ledger.RegisterAccount(new SimulationAccount(supplierAccount, supplier, currency));
var issuance = ledger.Issue(Id("c0000000-0000-0000-0000-000000000001"),
    sponsorAccount, Amount(400m, currency), at.AddDays(1));
var transfer = ledger.Transfer(Id("c0000000-0000-0000-0000-000000000002"),
    sponsorAccount, supplierAccount, Amount(100m, currency), at.AddDays(4));
book.RecordPayment(new ProjectPayment(
    new ProjectPaymentId(Id("d0000000-0000-0000-0000-000000000001")),
    project.Id, invoice.Id, Amount(100m, currency), at.AddDays(4), transfer),
    Id("60000000-0000-0000-0000-000000000005"));

var snapshot = book.GetSnapshot(project.Id);
if (snapshot.CurrentBudget != 500m || snapshot.UnconditionalFundingCommitted != 400m ||
    snapshot.IncurredCost != 200m || snapshot.ValidatedInvoiceAmount != 150m ||
    snapshot.PaidAmount != 100m || snapshot.BudgetRemainingAfterIncurredCost != 300m ||
    snapshot.ValidatedPayablesRemaining != 50m || ledger.GetBalance(sponsorAccount) != 300m ||
    ledger.GetBalance(supplierAccount) != 100m)
    throw new InvalidOperationException("The generated ProjectFinanceBook/SimulationLedger scenario failed its domain assertions.");

var document = new
{
    schema = "economy.project-finance-scenario.v1",
    sourceRevision = Environment.GetEnvironmentVariable("SOURCE_SHA") ?? "local-unpinned",
    scenario = "exchange-hall-capital-project",
    generatedAt = at,
    currency = new { currency.Name, currency.Symbol, currency.DecimalPlaces },
    project = new { id = project.Id.Value, project.Name, project.Scope, sponsor = sponsor.Value },
    baseline = new { version = baseline.Version, approved = baseline.IsApproved, budget = snapshot.CurrentBudget,
        lines = baseline.Lines.Select(x => new { id = x.Id.Value, x.Name, category = x.Category.ToString(),
            amount = x.Amount.Value, estimateBasis = x.EstimateBasis }) },
    funding = new { committed = snapshot.UnconditionalFundingCommitted,
        commitments = snapshot.FundingCommitments.Select(x => new { id = x.Id.Value, source = x.Source.Name,
            kind = x.Source.Kind.ToString(), amount = x.Amount.Value, conditional = x.IsConditional }) },
    costs = snapshot.Costs.Select(x => new { id = x.Id.Value, amount = x.Amount.Value,
        occurredAt = x.IncurredAt, evidenceReference = x.EvidenceReference }),
    invoices = snapshot.Invoices.Select(x => new { id = x.Id.Value, amount = x.Amount.Value,
        status = x.Status.ToString(), supplierReference = x.SupplierReference }),
    payments = snapshot.Payments.Select(x => new { id = x.Id.Value, amount = x.Amount.Value,
        paidAt = x.PaidAt, ledgerOperationId = x.LedgerReceipt.OperationId,
        ledgerReceiptKind = x.LedgerReceipt.Kind.ToString(), ledgerPostings = x.LedgerReceipt.Postings }),
    projection = new { snapshot.CurrentBudget, snapshot.UnconditionalFundingCommitted, snapshot.IncurredCost,
        snapshot.ValidatedInvoiceAmount, snapshot.PaidAmount, snapshot.BudgetRemainingAfterIncurredCost,
        snapshot.ValidatedPayablesRemaining },
    ledger = new { issuanceOperationId = issuance.OperationId, transferOperationId = transfer.OperationId,
        sponsorBalance = ledger.GetBalance(sponsorAccount), supplierBalance = ledger.GetBalance(supplierAccount),
        sponsorJournalEntries = ledger.GetEntries(sponsorAccount).Count,
        supplierJournalEntries = ledger.GetEntries(supplierAccount).Count },
    boundaries = new[] { "fictional-currency-only", "process-local-and-volatile",
        "funding-commitment-is-not-cash-receipt", "payment-links-an-existing-ledger-transfer",
        "no-real-money-or-provider-integration", "no-host-spending-authorization" }
};
var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.Never };
options.Converters.Add(new JsonStringEnumConverter());
var json = JsonSerializer.Serialize(document, options) + Environment.NewLine;
var fullPath = Path.GetFullPath(outputPath);
Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
await File.WriteAllTextAsync(fullPath, json);
Console.WriteLine($"Generated source-derived project-finance scenario: {fullPath}");
