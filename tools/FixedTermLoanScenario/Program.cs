using System.Text.Json;
using System.Text.Json.Serialization;
using TheSingularityWorkshop.Economy;

var outputPath = args.Length > 0 ? args[0] : "fixed-term-loan-scenario.json";
static Guid Id(string value) => Guid.Parse(value);

var at = new DateTimeOffset(2026, 12, 9, 12, 0, 0, TimeSpan.Zero);
var currency = new SimulatedCurrency(new SimulatedCurrencyId(Id("11000000-0000-0000-0000-000000000001")),
    "Singularity Credit", "SC", 2);
var borrower = new EconomyEntityId(Id("21000000-0000-0000-0000-000000000001"));
var lender = new EconomyEntityId(Id("21000000-0000-0000-0000-000000000002"));
var borrowerWallet = Id("31000000-0000-0000-0000-000000000001");
var lenderCash = Id("31000000-0000-0000-0000-000000000002");
var interestIncome = Id("31000000-0000-0000-0000-000000000003");
var ledger = new SimulationLedger();
ledger.RegisterAccount(new SimulationAccount(borrowerWallet, borrower, currency));
ledger.RegisterAccount(new SimulationAccount(lenderCash, lender, currency));
ledger.RegisterAccount(new SimulationAccount(interestIncome, lender, currency));
var welcomeGrant = ledger.Issue(Id("41000000-0000-0000-0000-000000000002"),
    borrowerWallet, new SimulatedAmount(1_000_000m, currency.Id), at);
var reserveIssue = ledger.Issue(Id("41000000-0000-0000-0000-000000000001"),
    lenderCash, new SimulatedAmount(250_000m, currency.Id), at);

var book = new FixedTermLoanBook(ledger);
var loanId = new FixedTermLoanId(Id("51000000-0000-0000-0000-000000000001"));
var loan = book.OriginateAndDisburse(
    loanId, Id("61000000-0000-0000-0000-000000000001"),
    borrower, lender, borrowerWallet, lenderCash, interestIncome,
    new SimulatedAmount(25_000m, currency.Id), 0.12m, 36,
    new DateOnly(2027, 1, 15), at.AddMinutes(1));
var firstInstallment = loan.Schedule[0];
var payment = book.MakeScheduledPayment(
    Id("61000000-0000-0000-0000-000000000002"),
    loanId, 1, firstInstallment.DueDate.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc));
var current = book.Get(loanId);
var statement = FixedTermLoanStatementBuilder.Create(current, new DateOnly(2027, 1, 1),
    new DateOnly(2027, 1, 31), new DateOnly(2027, 1, 31));

if (current.OriginalPrincipal.Value != 25_000m ||
    current.OutstandingPrincipal != firstInstallment.ClosingPrincipal ||
    payment.Principal.Value != firstInstallment.Principal ||
    payment.Interest.Value != firstInstallment.Interest ||
    payment.Total.Value != firstInstallment.TotalPayment ||
    ledger.GetBalance(borrowerWallet) != 1_025_000m - firstInstallment.TotalPayment ||
    ledger.GetBalance(lenderCash) != 225_000m + firstInstallment.Principal ||
    ledger.GetBalance(interestIncome) != firstInstallment.Interest ||
    payment.LedgerReceipt.Postings?.Count != 3 ||
    statement.OpeningPrincipal.Value != 25_000m ||
    statement.PrincipalRepaid.Value != firstInstallment.Principal ||
    statement.InterestPaid.Value != firstInstallment.Interest ||
    statement.ClosingPrincipal.Value != firstInstallment.ClosingPrincipal ||
    statement.Entries.Count != 1)
    throw new InvalidOperationException("The fixed-term loan book/ledger scenario failed its domain assertions.");

