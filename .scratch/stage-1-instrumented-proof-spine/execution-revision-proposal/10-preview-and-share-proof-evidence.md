# 10: Preview and share proof evidence

**What to build:** A tester previews selected local proof evidence and shares a redacted, coarse-context or explicitly consented exact/media bundle without changing the saved Beacons.

**Blocked by:** 03

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 8, 13-14; Testing Decisions.
Spec user stories: 06, 46, 47.

- [ ] Extend the already-working redacted local export with a consistent manifest and selected-session inventory covering normalized Beacons, revisions, observations, reviews and measurements; mark selection limits clearly.
- [ ] Default to pseudonymous labels and omission of exact spatial data, imagery and unreviewed free text/provider payloads. Check nested rays/transforms, metadata and names for location leaks.
- [ ] Provide separately consented coarse geographic context at 0.01-degree rounding, exact reconstructive export and optional bounded imagery/capture. Explain that rounding is not anonymity and redacted data may not support spatial recomputation.
- [ ] Keep provider processing, local precise recording and per-export/media choices distinct, including refusal/revocation paths; do not introduce automatic recording, continuous histories or upload.
- [ ] Show a content/omission preview, user-initiated Android save/share and explicit write/cancel outcomes. Failed or cancelled exports cannot mutate accepted state or observations.
- [ ] Pass journey privacy scenarios against real persistence and serialization for default, coarse and exact exports, hidden nested data, consent refusal/revocation, optional media, selected sessions, failure and cancellation. Demonstrate local sharing on Android. The already-safe baseline export remains available throughout.


## Proposed execution contract

Draft only: approval is required before publication to the active tracker.
Original acceptance criteria above and SPEC-003 remain the completion contract.
These are bounded assignments inside the existing ticket, not new tickets.

- Select one assignment per fresh implementation context. Include its coding,
  debugging, focused validation, independent review and durable handoff in scope.
  Stop there; do not automatically begin another assignment or close the parent.
- Read applicable instructions, the selected assignment, its cited specification
  sections, prerequisite handoff and relevant code. Avoid loading unrelated
  histories or the whole SDK. Check that prerequisite contracts really exist.
- Preserve existing work. Reuse the Proof journey, adapter, real journal/replay,
  clock, review and redacted export; do not invent parallel policy boundaries.
  Every feature emits its own review/export evidence from its earliest slice.
- Sizing is an estimate, not a guarantee: one bounded observable extension of
  established foundations. If an additional unfamiliar integration, prerequisite
  redesign or separate outcome emerges, preserve a checkpoint and rescope before
  expanding. Repeated compaction and uninformative build retries are not a plan.
- AFK means coding can proceed without the tester; it never waives required phone
  or independent ground-truth evidence. Missing field checks stay unverified.
  Parent completion and its blocking edges remain unchanged.
- Standard means a capable lower-cost coding tier; Strong means the stronger
  reasoning/coding tier. These are provisional risk estimates, not benchmarks or
  instructions to buy services. Escalate the smallest diagnosed question.
- Tests use real application logic, journal/replay and export, with scripted
  external observations and clock only. Use graphics-enabled renderer checks
  where relevant. Distinguish historical, simulated and current-device results.
- Follow implement/code-review for attributable commits and independent review.
  Review privacy, transaction or spatial integrity with a stronger tier. Do not
  mark a parent done until every original criterion and required gate is met.
- Handoff records baseline/commit, changed scope and contracts, check results,
  evidence links, unverified cases, blockers and the next proposed assignment.
  Phone permissions, capture, force-stop, reboot and outdoor actions require
  tester participation. No unrelated cleanup, configuration or device changes.

## Proposed assignments

### 10A: Export a selected redacted snapshot

**Blocked by:** 03 complete.
**Model:** Standard coding; strong privacy review.
**Participation:** AFK.

**Delivers:** Extend safe baseline export with selected sessions and a consistent committed boundary. Include manifest, normalized records/revisions/observations/reviews/measurements that exist, selection limits and inclusion/omission preview. Use the existing Android save/share route.

**Validation and boundary:** Real-serialization tests cover references, concurrent app writes, nested coordinates/rays/transforms, free text, payloads, filenames/metadata, refusal/revocation, cancel and write failure. Failed/cancelled sharing cannot mutate accepted state or observations. No optional profile/capture or arbitrary unreviewed payload export; later features extend the allowlist.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 10B: Choose coarse or exact location disclosure

**Blocked by:** 10A.
**Model:** Standard coding; strong privacy review.
**Participation:** AFK coding; brief HITL share/cancel choices.

**Delivers:** Add separately consented per-export coarse geographic context at 0.01-degree rounding or exact reconstructive data. Distinguish provider processing, local retention and disclosure consent. Preview contents and explain rounding is not anonymity and coarse/redacted evidence cannot reconstruct precise errors.

**Validation and boundary:** Test default/coarse/exact selected content, refusal/revocation, hidden nested values and cancellation/write failure. Demonstrate Android share/save/cancel and inspect actual output. No upload, invented precise errors from rounded points or silent payload inclusion.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 10C: Optionally capture and explicitly share bounded media

**Blocked by:** 10B.
**Model:** Strong privacy/integration reasoning.
**Participation:** AFK coding; HITL capture and inclusion choices.

**Delivers:** Add the optional bounded imagery/capture path with separate consent, review and explicit selected local sharing. Keep the journey usable without media. Record timing/omissions and inspect media/provider metadata before inclusion.

**Validation and boundary:** Test no automatic recording, consent/revocation, bounded capture, errors/cancellation, omission by default and explicit inclusion; check Android behavior. Reconcile all original criteria. No continuous stream, recognition or identity dependency. New plugin or substantial renderer needs trigger a bounded decision before expansion.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 10A |
| 2 | 10A |
| 3 | 10B, 10C |
| 4 | 10A, 10B, 10C |
| 5 | 10A, 10B |
| 6 | 10A, 10B, 10C |
