# 08: Confirm Anchor refinements with stable identity

**What to build:** A user previews a better interpretation of the same intended spot, accepts or rejects it, and reopens the same Beacon with the complete accepted revision chain and review evidence.

**Blocked by:** 03

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 6-8, 11-12; Testing Decisions.
Spec user stories: 18, 21, 22, 24.

- [ ] Offer refinement through the existing saved-Beacon selection and actual target-resolution journey, retaining selected point/base, altitude/frame semantics, derivation, provenance and uncertainty.
- [ ] Acceptance explicitly commits a new increasing Anchor revision, observation and current link atomically; rejection, abandonment and live provider improvement preserve the accepted revision and identity.
- [ ] Refinement refers to the same intended physical spot; choosing another destination creates another Beacon. A changed derived base must be actually resolved, previewed and confirmed without implicit terrain/rooftop reinterpretation.
- [ ] Duplicate or interrupted acceptance cannot create extra or half-applied revisions. Cold restart reconstructs the accepted revision and preserves earlier revisions and observations.
- [ ] Keep field judgement and independent evidence linked to the proposed/accepted revision, with pending or unjudgeable review explicit. Export the result as part of this slice.
- [ ] Pass application journey tests using real persistence and external provider scripting for accept/reject/abandon, provider-only improvement, duplicate/interrupted commits and restart, with a real-device confirmed-refinement or honest-refusal demonstration.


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

### 08A: Accept or reject refinement of the same saved spot

**Blocked by:** 03 complete.
**Model:** Standard coding; strong transaction review.
**Participation:** AFK.

**Delivers:** Use saved selection and the existing real resolver/preview for a better interpretation of the same spot. Explicit acceptance atomically adds the next revision/observation/current link, preserving history. Rejection, abandonment and provider-only improvement leave the accepted revision unchanged. Preserve independent review and export.

**Validation and boundary:** Journey tests cover accept/reject/abandon, previewed real base semantics, different-destination refusal, duplicates, interrupted commit and cold replay. Reuse existing coordinate/journal contracts. No advanced anchor resolution, replacement atomicity engine or broad lifecycle refactor.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 08B: Verify refinement identity and history on Android

**Blocked by:** 08A.
**Model:** Strong diagnostic review.
**Participation:** HITL: actual preview/accept/reject and reopen.

**Delivers:** Demonstrate confirmed refinement or honest refusal on the phone and inspect identity, current/prior revisions and independent pending/unjudgeable review through reopen/export.

**Validation and boundary:** Reconcile all original criteria and passing tests. Explicit confirmation alone does not establish greater accuracy. New faults get bounded follow-ups, not a new provider or repair campaign.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 08A |
| 2 | 08A |
| 3 | 08A |
| 4 | 08A |
| 5 | 08A, 08B |
| 6 | 08A, 08B |
