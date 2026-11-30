# 08: Confirm Anchor refinements with stable identity

**What to build:** A user previews a better interpretation of the same intended spot, accepts or rejects it, and reopens the same Beacon with the complete accepted revision chain and review evidence.

**Blocked by:** 03

**Status:** ready-for-agent

## Dispatch

GLM implementation after ticket 03; GPT transaction review; Kirill required for same-spot refinement checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 6-8, 11-12; Testing Decisions.
Spec user stories: 18, 21, 22, 24.

- [ ] Offer refinement through the existing saved-Beacon selection and actual target-resolution journey, retaining selected point/base, altitude/frame semantics, derivation, provenance and uncertainty.
- [ ] Acceptance explicitly commits a new increasing Anchor revision, observation and current link atomically; rejection, abandonment and live provider improvement preserve the accepted revision and identity.
- [ ] Refinement refers to the same intended physical spot; choosing another destination creates another Beacon. A changed derived base must be actually resolved, previewed and confirmed without implicit terrain/rooftop reinterpretation.
- [ ] Duplicate or interrupted acceptance cannot create extra or half-applied revisions. Cold restart reconstructs the accepted revision and preserves earlier revisions and observations.
- [ ] Keep field judgement and independent evidence linked to the proposed/accepted revision, with pending or unjudgeable review explicit. Export the result as part of this slice.
- [ ] Pass application journey tests using real persistence and external provider scripting for accept/reject/abandon, provider-only improvement, duplicate/interrupted commits and restart, with a real-device confirmed-refinement or honest-refusal demonstration.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 08A: Accept or reject refinement of the same saved spot

**Routing:** GLM. Blocked by ticket 03.

**Planning / input boundary:** Implement explicit revision acceptance with the existing resolver/journal; GPT reviews transaction safety. Kirill accepts/rejects a same-spot refinement.

**Blocked by:** 03 complete.
**Model:** Standard coding; strong transaction review.
**Participation:** AFK coding; brief HITL confirmation checkpoint.

**Delivers:** Use saved selection and the existing real resolver/preview for a better interpretation of the same spot. Explicit acceptance atomically adds the next revision/observation/current link, preserving history. Rejection, abandonment and provider-only improvement leave the accepted revision unchanged. Preserve independent review and export.

**Validation and boundary:** Journey tests cover accept/reject/abandon, previewed real base semantics, different-destination refusal, duplicates, interrupted commit and cold replay. Reuse existing coordinate/journal contracts. No advanced anchor resolution, replacement atomicity engine or broad lifecycle refactor.

**Device/acceptance checkpoint: Verify refinement identity and history on Android.**
**Delivers:** Demonstrate confirmed refinement or honest refusal on the phone and inspect identity, current/prior revisions and independent pending/unjudgeable review through reopen/export.

**Validation and boundary:** Reconcile all original criteria and passing tests. Explicit confirmation alone does not establish greater accuracy. New faults get bounded follow-ups, not a new provider or repair campaign.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 08A |
| 2 | 08A |
| 3 | 08A |
| 4 | 08A |
| 5 | 08A |
| 6 | 08A |
