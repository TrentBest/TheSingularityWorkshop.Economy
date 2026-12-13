namespace TheSingularityWorkshop.Economy;

/// <summary>One deterministic scheduled installment for a fictional fixed-term loan.</summary>
public sealed record FixedTermLoanInstallment(
    int Number, DateOnly DueDate, decimal OpeningPrincipal, decimal Principal,
    decimal Interest, decimal TotalPayment, decimal ClosingPrincipal);

/// <summary>
/// Deterministic amortization calculator for a fictional fixed-rate, monthly-installment loan.
/// It calculates obligations only; it does not create cash, post ledger entries, or approve credit.
/// </summary>
public static class FixedTermLoanSchedule
{
    /// <summary>
    /// Annual rate is a nominal decimal fraction (0.12 means 12%). Interest and payments are
    /// rounded to currency precision using midpoint-away-from-zero; the final installment
    /// clears remaining principal.
    /// </summary>
    public static IReadOnlyList<FixedTermLoanInstallment> Create(
        decimal principal, SimulatedCurrency currency, decimal annualNominalRate,
        int termMonths, DateOnly firstPaymentDate)
    {
        if (principal <= 0m)
            throw new ArgumentOutOfRangeException(nameof(principal), "Principal must be positive.");
        ArgumentNullException.ThrowIfNull(currency);
        if (decimal.Round(principal, currency.DecimalPlaces, MidpointRounding.AwayFromZero) != principal)
            throw new ArgumentOutOfRangeException(nameof(principal), "Principal exceeds currency precision.");
        if (annualNominalRate < 0m)
            throw new ArgumentOutOfRangeException(nameof(annualNominalRate), "The rate cannot be negative.");
        if (termMonths is < 1 or > 600)
            throw new ArgumentOutOfRangeException(nameof(termMonths), "Term must be between 1 and 600 months.");

        var monthlyRate = annualNominalRate / 12m;
        var regularPayment = monthlyRate == 0m
            ? decimal.Round(principal / termMonths, currency.DecimalPlaces, MidpointRounding.AwayFromZero)
            : decimal.Round(principal * monthlyRate /
                (1m - DecimalPower(1m + monthlyRate, termMonths)),
                currency.DecimalPlaces, MidpointRounding.AwayFromZero);

        var installments = new List<FixedTermLoanInstallment>(termMonths);
        var remaining = principal;
        for (var index = 1; index <= termMonths; index++)
        {
            var opening = remaining;
            var interest = decimal.Round(opening * monthlyRate, currency.DecimalPlaces,
                MidpointRounding.AwayFromZero);
            var payment = index == termMonths
                ? decimal.Round(opening + interest, currency.DecimalPlaces, MidpointRounding.AwayFromZero)
                : regularPayment;

            if (payment <= interest)
                throw new InvalidOperationException("The payment does not reduce principal; the schedule would negatively amortize.");

            var principalPaid = index == termMonths ? opening : decimal.Min(opening, payment - interest);
            remaining = decimal.Round(opening - principalPaid, currency.DecimalPlaces, MidpointRounding.AwayFromZero);
            var total = decimal.Round(principalPaid + interest, currency.DecimalPlaces, MidpointRounding.AwayFromZero);
            installments.Add(new FixedTermLoanInstallment(index, firstPaymentDate.AddMonths(index - 1),
                opening, principalPaid, interest, total, remaining));
        }

        if (remaining != 0m)
            throw new InvalidOperationException("The final installment did not clear the scheduled principal.");
        return Array.AsReadOnly(installments.ToArray());
    }

    private static decimal DecimalPower(decimal value, int exponent)
    {
        var result = 1m;
        for (var i = 0; i < exponent; i++)
            result = checked(result * value);
        return 1m / result;
    }
}
