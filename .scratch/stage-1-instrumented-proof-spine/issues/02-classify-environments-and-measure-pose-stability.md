# 02: Classify environments and measure pose stability

**What to build:** A tester gets a qualified support profile, can recover from permission or provider setup failures, and exports a bounded pose-stability measurement from the same Android instrument.

**Blocked by:** 01

**Status:** ready-for-agent

## Dispatch

GLM implementation after ticket 01; Kirill required at the device checkpoint; GPT measurement review.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 5, 12-13; increment A; Testing Decisions.
Spec user stories: 03, 04, 05, 43.

- [ ] Complete the specified session/device/capability/permission/field profile, including ARCore installation, Geospatial, VPS, Streetscape type/quality/range, Depth, Geospatial Depth prerequisites and observed contribution, thermal state and camera mode where available.
- [ ] Distinguish supported, partial, unsupported and inconclusive environments with actionable reasons and supported/unsupported/not-requested/pending/failed/unknown capability values; never infer success from VPS availability or requested depth.
- [ ] Distinguish camera permission, denied/approximate/precise location, network permission and connectivity, authorization, quota, tracking and geometry errors. Retry/reinitialize safely and retain the original failure and fresh preflight.
- [ ] Record valid Earth pose uncertainties, observation age, first usable pose and stabilization timings, timeout at 30 seconds and any later completion on the same attempt.
- [ ] Provide an explicit bounded 30-second pose-stability window with declared sampling, validity and summary methods. Retain summaries rather than continuous sensor streams; classify interrupted or insufficient windows as inconclusive. Pose evidence alone does not pass rendered-base stability.
- [ ] Reclassify on material permission/tracking/service/geometry changes and export all refused and partial sessions without deleting them from review.
- [ ] Pass scripted journey scenarios for classifier states, retries, timeouts, unknown data and storage failure. A real outdoor device must export a complete qualified support profile and stability evidence before placement work proceeds.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 02A: Classify, retry and measure a live session

**Routing:** GLM. Blocked by ticket 01.

**Planning / input boundary:** No further product planning identified. Implement the specified classifier and declared pose-summary method; GPT reviews measurement policy. Kirill performs the outdoor profile/stationary-window checkpoint.

**Blocked by:** 01 complete.
**Model:** Standard coding; strong review.
**Participation:** AFK coding; HITL at the device checkpoint.

**Delivers:** Extend the existing session review/export with the complete device, capability, permission and field profile. Show supported/partial/unsupported/inconclusive reasons and reclassify on material change. Retry in a fresh provider context, preserving the original failure. Requested Depth and VPS coverage do not prove localization or depth contribution.

**Validation and boundary:** Journey checks: classifier states, denial/approximate location, authorization/quota/network distinctions, unknown data, retry, material changes and storage failure. Reuse ticket-01 journal and privacy checks; no placement or toolchain work.

**Implementation steps in this assignment: Measure and export a bounded pose window.**
**Delivers:** Add an explicit stationary 30-second pose-measurement action using the existing clock, review and export. Record cadence, validity counts, uncertainty/age, first-pose and stabilization times, interrupted/insufficient outcomes, 30-second timeout and late completion on the same attempt. Persist summaries, not continuous streams.

**Validation and boundary:** Real-disk journey checks cover valid, stale, interrupted, insufficient, timeout and late windows. Declare summary method and proof-policy version. No rendered-base scoring or five-second navigation qualification; pose stability does not prove the rendering gate.

**Device/acceptance checkpoint: Qualify the classified-session continuation gate.**
**Delivers:** Demonstrate a real complete qualified outdoor support profile, available retry/refusal paths and bounded stability evidence. Inspect the exported file. Apply increment A continuation and stop gates before placement work.

**Validation and boundary:** Reconcile all original criteria, current-source checks and attributable device/build evidence. Unknown or unavailable cases stay explicit. A refusal does not replace a missing successful-session gate. New defects get a bounded repair handoff, not open-ended debugging.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 02A |
| 2 | 02A |
| 3 | 02A |
| 4 | 02A |
| 5 | 02A |
| 6 | 02A |
| 7 | 02A |
