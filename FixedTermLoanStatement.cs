namespace TheSingularityWorkshop.Economy;

/// <summary>Identifies a cash/obligation event shown on a fixed-term loan statement.</summary>
public enum FixedTermLoanStatementEntryKind
{
    Disbursement,
    ScheduledRepayment
}

/// <summary>One immutable source event in a fixed-term loan statement.</summary>
public sealed record FixedTermLoanStatementEntry(
    FixedTermLoanStatementEntryKind Kind,
    Guid OperationId,
    DateTimeOffset OccurredAt,
    decimal PrincipalChange,
    decimal Interest,
    decimal BorrowerCashChange,
    SimulatedCurrencyId CurrencyId,
    SimulationLedgerReceipt LedgerReceipt);

/// <summary>
/// Deterministic period projection over one process-local fixed-term loan snapshot.
/// It is a derived view, never a balance authority or mutable accounting record.
/// </summary>
public sealed record FixedTermLoanStatement(
    FixedTermLoanId LoanId,
    EconomyEntityId Borrower,
    EconomyEntityId Lender,
    SimulatedCurrencyId CurrencyId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    DateOnly AsOfDate,
    SimulatedAmount OpeningPrincipal,
    SimulatedAmount DisbursedPrincipal,
    SimulatedAmount PrincipalRepaid,
    SimulatedAmount InterestPaid,
    SimulatedAmount ClosingPrincipal,
    SimulatedAmount BorrowerCashIn,
    SimulatedAmount BorrowerCashOut,
    IReadOnlyList<FixedTermLoanStatementEntry> Entries);

/// <summary>Builds deterministic statement projections from a fixed-term loan snapshot and its ledger receipts.</summary>
public static class FixedTermLoanStatementBuilder
{
    /// <summary>
    /// Projects disbursement and scheduled repayment receipts into an inclusive UTC-date period.
    /// As-of is the reporting knowledge boundary; the period end cannot be later than that boundary.
    /// </summary>
    public static FixedTermLoanStatement Create(
        FixedTermLoanSnapshot loan,
        DateOnly periodStart,
        DateOnly periodEnd,
        DateOnly asOfDate)
    {
        ArgumentNullException.ThrowIfNull(loan);
        if (periodStart > periodEnd)
            throw new ArgumentException("The statement period start cannot be after its end.", nameof(periodStart));
        if (periodEnd > asOfDate)
            throw new ArgumentException("The statement period cannot extend beyond its as-of date.", nameof(asOfDate));

        var currencyId = loan.OriginalPrincipal.CurrencyId;
        var allEntries = new List<FixedTermLoanStatementEntry>
        {
            new(
                FixedTermLoanStatementEntryKind.Disbursement,
                loan.DisbursementReceipt.OperationId,
                loan.DisbursementReceipt.OccurredAt,
                loan.OriginalPrincipal.Value,
                0m,
                loan.OriginalPrincipal.Value,
                currencyId,
                loan.DisbursementReceipt)
        };

        foreach (var payment in loan.Payments)
        {
            if (payment.Principal.CurrencyId != currencyId ||
                payment.Interest.CurrencyId != currencyId ||
                payment.Total.CurrencyId != currencyId)
                throw new InvalidOperationException("A loan statement cannot combine different simulated currencies.");

            allEntries.Add(new FixedTermLoanStatementEntry(
                FixedTermLoanStatementEntryKind.ScheduledRepayment,
                payment.OperationId,
                payment.PaidAt,
                -payment.Principal.Value,
                payment.Interest.Value,
                -payment.Total.Value,
                currencyId,
                payment.LedgerReceipt));
        }

        var eligible = allEntries
            .Where(entry => DateOnly.FromDateTime(entry.OccurredAt.UtcDateTime) <= asOfDate)
            .OrderBy(entry => entry.OccurredAt)
            .ThenBy(entry => entry.OperationId)
            .ToArray();

        var opening = eligible
            .Where(entry => DateOnly.FromDateTime(entry.OccurredAt.UtcDateTime) < periodStart)
            .Sum(entry => entry.PrincipalChange);
        var entries = eligible
            .Where(entry =>
            {
                var date = DateOnly.FromDateTime(entry.OccurredAt.UtcDateTime);
                return date >= periodStart && date <= periodEnd;
            })
            .ToArray();

        var disbursed = entries
            .Where(entry => entry.Kind == FixedTermLoanStatementEntryKind.Disbursement)
            .Sum(entry => entry.PrincipalChange);
        var principalRepaid = -entries
            .Where(entry => entry.Kind == FixedTermLoanStatementEntryKind.ScheduledRepayment)
            .Sum(entry => entry.PrincipalChange);
        var interestPaid = entries.Sum(entry => entry.Interest);
        var borrowerCashIn = entries.Where(entry => entry.BorrowerCashChange > 0m).Sum(entry => entry.BorrowerCashChange);
        var borrowerCashOut = -entries.Where(entry => entry.BorrowerCashChange < 0m).Sum(entry => entry.BorrowerCashChange);
        var closing = checked(opening + disbursed - principalRepaid);
        if (opening < 0m || closing < 0m || disbursed < 0m || principalRepaid < 0m || interestPaid < 0m)
            throw new InvalidOperationException("The loan statement projection produced an invalid negative principal or component.");

        return new FixedTermLoanStatement(
            loan.LoanId,
            loan.Borrower,
            loan.Lender,
            currencyId,
            periodStart,
            periodEnd,
            asOfDate,
            new SimulatedAmount(opening, currencyId),
            new SimulatedAmount(disbursed, currencyId),
            new SimulatedAmount(principalRepaid, currencyId),
            new SimulatedAmount(interestPaid, currencyId),
            new SimulatedAmount(closing, currencyId),
            new SimulatedAmount(borrowerCashIn, currencyId),
            new SimulatedAmount(borrowerCashOut, currencyId),
            Array.AsReadOnly(entries));
    }
}
