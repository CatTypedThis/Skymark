# 03: Place, save, and reopen a targeted Beacon

**What to build:** A user selects a real visible target, inspects and confirms its base, saves a Beacon, terminates the app, then reopens that identity with honest recovery/degradation and a linked export.

**Blocked by:** 02

**Status:** ready-for-agent

## Dispatch

Mixed: focused GPT planning before 03A/03C; 03B/03D are GLM implementation after prerequisites. Kirill required for targets, reference judgements and phone checks.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 1-2, 6-8, 11-12; increment B; Testing Decisions.
Spec user stories: 08, 09, 10, 11, 12, 13, 14, 17, 18, 19, 20, 21, 23, 24.

- [ ] Use real centre-reticle or off-centre camera rays with Streetscape and trustworthy supported depth hits, choosing the nearest credible surface and recording ambiguity rather than guessing a fixed distance.
- [ ] Begin a durable trial/attempt before resolution, register the intended target and basic eligibility/range/class review, and retain correct, wrong, unresolved, cancelled, weak and interrupted outcomes.
- [ ] Preview selected point and distinct derived base, provenance, altitude interpretation and product confidence with a small anchored label and explicit perimeter confirm/cancel. Reject changed or older-than-one-second candidate evidence.
- [ ] Use default selected-point-equals-base WGS84 semantics, double-precision geography, explicit ellipsoid altitude and frame conversion; unknown altitude or an unreconstructable point cannot create an Active Beacon. Normalize other anchor semantics without silently substituting them.
- [ ] Confirmation atomically commits one application-generated identity, first Anchor revision and observation after durable completion. Duplicate confirmation cannot create another Beacon. Concrete weak solutions require a clear Low/Unknown warning.
- [ ] Cold restart reconstructs application state from journal records in a new provider session. Offer the saved collection and selected identity; until qualified world recovery exists, show Recovering, a qualified coarse cue, or Unavailable, never false alignment.
- [ ] Support multiple persisted identities without inheriting a three-Beacon cap. Removal/refinement controls may follow later, but creating another trial must not overwrite existing accepted identity or revision evidence.
- [ ] Preserve accepted state after an interrupted final write and close unfinished attempts honestly on restart. Storage failures stop further instrumented acceptance; app reopening cannot silently reset valid data.
- [ ] Export linked target, attempt, accepted revision, restart and recovery/refusal evidence with privacy controls already active. Demonstrate accepted and unsuccessful real outdoor attempts plus cold restart; do not substitute scripted targets for missing real hits.
- [ ] Pass primary journey scenarios for reticle/tap selection, candidate freshness, confirmation/cancellation, no-hit refusal, coordinate round-trip, duplicate commands, interrupted journal replay and source-versus-runtime identity.
- [ ] During this slice, record independent intended-feature judgement and available horizontal/vertical/combined base error with reference method and uncertainty. Export a per-trial review immediately; missing ground truth stays unjudgeable. Do not defer placement measurement or outcome review to the final report ticket.

## Bounded execution

Approved simplified breakdown, 2026-11-21. Original criteria, status and parent
blocking edges above remain unchanged. These are assignments within this ticket,
not new tickets. Follow [the shared execution guidance](../execution-plan.md).

Run only the selected assignment, including its focused checks, review and
handoff. Stop at its completion or a documented prerequisite/validation blocker.
Device checks are checkpoints within the assignment, not separate work tickets.
No parent completion until every original criterion and required field gate is met.

### 03A: Aim at and review one real surface

**Routing:** PLAN THEN GLM. Blocked by ticket 02.

**Planning / input boundary:** GPT first resolves the existing rotation/frame convention and records the ray-to-WGS84 conversion and credible-hit test contract. Kirill identifies the intended target and participates in the early real-hit check.

**Blocked by:** 02 complete.
**Model:** Strong spatial reasoning/coding.
**Participation:** AFK coding; brief early HITL target check.

**Delivers:** Register a trial and intended feature/class/eligibility/independent range before resolution. Use actual center/off-center camera rays against delivered Streetscape geometry. Preview the selected WGS84 point and equal base with explicit ellipsoid altitude, frame convention, provenance and at most Medium unvalidated confidence. Retain cancellation/no-hit and basic independent feature judgement through review/redacted export.

**Validation and boundary:** Test actual screen selection, nearest credible hit, ambiguity/no-hit, invalid altitude and cancellation. Demonstrate one real correct target or export its precise blocker before extending persistence. No accepted Beacon, Depth resolver, advanced anchors or full renderer. Normalize other semantics and refuse unsupported ones; resolve the existing rotation-field convention explicitly.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 03B: Confirm, cold-reopen and export one WGS84 Beacon

