# Proof-spine execution guidance

Status: approved simplified breakdown
Date: 2026-11-21 (Asia/Shanghai)

Keep the existing ten tickets and all 75 original acceptance criteria. Use one
assignment for 02, 04, 07 and 08. Split spatial integrations and independently
verifiable operations where useful. Device checks stay within their implementation
assignment rather than becoming separate assignments solely to schedule a test.
Ticket 01 and its six existing audited assignments are unchanged.

## Execution boundaries

- Treat assignments as verified milestones. For tickets 02–11, follow this
  guide in place of their routine single-assignment stop, general independent
  review and handoff wording. Continue through related assignments or tickets
  in the same session when authorised, prerequisites are verified, and no
  device, approval or other explicit gate blocks continuation. A request for
  one assignment authorises that assignment. Ticket 01 retains its own
  explicit run-by-run authorisation and independent acceptance contract.
- Inspect prerequisite code and the latest relevant checkpoint first. Read the
  ticket, its cited parent-spec sections and relevant code.
  Reuse completed foundations. If an additional unfamiliar integration or substantial
  contract redesign emerges, preserve a checkpoint and propose bounded prerequisite
  work before spending the session on it. Context compaction is not a sizing plan.
- Keep the Proof journey as the policy boundary and reuse the existing adapter,
  journal/replay, clock, review and redacted export. Every feature emits evidence
  while delivered. Do not defer its first review/measurement until report ticket 11.
- Tests use real application logic, storage and export with only provider input
  and clock scripted. Run graphics-enabled renderer checks where required.
  Follow `implement` for self-review and risk-based independent code review.
  Keep explicitly prescribed acceptance checks, including independent field
  judgements and 11B's independent acceptance review. Preserve unrelated work
  and record attributable checkpoints. Close a parent only with its original
  acceptance evidence and resolving commit.
- AFK describes coding. Required phone/ground-truth evidence remains mandatory.
  Record pending checks, actual versus injected results and unsupported conditions.
  A refusal can validate refusal handling without meeting a separate success gate.
- Record the baseline or commit, scope, checks, failed attempts, device gaps
  and next action in the existing ticket or task record at meaningful checkpoints.
  Use a handoff for an actual transfer or meaningful pause. Stop at the authorised
  boundary or unresolved gate. Pushing requires explicit authorisation.

## Dispatch and current queue

Start with the [project delivery map](map.md) for the ticket and assignment
overview in delivery order. This file retains detailed dispatch and execution rules.

Routing assessed: 2026-11-29. This is the current dispatch index for all 11
active proof-spine tickets and their 27 assignments. Ticket-local routing states
identify the same categories beside each assignment. Update both when a
prerequisite, decision or completion state changes.

**Ready for GLM with user supervision: 01.5, remaining cases.** Ticket 01
assignments 1-4 are complete. 01.5 was partially run on 2026-11-30: refusal,
interruption, cold reopen, preview and export cases passed. The Geospatial pose,
VPS and consented-evidence cases remain, blocked until the phone can reach
Google. Two app defects (D1 stale screen, D2 no camera after the first session)
are recorded in ticket 01, not repaired. GLM can lead the remaining procedure
with Kirill operating the phone and making consent choices. GPT is available for
difficult diagnosis. No remaining assignment is ready for fully unattended
completion today. After 01.5, 01.6 independently reconciles acceptance. Tickets
02-11 remain blocked by their existing parent chain. This queue does not start
the phone session.

### Categories

- **GLM:** Implementation is specified sufficiently for a GLM handoff once
  prerequisites are verified and the assignment is authorized. No additional
  planning round is required by this classification. GPT performs consequential
  policy, privacy, transaction or statistical review where indicated.
- **PLAN THEN GLM:** A focused GPT technical planning checkpoint precedes the
  unfamiliar integration or measurement. Inspect prerequisite code and evidence,
  record the named decision and first integrated verification in the existing
  ticket, then hand the bounded implementation to GLM. Reuse any prerequisite
  decision that already settles it. A new full feature spec is unnecessary.
