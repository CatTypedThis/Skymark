# 05: Recover world alignment or degrade honestly

**What to build:** After reopening a saved Beacon, a user receives qualified coarse guidance and, when evidence holds, a stable depth-tested world Beacon; loss of evidence visibly degrades without moving the saved place.

**Blocked by:** 03

**Status:** ready-for-agent

## Dispatch

05A is GLM implementation after ticket 03. Focused GPT planning precedes 05B/05C; Kirill required for return, alignment and measurement checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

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

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 05A: Reopen a Beacon into honest coarse guidance

**Routing:** GLM. Blocked by ticket 03.

**Planning / input boundary:** Implement specified replay, coarse-cue freshness and timing using established contracts; GPT reviews recovery policy. Kirill performs cold-return/refusal checks.

**Blocked by:** 03 complete.
**Model:** Strong reasoning/coding.
**Participation:** AFK coding; HITL cold-return check.

**Delivers:** Select and reconstruct the accepted WGS84 revision in a new session without mutating it. Show Recovering/Unavailable or a visually distinct fresh coarse cue. Export source/return session links, prerequisite/cue timing, timeout/late completion and independent feature/error review from the start.

**Validation and boundary:** Test missing bearing, five-second coarse expiry, fresh replay, source/runtime identity, failure and no timing reset. Cue target: within two seconds of usable prerequisites. Exercise actual cold reopen/refusal. No world column or arrival; use established coordinate and record contracts.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 05B: Recover guarded world alignment

**Routing:** PLAN THEN GLM. Blocked by 05A.

**Planning / input boundary:** GPT first defines the minimal anchor-to-world renderer and baseline visibility guard with an early integrated test. Kirill checks real alignment and tracking loss.

**Blocked by:** 05A.
**Model:** Strong spatial reasoning/coding.
**Participation:** AFK coding; early HITL alignment/loss check.

**Delivers:** Extend the same journey with a minimal world column and baseline depth-tested geometry guard. Consume valid live anchor/session/Earth evidence and all versioned age/uncertainty/range/yaw/compensated-movement limits over five continuous seconds. Unknown visibility suppresses rendering. Log qualification/resets/render/degradation and keep the accepted revision unchanged.

**Validation and boundary:** Journey and controlled renderer checks cover loss at 4.9 seconds, weak/stale pose, geometry/permission/service loss, one-second degradation and fresh qualification. Check actual phone behavior early. No glow polish or advanced occlusion. If baseline visibility cannot fit, stop with a focused prerequisite proposal rather than implementing all of 06.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 05C: Measure recovered-base stability and qualify recovery

**Routing:** PLAN THEN GLM. Blocked by 05B.

**Planning / input boundary:** GPT first fixes the angular reference, camera-motion compensation, cadence and missing-frame treatment. GLM implements the agreed measurement; Kirill performs a stationary window and independent base review.

**Blocked by:** 05B.
**Model:** Strong measurement reasoning; standard coding for established calculations.
**Participation:** AFK coding; HITL stationary 30-second window.

**Delivers:** Add a bounded stationary rendered-base measurement to the working journey. Compensate actual camera motion, declare angular reference/cadence, retain validity/suppression counts and summaries. Export recovery times and independent intended-feature/base-error review using existing review/measurement envelopes.

**Validation and boundary:** Controlled checks distinguish camera motion from jitter. Missing/suppressed frames cannot count as stable rendering. Assess 95% within 0.5 degrees and no jump over 1 degree only with sufficient evidence. Run a real window or mark inconclusive. No trajectory recording or campaign aggregate.

**Device/acceptance checkpoint: Qualify cold recovery and degradation.**
**Delivers:** Review actual cold recovery/degradation, coarse/world distinction, timing, independent intended feature and available base-error reference. Exercise available tracking/permission/service/geometry loss and label debug injection separately.

**Validation and boundary:** Reconcile every original criterion with current checks and real exports. Unsupported precision or mutation blocks closure; an honest failure cannot stand in for missing mandatory success. No broad cross-session claim or unlimited recovery-policy tuning.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 05A, 05B |
| 2 | 05A, 05B |
| 3 | 05B |
| 4 | 05B |
| 5 | 05A, 05B |
| 6 | 05A, 05B |
| 7 | 05C |
| 8 | 05A, 05B, 05C |
| 9 | 05A, 05C |
