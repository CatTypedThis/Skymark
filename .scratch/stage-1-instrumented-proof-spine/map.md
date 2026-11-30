# Skymark: Android Proof Delivery and Field Validation

Label: delivery:map
Updated: 2026-11-29
Current stage: ticket 01 foundation built; supervised Android session next

## Destination

Build an instrumented Android app that lets someone select a visible real-world
spot through the camera, save its Beacon, leave, and later identify that same
spot through the camera. Preserve the Beacon's identity, respect real obstacles,
and export evidence of successful, failed and unresolved attempts.

A runnable app and a validated spatial route are separate outcomes. This map
covers the integrated proof app and its feature-level device checks. The later
own-street and broader field campaigns remain separate work.

## Confirmed sequence and scope

- Follow [STRATEGY.md](../../STRATEGY.md) for the destination and proof gates,
  [CONTEXT.md](../../CONTEXT.md) for vocabulary, and
  [SPEC-003](../../specs/SPEC-003-stage-1-instrumented-proof-spine.md) for the
  implementation contract.
- Android first, using Unity, AR Foundation and ARCore Extensions. Keep an
  eventual iOS path. Use free technical options under the project's eligibility.
- Keep the camera dominant. Target a visible surface or landmark rather than
  substituting a point at a fixed distance along the heading.
- Build connected vertical slices. Verify a small real integration before
  extending an unfamiliar spatial capability.
- Preserve local Beacon identity, accepted Anchor revisions and unsuccessful
  observations across cold restarts. Provider improvements do not silently move
  the accepted location.
- Distinguish coarse guidance, qualified world alignment and degraded evidence.
  Missing geometry or tracking cannot produce false precision or arrival.
- Include measurement, review and safe local export in each delivering feature.
  Initialization and provider confidence do not prove spatial accuracy.
- Keep provider acknowledgement, local precise-evidence consent and export/media
  choices separate. No accounts, backend or automatic upload in this proof.
- The PWA remains an approximate demonstration and interaction reference.
  Native targeted placement, recovery and occlusion are still to be built.

## Work lanes and readiness

**GLM execution** means defined work that GLM can implement or verify with the
required tools. **GLM execution + user participation** means GLM can lead the
procedure while Kirill supplies phone actions, consent choices or field
judgements. Human participation does not require GPT to lead the session.

**Technical planning, then GLM** means GPT first resolves the named integration
or measurement contract using existing code and evidence. Kirill's thoughts are
needed if that exposes a product, scope, provider or cost decision. Routine
technical choices do not automatically require a new user planning session.

**Independent GPT review** means consequential acceptance judgement separate
from the implementation. GLM can prepare evidence and run bounded checks.

A lane does not mean ready. Dependencies, completed decisions, tool access and
the existing authorization boundary still apply. A ticket's `ready-for-agent`
status means specified; its blockers and device acceptance gates still matter.
Planning checkpoints stay within existing assignments. This map adds no tickets
and starts no implementation, delegation or phone session.

## Active and future work

| Ticket | Work and assignments | Lane | Readiness / prerequisite |
| --- | --- | --- | --- |
| [01](issues/01-run-a-live-android-session-and-export-evidence.md) | Live Android session and evidence: 01.1–01.4 complete; 01.5 phone session; 01.6 acceptance | GLM + user for testing; independent GPT review | 01.5 partially run; remaining cases need phone access to Google |
| [02](issues/02-classify-environments-and-measure-pose-stability.md) | 02A: environment classification, retries and bounded pose measurement | GLM execution + user device checkpoint | Ticket 01 complete |
| [03](issues/03-place-save-and-reopen-a-targeted-beacon.md) | 03A–03D: aim, preview, save, reopen, depth selection and placement review | Technical planning for 03A/03C; GLM implementation; user field judgements | Ticket 02 complete |
| [04](issues/04-refine-target-attempts-with-honest-denominators.md) | 04A: retry a target and reconcile resolution counts | GLM execution + user target checks | Ticket 03 complete |
| [05](issues/05-recover-world-alignment-or-degrade-honestly.md) | 05A–05C: coarse guidance, world recovery and rendered-base stability | GLM for 05A; technical planning before 05B/05C; user return checks | Ticket 03 complete |
| [06](issues/06-navigate-through-world-respecting-occlusion.md) | 06A–06C: mapped occlusion, foreground masking and visibility measurement | Technical planning, then GLM; user obstacle/movement checks | Ticket 05 complete |
| [07](issues/07-identify-and-confirm-beacon-arrival.md) | 07A: eligible arrival and explicit confirmation | GLM execution + user confirmation | Ticket 05 complete |
| [08](issues/08-confirm-anchor-refinements-with-stable-identity.md) | 08A: accept/reject refinement while retaining identity and history | GLM execution + user refinement check | Ticket 03 complete |
| [09](issues/09-remove-beacons-and-purge-diagnostics-deliberately.md) | 09A–09B: edit/remove, preserve history and explicitly purge diagnostics | GLM execution; user deletion scope and Android check | Ticket 03 complete |
| [10](issues/10-preview-and-share-proof-evidence.md) | 10A–10C: selected redacted exports, disclosure choices and optional media | GLM for 10A/10B; technical planning before 10C; user disclosure choices | Ticket 03 complete |
| [11](issues/11-review-and-export-a-complete-device-proof-run.md) | 11A–11B: reconciled report, integrated device proof and acceptance | GLM reporting/testing support; user fieldwork; independent GPT review | Tickets 04, 06, 07, 08, 09 and 10 complete |

