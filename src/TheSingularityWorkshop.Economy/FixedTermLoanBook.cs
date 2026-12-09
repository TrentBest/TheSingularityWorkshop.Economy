namespace TheSingularityWorkshop.Economy;

/// <summary>Stable identity for one fictional fixed-term loan.</summary>
public readonly record struct FixedTermLoanId(Guid Value)
{
    public static FixedTermLoanId New() => new(Guid.NewGuid());
}

/// <summary>One scheduled repayment allocated between principal and interest.</summary>
public sealed record FixedTermLoanPayment(
    Guid OperationId,
    int InstallmentNumber,
    SimulatedAmount Principal,
    SimulatedAmount Interest,
    SimulatedAmount Total,
    DateTimeOffset PaidAt,
    SimulationLedgerReceipt LedgerReceipt);

/// <summary>Immutable process-local projection of a fixed-term loan and its canonical cash receipts.</summary>
public sealed record FixedTermLoanSnapshot(
    FixedTermLoanId LoanId,
    EconomyEntityId Borrower,
    EconomyEntityId Lender,
    Guid BorrowerWalletAccountId,
    Guid LenderCashAccountId,
    Guid InterestIncomeAccountId,
    Guid DisbursementOperationId,
    SimulationLedgerReceipt DisbursementReceipt,
    SimulatedAmount OriginalPrincipal,
    decimal AnnualNominalRate,
    int TermMonths,
    DateOnly FirstPaymentDate,
    decimal OutstandingPrincipal,
    IReadOnlyList<FixedTermLoanInstallment> Schedule,
    IReadOnlyList<FixedTermLoanPayment> Payments)
{
    public bool IsPaidOff => OutstandingPrincipal == 0m;
    public int NextInstallmentNumber => Payments.Count + 1;
}

/// <summary>
/// Process-local fixed-term loan event book. Loan principal is tracked as an obligation projection;
/// all disbursement and repayment cash remains exclusively in SimulationLedger.
/// </summary>
/// <remarks>
/// Disbursement is one ledger transfer. Each scheduled repayment is one balanced ledger.Post:
/// borrower cash decreases by principal plus interest, lender cash receives principal, and the
/// interest-income account receives interest. The ledger operation is atomic across those cash
/// postings. The loan book and ledger are still separate volatile in-memory components; this is
/// not a durable cross-component transaction or crash-recovery protocol.
/// </remarks>
public sealed class FixedTermLoanBook
{
    private readonly object _sync = new();
    private readonly SimulationLedger _ledger;
    private readonly Dictionary<FixedTermLoanId, FixedTermLoanSnapshot> _loans = new();
    private readonly Dictionary<Guid, LoanOperationFingerprint> _operations = new();

    public FixedTermLoanBook(SimulationLedger ledger)
    {
        _ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
    }

    /// <summary>Creates the loan obligation and transfers its proceeds from lender cash to borrower cash.</summary>
    public FixedTermLoanSnapshot OriginateAndDisburse(
        FixedTermLoanId loanId,
        Guid disbursementOperationId,
        EconomyEntityId borrower,
        EconomyEntityId lender,
        Guid borrowerWalletAccountId,
        Guid lenderCashAccountId,
        Guid interestIncomeAccountId,
        SimulatedAmount principal,
        decimal annualNominalRate,
        int termMonths,
        DateOnly firstPaymentDate,
        DateTimeOffset disbursedAt)
    {
        if (loanId.Value == Guid.Empty || disbursementOperationId == Guid.Empty)
            throw new ArgumentException("Loan and disbursement operation identities are required.");
        if (borrower.Value == Guid.Empty)
            throw new ArgumentException("A borrower identity is required.", nameof(borrower));
        if (lender.Value == Guid.Empty)
            throw new ArgumentException("A lender identity is required.", nameof(lender));
        if (borrower == lender)
            throw new ArgumentException("Borrower and lender must be distinct economic entities.");
        if (borrowerWalletAccountId == Guid.Empty || lenderCashAccountId == Guid.Empty ||
            interestIncomeAccountId == Guid.Empty)
            throw new ArgumentException("Borrower, lender, and interest-income account identities are required.");
        if (new[] { borrowerWalletAccountId, lenderCashAccountId, interestIncomeAccountId }.Distinct().Count() != 3)
            throw new ArgumentException("Borrower, lender, and interest-income accounts must be distinct.");
        if (principal.Value <= 0m)
            throw new ArgumentOutOfRangeException(nameof(principal), "Loan principal must be positive.");

        var schedule = FixedTermLoanSchedule.Create(
            principal.Value,
            ResolveCurrency(principal.CurrencyId, lenderCashAccountId, borrowerWalletAccountId, interestIncomeAccountId),
            annualNominalRate,
            termMonths,
            firstPaymentDate);
        var fingerprint = new LoanOperationFingerprint(loanId, 0, true,
            borrower, lender, borrowerWalletAccountId, lenderCashAccountId, interestIncomeAccountId,
            principal, annualNominalRate, termMonths, firstPaymentDate);

        lock (_sync)
        {
            if (_operations.TryGetValue(disbursementOperationId, out var used))
            {
                if (used != fingerprint || !_loans.TryGetValue(loanId, out var replayed))
                    throw new InvalidOperationException("The disbursement operation identity was already used for a different loan request.");
                return replayed with
                {
                    DisbursementReceipt = replayed.DisbursementReceipt with { IsReplay = true }
                };
            }
            if (_loans.ContainsKey(loanId))
                throw new InvalidOperationException("The loan identity is already registered.");

            _ledger.ValidateAccountOwner(borrowerWalletAccountId, borrower);
            _ledger.ValidateAccountOwner(lenderCashAccountId, lender);
            _ledger.ValidateAccountOwner(interestIncomeAccountId, lender);
            _ledger.ValidateAccountCurrency(borrowerWalletAccountId, principal.CurrencyId);
            _ledger.ValidateAccountCurrency(lenderCashAccountId, principal.CurrencyId);
            _ledger.ValidateAccountCurrency(interestIncomeAccountId, principal.CurrencyId);
            _ = _ledger.GetBalance(lenderCashAccountId);
            _ = _ledger.GetBalance(interestIncomeAccountId);

            var receipt = _ledger.Transfer(
                disbursementOperationId, lenderCashAccountId, borrowerWalletAccountId,
                principal, disbursedAt);
            var loan = new FixedTermLoanSnapshot(
                loanId, borrower, lender, borrowerWalletAccountId, lenderCashAccountId,
                interestIncomeAccountId, disbursementOperationId, receipt, principal,
                annualNominalRate, termMonths, firstPaymentDate, principal.Value,
                schedule, Array.Empty<FixedTermLoanPayment>());
            _loans.Add(loanId, loan);
            _operations.Add(disbursementOperationId, fingerprint);
            return loan;
        }
    }

