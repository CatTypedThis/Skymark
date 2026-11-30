# 06: Navigate through world-respecting occlusion

**What to build:** A user walks behind and past a building or terrain obstacle while the same Beacon remains world-locked, hides only genuinely occluded portions, and recovers visibility or explicitly degrades.

**Blocked by:** 05

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 10-13; increment C; Testing Decisions.
Spec user stories: 29, 30, 31, 32, 33, 34, 43.

- [ ] Extend the existing guarded world renderer with Streetscape mesh and usable Depth occlusion, including glow/compositing depth behavior and tall-column perspective without changing logical identity or accepted base.
- [ ] Expose visible, lower-part-hidden, fully hidden, emerging and unknown results separately from off-screen state and alignment; keep distinct edge guidance and the genuinely clear skyward portion.
- [ ] Invalidate stale/removed meshes and unsupported depth coverage. Use mapped geometry where sufficient, but do not claim it detects dynamic or vegetated foreground obstacles.
- [ ] Major foreground obstacles must have validated occlusion evidence or suppress the unsupported column with visible degradation. A tester's unmodelled-obstacle flag immediately degrades and logs intervention as limitation/failure rather than an automatic pass.
- [ ] Record occluder/target distances, geometry/depth provenance, state transitions, frame/sample validity, longest lower-column see-through, flicker and independent class judgements. Internal predicted visibility is not ground truth.
- [ ] Use controlled PlayMode pixel/depth checks for all visibility classes, invalid evidence and glow leakage through the real renderer.
- [ ] On a real device check at least 180 degrees rotation, 30 m lateral movement, building hide/reappearance and terrain/foreground cases where available. Preserve the same identity and base; missing cases remain gaps.
- [ ] Report the canonical 95% independently judged class gate, 0.25-second maximum see-through and stationary flicker rule only where sampling and independent timing support them. Optional capture requires explicit consent; otherwise use sufficient controlled review or mark inconclusive.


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

### 06A: Navigate behind mapped geometry

**Blocked by:** 05 complete.
**Model:** Strong spatial/rendering reasoning.
**Participation:** AFK coding; early HITL building check.

**Delivers:** Extend the guarded world renderer with mapped building/terrain occluder depth and correct tall-column/glow compositing. Keep genuinely clear upper portions, distinguish five visibility classes from off-screen state and retain one identity/base. Review/export transitions, source validity and initial independent judgements.

**Validation and boundary:** Real-renderer PlayMode pixels/depth cover visible/lower-hidden/fully-hidden/emerging/unknown, stale/removed mesh and glow leakage. Check actual building hide/reappearance or diagnose absence. No new geometry provider; safe suppression remains active. Available terrain may be verified later.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 06B: Handle foreground obstacles or explicitly degrade

**Blocked by:** 06A.
**Model:** Strong spatial/rendering reasoning.
**Participation:** AFK coding; HITL foreground/available terrain cases.

**Delivers:** Integrate valid Depth for foreground masking through the same renderer and review/export path. Check source/freshness/coverage. Missing Depth need not invalidate supported mapped-building cases. Add the tester unmodelled-occluder action with immediate suppression and recorded intervention/limitation.

**Validation and boundary:** Pixel checks cover foreground obstacles, invalid depth and independently valid mapped geometry. Check available real vegetation/vehicle/fence obstacles and distances. Never claim Streetscape detects them or count manual intervention as an automatic pass. No media subsystem.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 06C: Measure visibility through movement

**Blocked by:** 06B.
**Model:** Strong diagnostic/measurement reasoning.
**Participation:** HITL: rotation, 30 m lateral movement, hide/reappearance and independent review.

**Delivers:** Add bounded independent visibility samples, counts, longest lower-column see-through and stationary flicker to the working obstacle journey. Demonstrate 180-degree rotation, lateral perspective and building/available terrain/foreground cases with unchanged identity/base. Persist summaries and linked independent review.

**Validation and boundary:** Apply 95% class correctness and 0.25-second maximum see-through only with adequate independent timing. Controlled review can support the check; optional existing capture needs consent, and new capture belongs to 10C. Low-rate labels or renderer predictions cannot prove subsecond timing. Reconcile all original criteria; record untestable cases.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 06A, 06B |
| 2 | 06A |
| 3 | 06A, 06B |
| 4 | 06B |
| 5 | 06A, 06B, 06C |
| 6 | 06A, 06B |
| 7 | 06A, 06C |
| 8 | 06C |
