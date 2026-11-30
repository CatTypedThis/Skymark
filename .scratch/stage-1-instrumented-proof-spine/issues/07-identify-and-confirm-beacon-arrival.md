# 07: Identify and explicitly confirm Beacon arrival

**What to build:** A user approaching a recovered Beacon can identify and explicitly confirm the intended spot only after sustained valid proximity, or reject it without moving or deleting the saved Beacon.

**Blocked by:** 05

**Status:** ready-for-agent

## Dispatch

GLM implementation after ticket 05; GPT eligibility-policy review; Kirill required for intended-spot confirmation checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 7, 9, 11-13; increment C; Testing Decisions.
Spec user stories: 35, 36, 37, 38.

- [ ] Offer the contextual perimeter confirmation only when the identifiable base remains within 3 m in three dimensions and evidence qualifies continuously for five seconds.
- [ ] Prevent eligibility from coarse/degraded guidance, Low/Unknown evidence, missing vertical information, an occluded/unidentifiable base or an unsafe/inaccessible arrival target.
- [ ] Reset eligibility immediately when alignment, range, identifiability or selected revision fails; confirmation revalidates current eligibility rather than trusting a previous candidate.
- [ ] Explicitly confirm or reject the intended physical feature and append an arrival observation with timing, uncertainty, spatial eligibility and independent judgement; numeric proximity cannot establish correct identity by itself.
- [ ] Keep confirmed and rejected-arrival Beacons active and preserve accepted revisions; rejection offers recovery or refinement rather than silently retargeting.
- [ ] Pass application journey checks for premature confirmation, five-second reset, beyond-3 m, stale/degraded evidence, hidden base, wrong feature and valid confirmation. Exercise the candidate/confirm or honest-refusal flow on a real return.
- [ ] Record independently judged intended-feature identity and available actual error in this ticket's arrival review/export; absence of independent evidence is explicit rather than waiting for a final review feature.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 07A: Offer arrival only while the intended base is eligible

**Routing:** GLM. Blocked by ticket 05.

**Planning / input boundary:** Implement the specified eligibility/confirm/reject policy; GPT reviews false-arrival prevention. Kirill identifies the spot and performs confirmation/refusal checks.

**Blocked by:** 05 complete.
**Model:** Standard coding; strong policy review.
**Participation:** AFK coding; brief HITL confirmation checkpoint.

**Delivers:** Extend navigation with contextual arrival candidate/confirm/reject. Require within-3 m three-dimensional distance and five continuous qualifying seconds, adequate confidence, identifiable safe base and usable alignment. Reset on evidence/revision/range loss. Revalidate confirmation and append reviewable arrival evidence without moving/deactivating the Beacon.

**Validation and boundary:** Real-disk journey tests cover premature/4.9-second actions, missing height, Low/Unknown confidence, coarse/degraded state, hidden/unsafe base, wrong feature, stale command and valid confirm/reject. Export existing independent error/reference fields. Rejection offers recovery/refinement, never silent retargeting. No new recovery policy.

**Device/acceptance checkpoint: Verify arrival on a real return.**
**Delivers:** Exercise the real candidate/confirm or honest refusal flow. Review current eligibility, independent feature judgement and available reference/error evidence through local export.

**Validation and boundary:** Reconcile every original criterion and automated checks with actual phone evidence. Missing valid-confirmation evidence stays untested. No spatial-policy relaxation or unrelated navigation work.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 07A |
| 2 | 07A |
| 3 | 07A |
| 4 | 07A |
| 5 | 07A |
| 6 | 07A |
| 7 | 07A |