    /// <summary>Collects the exact next scheduled installment and allocates cash to principal and interest.</summary>
    public FixedTermLoanPayment MakeScheduledPayment(
        Guid operationId,
        FixedTermLoanId loanId,
        int installmentNumber,
        DateTimeOffset paidAt)
    {
        if (operationId == Guid.Empty)
            throw new ArgumentException("A payment operation identity is required.", nameof(operationId));
        if (loanId.Value == Guid.Empty)
            throw new ArgumentException("A loan identity is required.", nameof(loanId));
        if (installmentNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(installmentNumber));

        lock (_sync)
        {
            if (!_loans.TryGetValue(loanId, out var loan))
                throw new KeyNotFoundException("The fixed-term loan is not registered.");

            var fingerprint = new LoanOperationFingerprint(
                loanId, installmentNumber, false, loan.Borrower, loan.Lender,
                loan.BorrowerWalletAccountId, loan.LenderCashAccountId,
                loan.InterestIncomeAccountId, loan.OriginalPrincipal,
                loan.AnnualNominalRate, loan.TermMonths, loan.FirstPaymentDate);
            if (_operations.TryGetValue(operationId, out var used))
            {
                if (used != fingerprint)
                    throw new InvalidOperationException("The payment operation identity was already used for a different loan operation.");
                var prior = loan.Payments.SingleOrDefault(payment => payment.OperationId == operationId)
                    ?? throw new InvalidOperationException("The payment operation is recorded without its loan payment projection.");
                return prior with { LedgerReceipt = prior.LedgerReceipt with { IsReplay = true } };
            }

            if (loan.IsPaidOff)
                throw new InvalidOperationException("The loan is already paid off.");
            if (installmentNumber != loan.NextInstallmentNumber)
                throw new InvalidOperationException("Only the next unpaid installment can be collected.");

            var installment = loan.Schedule[installmentNumber - 1];
            if (installment.OpeningPrincipal != loan.OutstandingPrincipal)
                throw new InvalidOperationException("The schedule opening principal does not match the loan obligation projection.");

            var principal = new SimulatedAmount(installment.Principal, loan.OriginalPrincipal.CurrencyId);
            var interest = new SimulatedAmount(installment.Interest, loan.OriginalPrincipal.CurrencyId);
            var total = new SimulatedAmount(installment.TotalPayment, loan.OriginalPrincipal.CurrencyId);
            var postings = new List<SimulationLedgerPosting>
            {
                new(loan.BorrowerWalletAccountId, total.CurrencyId, -total.Value),
                new(loan.LenderCashAccountId, principal.CurrencyId, principal.Value)
            };
            if (interest.Value > 0m)
                postings.Add(new SimulationLedgerPosting(loan.InterestIncomeAccountId, interest.CurrencyId, interest.Value));

            var receipt = _ledger.Post(operationId, postings, paidAt);
            var payment = new FixedTermLoanPayment(
                operationId, installmentNumber, principal, interest, total, paidAt, receipt);
            var payments = loan.Payments.Append(payment).ToArray();
            _loans[loanId] = loan with
            {
                OutstandingPrincipal = installment.ClosingPrincipal,
                Payments = Array.AsReadOnly(payments)
            };
            _operations.Add(operationId, fingerprint);
            return payment;
        }
    }

    /// <summary>Returns the latest immutable loan projection.</summary>
    public FixedTermLoanSnapshot Get(FixedTermLoanId loanId)
    {
        lock (_sync)
            return _loans.TryGetValue(loanId, out var loan)
                ? loan
                : throw new KeyNotFoundException("The fixed-term loan is not registered.");
    }

    private SimulatedCurrency ResolveCurrency(
        SimulatedCurrencyId currencyId,
        Guid lenderCashAccountId,
        Guid borrowerWalletAccountId,
        Guid interestIncomeAccountId)
    {
        _ = lenderCashAccountId;
        _ = borrowerWalletAccountId;
        _ = interestIncomeAccountId;
        return _ledger.GetCurrency(currencyId);

    private readonly record struct LoanOperationFingerprint(
        FixedTermLoanId LoanId,
        int InstallmentNumber,
        bool IsDisbursement,
        EconomyEntityId Borrower,
        EconomyEntityId Lender,
        Guid BorrowerWalletAccountId,
        Guid LenderCashAccountId,
        Guid InterestIncomeAccountId,
        SimulatedAmount Principal,
        decimal AnnualNominalRate,
        int TermMonths,
        DateOnly FirstPaymentDate);
}