**Routing:** GLM. Blocked by 03A.

**Planning / input boundary:** Use the established coordinate/journal contracts; GPT reviews atomic confirmation and replay. Kirill confirms a real placement and cold reopen. Substantial journal redesign needs a bounded prerequisite decision.

**Blocked by:** 03A.
**Model:** Strong reasoning/coding.
**Participation:** AFK coding; HITL accepted placement and cold reopen.

**Delivers:** Bind perimeter confirmation to the preview version and one-second evidence gate. Extend the existing journal with atomic Beacon/first revision/observation and operation identity. Replay from disk in a fresh process/provider context, showing that saved identity as Recovering or Unavailable without a world column. Export linked success, interruption and recovery/refusal evidence.

**Validation and boundary:** Test coordinate round-trip, changed/stale preview, duplicates, interrupted transaction, storage refusal and fresh-instance replay. Check one real accepted target plus cold reopen early. No replacement journal, full navigation or Terrain/Rooftop implementation. If the journal contract must change substantially, stop for a bounded prerequisite decision.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 03C: Resolve depth-supported selections without false targets

**Routing:** PLAN THEN GLM. Blocked by 03B.

**Planning / input boundary:** GPT first records depth freshness/range/credibility and mesh-conflict rules against actual provider capabilities. Kirill participates in supported-depth checks.

**Blocked by:** 03B.
**Model:** Strong spatial reasoning.
**Participation:** AFK coding; HITL where supported depth is available.

**Delivers:** Extend the same preview/save/reopen path with trustworthy local/Geospatial depth-backed hits. Prefer the nearest evidenced surface and retain source/range/uncertainty; conflicting or stale evidence remains unresolved. Keep direct Streetscape hits available beyond Depth coverage. Concrete Low/Unknown reconstructable solutions require a warning.

**Validation and boundary:** Test nearer obstacle versus farther mesh, invalid/missing Depth, conflict and weak concrete solutions. Exercise actual supported Depth or record its absence. No artificial 20/200 m runtime boundary, distant hit inferred from Depth, new provider or renderer. Record unknown Geospatial Depth contribution honestly.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

### 03D: Review saved placements and qualify the tracer bullet

**Routing:** GLM. Blocked by 03B; parent qualification also needs 03C.

**Planning / input boundary:** Implement defined collection/review/error records; GPT reviews reference/error semantics. Kirill supplies independent intended-feature and ground-truth judgements.

**Blocked by:** 03B.
**Model:** Standard coding; strong contract review.
**Participation:** AFK coding; HITL independent feature/reference judgements.

**Delivers:** Support multiple saved identities and selection without a three-item cap or overwrite. Extend basic reviews with independent method/uncertainty, horizontal/vertical/combined error, pending/unjudgeable outcomes and linked append-only corrections. Export linked target/revision/review evidence using baseline privacy controls.

**Validation and boundary:** Test multiple identities, wrong feature despite small numeric error, weak/missing reference, confidence evidence, correction history and nested-coordinate omission. No guided-aim counts, durable refinement, removal, advanced export or campaign statistics.

**Device/acceptance checkpoint: Qualify the targeted-placement tracer bullet.**
This final parent qualification also requires 03C. Implementation of 03D may proceed after 03B alongside 03C only with disjoint writable scope; parent closure waits for both.

**Delivers:** Reconcile early live checks from 03A/B/C into the real center/off-center preview-confirm-save-cold-reopen-review-export journey. Attempt safely available required bands and retain unsuccessful attempts and unavailable bands. Judge the actual feature and available independent base error.

**Validation and boundary:** Run applicable journey checks and current-source APK verification, cover every original criterion and apply increment B gates. Do not postpone first phone integration until this assignment. Mock hits and SDK uncertainty cannot pass field accuracy; missing mandatory success evidence blocks closure.

**Stop:** after this assignment's checks, independent review and handoff. If phone evidence is pending, preserve the implemented state and report that gap; do not claim completion or start another assignment automatically.

## Original acceptance coverage

Numbers follow the unchanged original checkbox order.

| Criterion | Assignment owners |
| --- | --- |
| 1 | 03A, 03C |
| 2 | 03A, 03B |
| 3 | 03A, 03B |
| 4 | 03A, 03B |
| 5 | 03B |
| 6 | 03B |
| 7 | 03D |
| 8 | 03B |
| 9 | 03B, 03C, 03D |
| 10 | 03A, 03B, 03C, 03D |
| 11 | 03A, 03D |
