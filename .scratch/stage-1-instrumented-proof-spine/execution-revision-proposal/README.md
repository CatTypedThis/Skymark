# Superseded proposal

The user approved a simpler breakdown. Use [the active execution guidance](../execution-plan.md) and active issue files. Files here preserve the earlier unapproved 30-assignment proposal for provenance; do not implement them.

# Remaining proof-spine execution review

Status: draft for approval; active tickets unchanged
Date: 2026-11-21 (Asia/Shanghai)

## Recommendation

Keep tickets 02-11 and their acceptance contracts; add bounded internal assignments,
following the structure already adopted for ticket 01. No new tracker or Wayfinder
tickets are proposed. Every ticket needs execution guidance; the largest spatial,
privacy and final-validation tickets need several separate feedback loops.

Ticket 01 already has six audited remaining assignments and an explicit stopping
contract. Leave it intact. The native shell, normalized observations, real journal,
clock and baseline redacted export now exist, but their presence is not completion
or independent verification. Ticket 02 stays blocked on actual ticket-01 completion,
including required device evidence. No implementation or phone work resumed here.

Reviewed: all original tickets, current ticket-01 assignments, SPEC-003 implementation,
evidence and test contracts, tracker/domain guidance, native README, runtime boundary
and record declarations, and paused implementation evidence. This review assesses
execution scope, not code quality or current vendor compatibility. Existing audit
findings remain the responsibility of the ticket-01 follow-up assignments.

## Proposed revisions

Each link contains a complete draft ticket, the original unchanged checkboxes,
numbered assignments with blockers, outcomes, validation/scope limits, model and
human guidance, and a complete original-criterion ownership map.

| Existing ticket | Bounded assignments | Delivery sequence |
| --- | --- | --- |
| [02: Classify environments and measure pose stability](02-classify-environments-and-measure-pose-stability.md) | 3 | 02A: Review and retry a classified session; 02B: Measure and export a bounded pose window; 02C: Qualify the classified-session continuation gate |
| [03: Place, save, and reopen a targeted Beacon](03-place-save-and-reopen-a-targeted-beacon.md) | 5 | 03A: Aim at and review one real surface; 03B: Confirm, cold-reopen and export one WGS84 Beacon; 03C: Resolve depth-supported selections without false targets; 03D: Review multiple saved placements and independent errors; 03E: Qualify the targeted-placement tracer bullet |
| [04: Refine unresolved targets and preserve honest denominators](04-refine-target-attempts-with-honest-denominators.md) | 2 | 04A: Retry one intended target without multiplying trials; 04B: Correct reviews and reconcile resolution rates |
| [05: Recover world alignment or degrade honestly](05-recover-world-alignment-or-degrade-honestly.md) | 4 | 05A: Reopen a Beacon into honest coarse guidance; 05B: Recover guarded world alignment; 05C: Measure and review recovered-base stability; 05D: Qualify cold recovery and degradation |
| [06: Navigate through world-respecting occlusion](06-navigate-through-world-respecting-occlusion.md) | 3 | 06A: Navigate behind mapped geometry; 06B: Handle foreground obstacles or explicitly degrade; 06C: Measure visibility through movement |
| [07: Identify and explicitly confirm Beacon arrival](07-identify-and-confirm-beacon-arrival.md) | 2 | 07A: Offer arrival only while the intended base is eligible; 07B: Verify arrival on a real return |
| [08: Confirm Anchor refinements with stable identity](08-confirm-anchor-refinements-with-stable-identity.md) | 2 | 08A: Accept or reject refinement of the same saved spot; 08B: Verify refinement identity and history on Android |
| [09: Remove Beacons and deliberately purge diagnostics](09-remove-beacons-and-purge-diagnostics-deliberately.md) | 3 | 09A: Edit/remove a Beacon while retaining history; 09B: Purge diagnostics with explicit scope; 09C: Verify remove/archive/purge on Android |
| [10: Preview and share proof evidence](10-preview-and-share-proof-evidence.md) | 3 | 10A: Export a selected redacted snapshot; 10B: Choose coarse or exact location disclosure; 10C: Optionally capture and explicitly share bounded media |
| [11: Review and export a complete device proof run](11-review-and-export-a-complete-device-proof-run.md) | 3 | 11A: Reconcile per-feature reviews into one report; 11B: Review an attributable integrated device run; 11C: Independently decide proof-spine acceptance |

## Shared contracts and first owners

The parent spec already fixes the main architecture; do not make each implementer
rediscover it. Extend the existing Proof journey as the policy boundary. Provider
normalization stays in the adapter; UI and renderer consume allowed presentation,
not separate confidence policies. Keep versioned journal additions replay-compatible.

