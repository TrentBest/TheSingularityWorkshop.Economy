import test from "node:test";
import { readFile } from "node:fs/promises";
import assert from "node:assert/strict";
import {
  arrivalBeats,
  arrivalDurationMs,
  beatDurationMs,
  beatIndexAt
} from "../../docs/assets/exchange-arrival-sequence.mjs";

test("Exchange Hall declares the five shared narrative beats in order", () => {
  assert.deepEqual(arrivalBeats.map(beat => beat.id), [
    "arrival", "purpose", "composition", "proof", "handoff"
  ]);
  assert.equal(arrivalDurationMs, 25_000);
  assert.ok(arrivalBeats.every(beat => beat.title && beat.caption && beat.label));
});

test("arrival beat selection respects five-second boundaries", () => {
  assert.equal(beatIndexAt(0), 0);
  assert.equal(beatIndexAt(beatDurationMs - 1), 0);
  assert.equal(beatIndexAt(beatDurationMs), 1);
  assert.equal(beatIndexAt(beatDurationMs * 3), 3);
  assert.equal(beatIndexAt(arrivalDurationMs - 1), 4);
  assert.equal(beatIndexAt(arrivalDurationMs), 4);
});

test("arrival beat selection rejects invalid elapsed time", () => {
  assert.throws(() => beatIndexAt(-1), RangeError);
  assert.throws(() => beatIndexAt(Number.NaN), RangeError);
  assert.throws(() => beatIndexAt(Number.POSITIVE_INFINITY), RangeError);
});


test("Exchange Hall exposes the source-derived Private Credit Desk", async () => {
  const landing = await readFile(new URL("../../docs/index.md", import.meta.url), "utf8");
  const creditDesk = await readFile(new URL("../../docs/credit-desk.html", import.meta.url), "utf8");

  assert.match(landing, /href="credit-desk\/">\s*<strong>Private Credit Desk/);
  assert.match(creditDesk, /permalink: \/credit-desk\//);
  assert.match(creditDesk, /fixed-term-loan-scenario\.json/);
  assert.match(creditDesk, /Source revision/);
});