The main chain is **01 → 02 → 03**. Then 04, 05, 08, 09 and 10 become eligible.
Completing 05 unlocks 06 and 07. Ticket 11 waits for all six listed blockers.
Ticket numbers identify work; they do not require every ticket to run in numeric
order. Shared journey, journal, UI and Unity build/cache changes need coordinated
editing. No automatic parallel delegation is implied.

## Assignment map

### Ready for supervised execution

| Assignment | Work | Lane | Required input / next step |
| --- | --- | --- | --- |
| [01.5](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-5-demonstrate-one-supervised-android-session-and-export) | Camera → real session/refusal → journal → cold reopen → preview → save | GLM execution + user participation | Partially run 2026-11-30: refusal, interruption, cold reopen, preview and export passed. Remaining: Geospatial pose, VPS and consented evidence, blocked until the phone can reach Google. Defects D1 and D2 recorded, not repaired. |

01.5 requires a separately selected run under ticket 01's existing contract.
Record new defects and the smallest proposed repair rather than expanding the
phone session into an unbounded repair effort. A provider refusal can validate
refusal handling but cannot pass an unexecuted successful-session requirement.

### Defined GLM work, waiting for dependencies

These assignments need no further planning round merely to dispatch their
specified implementation. Named consequential reviews and phone checks remain.

