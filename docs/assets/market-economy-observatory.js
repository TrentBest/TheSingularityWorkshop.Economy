const status = document.querySelector("#scenario-status");
const amount = value => Number(value).toLocaleString(undefined, { maximumFractionDigits: 2 });
const labels = {
  CentralBankTreasury: "Central-bank treasury",
  CommercialBankClearing: "Commercial-bank clearing",
  CommercialBankReserves: "Commercial-bank reserves",
  EmployerTreasury: "Employer treasury",
  HouseholdDeposit: "Household deposit",
  MerchantTreasury: "Merchant treasury"
};
try {
  const response = await fetch(new URL("./assets/market-economy-scenario.json", document.baseURI), { cache: "no-store" });
  if (!response.ok) throw new Error(`Evidence request failed: HTTP ${response.status}`);
  const scenario = await response.json();
  if (scenario.schema !== "economy.market-economy-scenario.v1") throw new Error("Unsupported scenario evidence schema.");
  if (!scenario.invariants?.valueConserved) throw new Error("The generated scenario did not pass its value-conservation assertion.");
  document.querySelector("#issued").textContent = amount(scenario.totalIssued);
  document.querySelector("#account-count").textContent = scenario.balances.length;
  document.querySelector("#event-count").textContent = scenario.events.length;
  document.querySelector("#conservation").textContent = "PASS";
  document.querySelector("#currency").textContent = `${scenario.currency.name} · ${scenario.currency.symbol}`;
  const balances = document.querySelector("#balances");
  balances.replaceChildren(...scenario.balances.map(item => {
    const row = document.createElement("tr");
    const name = document.createElement("td");
    const value = document.createElement("td");
    name.textContent = labels[item.role] ?? item.role;
    value.textContent = amount(item.amount);
    row.append(name, value);
    return row;
  }));
  const events = document.querySelector("#events");
  events.replaceChildren(...scenario.events.map((item, index) => {
    const row = document.createElement("tr");
    for (const value of [`${String(index + 1).padStart(2, "0")} · ${item.kind}`, amount(item.amount), item.receiptKind, item.postingCount]) {
      const cell = document.createElement("td");
      cell.textContent = value;
      row.append(cell);
    }
    return row;
  }));
  status.textContent = `SOURCE ${scenario.sourceRevision.slice(0, 12)} · ${scenario.events.length} RECEIPTS VERIFIED`;
} catch (error) {
  status.textContent = "EVIDENCE UNAVAILABLE";
  const notice = document.createElement("p");
  notice.className = "notice";
  notice.textContent = `The source-generated scenario could not be loaded: ${error.message}`;
  document.querySelector(".observatory").prepend(notice);
}
