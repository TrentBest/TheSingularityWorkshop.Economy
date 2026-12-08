(() => {
  const $ = (id) => document.getElementById(id);
  const money = (value, currency) => new Intl.NumberFormat(undefined, {
    minimumFractionDigits: currency.decimalPlaces, maximumFractionDigits: currency.decimalPlaces
  }).format(value) + " " + currency.symbol;
  const date = (value) => new Intl.DateTimeFormat(undefined, { dateStyle: "medium", timeZone: "UTC" }).format(new Date(value));
  const item = (title, detail, value) => {
    const li = document.createElement("li");
    const strong = document.createElement("strong"); strong.textContent = title;
    const span = document.createElement("span"); span.textContent = detail;
    const amount = document.createElement("b"); amount.textContent = value;
    li.append(strong, span, amount); return li;
  };
  fetch("assets/project-finance-scenario.json", { cache: "no-store" })
    .then(response => { if (!response.ok) throw new Error("Scenario artifact unavailable (" + response.status + ")"); return response.json(); })
    .then(data => {
      if (data.schema !== "economy.project-finance-scenario.v1") throw new Error("Unsupported scenario schema");
      const p = data.projection, c = data.currency;
      $("metric-budget").textContent = money(p.currentBudget, c);
      $("metric-funding").textContent = money(p.unconditionalFundingCommitted, c);
      $("metric-cost").textContent = money(p.incurredCost, c);
      $("metric-invoice").textContent = money(p.validatedInvoiceAmount, c);
      $("metric-paid").textContent = money(p.paidAmount, c);
      $("metric-payable").textContent = money(p.validatedPayablesRemaining, c);
      $("project-name").textContent = data.project.name;
      $("project-scope").textContent = data.project.scope;
      const ratio = p.currentBudget === 0 ? 0 : Math.max(0, Math.min(100, p.incurredCost / p.currentBudget * 100));
      $("budget-consumed").textContent = ratio.toFixed(1) + "%";
      $("budget-track-fill").style.width = ratio + "%";
      $("budget-remaining").textContent = money(p.budgetRemainingAfterIncurredCost, c) + " remaining after recognized cost";
      $("sponsor-balance").textContent = money(data.ledger.sponsorBalance, c);
      $("supplier-balance").textContent = money(data.ledger.supplierBalance, c);
      $("ledger-postings").textContent = data.ledger.sponsorJournalEntries + " sponsor / " + data.ledger.supplierJournalEntries + " supplier";
      const chain = $("evidence-chain"); chain.replaceChildren();
      chain.append(
        item("01 · Baseline approved", "Version " + data.baseline.version + " · " + date(data.generatedAt), money(data.baseline.budget, c)),
        item("02 · Funding committed", data.funding.commitments[0].source + " · commitment only", money(data.funding.committed, c)),
        item("03 · Cost recognized", data.costs[0].evidenceReference + " · " + date(data.costs[0].occurredAt), money(data.projection.incurredCost, c)),
        item("04 · Invoice validated", data.invoices[0].supplierReference + " · " + data.invoices[0].status, money(data.projection.validatedInvoiceAmount, c)),
        item("05 · Payment recorded", "Ledger transfer " + data.payments[0].ledgerOperationId, money(data.projection.paidAmount, c))
      );
      $("scenario-status").textContent = "SOURCE-DERIVED SCENARIO · VERIFIED";
      $("source-revision").textContent = "SOURCE SHA · " + data.sourceRevision.slice(0, 12);
    })
    .catch(error => {
      $("scenario-status").textContent = "SCENARIO UNAVAILABLE · " + error.message;
      $("evidence-chain").replaceChildren(item("No financial projection loaded", "The page will not substitute hand-authored figures.", "—"));
    });
})();