- 02A owns complete profiles/classification and retry outcomes. 02B owns bounded
  pose-window summaries using the shared measurement envelope.
- 03A owns trial/aim identity and eligibility, selected point versus base, actual
  ray/hit evidence, explicit WGS84 ellipsoid altitude/frame and candidate version.
  Resolve the current rotation convention explicitly; a field name is not proof.
- 03B owns the Beacon/first-revision/confirmation atomic transaction, operation
  identity, replayed state and source/return relationships. Initial base equals
  the selected WGS84 point. Normalize other meanings and refuse unsupported ones;
  do not delay the first end-to-end slice for advanced anchor types.
- 03D completes independent error/reference reviews and append-only corrections.
  Basic intended-feature judgement is already present in 03A/B.
- 05A/B own current recovery state, coarse ages, reconstructed base, operational
  stability and world-render permission. A minimal validated visibility guard is
  mandatory before a world column; 06 extends it rather than adding first safety.
- 06 owns extended mesh/depth visibility evidence; lifecycle, recovery and visibility
  remain separate. 07/08/09 add arrival, revision acceptance and removal/purge to
  existing contracts. They must not each invent another persistence model.
- Each feature extends safe baseline review/export while delivered. 10 adds optional
  selection/disclosure/media journeys; 11 aggregates existing feature evidence.

## Dependency and parallel execution plan

Retain existing parent edges: 01 -> 02 -> 03; then 04, 05, 08, 09 and 10 may start.
After 05, 06 and 07 may start. 11 waits for 04, 06, 07, 08, 09 and 10. A parent
is not complete merely because its code compiles or an internal assignment ends.

Within 03, 03C and 03D can proceed after 03B if writable scope is disjoint. 03E waits
for both. Within 05, 05D waits for world recovery and its measurement. All remaining
internal chains are ordered. Eligibility is not permission for shared-file edits.

Recommended lanes after 03, with one coordinating integrator:

1. Strong lead: 05 then 06, the spatial critical path.
2. Standard worker: 04 then 08, initially serialized because they share trial,
   review and journal behavior.
3. Standard worker: 10A/B after schemas stabilize. Coordinate other features'
   export additions through one integrator; 10 does not block their baseline exports.
4. Queue 09 behind shared lifecycle writes. 07 may run alongside 06 only once
   recovery/visibility interfaces are stable. Optional media 10C is separately scoped.

These are conservative scheduling recommendations, not extra parent blockers.
At dispatch record writable scope, input-contract revision and integration owner.
Use disjoint modules in a shared checkout or isolated worktrees; subagents otherwise
share files. Serialize Unity test/build runs for one project, or give isolated
worktrees separate project/cache state. Do not run concurrent editors against
one Unity project. Schema/public-contract changes integrate before dependent dispatch.

## Sizing, model cost and tester checkpoints

The original single-context rule covers coding, debugging, validation, review and
repair. Each proposed run has a bounded observable outcome. No token estimate can
guarantee fit: before starting, inspect prerequisite code and confirm no foundational
redesign is required. If that fails, stop with a small prerequisite proposal instead
of silently absorbing the work. Do not treat the parent as one agent run.

Stronger lead for 03A/B/C, 05, 06, 10C and final integrated acceptance. Standard
coding can handle 02A/B, 03D, 04, 07A, 08A, 09, 10A/B and 11A with strong review
of transaction, privacy, statistics and eligibility rules. These are provisional
judgements, not measured model results. Prefer escalation of one uncertain question
to restarting an entire ticket. No new paid dependency or specific model is selected.

Batch human work where dependencies permit: classifier/stationary pose first;
live preview and save/cold reopen early in placement; recovery and stationary base;
obstacle movement/arrival; short refinement/removal/share checks; integrated reboot
and return. Use disposable purge records. Do not postpone all field validation into
one final session. Missing human availability leaves explicit unverified evidence,
not an automated pass or implicit completion. A refusal can validate a refusal path
without meeting a separate required successful journey.

Every assignment stops with a concise handoff. Run the implement workflow on that
assignment only, including review and attributable commit, while leaving the parent
open until all original criteria are met. No Stage 5/6 campaign or production work
is added. Existing numeric gates, privacy obligations and unsuccessful outcomes
remain part of the parent contract.

## Publication gate and baseline

The to-tickets skill says: "Iterate until the user approves the breakdown."
Approve or adjust this concrete proposal before applying it to active ticket files.
Do not overwrite intervening comments/status changes. baseline.json records source
SHA-256 values; original criteria are retained verbatim in all ten drafts.

Inspection HEAD: 8f52a3963cfd85ceeb566f53a80a9a9ba880f298. The tracker and native
implementation are untracked, so HEAD alone cannot identify their contents.
No parent spec, strategy, ticket status, ticket-01 work or application code changed.
