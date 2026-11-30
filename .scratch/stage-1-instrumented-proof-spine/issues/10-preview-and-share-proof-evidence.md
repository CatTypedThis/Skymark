# 10: Preview and share proof evidence

**What to build:** A tester previews selected local proof evidence and shares a redacted, coarse-context or explicitly consented exact/media bundle without changing the saved Beacons.

**Blocked by:** 03

**Status:** ready-for-agent

## Dispatch

10A/10B are GLM implementation after prerequisites; focused GPT privacy/integration planning precedes 10C. Kirill required for disclosure/media choices and Android sharing checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 8, 13-14; Testing Decisions.
Spec user stories: 06, 46, 47.

- [ ] Extend the already-working redacted local export with a consistent manifest and selected-session inventory covering normalized Beacons, revisions, observations, reviews and measurements; mark selection limits clearly.
- [ ] Default to pseudonymous labels and omission of exact spatial data, imagery and unreviewed free text/provider payloads. Check nested rays/transforms, metadata and names for location leaks.
- [ ] Provide separately consented coarse geographic context at 0.01-degree rounding, exact reconstructive export and optional bounded imagery/capture. Explain that rounding is not anonymity and redacted data may not support spatial recomputation.
- [ ] Keep provider processing, local precise recording and per-export/media choices distinct, including refusal/revocation paths; do not introduce automatic recording, continuous histories or upload.
- [ ] Show a content/omission preview, user-initiated Android save/share and explicit write/cancel outcomes. Failed or cancelled exports cannot mutate accepted state or observations.
- [ ] Pass journey privacy scenarios against real persistence and serialization for default, coarse and exact exports, hidden nested data, consent refusal/revocation, optional media, selected sessions, failure and cancellation. Demonstrate local sharing on Android. The already-safe baseline export remains available throughout.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 10A: Export a selected redacted snapshot

**Routing:** GLM. Blocked by ticket 03.

**Planning / input boundary:** Implement selected committed snapshots and allowlisted redaction; GPT reviews privacy. No new user decision needed for background implementation; parent Android sharing evidence remains mandatory.

**Blocked by:** 03 complete.
**Model:** Standard coding; strong privacy review.
**Participation:** AFK.

**Delivers:** Extend safe baseline export with selected sessions and a consistent committed boundary. Include manifest, normalized records/revisions/observations/reviews/measurements that exist, selection limits and inclusion/omission preview. Use the existing Android save/share route.

**Validation and boundary:** Real-serialization tests cover references, concurrent app writes, nested coordinates/rays/transforms, free text, payloads, filenames/metadata, refusal/revocation, cancel and write failure. Failed/cancelled sharing cannot mutate accepted state or observations. No optional profile/capture or arbitrary unreviewed payload export; later features extend the allowlist.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 10B: Choose coarse or exact location disclosure

**Routing:** GLM. Blocked by 10A.

**Planning / input boundary:** Implement the already specified disclosure choices; GPT reviews nested-data privacy. Kirill chooses coarse/exact disclosure and exercises Android save/share/cancel.

**Blocked by:** 10A.
**Model:** Standard coding; strong privacy review.
**Participation:** AFK coding; brief HITL share/cancel choices.

**Delivers:** Add separately consented per-export coarse geographic context at 0.01-degree rounding or exact reconstructive data. Distinguish provider processing, local retention and disclosure consent. Preview contents and explain rounding is not anonymity and coarse/redacted evidence cannot reconstruct precise errors.

**Validation and boundary:** Test default/coarse/exact selected content, refusal/revocation, hidden nested values and cancellation/write failure. Demonstrate Android share/save/cancel and inspect actual output. No upload, invented precise errors from rounded points or silent payload inclusion.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 10C: Optionally capture and explicitly share bounded media

**Routing:** PLAN THEN GLM. Blocked by 10B.

**Planning / input boundary:** GPT first records bounded capture, retention/cleanup, metadata filtering and consent boundaries using the existing free stack. Kirill explicitly chooses capture and media inclusion; a new plugin or substantial renderer change needs a bounded decision.

**Blocked by:** 10B.
**Model:** Strong privacy/integration reasoning.
**Participation:** AFK coding; HITL capture and inclusion choices.

**Delivers:** Add the optional bounded imagery/capture path with separate consent, review and explicit selected local sharing. Keep the journey usable without media. Record timing/omissions and inspect media/provider metadata before inclusion.

**Validation and boundary:** Test no automatic recording, consent/revocation, bounded capture, errors/cancellation, omission by default and explicit inclusion; check Android behavior. Reconcile all original criteria. No continuous stream, recognition or identity dependency. New plugin or substantial renderer needs trigger a bounded decision before expansion.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 10A |
| 2 | 10A |
| 3 | 10B, 10C |
| 4 | 10A, 10B, 10C |
| 5 | 10A, 10B |
| 6 | 10A, 10B, 10C |
