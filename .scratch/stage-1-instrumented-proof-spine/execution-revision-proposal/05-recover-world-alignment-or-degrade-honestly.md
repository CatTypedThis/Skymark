# 05: Recover world alignment or degrade honestly

**What to build:** After reopening a saved Beacon, a user receives qualified coarse guidance and, when evidence holds, a stable depth-tested world Beacon; loss of evidence visibly degrades without moving the saved place.

**Blocked by:** 03

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 4, 9-12; increment C; Testing Decisions.
Spec user stories: 25, 26, 27, 28, 29, 30, 41, 43.

- [ ] Reconstruct the accepted provider-neutral WGS84 revision in a fresh session, keeping identity and accepted revision unchanged; transient improved provider results remain observations.
- [ ] Implement Coarse approach, Recovering, World-aligned, Degraded and Unavailable separately from lifecycle and visibility; provide immediate honest state and a distinct qualified coarse cue within two seconds of usable basic location/bearing.
- [ ] Apply the spec's versioned pose age, horizontal/vertical/yaw and range-dependent limits and five continuous qualifying seconds, with compensated base movement at least 95% within 0.5 degrees and no jump over 1 degree. Invalid evidence resets qualification.
- [ ] Render only depth-tested, evidence-supported world geometry with the baseline occlusion/visibility guard already active. Unknown visibility suppresses unsupported rendering; do not defer this integrity rule to the later obstacle ticket.
- [ ] Move to an appropriate recovery/degraded/unavailable presentation within one second of detecting a failure. Coarse measurements expire after five seconds; resuming world rendering requires a new qualifying stability window.
- [ ] Record camera-open, prerequisite readiness, cue time, first pose, stability resets/completion, timeout at 30 seconds and late completion without resetting the original measurement.
- [ ] Expose recovery viewpoint/session relationships and an explicit stationary rendered-base measurement window. Compensate for real camera motion; record suppressed/invalid frames rather than counting them as stability success.
- [ ] Pass real-persistence journey scenarios including failure at 4.9 seconds, weak/stale pose, service/permission/geometry loss, restored alignment and unchanged saved revision. Real-device cold recovery must either render on sufficient evidence or export honest degradation.
- [ ] During this slice, review the recovered intended feature and independent base error, and export per-trial recovery time, stability and failure judgements. Cross-session evidence and trial summaries work before aggregate reporting is added.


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

### 05A: Reopen a Beacon into honest coarse guidance

**Blocked by:** 03 complete.
**Model:** Strong reasoning/coding.
**Participation:** AFK coding; HITL cold-return check.

**Delivers:** Select and reconstruct the accepted WGS84 revision in a new session without mutating it. Show Recovering/Unavailable or a visually distinct fresh coarse cue. Export source/return session links, prerequisite/cue timing, timeout/late completion and independent feature/error review from the start.

**Validation and boundary:** Test missing bearing, five-second coarse expiry, fresh replay, source/runtime identity, failure and no timing reset. Cue target: within two seconds of usable prerequisites. Exercise actual cold reopen/refusal. No world column or arrival; use established coordinate and record contracts.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 05B: Recover guarded world alignment

**Blocked by:** 05A.
**Model:** Strong spatial reasoning/coding.
**Participation:** AFK coding; early HITL alignment/loss check.

**Delivers:** Extend the same journey with a minimal world column and baseline depth-tested geometry guard. Consume valid live anchor/session/Earth evidence and all versioned age/uncertainty/range/yaw/compensated-movement limits over five continuous seconds. Unknown visibility suppresses rendering. Log qualification/resets/render/degradation and keep the accepted revision unchanged.

**Validation and boundary:** Journey and controlled renderer checks cover loss at 4.9 seconds, weak/stale pose, geometry/permission/service loss, one-second degradation and fresh qualification. Check actual phone behavior early. No glow polish or advanced occlusion. If baseline visibility cannot fit, stop with a focused prerequisite proposal rather than implementing all of 06.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 05C: Measure and review recovered-base stability

**Blocked by:** 05B.
**Model:** Strong measurement reasoning; standard coding for established calculations.
**Participation:** AFK coding; HITL stationary 30-second window.

**Delivers:** Add a bounded stationary rendered-base measurement to the working journey. Compensate actual camera motion, declare angular reference/cadence, retain validity/suppression counts and summaries. Export recovery times and independent intended-feature/base-error review using existing review/measurement envelopes.

**Validation and boundary:** Controlled checks distinguish camera motion from jitter. Missing/suppressed frames cannot count as stable rendering. Assess 95% within 0.5 degrees and no jump over 1 degree only with sufficient evidence. Run a real window or mark inconclusive. No trajectory recording or campaign aggregate.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 05D: Qualify cold recovery and degradation

**Blocked by:** 05B, 05C.
**Model:** Strong diagnostic reasoning.
**Participation:** HITL: return to saved place and available failure checks.

**Delivers:** Review actual cold recovery/degradation, coarse/world distinction, timing, independent intended feature and available base-error reference. Exercise available tracking/permission/service/geometry loss and label debug injection separately.

**Validation and boundary:** Reconcile every original criterion with current checks and real exports. Unsupported precision or mutation blocks closure; an honest failure cannot stand in for missing mandatory success. No broad cross-session claim or unlimited recovery-policy tuning.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 05A, 05B |
| 2 | 05A, 05B |
| 3 | 05B |
| 4 | 05B |
| 5 | 05A, 05B |
| 6 | 05A, 05B |
| 7 | 05C |
| 8 | 05A, 05B, 05D |
| 9 | 05A, 05C, 05D |
