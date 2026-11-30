# 04: Refine unresolved targets and preserve honest denominators

**What to build:** A tester rescans, re-aims or changes viewpoint for one intended target, reviews the outcome, and exports first-aim and refined results without inflating the number of trials.

**Blocked by:** 03

**Status:** ready-for-agent

## Dispatch

GLM implementation after ticket 03; GPT denominator review; Kirill required for real-target checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 6, 11-13; Testing Decisions.
Spec user stories: 15, 16, 39, 40, 44, 45.

- [ ] Provide guided rescan/re-aim/safe-viewpoint actions through the same resolver; retain one parent target trial with ordered aims and individual outcomes.
- [ ] Register eligibility independently of resolver success and retain target class, independent range evidence, required distance band, intended feature and Placement vantage point. Provider coverage gaps cannot retroactively exclude an otherwise eligible target.
- [ ] Allow correct-feature, wrong-feature, unresolved and unjudgeable preview reviews, reasoned exclusions, pending reviews and append-only corrections without changing accepted coordinates.
- [ ] Export first-aim and final-after-refinement numerators/denominators, eligible unresolved trials, exclusions and pending results; repeated aims cannot become independent first-aim successes.
- [ ] Treat wrong physical features as failures regardless of coordinate proximity and retain consented supporting evidence separately from provider uncertainty.
- [ ] Pass journey scenarios spanning refinement success, persistent no-hit, abandoned attempts, later insufficient ground truth, correction and interruption. Demonstrate the same review/export flow on real available targets without claiming untested distance bands.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 04A: Refine a target and reconcile its resolution outcome

**Routing:** GLM. Blocked by ticket 03.

**Planning / input boundary:** Implement the specified trial/aim/review counts; GPT reviews denominator correctness. Kirill exercises real retry/review targets.

**Blocked by:** 03 complete.
**Model:** Standard coding; strong review.
**Participation:** AFK coding; HITL at the device checkpoint.

**Delivers:** Add rescan/re-aim/safe-viewpoint retry to the existing resolver, UI, journal, review and export. Retain one trial identity, ordered aims and independently registered class/range/eligibility/viewpoint. Preserve unresolved, abandoned, wrong-feature and interrupted outcomes.

**Validation and boundary:** Test refined success, persistent no-hit, interruption and provider loss during an eligible attempt. Re-aim never increases the trial denominator; coverage cannot retroactively exclude targets. No triangulation, new provider or durable Anchor refinement.

**Implementation steps in this assignment: Correct reviews and reconcile resolution rates.**
**Delivers:** Extend linked reviews with reasoned exclusions, pending/unjudgeable results and append-only corrections. Display/export first-aim and final-after-refinement numerators/denominators, retaining unresolved eligible trials and wrong-feature failures.

**Validation and boundary:** Fixtures cover later insufficient ground truth, correction, exclusion, interruption and raw-count reconciliation. Demonstrate the same retry/review/export flow on available real targets. No unsupported distance or campaign claims. Reconcile all original criteria before closure.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 04A |
| 2 | 04A |
| 3 | 04A |
| 4 | 04A |
| 5 | 04A |
| 6 | 04A |
