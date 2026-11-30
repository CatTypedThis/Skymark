# 03: Place, save, and reopen a targeted Beacon

**What to build:** A user selects a real visible target, inspects and confirms its base, saves a Beacon, terminates the app, then reopens that identity with honest recovery/degradation and a linked export.

**Blocked by:** 02

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 1-2, 6-8, 11-12; increment B; Testing Decisions.
Spec user stories: 08, 09, 10, 11, 12, 13, 14, 17, 18, 19, 20, 21, 23, 24.

- [ ] Use real centre-reticle or off-centre camera rays with Streetscape and trustworthy supported depth hits, choosing the nearest credible surface and recording ambiguity rather than guessing a fixed distance.
- [ ] Begin a durable trial/attempt before resolution, register the intended target and basic eligibility/range/class review, and retain correct, wrong, unresolved, cancelled, weak and interrupted outcomes.
- [ ] Preview selected point and distinct derived base, provenance, altitude interpretation and product confidence with a small anchored label and explicit perimeter confirm/cancel. Reject changed or older-than-one-second candidate evidence.
- [ ] Use default selected-point-equals-base WGS84 semantics, double-precision geography, explicit ellipsoid altitude and frame conversion; unknown altitude or an unreconstructable point cannot create an Active Beacon. Normalize other anchor semantics without silently substituting them.
- [ ] Confirmation atomically commits one application-generated identity, first Anchor revision and observation after durable completion. Duplicate confirmation cannot create another Beacon. Concrete weak solutions require a clear Low/Unknown warning.
- [ ] Cold restart reconstructs application state from journal records in a new provider session. Offer the saved collection and selected identity; until qualified world recovery exists, show Recovering, a qualified coarse cue, or Unavailable, never false alignment.
- [ ] Support multiple persisted identities without inheriting a three-Beacon cap. Removal/refinement controls may follow later, but creating another trial must not overwrite existing accepted identity or revision evidence.
- [ ] Preserve accepted state after an interrupted final write and close unfinished attempts honestly on restart. Storage failures stop further instrumented acceptance; app reopening cannot silently reset valid data.
- [ ] Export linked target, attempt, accepted revision, restart and recovery/refusal evidence with privacy controls already active. Demonstrate accepted and unsuccessful real outdoor attempts plus cold restart; do not substitute scripted targets for missing real hits.
- [ ] Pass primary journey scenarios for reticle/tap selection, candidate freshness, confirmation/cancellation, no-hit refusal, coordinate round-trip, duplicate commands, interrupted journal replay and source-versus-runtime identity.
- [ ] During this slice, record independent intended-feature judgement and available horizontal/vertical/combined base error with reference method and uncertainty. Export a per-trial review immediately; missing ground truth stays unjudgeable. Do not defer placement measurement or outcome review to the final report ticket.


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

### 03A: Aim at and review one real surface

**Blocked by:** 02 complete.
**Model:** Strong spatial reasoning/coding.
**Participation:** AFK coding; brief early HITL target check.

**Delivers:** Register a trial and intended feature/class/eligibility/independent range before resolution. Use actual center/off-center camera rays against delivered Streetscape geometry. Preview the selected WGS84 point and equal base with explicit ellipsoid altitude, frame convention, provenance and at most Medium unvalidated confidence. Retain cancellation/no-hit and basic independent feature judgement through review/redacted export.

**Validation and boundary:** Test actual screen selection, nearest credible hit, ambiguity/no-hit, invalid altitude and cancellation. Demonstrate one real correct target or export its precise blocker before extending persistence. No accepted Beacon, Depth resolver, advanced anchors or full renderer. Normalize other semantics and refuse unsupported ones; resolve the existing rotation-field convention explicitly.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 03B: Confirm, cold-reopen and export one WGS84 Beacon

**Blocked by:** 03A.
**Model:** Strong reasoning/coding.
**Participation:** AFK coding; HITL accepted placement and cold reopen.

**Delivers:** Bind perimeter confirmation to the preview version and one-second evidence gate. Extend the existing journal with atomic Beacon/first revision/observation and operation identity. Replay from disk in a fresh process/provider context, showing that saved identity as Recovering or Unavailable without a world column. Export linked success, interruption and recovery/refusal evidence.

**Validation and boundary:** Test coordinate round-trip, changed/stale preview, duplicates, interrupted transaction, storage refusal and fresh-instance replay. Check one real accepted target plus cold reopen early. No replacement journal, full navigation or Terrain/Rooftop implementation. If the journal contract must change substantially, stop for a bounded prerequisite decision.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 03C: Resolve depth-supported selections without false targets

**Blocked by:** 03B.
**Model:** Strong spatial reasoning.
**Participation:** AFK coding; HITL where supported depth is available.

**Delivers:** Extend the same preview/save/reopen path with trustworthy local/Geospatial depth-backed hits. Prefer the nearest evidenced surface and retain source/range/uncertainty; conflicting or stale evidence remains unresolved. Keep direct Streetscape hits available beyond Depth coverage. Concrete Low/Unknown reconstructable solutions require a warning.

**Validation and boundary:** Test nearer obstacle versus farther mesh, invalid/missing Depth, conflict and weak concrete solutions. Exercise actual supported Depth or record its absence. No artificial 20/200 m runtime boundary, distant hit inferred from Depth, new provider or renderer. Record unknown Geospatial Depth contribution honestly.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 03D: Review multiple saved placements and independent errors

**Blocked by:** 03B.
**Model:** Standard coding; strong contract review.
**Participation:** AFK coding; HITL independent feature/reference judgements.

**Delivers:** Support multiple saved identities and selection without a three-item cap or overwrite. Extend basic reviews with independent method/uncertainty, horizontal/vertical/combined error, pending/unjudgeable outcomes and linked append-only corrections. Export linked target/revision/review evidence using baseline privacy controls.

**Validation and boundary:** Test multiple identities, wrong feature despite small numeric error, weak/missing reference, confidence evidence, correction history and nested-coordinate omission. No guided-aim counts, durable refinement, removal, advanced export or campaign statistics.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 03E: Qualify the targeted-placement tracer bullet

**Blocked by:** 03C, 03D.
**Model:** Strong diagnostic reasoning.
**Participation:** HITL: outdoor success/failure targets and cold restart.

**Delivers:** Reconcile early live checks from 03A/B/C into the real center/off-center preview-confirm-save-cold-reopen-review-export journey. Attempt safely available required bands and retain unsuccessful attempts and unavailable bands. Judge the actual feature and available independent base error.

**Validation and boundary:** Run applicable journey checks and current-source APK verification, cover every original criterion and apply increment B gates. Do not postpone first phone integration until this assignment. Mock hits and SDK uncertainty cannot pass field accuracy; missing mandatory success evidence blocks closure.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 03A, 03C |
| 2 | 03A, 03B |
| 3 | 03A, 03B |
| 4 | 03A, 03B |
| 5 | 03B |
| 6 | 03B |
| 7 | 03D |
| 8 | 03B |
| 9 | 03B, 03C, 03D, 03E |
| 10 | 03A, 03B, 03C, 03D |
| 11 | 03A, 03D, 03E |