var document = new
{
    schema = "economy.fixed-term-loan-scenario.v1",
    sourceRevision = Environment.GetEnvironmentVariable("SOURCE_SHA") ?? "local-unpinned",
    scenario = "singularity-casino-vip-credit",
    generatedAt = at,
    currency = new { currency.Name, currency.Symbol, currency.DecimalPlaces },
    borrower = new { id = borrower.Value, label = "VIP guest (fictional scenario)" },
    lender = new { id = lender.Value, label = "Singularity Casino (fictional institution)" },
    terms = new
    {
        loanId = loan.LoanId.Value,
        originalPrincipal = loan.OriginalPrincipal.Value,
        annualNominalRate = loan.AnnualNominalRate,
        termMonths = loan.TermMonths,
        firstPaymentDate = loan.FirstPaymentDate,
        outstandingPrincipalAfterFirstPayment = current.OutstandingPrincipal,
        nextInstallmentNumber = current.NextInstallmentNumber
    },
    schedule = current.Schedule.Select(item => new
    {
        item.Number, dueDate = item.DueDate, item.OpeningPrincipal, item.Principal,
        item.Interest, item.TotalPayment, item.ClosingPrincipal
    }),
    firstPayment = new
    {
        payment.OperationId,
        payment.InstallmentNumber,
        principal = payment.Principal.Value,
        interest = payment.Interest.Value,
        total = payment.Total.Value,
        payment.PaidAt,
        ledgerReceiptKind = payment.LedgerReceipt.Kind.ToString(),
        postings = payment.LedgerReceipt.Postings
    },
    vipWelcomeGrant = new
    {
        operationId = welcomeGrant.OperationId,
        amount = welcomeGrant.Amount.Value,
        ledgerReceiptKind = welcomeGrant.Kind.ToString(),
        accountId = borrowerWallet
    },
    statement = new
    {
        periodStart = statement.PeriodStart,
        periodEnd = statement.PeriodEnd,
        asOfDate = statement.AsOfDate,
        openingPrincipal = statement.OpeningPrincipal.Value,
        disbursedPrincipal = statement.DisbursedPrincipal.Value,
        principalRepaid = statement.PrincipalRepaid.Value,
        interestPaid = statement.InterestPaid.Value,
        closingPrincipal = statement.ClosingPrincipal.Value,
        borrowerCashIn = statement.BorrowerCashIn.Value,
        borrowerCashOut = statement.BorrowerCashOut.Value,
        entries = statement.Entries.Select(entry => new
        {
            kind = entry.Kind.ToString(),
            entry.OperationId,
            entry.OccurredAt,
            entry.PrincipalChange,
            entry.Interest,
            entry.BorrowerCashChange,
            ledgerOperationId = entry.LedgerReceipt.OperationId
        })
    },
    reserve = new
    {
        issuanceOperationId = reserveIssue.OperationId,
        originalReserve = 250_000m
    },
    ledger = new
    {
        disbursementOperationId = loan.DisbursementReceipt.OperationId,
        borrowerWalletBalance = ledger.GetBalance(borrowerWallet),
        lenderCashBalance = ledger.GetBalance(lenderCash),
        interestIncomeBalance = ledger.GetBalance(interestIncome),
        borrowerJournalEntries = ledger.GetEntries(borrowerWallet).Count,
        lenderJournalEntries = ledger.GetEntries(lenderCash).Count,
        interestJournalEntries = ledger.GetEntries(interestIncome).Count
    },
    boundaries = new[]
    {
        "fictional-currency-only",
        "process-local-and-volatile",
        "fixed-rate-monthly-amortization",
        "vip-welcome-is-explicit-simulated-issuance",
        "loan-proceeds-are-not-income",
        "principal-and-interest-are-separate-cash-postings",
        "ledger-linked-disbursement-and-repayment",
        "no-underwriting-or-credit-decision",
        "no-browser-host-connection",
        "no-real-money-or-provider-integration"
    }
};
var options = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never
};
options.Converters.Add(new JsonStringEnumConverter());
var json = JsonSerializer.Serialize(document, options) + Environment.NewLine;
var fullPath = Path.GetFullPath(outputPath);
Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
await File.WriteAllTextAsync(fullPath, json);
Console.WriteLine($"Generated source-derived fixed-term loan scenario: {fullPath}");
