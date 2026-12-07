import {
  arrivalBeats,
  arrivalDurationMs,
  beatIndexAt
} from "./exchange-arrival-sequence.mjs";

const overlay = document.querySelector("#exchange-arrival");
const replay = document.querySelector("#replay-arrival");
const skip = document.querySelector("#skip-arrival");
const title = document.querySelector("#arrival-title");
const caption = document.querySelector("#arrival-caption");
const label = document.querySelector("#arrival-label");
const counter = document.querySelector("#arrival-counter");
const progress = document.querySelector("#arrival-progress");
const progressTrack = document.querySelector("#arrival-progress-track");
const proofDetail = document.querySelector("#proof-detail");
const proofButtons = [...document.querySelectorAll("[data-proof-path]")];
const viewButtons = [...document.querySelectorAll("[data-view-target]")];
const views = [...document.querySelectorAll("[data-view]")];

function showView(viewId, updateLocation = false) {
  const target = views.find(view => view.dataset.view === viewId);
  if (!target) return;
  for (const view of views) view.hidden = view !== target;
  for (const button of viewButtons) {
    button.setAttribute("aria-pressed", String(button.dataset.viewTarget === viewId));
  }
  target.focus({ preventScroll: true });
  if (updateLocation && window.location.hash !== `#${viewId}`) {
    window.location.hash = viewId;
  }
}

for (const button of viewButtons) {
  button.addEventListener("click", () => showView(button.dataset.viewTarget, true));
}
const requestedView = window.location.hash.slice(1);
showView(views.some(view => view.dataset.view === requestedView) ? requestedView : "floor");
window.addEventListener("hashchange", () => {
  const nextView = window.location.hash.slice(1);
  if (views.some(view => view.dataset.view === nextView)) showView(nextView);
});


function showProofPath(path) {
  if (!proofDetail || proofButtons.length === 0) return;
  const copy = {
    settle: {
      title: "Settlement and claim",
      body: "A wager is placed into escrow, resolved against a declared outcome, and any amount owed is claimed through a separate operation. Resolution and claim have distinct operation identities; an exact retry replays its receipt."
    },
    cancel: {
      title: "Explicit cancellation",
      body: "For an unresolved wager, CancelWager moves the full simulated stake from escrow back to the player's chip account and records the operation ID, reason, and cancellation receipt. A resolved wager cannot be cancelled."
    },
    escrow: {
      title: "Escrow custody",
      body: "Placement transfers the player's simulated chip stake into the configured escrow account. Resolution routes the stake according to the declared outcome; cancellation returns the unresolved stake. The ledger balances are checked by the C# tests."
    },
    identity: {
      title: "Operation identity",
      body: "Place, resolve, claim, and cancel use distinct operation identities. An exact retry replays its receipt; conflicting payloads, reused identities across lifecycle phases, and attempts to cancel a resolved wager are rejected."
    }
  }[path];
  if (!copy) return;
  proofDetail.replaceChildren();
  const heading = document.createElement("strong");
  heading.textContent = copy.title;
  const paragraph = document.createElement("p");
  paragraph.textContent = copy.body;
  proofDetail.append(heading, paragraph);
  for (const button of proofButtons) {
    button.setAttribute("aria-pressed", String(button.dataset.proofPath === path));
  }
}

for (const button of proofButtons) {
  button.addEventListener("click", () => showProofPath(button.dataset.proofPath));
}

if (overlay && replay && skip && title && caption && label && counter && progress && progressTrack) {
  const seenKey = "economy-exchange-arrival-seen";
  let timer = null;

  function hasSeen() {
    try { return window.sessionStorage.getItem(seenKey) === "1"; }
    catch { return false; }
  }

  function markSeen() {
    try { window.sessionStorage.setItem(seenKey, "1"); }
    catch { /* The visitor sequence remains usable without storage. */ }
  }

  function showBeat(index, elapsed) {
    const beat = arrivalBeats[index];
    title.textContent = beat.title;
    caption.textContent = beat.caption;
    label.textContent = beat.label;
    counter.textContent = `${String(index + 1).padStart(2, "0")} / 05`;
    const percent = Math.min(100, Math.max(0, elapsed / arrivalDurationMs * 100));
    progress.style.width = `${percent}%`;
    progressTrack.setAttribute("aria-valuenow", String(Math.round(percent)));
  }

  function finish() {
    if (timer !== null) {
      window.clearInterval(timer);
      timer = null;
    }
    markSeen();
    overlay.hidden = true;
    document.querySelector("#exchange-main")?.focus({ preventScroll: true });
  }

  function play() {
    if (timer !== null) window.clearInterval(timer);
    overlay.hidden = false;
    const startedAt = window.performance.now();
    showBeat(0, 0);
    skip.focus({ preventScroll: true });
    timer = window.setInterval(() => {
      const elapsed = window.performance.now() - startedAt;
      if (elapsed >= arrivalDurationMs) {
        finish();
        return;
      }
      showBeat(beatIndexAt(elapsed), elapsed);
    }, 100);
  }

  skip.addEventListener("click", finish);
  replay.addEventListener("click", play);
  const isLanding = !window.location.hash || window.location.hash === "#exchange" || window.location.hash === "#floor";
  if (!hasSeen() && isLanding) play();
}

showProofPath("settle");
