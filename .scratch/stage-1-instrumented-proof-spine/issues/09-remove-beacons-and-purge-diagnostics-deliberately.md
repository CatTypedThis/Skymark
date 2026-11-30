# 09: Remove Beacons and deliberately purge diagnostics

**What to build:** A user removes a saved Beacon from active navigation while retaining its history, then can deliberately purge diagnostic data with a clear explanation of affected Beacons.

**Blocked by:** 03

**Status:** ready-for-agent

## Dispatch

GLM implementation after prerequisites, using disposable stores; GPT durability/privacy review. Kirill chooses actual deletion scope and participates in Android qualification.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 7-8, 11, 14; Testing Decisions.
Spec user stories: 24, 48, 49.

- [ ] Provide contextual saved-Beacon selection, name/colour editing and removal controls while preserving the peripheral camera hierarchy and multiple saved identities without a three-item cap.
- [ ] Removal durably appends its observation and deactivates normal recovery while retaining identity, all accepted revisions and previous observations. Duplicate removal or interrupted commit cannot corrupt the active/archive view.
- [ ] Cold restart preserves active-versus-removed status and inspectable archived history. Normal removal or replacement cannot erase failed proof attempts.
- [ ] Provide a separate deliberate diagnostic purge with previewed scope and recording-epoch closure. Archive-only purge cannot break active references; deleting reconstructive data must also explicitly remove affected active Beacons.
- [ ] Export the removal observation and retained history before purge, and make the new recording epoch explicit after purge without retaining data the purge promised to erase.
- [ ] Pass journey tests with real persistence for multiple identities, removal, interrupted replay, excluded active recovery, archive-only purge and removal of active reconstructive data. Demonstrate the remove-review-purge workflow on Android.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 09A: Edit/remove a Beacon while retaining history

**Routing:** GLM. Blocked by ticket 03.

**Planning / input boundary:** Implement defined editing/removal/archive semantics; GPT reviews durability. Coding uses disposable records; Android workflow evidence remains required with 09B.

**Blocked by:** 03 complete.
**Model:** Standard coding; strong transaction review.
**Participation:** AFK.

**Delivers:** Add name/colour editing, durable removal and archived review/export to saved selection. Removal appends one observation and stops active recovery while retaining identity, revisions and failed evidence. Cold replay preserves active/archive status.

**Validation and boundary:** Test multiple identities, edits, duplicates, interrupted removal, cold replay and refused recovery of removed records. Reuse existing transactions and redaction of names. No purge or broad drawer/journal redesign. Later navigation consumes the same active-state contract.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 09B: Purge diagnostics with explicit scope

**Routing:** GLM. Blocked by 09A.

**Planning / input boundary:** Implement specified purge scopes using disposable stores; GPT reviews privacy/durability. Kirill chooses the actual device deletion scope and participates in the Android workflow. Preserve accumulated field evidence.

**Blocked by:** 09A.
**Model:** Standard coding; strong privacy/durability review.
**Participation:** AFK with disposable stores.

**Delivers:** Add a separate deliberate purge action and scope preview. Archive-only purge preserves active references; erasing active reconstructive data explicitly removes affected Beacons. Close the old recording epoch. Review/export the new epoch without retaining data promised erased.

**Validation and boundary:** Real-disk journey tests cover preview/cancel, archive-only/active-data purge, interrupted/error paths and cold restart. Include app-owned snapshots/export caches in scope. Never test destructively on user evidence or promise to erase already shared external copies.

**Device/acceptance checkpoint: Verify remove/archive/purge on Android.**
**Delivers:** Demonstrate edit/remove, retained archive and pre-purge export, explicit scoped deletion and new-epoch state. Inspect cold reopen and surviving active references.

**Validation and boundary:** Reconcile all original criteria and retain unrelated proof evidence. Tester chooses actual deletion scope; do not purge accumulated field data or automate destructive phone actions unattended.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 09A |
| 2 | 09A |
| 3 | 09A |
| 4 | 09B |
| 5 | 09B |
| 6 | 09A, 09B |
