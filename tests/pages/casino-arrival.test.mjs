import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const page = await readFile(new URL("../../docs/casino/index.html", import.meta.url), "utf8");
const creditDesk = await readFile(new URL("../../docs/credit-desk.html", import.meta.url), "utf8");

test("casino arrival stages the exterior approach before the VIP welcome", () => {
  assert.match(page, /id="arrival"[^>]*data-phase="approach"/);
  assert.ok(page.indexOf("Approach the entrance") < page.indexOf("Welcome, honored guest."));
  assert.match(page, /id="approachCasino"/);
  assert.match(page, /data-phase="flight"/);
  assert.match(page, /animationend/);
  assert.ok(!page.includes("\\\
"));
  assert.match(page, /id="acceptVip"/);
  assert.match(page, /class="greeter-pair"/);
  assert.match(page, /prefers-reduced-motion:reduce/);
});

test("VIP welcome bankroll is fictional and local to the browser", () => {
  assert.match(page, /one million fictional credits/);
  assert.match(page, /let balance=1000000/);
  assert.match(page, /SIMULATION ONLY · NO REAL VALUE/);
  assert.match(page, /reset on refresh/);
  assert.match(page, /not connected to Economy's C# SimulationLedger/);
});

test("credit concierge distinguishes a schedule from an available loan advance", () => {
  assert.match(page, /SCHEDULE PREVIEW · ADVANCES NOT ENABLED/);
  assert.match(page, /deterministic fixed-term schedule/);
  assert.match(page, /Loan origination & disbursement/);
  assert.match(page, /Domain implemented · host bridge pending/);
  assert.match(page, /Not available in this browser demo/);
});

test("VIP credit desk consumes source-derived loan evidence and displays provenance", () => {
  assert.match(page, /\.\.\/credit-desk\//);
  assert.match(creditDesk, /fixed-term-loan-scenario\.json/);
  assert.match(creditDesk, /economy\.fixed-term-loan-scenario\.v1/);
  assert.match(creditDesk, /id="welcomeGrant"/);
  assert.match(creditDesk, /id="welcomeGrantOperation"/);
  assert.match(creditDesk, /id="schedule"/);
  assert.match(creditDesk, /id="disbursement"/);
  assert.match(creditDesk, /id="revision"/);
  assert.match(creditDesk, /not a live offer/);
});
