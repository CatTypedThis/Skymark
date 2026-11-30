# 11: Review and export a complete device proof run

**What to build:** A tester reviews a full real-device placement/return run and exports a reconciled proof-gate report that separates passed behavior, failures, unsupported cases, insufficient ground truth and untested gaps.

**Blocked by:** 04, 06, 07, 08, 09, 10

**Status:** ready-for-agent

## Dispatch

11A is GLM report implementation after all parent blockers. 11B permits GLM-led defined field checks with Kirill; GPT independently reviews acceptance.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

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

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 11A: Reconcile per-feature reviews into one report

**Routing:** GLM. Blocked by tickets 04, 06, 07, 08, 09, 10.

**Planning / input boundary:** Implement specified aggregation and nearest-rank summaries; GPT reviews statistics and spec compliance. No new user input needed unless upstream evidence is missing or disputed.

**Blocked by:** 04, 06, 07, 08, 09, 10 complete.
**Model:** Standard coding; strong statistics/spec review.
**Participation:** AFK.

**Delivers:** Aggregate existing linked placement/recovery/visibility/arrival/refinement/removal evidence into on-device and exported gate summaries. Show counts, nearest-rank median/95th percentiles, worst cases, pending/unjudgeable/wrong/unresolved results, censoring and selection limits with policy/reference provenance.

**Validation and boundary:** Known journey fixtures reconcile raw trials and first/refined denominators. Missing height cannot pass 3D error; wrong feature fails below 3 m. Redaction cannot fabricate spatial recomputation. No first measurement/review implementation: diagnose missing upstream evidence separately.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 11B: Qualify and independently review the integrated proof

**Routing:** GLM + USER for defined checks; GPT REVIEW for independent acceptance. Blocked by 11A.

**Planning / input boundary:** GLM can coordinate defined device checks with Kirill performing outdoor return, supervised force-stop/reboot and independent judgements. GPT independently reviews acceptance and handles difficult diagnosis if needed. Kirill decides the subsequent field-proof direction.

**Blocked by:** 11A.
**Model:** Strong diagnostic reasoning.
**Participation:** HITL: outdoor return, supervised force-stop and reboot.

**Delivers:** Run current-source journey and graphics-enabled renderer checks; produce the signed reproducible APK with existing tooling. Review real accepted/unresolved placement, cold recovery/degradation, occlusion/degradation and arrival evidence, including identity/revision survival through actual force-stop/reboot. Reuse sufficient earlier evidence while checking integrated compatibility.

**Validation and boundary:** Link device/build/session/export artifacts, actual versus declared return context, independent judgements and exact cost/toolchain/capability profile. Label debug injections and later-return gaps. New faults get bounded repair handoffs. Do not run or imply Stage 5/6 campaigns.

**Independent acceptance checkpoint: Independently decide proof-spine acceptance.**
**Delivers:** Use code-review and independent Standards/Spec reviewers on the final attributable change set. Reconcile every original criterion and Stage 2-4 gate. Deliver passed/failed/unsupported/inconclusive/untested outcomes and an evidence-based next step.

**Validation and boundary:** Verify current checks, build, real exports and resolving commits. Critical false precision or identity defects block closure. Missing mandatory evidence is not waived. No production promotion, upstream closure by implication, campaign claim or push.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 11A |
| 2 | 11A |
| 3 | 11A |
| 4 | 11A, 11B |
| 5 | 11A |
| 6 | 11B |
| 7 | 11B |
| 8 | 11B |
| 9 | 11B |
