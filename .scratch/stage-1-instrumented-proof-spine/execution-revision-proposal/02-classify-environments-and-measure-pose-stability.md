# 02: Classify environments and measure pose stability

**What to build:** A tester gets a qualified support profile, can recover from permission or provider setup failures, and exports a bounded pose-stability measurement from the same Android instrument.

**Blocked by:** 01

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 5, 12-13; increment A; Testing Decisions.
Spec user stories: 03, 04, 05, 43.

- [ ] Complete the specified session/device/capability/permission/field profile, including ARCore installation, Geospatial, VPS, Streetscape type/quality/range, Depth, Geospatial Depth prerequisites and observed contribution, thermal state and camera mode where available.
- [ ] Distinguish supported, partial, unsupported and inconclusive environments with actionable reasons and supported/unsupported/not-requested/pending/failed/unknown capability values; never infer success from VPS availability or requested depth.
- [ ] Distinguish camera permission, denied/approximate/precise location, network permission and connectivity, authorization, quota, tracking and geometry errors. Retry/reinitialize safely and retain the original failure and fresh preflight.
- [ ] Record valid Earth pose uncertainties, observation age, first usable pose and stabilization timings, timeout at 30 seconds and any later completion on the same attempt.
- [ ] Provide an explicit bounded 30-second pose-stability window with declared sampling, validity and summary methods. Retain summaries rather than continuous sensor streams; classify interrupted or insufficient windows as inconclusive. Pose evidence alone does not pass rendered-base stability.
- [ ] Reclassify on material permission/tracking/service/geometry changes and export all refused and partial sessions without deleting them from review.
- [ ] Pass scripted journey scenarios for classifier states, retries, timeouts, unknown data and storage failure. A real outdoor device must export a complete qualified support profile and stability evidence before placement work proceeds.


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

### 02A: Review and retry a classified session

**Blocked by:** 01 complete.
**Model:** Standard coding; strong review.
**Participation:** AFK.

**Delivers:** Extend the existing session review/export with the complete device, capability, permission and field profile. Show supported/partial/unsupported/inconclusive reasons and reclassify on material change. Retry in a fresh provider context, preserving the original failure. Requested Depth and VPS coverage do not prove localization or depth contribution.

**Validation and boundary:** Journey checks: classifier states, denial/approximate location, authorization/quota/network distinctions, unknown data, retry, material changes and storage failure. Reuse ticket-01 journal and privacy checks; no placement or toolchain work.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 02B: Measure and export a bounded pose window

**Blocked by:** 02A.
**Model:** Standard coding; strong review.
**Participation:** AFK.

**Delivers:** Add an explicit stationary 30-second pose-measurement action using the existing clock, review and export. Record cadence, validity counts, uncertainty/age, first-pose and stabilization times, interrupted/insufficient outcomes, 30-second timeout and late completion on the same attempt. Persist summaries, not continuous streams.

**Validation and boundary:** Real-disk journey checks cover valid, stale, interrupted, insufficient, timeout and late windows. Declare summary method and proof-policy version. No rendered-base scoring or five-second navigation qualification; pose stability does not prove the rendering gate.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 02C: Qualify the classified-session continuation gate

**Blocked by:** 02A, 02B.
**Model:** Strong diagnostic reasoning.
**Participation:** HITL: outdoor phone, permissions, stationary window and export.

**Delivers:** Demonstrate a real complete qualified outdoor support profile, available retry/refusal paths and bounded stability evidence. Inspect the exported file. Apply increment A continuation and stop gates before placement work.

**Validation and boundary:** Reconcile all original criteria, current-source checks and attributable device/build evidence. Unknown or unavailable cases stay explicit. A refusal does not replace a missing successful-session gate. New defects get a bounded repair handoff, not open-ended debugging.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 02A |
| 2 | 02A |
| 3 | 02A |
| 4 | 02B |
| 5 | 02B |
| 6 | 02A |
| 7 | 02A, 02B, 02C |
