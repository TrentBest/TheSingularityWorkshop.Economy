namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Process-local coordinator for project-finance records. It aggregates domain facts and
/// protects their identities; it does not execute payments, authorize spending, or persist state.
/// </summary>
public sealed class ProjectFinanceBook
{
    private readonly object _sync = new();
    private readonly Dictionary<CapitalProjectId, CapitalProject> _projects = new();
    private readonly Dictionary<CapitalProjectId, SortedDictionary<int, ProjectBudgetBaseline>> _baselines = new();
    private readonly Dictionary<ProjectFundingCommitmentId, ProjectFundingCommitment> _funding = new();
    private readonly Dictionary<ProjectCostRecordId, ProjectCostRecord> _costs = new();
    private readonly Dictionary<ProjectInvoiceId, ProjectInvoice> _invoices = new();
    private readonly Dictionary<ProjectPaymentId, ProjectPayment> _payments = new();
    private readonly HashSet<Guid> _ledgerOperationIds = new();
    private readonly Dictionary<Guid, string> _operations = new();

    /// <summary>Registers a project and its first budget snapshot as one atomic operation.</summary>
    public void RegisterProject(CapitalProject project, ProjectBudgetBaseline baseline, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(baseline);
        ValidateOperationId(operationId);
        if (baseline.ProjectId != project.Id || baseline.Version != 1)
            throw new InvalidOperationException("A project must begin with its own version-one budget baseline.");

        lock (_sync)
        {
            var fingerprint = $"project:{project.Id.Value:N}:{project.Sponsor.Value:N}:{project.Name}:{project.Scope}:{project.CreatedAt:O}:{baselineFingerprint(baseline)}";
            if (Replay(operationId, fingerprint)) return;
            if (_projects.ContainsKey(project.Id))
                throw new InvalidOperationException("The project is already registered.");
            _projects.Add(project.Id, project);
            _baselines.Add(project.Id, new SortedDictionary<int, ProjectBudgetBaseline> { [1] = baseline });
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>Adds an append-only baseline revision. Versions must increase by exactly one.</summary>
    public void AddBaseline(ProjectBudgetBaseline baseline, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ValidateOperationId(operationId);
        lock (_sync)
        {
            var history = GetBaselines(baseline.ProjectId);
            var fingerprint = $"baseline:{baselineFingerprint(baseline)}";
            if (Replay(operationId, fingerprint)) return;
            if (baseline.Version != history.Keys.Max() + 1)
                throw new InvalidOperationException("A baseline revision must be the next sequential version.");
            var first = history.Values.First();
            if (baseline.CurrencyId != first.CurrencyId)
                throw new InvalidOperationException("A project cannot change its baseline currency.");
            history.Add(baseline.Version, baseline);
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>Registers a funding promise; it is not cash received or spending authority.</summary>
    public void RegisterFunding(ProjectFundingCommitment commitment, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(commitment);
        ValidateOperationId(operationId);
        lock (_sync)
        {
            var baseline = GetCurrentBaseline(commitment.ProjectId);
            var fingerprint = $"funding:{commitment.Id.Value:N}:{commitment.ProjectId.Value:N}:{commitment.Source.Id.Value:N}:{commitment.Source.Name}:{commitment.Source.Kind}:{commitment.Source.CurrencyId.Value:N}:{commitment.Source.Restriction}:{commitment.Amount.Value}:{commitment.Amount.CurrencyId.Value:N}:{commitment.CommittedAt:O}:{commitment.ExpectedAt:O}:{commitment.IsConditional}";
            if (Replay(operationId, fingerprint)) return;
            if (commitment.Amount.CurrencyId != baseline.CurrencyId)
                throw new InvalidOperationException("Funding currency must match the project's currency.");
            if (_funding.ContainsKey(commitment.Id))
                throw new InvalidOperationException("The funding commitment is already registered.");
            _funding.Add(commitment.Id, commitment);
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>Records recognized cost against a line in the current or a historical baseline.</summary>
    public void RecordCost(ProjectCostRecord cost, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(cost);
        ValidateOperationId(operationId);
        lock (_sync)
        {
            var baselines = GetBaselines(cost.ProjectId);
            var fingerprint = $"cost:{cost.Id.Value:N}:{cost.ProjectId.Value:N}:{cost.BudgetLineId.Value:N}:{cost.Amount.Value}:{cost.Amount.CurrencyId.Value:N}:{cost.IncurredAt:O}:{cost.EvidenceReference}";
            if (Replay(operationId, fingerprint)) return;
            if (cost.Amount.CurrencyId != baselines.Values.First().CurrencyId)
                throw new InvalidOperationException("Cost currency must match the project currency.");
            if (!baselines.Values.Any(b => b.Lines.Any(line => line.Id == cost.BudgetLineId)))
                throw new InvalidOperationException("The cost must reference a line in the project's baseline history.");
            if (_costs.ContainsKey(cost.Id))
                throw new InvalidOperationException("The cost record is already registered.");
            _costs.Add(cost.Id, cost);
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>Registers an invoice only when its recognized cost exists and amount does not exceed it.</summary>
    public void RegisterInvoice(ProjectInvoice invoice, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ValidateOperationId(operationId);
        lock (_sync)
        {
            var fingerprint = $"invoice:{invoice.Id.Value:N}:{invoice.ProjectId.Value:N}:{invoice.CostRecordId.Value:N}:{invoice.Amount.Value}:{invoice.Amount.CurrencyId.Value:N}:{invoice.SupplierReference}:{invoice.ReceivedAt:O}:{invoice.Status}";
            if (Replay(operationId, fingerprint)) return;
            if (!_costs.TryGetValue(invoice.CostRecordId, out var cost) || cost.ProjectId != invoice.ProjectId)
                throw new InvalidOperationException("The invoice must reference a recognized cost in the same project.");
            if (invoice.Amount.CurrencyId != cost.Amount.CurrencyId || invoice.Amount.Value > cost.Amount.Value)
                throw new InvalidOperationException("Invoice amount must use the cost currency and cannot exceed recognized cost.");
            if (invoice.Status is ProjectInvoiceStatus.Draft or ProjectInvoiceStatus.Rejected or ProjectInvoiceStatus.Cancelled)
                throw new InvalidOperationException("Only submitted, validated, or disputed invoices can be registered.");
            if (_invoices.ContainsKey(invoice.Id))
                throw new InvalidOperationException("The invoice is already registered.");
            var previouslyInvoiced = _invoices.Values.Where(x => x.CostRecordId == cost.Id && x.Status != ProjectInvoiceStatus.Rejected && x.Status != ProjectInvoiceStatus.Cancelled).Sum(x => x.Amount.Value);
            if (checked(previouslyInvoiced + invoice.Amount.Value) > cost.Amount.Value)
                throw new InvalidOperationException("Cumulative invoices cannot exceed the recognized cost.");
            _invoices.Add(invoice.Id, invoice);
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>
    /// Records a partial or final payment against a validated invoice. The ledger transfer must
    /// already exist; its operation identity can be linked to only one project payment.
    /// </summary>
    public void RecordPayment(ProjectPayment payment, Guid operationId)
    {
        ArgumentNullException.ThrowIfNull(payment);
        ValidateOperationId(operationId);
        lock (_sync)
        {
            var receipt = payment.LedgerReceipt;\n            var postings = string.Join(",", (receipt.Postings ?? Array.Empty<SimulationLedgerPosting>()).Select(p => $"{p.AccountId:N}/{p.CurrencyId.Value:N}/{p.Delta}"));\n            var fingerprint = $"payment:{payment.Id.Value:N}:{payment.ProjectId.Value:N}:{payment.InvoiceId.Value:N}:{payment.Amount.Value}:{payment.Amount.CurrencyId.Value:N}:{payment.PaidAt:O}:{receipt.OperationId:N}:{receipt.Kind}:{receipt.FromAccountId}:{receipt.ToAccountId}:{receipt.Amount.Value}:{receipt.Amount.CurrencyId.Value:N}:{receipt.OccurredAt:O}:{postings}";
            if (Replay(operationId, fingerprint)) return;
            if (!_invoices.TryGetValue(payment.InvoiceId, out var invoice) || invoice.ProjectId != payment.ProjectId)
                throw new InvalidOperationException("The payment must reference an invoice in the same project.");
            if (invoice.Status != ProjectInvoiceStatus.Validated)
                throw new InvalidOperationException("Only a validated invoice can be paid.");
            if (payment.Amount.CurrencyId != invoice.Amount.CurrencyId)
                throw new InvalidOperationException("Payment currency must match the invoice currency.");
            if (_payments.ContainsKey(payment.Id))
                throw new InvalidOperationException("The payment is already registered.");
            if (_ledgerOperationIds.Contains(payment.LedgerReceipt.OperationId))
                throw new InvalidOperationException("A ledger transfer receipt can be linked to only one project payment.");
            var paid = _payments.Values.Where(p => p.InvoiceId == invoice.Id).Sum(p => p.Amount.Value);
            if (checked(paid + payment.Amount.Value) > invoice.Amount.Value)
                throw new InvalidOperationException("Cumulative payments cannot exceed the invoice amount.");

            _payments.Add(payment.Id, payment);
            _ledgerOperationIds.Add(payment.LedgerReceipt.OperationId);
            CommitOperation(operationId, fingerprint);
        }
    }

    /// <summary>Returns an immutable, internally consistent projection of the registered records.</summary>
    public ProjectFinanceSnapshot GetSnapshot(CapitalProjectId projectId)
    {
        lock (_sync)
        {
            if (!_projects.TryGetValue(projectId, out var project))
                throw new KeyNotFoundException("The project is not registered.");
            var baselines = Array.AsReadOnly(GetBaselines(projectId).Values.ToArray());
            var commitments = Array.AsReadOnly(_funding.Values.Where(x => x.ProjectId == projectId).ToArray());
            var costs = Array.AsReadOnly(_costs.Values.Where(x => x.ProjectId == projectId).ToArray());
            var invoices = Array.AsReadOnly(_invoices.Values.Where(x => x.ProjectId == projectId).ToArray());
            var payments = Array.AsReadOnly(_payments.Values.Where(x => x.ProjectId == projectId).ToArray());
            var current = baselines[^1];
            var incurred = costs.Sum(x => x.Amount.Value);
            var committed = commitments.Where(x => !x.IsConditional).Sum(x => x.Amount.Value);
            var invoiced = invoices.Where(x => x.Status == ProjectInvoiceStatus.Validated).Sum(x => x.Amount.Value);
            var paid = payments.Sum(x => x.Amount.Value);
            return new ProjectFinanceSnapshot(project, baselines, commitments, costs, invoices, payments,
                current.Total, committed, incurred, invoiced, paid,
                current.Total - incurred, Math.Max(0m, invoiced - paid));
        }
    }

    private SortedDictionary<int, ProjectBudgetBaseline> GetBaselines(CapitalProjectId id) =>
        _baselines.TryGetValue(id, out var history)
            ? history
            : throw new KeyNotFoundException("The project is not registered.");

    private ProjectBudgetBaseline GetCurrentBaseline(CapitalProjectId id) => GetBaselines(id).Values.Last();

    private bool Replay(Guid operationId, string fingerprint)
    {
        if (!_operations.TryGetValue(operationId, out var existing)) return false;
        if (!StringComparer.Ordinal.Equals(existing, fingerprint))
            throw new InvalidOperationException("The operation identifier was already used for a different project-finance request.");
        return true;
    }

    private void CommitOperation(Guid operationId, string fingerprint) => _operations.Add(operationId, fingerprint);

    private static string baselineFingerprint(ProjectBudgetBaseline baseline) =>\n        $"{baseline.ProjectId.Value:N}:{baseline.Version}:{baseline.CurrencyId.Value:N}:{baseline.ApprovedAt:O}:{baseline.ApprovalReference}:" +\n        string.Join(";", baseline.Lines.Select(line => $"{line.Id.Value:N}/{line.Name}/{line.Category}/{line.Amount.Value}/{line.Amount.CurrencyId.Value:N}/{line.EstimateBasis}"));\n\n    private static void ValidateOperationId(Guid operationId)
    {
        if (operationId == Guid.Empty)
            throw new ArgumentException("A project-finance operation identifier is required.", nameof(operationId));
    }
}

/// <summary>Read-only aggregate projection; all amounts share the project's explicit currency.</summary>
public sealed record ProjectFinanceSnapshot(
    CapitalProject Project,
    IReadOnlyList<ProjectBudgetBaseline> Baselines,
    IReadOnlyList<ProjectFundingCommitment> FundingCommitments,
    IReadOnlyList<ProjectCostRecord> Costs,
    IReadOnlyList<ProjectInvoice> Invoices,
    IReadOnlyList<ProjectPayment> Payments,
    decimal CurrentBudget,
    decimal UnconditionalFundingCommitted,
    decimal IncurredCost,
    decimal ValidatedInvoiceAmount,
    decimal PaidAmount,
    decimal BudgetRemainingAfterIncurredCost,
    decimal ValidatedPayablesRemaining);
