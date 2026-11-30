# 04: Refine unresolved targets and preserve honest denominators

**What to build:** A tester rescans, re-aims or changes viewpoint for one intended target, reviews the outcome, and exports first-aim and refined results without inflating the number of trials.

**Blocked by:** 03

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 6, 11-13; Testing Decisions.
Spec user stories: 15, 16, 39, 40, 44, 45.

- [ ] Provide guided rescan/re-aim/safe-viewpoint actions through the same resolver; retain one parent target trial with ordered aims and individual outcomes.
- [ ] Register eligibility independently of resolver success and retain target class, independent range evidence, required distance band, intended feature and Placement vantage point. Provider coverage gaps cannot retroactively exclude an otherwise eligible target.
- [ ] Allow correct-feature, wrong-feature, unresolved and unjudgeable preview reviews, reasoned exclusions, pending reviews and append-only corrections without changing accepted coordinates.
- [ ] Export first-aim and final-after-refinement numerators/denominators, eligible unresolved trials, exclusions and pending results; repeated aims cannot become independent first-aim successes.
- [ ] Treat wrong physical features as failures regardless of coordinate proximity and retain consented supporting evidence separately from provider uncertainty.
- [ ] Pass journey scenarios spanning refinement success, persistent no-hit, abandoned attempts, later insufficient ground truth, correction and interruption. Demonstrate the same review/export flow on real available targets without claiming untested distance bands.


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

### 04A: Retry one intended target without multiplying trials

**Blocked by:** 03 complete.
**Model:** Standard coding; strong review.
**Participation:** AFK.

**Delivers:** Add rescan/re-aim/safe-viewpoint retry to the existing resolver, UI, journal, review and export. Retain one trial identity, ordered aims and independently registered class/range/eligibility/viewpoint. Preserve unresolved, abandoned, wrong-feature and interrupted outcomes.

**Validation and boundary:** Test refined success, persistent no-hit, interruption and provider loss during an eligible attempt. Re-aim never increases the trial denominator; coverage cannot retroactively exclude targets. No triangulation, new provider or durable Anchor refinement.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 04B: Correct reviews and reconcile resolution rates

**Blocked by:** 04A.
**Model:** Standard coding; strong statistical review.
**Participation:** AFK coding; brief HITL retries/review.

**Delivers:** Extend linked reviews with reasoned exclusions, pending/unjudgeable results and append-only corrections. Display/export first-aim and final-after-refinement numerators/denominators, retaining unresolved eligible trials and wrong-feature failures.

**Validation and boundary:** Fixtures cover later insufficient ground truth, correction, exclusion, interruption and raw-count reconciliation. Demonstrate the same retry/review/export flow on available real targets. No unsupported distance or campaign claims. Reconcile all original criteria before closure.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 04A |
| 2 | 04A |
| 3 | 04B |
| 4 | 04B |
| 5 | 04A, 04B |
| 6 | 04A, 04B |
