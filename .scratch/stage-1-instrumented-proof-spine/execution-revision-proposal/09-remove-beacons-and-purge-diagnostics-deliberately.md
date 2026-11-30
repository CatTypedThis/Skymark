# 09: Remove Beacons and deliberately purge diagnostics

**What to build:** A user removes a saved Beacon from active navigation while retaining its history, then can deliberately purge diagnostic data with a clear explanation of affected Beacons.

**Blocked by:** 03

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 7-8, 11, 14; Testing Decisions.
Spec user stories: 24, 48, 49.

- [ ] Provide contextual saved-Beacon selection, name/colour editing and removal controls while preserving the peripheral camera hierarchy and multiple saved identities without a three-item cap.
- [ ] Removal durably appends its observation and deactivates normal recovery while retaining identity, all accepted revisions and previous observations. Duplicate removal or interrupted commit cannot corrupt the active/archive view.
- [ ] Cold restart preserves active-versus-removed status and inspectable archived history. Normal removal or replacement cannot erase failed proof attempts.
- [ ] Provide a separate deliberate diagnostic purge with previewed scope and recording-epoch closure. Archive-only purge cannot break active references; deleting reconstructive data must also explicitly remove affected active Beacons.
- [ ] Export the removal observation and retained history before purge, and make the new recording epoch explicit after purge without retaining data the purge promised to erase.
- [ ] Pass journey tests with real persistence for multiple identities, removal, interrupted replay, excluded active recovery, archive-only purge and removal of active reconstructive data. Demonstrate the remove-review-purge workflow on Android.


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

### 09A: Edit/remove a Beacon while retaining history

**Blocked by:** 03 complete.
**Model:** Standard coding; strong transaction review.
**Participation:** AFK.

**Delivers:** Add name/colour editing, durable removal and archived review/export to saved selection. Removal appends one observation and stops active recovery while retaining identity, revisions and failed evidence. Cold replay preserves active/archive status.

**Validation and boundary:** Test multiple identities, edits, duplicates, interrupted removal, cold replay and refused recovery of removed records. Reuse existing transactions and redaction of names. No purge or broad drawer/journal redesign. Later navigation consumes the same active-state contract.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 09B: Purge diagnostics with explicit scope

**Blocked by:** 09A.
**Model:** Standard coding; strong privacy/durability review.
**Participation:** AFK with disposable stores.

**Delivers:** Add a separate deliberate purge action and scope preview. Archive-only purge preserves active references; erasing active reconstructive data explicitly removes affected Beacons. Close the old recording epoch. Review/export the new epoch without retaining data promised erased.

**Validation and boundary:** Real-disk journey tests cover preview/cancel, archive-only/active-data purge, interrupted/error paths and cold restart. Include app-owned snapshots/export caches in scope. Never test destructively on user evidence or promise to erase already shared external copies.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 09C: Verify remove/archive/purge on Android

**Blocked by:** 09B.
**Model:** Standard coding; strong acceptance review.
**Participation:** HITL: brief workflow with disposable phone records.

**Delivers:** Demonstrate edit/remove, retained archive and pre-purge export, explicit scoped deletion and new-epoch state. Inspect cold reopen and surviving active references.

**Validation and boundary:** Reconcile all original criteria and retain unrelated proof evidence. Tester chooses actual deletion scope; do not purge accumulated field data or automate destructive phone actions unattended.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 09A |
| 2 | 09A |
| 3 | 09A |
| 4 | 09B |
| 5 | 09B |
| 6 | 09A, 09B, 09C |