- **GLM + USER:** GLM leads the specified procedure; Kirill supplies required
  phone actions and choices. GPT is an escalation path for difficult diagnosis.
- **USER + GPT:** The assignment itself needs Kirill's participation and GPT
  diagnosis or acceptance judgement. GLM can assist with bounded preparation,
  checks and evidence assembly.
- **GPT REVIEW:** Independent acceptance judgement after required evidence is
  available. GLM can assemble evidence but does not replace the independent
  reviewer specified by the ticket.
- **DONE:** Preserve the recorded result; this is not work to dispatch again.

Planning is technical agent work unless it changes product scope, proof gates,
provider/cost choices or requires a decision only Kirill can make. No unresolved
product question is currently recorded as blocking the next assignment. Phone
participation, consent, intended-feature/reference judgements and deletion/share
choices are user inputs, even when implementation is already GLM-ready.

All GLM dispatch assumes the required repository, Unity, shell and artifact tools
are available. If tools are missing, record an environment blocker. The routing labels refine the older model-tier hints: use GLM for bounded
implementation and GPT for the named planning or independent judgement. Routing
is separate from start authorization, dependency completion and ticket acceptance.
This classification starts no implementation or delegation and preserves existing
acceptance criteria and stopping contracts.

### Completed

| Assignment | Result |
| --- | --- |
| [01.1](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-1-repair-journal-replay-robustness) | Journal replay repair verified. |
| [01.2](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-2-repair-observation-fidelity-and-version-the-proof-policy) | Observation fidelity and proof-policy repair verified. |
| [01.3](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-3-close-build-provenance-and-repeatability-gaps) | Current-source checks and signed build verification recorded. |
| [01.4](issues/01-run-a-live-android-session-and-export-evidence.md#assignment-4-make-the-omission-preview-readable) | Readable omission preview repaired and reviewed. |

### Ready for GLM with user supervision

| Assignment | Current prerequisite / state | Model and user roles |
| --- | --- | --- |
| [01.5](issues/01-run-a-live-android-session-and-export-evidence.md) | Partially run 2026-11-30; remaining cases need phone access to Google. Defects D1 and D2 recorded, not repaired. | GLM leads the remaining defined checks, captures logs and inspects the export. Kirill handles phone actions and consent choices. GPT diagnoses unclear failures if needed; new defects follow the existing bounded repair handoff. |

### User participation or independent acceptance first

| Assignment | Current prerequisite / state | Planning, review or user input |
| --- | --- | --- |
| [01.6](issues/01-run-a-live-android-session-and-export-evidence.md) | Blocked by 01.5 | Fresh independent acceptance review. Kirill decides any unresolved field limitation or continuation question; GLM may collect evidence. |
| [11B](issues/11-review-and-export-a-complete-device-proof-run.md) | Blocked by 11A | GLM can coordinate defined device checks with Kirill performing outdoor return, supervised force-stop/reboot and independent judgements. GPT independently reviews acceptance and handles difficult diagnosis if needed. Kirill decides the subsequent field-proof direction. |

### Specified GLM implementation, waiting for dependencies

| Assignment | Current prerequisite / state | Planning, review or user input |
| --- | --- | --- |
| [02A](issues/02-classify-environments-and-measure-pose-stability.md) | Blocked by ticket 01 | No further product planning identified. Implement the specified classifier and declared pose-summary method; GPT reviews measurement policy. Kirill performs the outdoor profile/stationary-window checkpoint. |
| [03B](issues/03-place-save-and-reopen-a-targeted-beacon.md) | Blocked by 03A | Use the established coordinate/journal contracts; GPT reviews atomic confirmation and replay. Kirill confirms a real placement and cold reopen. Substantial journal redesign needs a bounded prerequisite decision. |
| [03D](issues/03-place-save-and-reopen-a-targeted-beacon.md) | Blocked by 03B; parent qualification also needs 03C | Implement defined collection/review/error records; GPT reviews reference/error semantics. Kirill supplies independent intended-feature and ground-truth judgements. |
| [04A](issues/04-refine-target-attempts-with-honest-denominators.md) | Blocked by ticket 03 | Implement the specified trial/aim/review counts; GPT reviews denominator correctness. Kirill exercises real retry/review targets. |
| [05A](issues/05-recover-world-alignment-or-degrade-honestly.md) | Blocked by ticket 03 | Implement specified replay, coarse-cue freshness and timing using established contracts; GPT reviews recovery policy. Kirill performs cold-return/refusal checks. |
| [07A](issues/07-identify-and-confirm-beacon-arrival.md) | Blocked by ticket 05 | Implement the specified eligibility/confirm/reject policy; GPT reviews false-arrival prevention. Kirill identifies the spot and performs confirmation/refusal checks. |
| [08A](issues/08-confirm-anchor-refinements-with-stable-identity.md) | Blocked by ticket 03 | Implement explicit revision acceptance with the existing resolver/journal; GPT reviews transaction safety. Kirill accepts/rejects a same-spot refinement. |
| [09A](issues/09-remove-beacons-and-purge-diagnostics-deliberately.md) | Blocked by ticket 03 | Implement defined editing/removal/archive semantics; GPT reviews durability. Coding uses disposable records; Android workflow evidence remains required with 09B. |
| [09B](issues/09-remove-beacons-and-purge-diagnostics-deliberately.md) | Blocked by 09A | Implement specified purge scopes using disposable stores; GPT reviews privacy/durability. Kirill chooses the actual device deletion scope and participates in the Android workflow. Preserve accumulated field evidence. |
| [10A](issues/10-preview-and-share-proof-evidence.md) | Blocked by ticket 03 | Implement selected committed snapshots and allowlisted redaction; GPT reviews privacy. No new user decision needed for background implementation; parent Android sharing evidence remains mandatory. |
| [10B](issues/10-preview-and-share-proof-evidence.md) | Blocked by 10A | Implement the already specified disclosure choices; GPT reviews nested-data privacy. Kirill chooses coarse/exact disclosure and exercises Android save/share/cancel. |
| [11A](issues/11-review-and-export-a-complete-device-proof-run.md) | Blocked by tickets 04, 06, 07, 08, 09, 10 | Implement specified aggregation and nearest-rank summaries; GPT reviews statistics and spec compliance. No new user input needed unless upstream evidence is missing or disputed. |

### Focused technical planning before GLM implementation

| Assignment | Current prerequisite / state | Planning, review or user input |
| --- | --- | --- |
| [03A](issues/03-place-save-and-reopen-a-targeted-beacon.md) | Blocked by ticket 02 | GPT first resolves the existing rotation/frame convention and records the ray-to-WGS84 conversion and credible-hit test contract. Kirill identifies the intended target and participates in the early real-hit check. |
| [03C](issues/03-place-save-and-reopen-a-targeted-beacon.md) | Blocked by 03B | GPT first records depth freshness/range/credibility and mesh-conflict rules against actual provider capabilities. Kirill participates in supported-depth checks. |
| [05B](issues/05-recover-world-alignment-or-degrade-honestly.md) | Blocked by 05A | GPT first defines the minimal anchor-to-world renderer and baseline visibility guard with an early integrated test. Kirill checks real alignment and tracking loss. |
| [05C](issues/05-recover-world-alignment-or-degrade-honestly.md) | Blocked by 05B | GPT first fixes the angular reference, camera-motion compensation, cadence and missing-frame treatment. GLM implements the agreed measurement; Kirill performs a stationary window and independent base review. |
| [06A](issues/06-navigate-through-world-respecting-occlusion.md) | Blocked by ticket 05 | GPT first defines occluder depth, column/glow compositing and pixel/depth checks in the actual renderer. Kirill performs the building hide/reappearance check. |
| [06B](issues/06-navigate-through-world-respecting-occlusion.md) | Blocked by 06A | GPT first defines Depth-to-renderer alignment, freshness/coverage and coexistence with mapped occlusion. Kirill checks available foreground/terrain cases. |
| [06C](issues/06-navigate-through-world-respecting-occlusion.md) | Blocked by 06B | GPT first establishes independent visibility judgement and sufficient timing for the 0.25-second gate. Kirill performs rotation/lateral movement and independent observations; GLM implements agreed bounded measurement. |
| [10C](issues/10-preview-and-share-proof-evidence.md) | Blocked by 10B | GPT first records bounded capture, retention/cleanup, metadata filtering and consent boundaries using the existing free stack. Kirill explicitly chooses capture and media inclusion; a new plugin or substantial renderer change needs a bounded decision. |

## Dependencies, contracts and parallel work

Retain parent edges: 01 -> 02 -> 03. Then 04, 05, 08, 09 and 10 are eligible;
after 05, 06 and 07 are eligible. 11 waits for its original six blockers.
Parents require all original acceptance evidence before they unblock successors.
Within 03, depth integration and independent-review work can proceed after 03B;
final parent qualification waits for both. Other internal chains remain ordered.

First contract owners: 02 profiles/retry and bounded pose summaries; 03A trial/aim,
eligibility, WGS84 ellipsoid/frame and preview version; 03B atomic Beacon/revision
confirmation, replay and return links; 03D independent review/error corrections;
05 recovery/coarse ages/guarded render permission; 06 extended visibility evidence.
07-09 extend those records with arrival, refinement and removal/purge. 10 extends
baseline export selection/disclosure; it is not another feature's first exporter.
No automatic coordinate replacement, fixed-distance fallback or arrival from
coarse/degraded evidence. Initial selected point and WGS84 base remain equal.

Logical independence does not permit simultaneous edits to shared journey,
journal, review or UI code. Record writable scope and input contract at dispatch.
Use disjoint modules or isolated worktrees with one integrator; serialize public
contract changes and Unity builds/tests against a single project/cache.

Suggested lanes after 03: strong lead on 05 then 06; standard worker on 04 then
08; standard worker on 10A/B with coordinated export changes. Queue 09 behind
shared lifecycle edits. 07 can run beside 06 once recovery/visibility contracts
are stable. These are scheduling recommendations, not extra ticket blockers.

## Model cost and human checkpoints

Use a capable model for the assignment and verify an early integrated checkpoint.
GLM suits well-defined implementation when it has the necessary tools. Use GPT
selectively for consequential spatial, privacy, transactional or statistical
decisions, difficult diagnosis or independent acceptance. Assignment model tiers
are risk guidance. Escalate the specific unresolved question and preserve the
checkpoint. Use existing free toolchains and dependencies.

Batch phone work where dependencies permit, while keeping first integration early:
classifier/stationary pose, real target preview and save/cold reopen, recovered-base
stability, obstacle movement/arrival, short refinement/removal/share workflows,
then integrated reboot/return. Use disposable purge records. Prepare checks before
asking for participation. Do not take over phone/camera, force-stop or reboot
without the tester's participation. No Stage 5/6 campaign is added by this plan.

## Provenance

The user approved this simpler approach after reviewing the larger proposal.
Previous drafts under execution-revision-proposal are historical, not execution
instructions. All active criteria and parent blockers are preserved. Ticket 01,
STRATEGY.md, SPEC-003 and application code were not changed by this publication.

## Routing update, 2026-11-29

Added dispatch categories and assignment-local labels at the user's request.
The approved execution breakdown, ticket IDs, parent blockers, original
acceptance checkboxes and assignment authorization boundaries are preserved.
Completed strategy/PWA work and superseded execution proposals are historical;
they are outside this active queue. No new tickets were created.

### Supervised GLM clarification

01.5 is suitable for GLM-led execution with Kirill supervising. The earlier
USER + GPT label conflated required human participation with model selection.
The original acceptance scope, separate run authorization and stop-on-new-defect
contract remain intact. 01.6 retains the independent acceptance review.
