# 11: Review and export a complete device proof run

**What to build:** A tester reviews a full real-device placement/return run and exports a reconciled proof-gate report that separates passed behavior, failures, unsupported cases, insufficient ground truth and untested gaps.

**Blocked by:** 04, 06, 07, 08, 09, 10

**Status:** draft-for-review

Source: SPEC-003, Implementation Decisions 11-14; Testing Decisions and Stage 2-4 completion; Testing Decisions.
Spec user stories: 39, 40, 41, 42, 43, 44, 45, 50, 51, 52.

- [ ] Per-feature measurement windows, ground-truth judgements and trial-level review/export must already work in their delivering tickets. Add cross-trial reconciliation and the complete gate report without introducing the first measurement or review path here.
- [ ] Reconcile the existing linked reviews for placement, recovery, occlusion, arrival, refinement and removal, preserving reference methods/uncertainty, horizontal/vertical/combined errors, corrections, missing judgements and exclusion reasons.
- [ ] Produce readable per-gate summaries with counts, first/refined resolution denominators, nearest-rank median/95th-percentile error and time summaries, worst cases, unjudgeable results, failures and timeout/censoring information. SDK estimates cannot substitute for measured error.
- [ ] Retain target bands/classes, site/device/build context, placement/return viewpoint and process-termination/reboot/later-day/start-distance/approach-angle evidence, distinguishing observed results from tester declarations.
- [ ] Keep raw attempt outcomes and policy versions auditable through both the on-device review and appropriate redacted/exact export. Wrong intended features fail even below 3 m numeric error; missing vertical/ground truth cannot become a 3D pass.
- [ ] Run the required application-journey and renderer checks and produce the reproducible APK and exact cost/toolchain/capability evidence. Include real successful and unresolved placement, cold recovery or honest degradation, controlled occlusion or explicit degradation, and arrival eligibility/confirmation evidence.
- [ ] Demonstrate accepted identity/revision survival through actual force-stop and at least one device reboot, with later return where practical. Label debug-injected versus actual failures and record any missing real-device case.
- [ ] Apply Stage 2-4 continuation and stop gates with explicit passed/failed/unsupported/inconclusive/not-yet-tested outcomes. A critical false-precision or identity defect blocks completion/promotion until repaired.
- [ ] Do not run or claim the Stage 5/6 campaign by implication: preserve the later own-street 12-18 placements/6 returns and broader 60-placement/60-recovery requirements as separate future execution. Finish with a reviewable decision bundle and a justified next step.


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

### 11A: Reconcile per-feature reviews into one report

**Blocked by:** 04, 06, 07, 08, 09, 10 complete.
**Model:** Standard coding; strong statistics/spec review.
**Participation:** AFK.

**Delivers:** Aggregate existing linked placement/recovery/visibility/arrival/refinement/removal evidence into on-device and exported gate summaries. Show counts, nearest-rank median/95th percentiles, worst cases, pending/unjudgeable/wrong/unresolved results, censoring and selection limits with policy/reference provenance.

**Validation and boundary:** Known journey fixtures reconcile raw trials and first/refined denominators. Missing height cannot pass 3D error; wrong feature fails below 3 m. Redaction cannot fabricate spatial recomputation. No first measurement/review implementation: diagnose missing upstream evidence separately.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 11B: Review an attributable integrated device run

**Blocked by:** 11A.
**Model:** Strong diagnostic reasoning.
**Participation:** HITL: outdoor return, supervised force-stop and reboot.

**Delivers:** Run current-source journey and graphics-enabled renderer checks; produce the signed reproducible APK with existing tooling. Review real accepted/unresolved placement, cold recovery/degradation, occlusion/degradation and arrival evidence, including identity/revision survival through actual force-stop/reboot. Reuse sufficient earlier evidence while checking integrated compatibility.

**Validation and boundary:** Link device/build/session/export artifacts, actual versus declared return context, independent judgements and exact cost/toolchain/capability profile. Label debug injections and later-return gaps. New faults get bounded repair handoffs. Do not run or imply Stage 5/6 campaigns.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

### 11C: Independently decide proof-spine acceptance

**Blocked by:** 11B.
**Model:** Strong independent reasoning/review.
**Participation:** AFK review; HITL unresolved route/field decisions only.

**Delivers:** Use code-review and independent Standards/Spec reviewers on the final attributable change set. Reconcile every original criterion and Stage 2-4 gate. Deliver passed/failed/unsupported/inconclusive/untested outcomes and an evidence-based next step.

**Validation and boundary:** Verify current checks, build, real exports and resolving commits. Critical false precision or identity defects block closure. Missing mandatory evidence is not waived. No production promotion, upstream closure by implication, campaign claim or push.

**Stop:** after checks, independent review and handoff. Do not continue automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order; the full criteria remain above.

| Criterion | Delivering assignments |
| --- | --- |
| 1 | 11A |
| 2 | 11A |
| 3 | 11A |
| 4 | 11A, 11B |
| 5 | 11A |
| 6 | 11B |
| 7 | 11B |
| 8 | 11B, 11C |
| 9 | 11B, 11C |