| Assignment | Work | Readiness / prerequisite | User input or review |
| --- | --- | --- | --- |
| [02A](issues/02-classify-environments-and-measure-pose-stability.md#02a-classify-retry-and-measure-a-live-session) | Support classifier, retries and 30-second pose window | Ticket 01 complete | Outdoor profile/stationary check; GPT reviews measurement policy |
| [03B](issues/03-place-save-and-reopen-a-targeted-beacon.md#03b-confirm-cold-reopen-and-export-one-wgs84-beacon) | Atomic confirmation, persistence and cold reopen | 03A | Real placement/reopen; GPT reviews transaction safety |
| [03D](issues/03-place-save-and-reopen-a-targeted-beacon.md#03d-review-saved-placements-and-qualify-the-tracer-bullet) | Multiple saved Beacons, independent error reviews and qualification | 03B; parent qualification also needs 03C | Intended-feature/reference judgements; GPT reviews error semantics |
| [04A](issues/04-refine-target-attempts-with-honest-denominators.md#04a-refine-a-target-and-reconcile-its-resolution-outcome) | Ordered re-aims, corrections and honest resolution counts | Ticket 03 complete | Real target retries; GPT reviews denominators |
| [05A](issues/05-recover-world-alignment-or-degrade-honestly.md#05a-reopen-a-beacon-into-honest-coarse-guidance) | Reopen into fresh coarse guidance or honest refusal | Ticket 03 complete | Cold-return check; GPT reviews recovery policy |
| [07A](issues/07-identify-and-confirm-beacon-arrival.md#07a-offer-arrival-only-while-the-intended-base-is-eligible) | Arrival eligibility and confirm/reject flow | Ticket 05 complete | Identify/confirm the spot; GPT reviews eligibility policy |
| [08A](issues/08-confirm-anchor-refinements-with-stable-identity.md#08a-accept-or-reject-refinement-of-the-same-saved-spot) | Explicit next revision, preserved identity/history | Ticket 03 complete | Accept/reject same-spot refinement; GPT reviews transaction safety |
| [09A](issues/09-remove-beacons-and-purge-diagnostics-deliberately.md#09a-editremove-a-beacon-while-retaining-history) | Edit/remove, archived history and cold replay | Ticket 03 complete | Background coding with disposable records; Android qualification with 09B |
| [09B](issues/09-remove-beacons-and-purge-diagnostics-deliberately.md#09b-purge-diagnostics-with-explicit-scope) | Scoped purge, recording epochs and surviving references | 09A | Kirill chooses actual deletion scope; GPT reviews privacy/durability |
| [10A](issues/10-preview-and-share-proof-evidence.md#10a-export-a-selected-redacted-snapshot) | Consistent selected-session redacted snapshot | Ticket 03 complete | No new user decision for coding; GPT privacy review |
| [10B](issues/10-preview-and-share-proof-evidence.md#10b-choose-coarse-or-exact-location-disclosure) | Explicit coarse/exact export and omission preview | 10A | Disclosure choice and Android save/share/cancel; GPT privacy review |
| [11A](issues/11-review-and-export-a-complete-device-proof-run.md#11a-reconcile-per-feature-reviews-into-one-report) | Reconcile existing trials into a proof-gate report | Tickets 04, 06, 07, 08, 09, 10 complete | No new user input unless evidence is missing/disputed; GPT statistical/spec review |

### Technical planning before GLM implementation

Each row names a focused technical decision, not a new full-project planning
exercise. Record the result in that assignment and reuse existing decisions
where they already settle the question. All rows retain their dependencies.

| Assignment | Work | Readiness / prerequisite | Decision to settle before GLM / user checkpoint |
| --- | --- | --- | --- |
| [03A](issues/03-place-save-and-reopen-a-targeted-beacon.md#03a-aim-at-and-review-one-real-surface) | Real surface targeting and WGS84 preview | Ticket 02 complete | Rotation/frame convention, ray conversion and credible-hit checks; Kirill identifies a real target |
| [03C](issues/03-place-save-and-reopen-a-targeted-beacon.md#03c-resolve-depth-supported-selections-without-false-targets) | Trustworthy depth-supported selections | 03B | Depth freshness/range/credibility and mesh conflicts; supported-depth phone check |
| [05B](issues/05-recover-world-alignment-or-degrade-honestly.md#05b-recover-guarded-world-alignment) | Qualified world column with safe degradation | 05A | Anchor-to-world renderer and baseline visibility guard; early phone alignment/loss check |
| [05C](issues/05-recover-world-alignment-or-degrade-honestly.md#05c-measure-recovered-base-stability-and-qualify-recovery) | Rendered-base stability and recovery qualification | 05B | Angular reference, camera-motion compensation and valid sampling; stationary phone window/reference judgement |
| [06A](issues/06-navigate-through-world-respecting-occlusion.md#06a-navigate-behind-mapped-geometry) | Mapped occluders and world-respecting column/glow | Ticket 05 complete | Depth/compositing integration and pixel checks; building hide/reappearance |
| [06B](issues/06-navigate-through-world-respecting-occlusion.md#06b-handle-foreground-obstacles-or-explicitly-degrade) | Depth masking alongside mapped geometry | 06A | Depth alignment, validity/coverage and fallback; available foreground/terrain checks |
| [06C](issues/06-navigate-through-world-respecting-occlusion.md#06c-measure-visibility-through-movement) | Independent visibility and movement measurement | 06B | Sufficient independent timing for the 0.25-second gate; Kirill performs rotation/lateral movement and judgements |
| [10C](issues/10-preview-and-share-proof-evidence.md#10c-optionally-capture-and-explicitly-share-bounded-media) | Optional bounded media and explicit sharing | 10B | Capture bounds, cleanup, consent and metadata filtering; Kirill chooses capture/inclusion |

### Independent acceptance and integrated fieldwork

| Assignment | Work | Lane | Readiness / user input |
| --- | --- | --- | --- |
| [01.6](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-6-independently-review-acceptance-and-close-ticket-01) | Independently reconcile ticket 01 acceptance and close if satisfied | Independent GPT review; GLM evidence support | After 01.5 and all required evidence. Kirill decides unresolved field limitations or continuation questions. |
| [11B](issues/11-review-and-export-a-complete-device-proof-run.md#11b-qualify-and-independently-review-the-integrated-proof) | Integrated device qualification and independent proof-spine acceptance | GLM can coordinate defined checks with Kirill; GPT independently reviews acceptance | After 11A. Outdoor return, supervised force-stop/reboot and independent judgements require Kirill. Escalate difficult diagnosis to GPT. |

## Required field feedback and evidence

- Kirill supplies actual consent, permission, disclosure and deletion choices.
  Agents can prepare the procedure and inspect outputs.
- Intended-feature and independent ground-truth judgements come from observed
  field evidence. Provider uncertainty and scripted targets cannot replace them.
- Preserve passed, failed, unsupported, inconclusive and not-tested outcomes.
  Missing mandatory success evidence keeps the corresponding gate open.
- Validate early on the real phone, then batch compatible checks where practical.
  Phone checks remain within their delivering assignments.
- Keep journals private and default shared exports redacted. Inspect the actual
  Android-saved output rather than assuming serialization tests prove the picker.
- Accumulated field evidence is preserved. Purge tests use disposable stores;
  any actual deletion requires Kirill's explicit scope choice.

## Review and decision record

[Execution guidance](execution-plan.md) contains the dispatch categories,
dependency rules, contract owners and existing authorization boundaries. Individual
tickets retain the acceptance criteria, assignment details and chronological
handoffs. This map is the human-readable navigation entry point.

The latest ticket 01 comments supersede the older
[paused implementation handoff](../../docs/evidence/ticket-01-paused-handoff.md).
Its audit findings were subsequently addressed through assignments 01.1–01.4.
Do not treat the historical pause as the latest assignment state.

No unresolved product question is currently recorded as blocking 01.5. New
scope, provider, cost or proof-gate choices must be made explicit when encountered;
GLM should receive the resulting bounded contract rather than guess.

## Decisions and completed work

- [Strategy and canon handoff](../accurate-camera-beacon-strategy/map.md):
  completed. The accurate camera-based destination and conditional Android
  spatial route replace fixed-distance PWA planning as active direction.
- [Stage 1 specification](../../specs/SPEC-003-stage-1-instrumented-proof-spine.md):
  the proof-spine implementation contract exists; its delivery tickets remain open.
- [01.1 Journal replay robustness](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-1-repair-journal-replay-robustness):
  completed with regression evidence and handoff.
- [01.2 Observation fidelity and policy versioning](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-2-repair-observation-fidelity-and-version-the-proof-policy):
  completed with targeted verification and independent review.
- [01.3 Build provenance and repeatability](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-3-close-build-provenance-and-repeatability-gaps):
  completed. Recorded 64 Unity EditMode passes, one graphics-enabled PlayMode
  pass, two signed ARM64 builds and independent APK inspection. APK bytes differ;
  byte-identical output is not claimed. Real-device behavior remains unverified.
- [01.4 Omission preview readability](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-4-make-the-omission-preview-readable):
  completed and independently reviewed.

Ticket 01 remains open until its device evidence, independent acceptance and
resolving commit meet the original contract. Native implementation remains
uncommitted in the latest recorded checkpoint.

## Historical research

- [Accurate camera strategy research and decisions](../accurate-camera-beacon-strategy/map.md)
  explain platform selection, spatial techniques and the proof gates.
- [Fixed-distance PWA archive](../../docs/history/fixed-distance-pwa/README.md)
  documents the earlier prototype; it does not define the accurate route.
- [Superseded execution proposal](execution-revision-proposal/README.md)
  is preserved for provenance. Use the active tickets and execution guidance.

## Deferred and excluded work

- Stage 5 own-street proof and Stage 6 broader testing follow the integrated
  proof app. They are not completed by feature checks or ticket 11 acceptance.
- Broad accuracy, cross-device portability and production readiness remain
  evidence-dependent claims.
- iOS implementation, production hardening, store publication and commercial
  release are outside the current proof-spine delivery scope.
- No account, backend, cloud sync, automatic media upload or paid-service
  dependency is added by this map.
- A framework switch requires the strategy's explicit fallback decision if the
  selected route fails its capability, free-use or build-friction gate.

**Next step:** finish 01.5 once the phone can reach Google (Geospatial pose,
VPS and consented evidence), and decide whether to repair defects D1 and D2
first. After its handoff, select 01.6 for independent acceptance; ticket 02
starts only after 01 closes.
