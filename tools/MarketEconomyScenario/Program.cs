using System.Text.Json;
using System.Text.Json.Serialization;
using TheSingularityWorkshop.Economy;

var outputPath = args.Length > 0 ? args[0] : "market-economy-scenario.json";
var result = MarketEconomyScenario.Run();
var expectedBalances = new Dictionary<MarketEconomyAccountRole, decimal>
{
    [MarketEconomyAccountRole.CentralBankTreasury] = 9_400m,
    [MarketEconomyAccountRole.CommercialBankClearing] = 0m,
    [MarketEconomyAccountRole.CommercialBankReserves] = 2m,
    [MarketEconomyAccountRole.EmployerTreasury] = 458m,
    [MarketEconomyAccountRole.HouseholdDeposit] = 115m,
    [MarketEconomyAccountRole.MerchantTreasury] = 25m
};
var actualTotal = result.Balances.Values.Sum();
if (actualTotal != result.TotalIssued ||
    expectedBalances.Any(pair => result.Balances.GetValueOrDefault(pair.Key) != pair.Value))
    throw new InvalidOperationException("MarketEconomyScenario failed its ledger-derived balance or conservation assertions.");

var document = new
{
    schema = "economy.market-economy-scenario.v1",
    sourceRevision = Environment.GetEnvironmentVariable("SOURCE_SHA") ?? "local-unpinned",
    scenario = "deterministic-multi-institution-market-economy",
    currency = new { name = result.Currency.Name, symbol = result.Currency.Symbol, decimalPlaces = result.Currency.DecimalPlaces },
    totalIssued = result.TotalIssued,
    balances = result.Balances.OrderBy(pair => pair.Key).Select(pair => new
    {
        role = pair.Key.ToString(),
        amount = pair.Value
    }),
    events = result.Events.Select(item => new
    {
        operationId = item.OperationId,
        kind = item.Kind.ToString(),
        amount = item.Amount.Value,
        occurredAt = item.OccurredAt,
        receiptKind = item.LedgerReceipt.Kind.ToString(),
        receiptOperationId = item.LedgerReceipt.OperationId,
        postingCount = item.LedgerReceipt.Postings?.Count ?? 0
    }),
    invariants = new
    {
        valueConserved = actualTotal == result.TotalIssued,
        allEventsHaveReceipts = result.Events.All(item => item.LedgerReceipt.OperationId == item.OperationId),
        uniqueOperationIds = result.Events.Select(item => item.OperationId).Distinct().Count() == result.Events.Count
    },
    boundaries = new[]
    {
        "fictional-currency-only",
        "closed-deterministic-scenario",
        "ledger-derived-balances",
        "process-local-and-volatile",
        "not-a-bank-or-payment-service",
        "no-deposit-creation-or-lending",
        "no-securities-or-external-settlement"
    }
};
if (!document.invariants.allEventsHaveReceipts || !document.invariants.uniqueOperationIds)
    throw new InvalidOperationException("Market economy event/receipt identity invariants failed.");

var options = new JsonSerializerOptions { WriteIndented = true };
options.Converters.Add(new JsonStringEnumConverter());
var json = JsonSerializer.Serialize(document, options) + Environment.NewLine;
var directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
if (directory is not null) Directory.CreateDirectory(directory);
await File.WriteAllTextAsync(outputPath, json);
Console.WriteLine($"Wrote {result.Events.Count} receipt-linked events and {result.Balances.Count} ledger-derived balances to {outputPath}.");
