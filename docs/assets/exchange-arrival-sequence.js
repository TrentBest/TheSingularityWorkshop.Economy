export const beatDurationMs = 5_000;

export const arrivalBeats = Object.freeze([
  Object.freeze({
    id: "arrival",
    label: "01 / ARRIVAL · EXCHANGE HALL",
    title: "Welcome to the Exchange.",
    caption: "Enter the Market Hall: a place to inspect how value, resources, and obligations move through explicit economic operations."
  }),
  Object.freeze({
    id: "purpose",
    label: "02 / PURPOSE · ECONOMIC AUTHORITY",
    title: "Value moves by declared rules.",
    caption: "Economy supplies provider-neutral accounts, typed fictional amounts, transfers, production, and market primitives. It does not grant a host permission to execute them."
  }),
  Object.freeze({
    id: "composition",
    label: "03 / COMPOSITION · WORKSHOP BOUNDARIES",
    title: "One Workshop. Distinct authorities.",
    caption: "Experiences owns world policy and inventory meaning. Economy owns economic semantics. Physics owns physical constraints. StoryBuilder connects the visitor journey—not the runtimes."
  }),
  Object.freeze({
    id: "proof",
    label: "04 / PROOF · ESCROW AND REVERSAL",
    title: "Follow the value. Inspect the receipt.",
    caption: "The C# wager book can place a stake in escrow, resolve it, or explicitly cancel an unresolved wager and return its simulated stake. The current objects remain process-local."
  }),
  Object.freeze({
    id: "handoff",
    label: "05 / HANDOFF · EXPLORE",
    title: "Choose an instrument.",
    caption: "Inspect the tested wager lifecycle, compose a production recipe, or follow project-finance records—then return to the Workshop archive."
  })
]);

export const arrivalDurationMs = beatDurationMs * arrivalBeats.length;

export function beatIndexAt(elapsedMilliseconds) {
  if (!Number.isFinite(elapsedMilliseconds) || elapsedMilliseconds < 0) {
    throw new RangeError("Arrival elapsed time must be finite and non-negative.");
  }

  return Math.min(
    arrivalBeats.length - 1,
    Math.floor(elapsedMilliseconds / beatDurationMs)
  );
}
