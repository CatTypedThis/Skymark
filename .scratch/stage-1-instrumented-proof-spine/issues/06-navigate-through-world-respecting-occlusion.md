# 06: Navigate through world-respecting occlusion

**What to build:** A user walks behind and past a building or terrain obstacle while the same Beacon remains world-locked, hides only genuinely occluded portions, and recovers visibility or explicitly degrades.

**Blocked by:** 05

**Status:** ready-for-agent

## Dispatch

Focused GPT spatial/rendering/measurement planning before each assignment; GLM implements the recorded contracts. Kirill required for obstacle/movement checks and independent judgements.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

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

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 06A: Navigate behind mapped geometry

**Routing:** PLAN THEN GLM. Blocked by ticket 05.

**Planning / input boundary:** GPT first defines occluder depth, column/glow compositing and pixel/depth checks in the actual renderer. Kirill performs the building hide/reappearance check.

**Blocked by:** 05 complete.
**Model:** Strong spatial/rendering reasoning.
**Participation:** AFK coding; early HITL building check.

**Delivers:** Extend the guarded world renderer with mapped building/terrain occluder depth and correct tall-column/glow compositing. Keep genuinely clear upper portions, distinguish five visibility classes from off-screen state and retain one identity/base. Review/export transitions, source validity and initial independent judgements.

**Validation and boundary:** Real-renderer PlayMode pixels/depth cover visible/lower-hidden/fully-hidden/emerging/unknown, stale/removed mesh and glow leakage. Check actual building hide/reappearance or diagnose absence. No new geometry provider; safe suppression remains active. Available terrain may be verified later.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 06B: Handle foreground obstacles or explicitly degrade

**Routing:** PLAN THEN GLM. Blocked by 06A.

**Planning / input boundary:** GPT first defines Depth-to-renderer alignment, freshness/coverage and coexistence with mapped occlusion. Kirill checks available foreground/terrain cases.

**Blocked by:** 06A.
**Model:** Strong spatial/rendering reasoning.
**Participation:** AFK coding; HITL foreground/available terrain cases.

**Delivers:** Integrate valid Depth for foreground masking through the same renderer and review/export path. Check source/freshness/coverage. Missing Depth need not invalidate supported mapped-building cases. Add the tester unmodelled-occluder action with immediate suppression and recorded intervention/limitation.

**Validation and boundary:** Pixel checks cover foreground obstacles, invalid depth and independently valid mapped geometry. Check available real vegetation/vehicle/fence obstacles and distances. Never claim Streetscape detects them or count manual intervention as an automatic pass. No media subsystem.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 06C: Measure visibility through movement

**Routing:** PLAN THEN GLM. Blocked by 06B.

**Planning / input boundary:** GPT first establishes independent visibility judgement and sufficient timing for the 0.25-second gate. Kirill performs rotation/lateral movement and independent observations; GLM implements agreed bounded measurement.

**Blocked by:** 06B.
**Model:** Strong diagnostic/measurement reasoning.
**Participation:** HITL: rotation, 30 m lateral movement, hide/reappearance and independent review.

**Delivers:** Add bounded independent visibility samples, counts, longest lower-column see-through and stationary flicker to the working obstacle journey. Demonstrate 180-degree rotation, lateral perspective and building/available terrain/foreground cases with unchanged identity/base. Persist summaries and linked independent review.

**Validation and boundary:** Apply 95% class correctness and 0.25-second maximum see-through only with adequate independent timing. Controlled review can support the check; optional existing capture needs consent, and new capture belongs to 10C. Low-rate labels or renderer predictions cannot prove subsecond timing. Reconcile all original criteria; record untestable cases.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 06A, 06B |
| 2 | 06A |
| 3 | 06A, 06B |
| 4 | 06B |
| 5 | 06A, 06B, 06C |
| 6 | 06A, 06B |
| 7 | 06A, 06C |
| 8 | 06C |
