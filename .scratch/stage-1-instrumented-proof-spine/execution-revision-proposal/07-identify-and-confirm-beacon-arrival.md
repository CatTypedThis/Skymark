# 07: Identify and explicitly confirm Beacon arrival

**What to build:** A user approaching a recovered Beacon can identify and explicitly confirm the intended spot only after sustained valid proximity, or reject it without moving or deleting the saved Beacon.

**Blocked by:** 05

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 7, 9, 11-13; increment C; Testing Decisions.
Spec user stories: 35, 36, 37, 38.

- [ ] Offer the contextual perimeter confirmation only when the identifiable base remains within 3 m in three dimensions and evidence qualifies continuously for five seconds.
- [ ] Prevent eligibility from coarse/degraded guidance, Low/Unknown evidence, missing vertical information, an occluded/unidentifiable base or an unsafe/inaccessible arrival target.
- [ ] Reset eligibility immediately when alignment, range, identifiability or selected revision fails; confirmation revalidates current eligibility rather than trusting a previous candidate.
- [ ] Explicitly confirm or reject the intended physical feature and append an arrival observation with timing, uncertainty, spatial eligibility and independent judgement; numeric proximity cannot establish correct identity by itself.
- [ ] Keep confirmed and rejected-arrival Beacons active and preserve accepted revisions; rejection offers recovery or refinement rather than silently retargeting.
- [ ] Pass application journey checks for premature confirmation, five-second reset, beyond-3 m, stale/degraded evidence, hidden base, wrong feature and valid confirmation. Exercise the candidate/confirm or honest-refusal flow on a real return.
- [ ] Record independently judged intended-feature identity and available actual error in this ticket's arrival review/export; absence of independent evidence is explicit rather than waiting for a final review feature.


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

### 07A: Offer arrival only while the intended base is eligible

**Blocked by:** 05 complete.
**Model:** Standard coding; strong policy review.
**Participation:** AFK.

**Delivers:** Extend navigation with contextual arrival candidate/confirm/reject. Require within-3 m three-dimensional distance and five continuous qualifying seconds, adequate confidence, identifiable safe base and usable alignment. Reset on evidence/revision/range loss. Revalidate confirmation and append reviewable arrival evidence without moving/deactivating the Beacon.

**Validation and boundary:** Real-disk journey tests cover premature/4.9-second actions, missing height, Low/Unknown confidence, coarse/degraded state, hidden/unsafe base, wrong feature, stale command and valid confirm/reject. Export existing independent error/reference fields. Rejection offers recovery/refinement, never silent retargeting. No new recovery policy.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 07B: Verify arrival on a real return

**Blocked by:** 07A.
**Model:** Strong diagnostic review.
**Participation:** HITL: approach and identify/confirm/reject the spot.

**Delivers:** Exercise the real candidate/confirm or honest refusal flow. Review current eligibility, independent feature judgement and available reference/error evidence through local export.

**Validation and boundary:** Reconcile every original criterion and automated checks with actual phone evidence. Missing valid-confirmation evidence stays untested. No spatial-policy relaxation or unrelated navigation work.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 07A |
| 2 | 07A |
| 3 | 07A |
| 4 | 07A, 07B |
| 5 | 07A |
| 6 | 07A, 07B |
| 7 | 07A, 07B |
