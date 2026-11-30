# 01: Run a live Android camera session and export evidence

**What to build:** A tester opens the native peripheral camera instrument on a real Android phone, observes a real Geospatial session or honest refusal, closes and reopens the app, and exports locally retained session evidence.

**Blocked by:** None; can start immediately

**Status:** ready-for-agent

## Dispatch

Assignments 1-4 complete. Assignment 5 is ready for GLM to lead with Kirill supervising the phone session; GPT is available for difficult diagnosis. Assignment 6 is independent GPT acceptance review after 5.

Routing assessed: 2026-11-29. See [dispatch categories and current queue](../execution-plan.md#dispatch-and-current-queue). `ready-for-agent` means specified; start eligibility also requires completed blockers and the existing authorization boundary. Assignment routing below separates implementation from planning, user participation and acceptance review.

Source: SPEC-003, Implementation Decisions 1-4, 7-8, 14; increment A; Testing Decisions.
Spec user stories: 01, 02, 06, 07, 23, 46, 50, 51, 52.

- [ ] Produce a reproducible ARM64 development APK with compatible pinned editor, AR Foundation, XR Plugin, Extensions, and Android toolchain versions, recorded build identity, and working batch build/test entry points.
- [ ] Verify current free eligibility, terms, setup, authorization, and quotas and record the result. Apply the native Android fallback-spec stop gate if Unity capability, cost, or unresolved build friction blocks the route.
- [ ] Run one camera scene and the shared Proof journey boundary with real provider input, monotonic timing, UTC correlation, and AR Optional refusal handling; expose session status and review/export at the perimeter.
- [ ] Obtain provider processing acknowledgement and separate local precise-evidence consent before enabling or retaining the corresponding data; without consent, retain only permitted capability/refusal evidence. Disable automatic cloud backup of precise proof data.
- [ ] Record valid Earth-tracking pose evidence, explicit unavailable/unknown fields, session identity, actual device/build versions, provider failures, and session completion/interruption; do not treat initialization as spatial success.
- [ ] Use the real versioned transaction journal with checksums, sequence and transaction identities, durable writes and cold replay. Preserve valid data after interrupted writes and surface storage errors rather than clearing evidence.
- [ ] Export a consistent, versioned redacted local session bundle through a user-initiated save/share action with an omission preview, no credentials or exact nested spatial data, and no automatic media collection or upload.
- [ ] Demonstrate real-device camera-to-session-to-export behavior and unsupported/refused behavior where available; repeatable journey tests use scripted external observations and real application logic, persistence, and export.

## Bounded remaining assignments

Added with the user's authorization on 2026-11-21 following the independent
audit. These are six assignments within ticket 01, not additional tickets.
The original acceptance criteria above remain the completion contract.

### Execution and stopping contract

- Each run is authorized for only the assignment explicitly selected by the
  user. Reading this ticket does not authorize executing the other assignments.
- Complete that assignment's bounded scope, run relevant checks, and report
  the evidence, remaining gaps, and any dependency that is still blocked.
- Append a concise handoff under `## Comments`, identifying the assignment,
  changed files, check results, unresolved findings, and proposed next step.
- Stop after the handoff. Do not begin another assignment, including an
  unblocked assignment, without a separate user request.
- Preserve the existing implementation and pre-existing unrelated work.
  Repair diagnosed faults locally; do not assume a rewrite or framework switch.
- Do not mark this parent ticket done merely because an assignment finishes.
  Follow the tracker completion rule and satisfy all parent acceptance criteria.
- If a check cannot run, record its exact blocker. An unexecuted check is not
  passed, and an unavailable device result is not automatically a code defect.

Audit baseline: HEAD `8f52a3963cfd85ceeb566f53a80a9a9ba880f298` plus
the untracked native implementation. The implementation handoff identifies
pre-existing PWA/specification work outside that implementation. Recheck the
current working tree before editing; do not treat unrelated local changes as
assignment changes. Read the ticket, parent SPEC-003, applicable instructions,
and the latest evidence/handoff before starting.

### Assignment 1: Repair journal replay robustness

**Routing:** DONE. Complete.

**Planning / input boundary:** Journal replay repair verified.

- [x] Complete this assignment and record its handoff.

**Dependencies:** None. Recommended first assignment.
**Suitable model tier:** Strong reasoning and coding.
**User participation:** None expected.
**Audit finding:** SPEC-1.

Scope: repair unsafe metadata conversions in
`native/skymark-unity/Assets/Proof/Runtime/ProofJourney.cs`. Preserve the
validated journal prefix and diagnostic/export access when later transactions
contain malformed token types, invalid values, or numeric overflow. Keep the
existing transaction format, checksums, durable writes, and cold-replay design.
A private journal helper is optional if it makes the repair easier to contain;
a broad architecture refactor is outside this assignment.

Completion evidence: journey-level regression cases reproduce malformed schema
and sequence fields after valid records, then demonstrate a surfaced storage
error, exportable valid prefix, preserved original evidence, and refused further
writes. Run the relevant existing journal/journey tests. Report any verification
limits rather than claiming a Unity or device pass from standalone execution.

**Stop:** after the repair, checks, and handoff. Do not start assignment 2.

### Assignment 2: Repair observation fidelity and version the proof policy

**Routing:** DONE. Complete.

**Planning / input boundary:** Observation fidelity and proof-policy repair verified.

- [x] Complete this assignment and record its handoff.

**Dependencies:** None logically; execute after assignment 1 by default because
both touch the journey code. Do not edit shared files concurrently.
**Suitable model tier:** Standard coding, with strong independent review.
**User participation:** None expected.
**Audit findings:** SPEC-2, SPEC-3, SPEC-4.

Scope: include session/Earth tracking states in material-observation
deduplication; preserve VPS results and normalized causes independently of Earth
status; distinguish unknown results from failures; record and export a stable
proof-policy identifier for new sessions. Preserve the one-consented-pose
retention limit and existing privacy behavior.

Completion evidence: observable journal/export regression cases retain tracking
transitions with otherwise identical input, distinguish the pinned SDK's VPS
authorization/network/quota/internal/unknown outcomes, and retain the session's
policy identifier through cold replay and redacted export. Run relevant existing
journey tests. Script only external observations and the clock, not persistence
or export. Full classification and stability measurement remain ticket 02 work.

**Stop:** after the bounded repairs, checks, and handoff. Do not start build or
device work.

### Assignment 3: Close build provenance and repeatability gaps

**Routing:** DONE. Complete.

**Planning / input boundary:** Current-source checks and signed build verification recorded.

- [x] Complete this assignment and record its handoff.

**Dependencies:** input/provenance work can be prepared independently; final
validation and APK must include completed assignments 1, 2, and 4.
**Suitable model tier:** Standard coding; escalate uncertain toolchain diagnosis
to a strong reasoning tier.
**User participation:** Unity sign-in/activation only if the recorded licensing
blocker persists and requires an interactive account action. Reuse confirmed
eligibility, account setup, and the original signing identity.
**Audit findings:** SPEC-6, build-related SPEC-5 gaps, STD-2.

Scope: lock or constrain the resolved Android Maven dependency graph so that
External Dependency Manager regeneration cannot restore floating inputs. Derive
accurate build/runtime version metadata from resolved inputs. Keep generated
build debris such as `.utmp` out of the intended source delivery without deleting
preserved evidence. Preserve the pinned Unity route and existing build entry
point; keep credentials outside source and exports.

Completion evidence: current-source Unity EditMode and graphics-enabled PlayMode
checks; repeat dependency resolution/build with recorded exact inputs and source
identity; signed ARM64 development APK; independent certificate/ABI/manifest
inspection. Establish repeatability of inputs and the build procedure, and state
whether APK bytes differ rather than promising byte-identical output without
evidence. Keep audit/build output ignored. No phone installation or launch.

Known baseline: the audit verified the existing APK's signature, matching
certificate, ARM64 ABI, API 29/36, custom Activity, AR Optional, and backup rules.
It ran the unchanged 12 journey tests successfully through standalone
Roslyn/Mono. A fresh Unity attempt stopped before compilation with licensing
exit 198; historical Unity results are not a current-source rerun.

**Stop:** after build verification and the handoff. If licensing prevents the
required checks, report that blocker and stop without starting device work.

### Assignment 4: Make the omission preview readable

**Routing:** DONE. Complete.

**Planning / input boundary:** Readable omission preview repaired and reviewed.

- [x] Complete this assignment and record its handoff.

**Dependencies:** None; finish before assignment 3's final verification/build.
**Suitable model tier:** Fast coding.
**User participation:** None expected.
**Audit finding:** STD-1.

Scope: replace the dense inclusion/omission prose in `ProofInstrument.cs` with
short readable statements. Retain the existing captured export snapshot,
redaction behavior, explicit save action, and cancellation semantics. Do not
redesign the instrument or add unrelated UI changes.

Completion evidence: inspect the revised text against the actual bundle fields
and omissions. Confirm the preview still communicates its scope and limitations.
Use appropriate existing checks; no new test suite is needed for wording alone.
Phone layout remains an explicit check in assignment 5.

**Stop:** after the wording change, verification, and handoff. Do not start
another assignment.

### Assignment 5: Demonstrate one supervised Android session and export

**Routing:** GLM + USER. Partially run 2026-11-30; remaining cases blocked by phone network access to Google and by defect D2.

**Planning / input boundary:** GLM prepares and leads the defined checks, collects logs and inspects the export. Kirill supplies permission and consent choices, outdoor camera use, cold reopen and save/cancel actions. Escalate unclear provider, lifecycle or privacy failures to GPT with reproduction evidence; record new defects and a bounded repair proposal under the existing stop contract.

- [ ] Complete this assignment and record its handoff.

**Dependencies:** assignments 1-4 complete, required current-source checks pass,
and a verified signed APK from assignment 3 is available.
**Suitable model tier:** GLM for the defined supervised test procedure; GPT for difficult diagnosis if needed.
**User participation:** Required for phone permissions, separate consent choices,
safe outdoor camera use, cold-process checks, and the document picker. Coordinate
force-stop or reboot explicitly if needed; do not unexpectedly control the phone.
**Audit finding:** device-related SPEC-5 gaps.

Scope: demonstrate the existing camera-to-session-to-journal-to-cold-reopen-to-
preview-to-save path. Confirm actual provider access in the existing free-only
setup, or retain the exact refusal and diagnose it without claiming success.
Exercise permitted capability/refusal reporting without local precise consent,
consented evidence where available, interruption/cold replay, and actual Android
save/cancel/error behavior. Inspect the exported file for consistent boundaries,
correct outcomes, and redaction. Check preview readability on the phone.

Completion evidence: attributable device/build/session records and a reviewed
real export, with every exercised case labelled passed, failed, unsupported,
inconclusive, or not tested. Preserve unsuccessful outcomes. A provider refusal
can validate a refusal path but cannot substitute for an unexecuted successful
camera/Geospatial check. Identify any unavailable unsupported-device case honestly.
Do not infer spatial accuracy from Earth tracking. Full classification, bounded
stability, placement, occlusion, and arrival remain later-ticket work.

**Stop:** after the supervised checks and handoff. If a new defect is found,
record reproduction evidence and the smallest proposed repair; do not expand
this assignment into an open-ended repair or framework migration.

### Assignment 6: Independently review acceptance and close ticket 01

**Routing:** GPT REVIEW. Blocked by 01.5.

**Planning / input boundary:** Fresh independent acceptance review. Kirill decides any unresolved field limitation or continuation question; GLM may collect evidence.

- [ ] Complete this assignment and record its handoff.

**Dependencies:** assignment 5 and all earlier assignments complete with their
required evidence. Unresolved blockers prevent closure.
**Suitable model tier:** Strong independent review in a fresh context.
**User participation:** Assess any unresolved field limitation or continuation
decision; do not assume silence accepts an incomplete criterion.
**Audit findings:** final reconciliation of STD-1/2/4 and SPEC-1 through SPEC-6.

Scope: use the code-review skill to independently assess the final attributable
changes against ticket 01 and its parent specification. Verify each original
checkbox against current artifacts. Distinguish corrected defects, unfinished
requirements, and unverified behavior. Advisory refactoring is not automatically
a closure blocker. Preserve pre-existing unrelated work in any delivery.

Completion evidence: independent review results, relevant successful checks,
reviewable build/device/export evidence, and explicit disposition of every
acceptance criterion. Mark the parent done only when all required work is
satisfied and the resolving commit can be recorded under the tracker rules.
Otherwise leave it open with the precise remaining blocker. No automatic push.

**Stop:** after the review, acceptance reconciliation, and handoff. Recommend
ticket 02 as the next step only when ticket 01 is complete; do not start it.

## Comments

- 2026-11-21: The user authorized adding the six bounded remaining assignments
  after confirming that each agent must stop at its own completion boundary.
  This edit records assignments only. No implementation or device work resumed.

### 2026-11-21: Assignment 1 repair and handoff

The user selected assignment 1 explicitly in this chat. Its bounded repair is
complete; ticket 01 remains `ready-for-agent` with its original acceptance
criteria unchecked. No other assignment, APK build, or phone work was started.

Changed files:

- `native/skymark-unity/Assets/Proof/Runtime/ProofJourney.cs`: validate integer
  token types and Int64 range before reading schema and sequence metadata.
  Require string tokens for envelope payload, checksum, and transaction identity.
  Validate record sequence/identity and the string fields consumed by replay
  and export before accepting the record. Invalid later transactions surface
  schema incompatibility or journal corruption while retaining the valid prefix.
- `native/skymark-unity/Assets/Proof/Tests/EditMode/ProofJourneyTests.cs`: add
  31 journey regression cases for malformed, missing, incorrectly typed,
  out-of-range, and mismatched metadata. Record-payload corruption fixtures
  retain valid envelope checksums. Each case cold-reopens twice, checks review
  and redacted export of the valid prefix, verifies a surfaced storage error,
  refuses a new durable session, and verifies unchanged journal bytes.
- This ticket: assignment checkbox and this handoff only.

Checks and evidence:

- Standalone Roslyn/Mono execution of the actual journey tests with pinned
  project Newtonsoft/NUnit assemblies: **43 passed, 0 failed**, comprising
  the 12 existing tests and 31 new cases. The initial schema-object case
  reproduced `ArgumentException`; the expanded red run reproduced 14 failing
  cases, including escaping conversion exceptions and unsafe coercion.
- Existing interrupted-tail recovery, committed-checksum corruption, durable
  write failure, privacy, cold-replay, and export scenarios remain passing.
  The journal format, checksums, durable writes, and existing tail-preservation
  procedure were retained.
- Current-source Unity EditMode attempt: **blocked**, not passed. The log
  reports no valid Unity Editor license and termination code **198**. No
  results XML was produced. Standalone execution does not establish Unity,
  PlayMode, Android, or device correctness. No licensing setup was changed.
- Independent read-only reviews of the pinned assignment delta: Standards
  **0 blocking, 0 advisory**; Spec **0 blocking**.
- `git diff --check` passed for tracked changes. The native files remain
  pre-existing untracked files, so they are outside that command's coverage.
  The two attributable native diffs were separately inspected by both reviewers.

Reproduction scripts, before-copies, baseline Git inventories, red/green output,
Unity log, and pinned review files are preserved under ignored
`artifacts/proof/assignment-01/`. The standalone runner is
`run-journey-checks.ps1`; final output is `metadata-green.txt`.
Review reports are in `review/results.txt`.

Starting and ending branch: `main`; HEAD:
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. No commit or push was made:
the native implementation and ticket were already untracked at entry, and
committing either whole file would also commit pre-existing work outside this
assignment. The saved before-copies and patches distinguish this repair for
later delivery without staging that earlier implementation. Existing tracked
PWA changes and other untracked work were preserved.

Remaining verification dependency: Unity activation must be restored before
the current-source Unity checks can pass; assignment 3 retains that verification
and build responsibility. Proposed next step: separately authorize assignment 2
(observation fidelity and proof-policy versioning). Stop here until selected.

### 2026-11-21: Assignment 2 repair and handoff

The user selected assignment 2 explicitly in this chat. Its bounded repair is
complete; the assignment 2 checkbox above remains unchecked pending the
separate independent GPT review, and ticket 01 remains `ready-for-agent` with
its original acceptance criteria unchecked. No other assignment, build, APK,
or device work was started, and no licensing setup was changed.

Changed files (audit findings SPEC-2, SPEC-3, SPEC-4):

- `native/skymark-unity/Assets/Proof/Runtime/ProofJourney.cs`: include
  SessionTracking and EarthTracking in the material-observation
  deduplication key so tracking-only transitions are retained. Add the
  `VpsAvailabilityResult` input and a `vps-availability` record appended
  before deduplication, retaining the normalized outcome, raw result, and
  delivery-time tracking context independently of Earth status. Record
  `ProofPolicyId` (`skymark-proof-policy/1`) on every new session-start, add
  it to the export manifest and redaction allowlist, count `vpsResults` in
  exports, and extend replay validation to reject non-string `proofPolicy`
  and `rawResult` fields (null-tolerant, so earlier journals still replay)
  while preserving the valid prefix.
- `native/skymark-unity/Assets/Proof/Runtime/VpsResultMap.cs` (new): map the
  pinned Extensions 1.57.0 `VpsAvailability` set exactly (Available,
  Unavailable, Unknown, ErrorInternal, ErrorNetworkConnection,
  ErrorNotAuthorized, ErrorResourceExhausted) to distinct normalized causes,
  retain the raw result, and classify Unknown (and any unmapped future
  value) as `Capability.Unknown`, never `Failed`.
- `native/skymark-unity/Assets/Proof/Runtime/AndroidSpatialAdapter.cs`:
  `CheckVps` no longer collapses outcomes; the completed result updates the
  capability through `VpsResultMap` and is delivered once with the next
  observation or failure report regardless of Earth tracking. The single VPS
  check is still requested after the first valid Earth pose because it needs
  a location; only result retention is Earth-independent.
- `native/skymark-unity/Assets/Proof/Tests/EditMode/ProofJourneyTests.cs`:
  14 new cases: tracking-only transitions retained with otherwise identical
  input (repeats still deduplicate, one-consented-pose limit preserved),
  VPS evidence retained independently of Earth status, failure, and
  observation deduplication through cold replay and redacted export, proof
  policy identity surviving cold replay (including an interrupted session)
  and redacted export, malformed `proofPolicy`/`rawResult` stopping replay
  with a preserved prefix, and the pinned-SDK VPS outcome matrix plus the
  unmapped-value-is-unknown rule.
- `native/skymark-unity/Assets/Proof/Tests/EditMode/Skymark.Proof.Tests.asmdef`:
  reference `Google.XR.ARCoreExtensions` so EditMode tests use the pinned
  enum directly.
- This ticket: this handoff only.

Checks and evidence (preserved under ignored
`artifacts/proof/assignment-02/`, README.md summarizing):

- Standalone Roslyn/Mono execution of the actual journey and mapping tests
  with pinned Newtonsoft/NUnit/Extensions assemblies: **57 passed, 0 failed**
  (the 43 pre-existing cases plus 14 new). Red runs were captured for each
  repair: the SPEC-2 case reproduced two of four tracking transitions being
  dropped; the SPEC-4 case reproduced the missing policy identifier; the
  SPEC-3 cases failed to compile against the absent seam members; the
  replay-guard cases reproduced acceptance of malformed `proofPolicy`/
  `rawResult` with the guards temporarily disabled.
- The whole Runtime assembly, including the Unity-only adapter and
  instrument, compiles cleanly (`compile-runtime.ps1`, exit 0) against the
  pinned editor and ScriptAssemblies.
- `git diff --check` passed; the tracked set is untouched by this
  assignment. Native files remain pre-existing untracked files, so
  assignment attribution is the saved before-copies plus per-file
  `git diff --no-index` patches in `assignment-02-diffs/`. Exactly one new
  untracked path was created (`VpsResultMap.cs`); pre-existing tracked PWA
  changes and other untracked work were preserved.
- Current-source Unity EditMode attempt: **blocked**, not passed. The log
  reports no valid Unity Editor license and termination code **198**. No
  results XML was produced. Standalone execution does not establish Unity,
  PlayMode, Android, or device correctness.

Preserved: journal transaction format, checksums, durable writes,
interrupted-tail recovery, assignment 1's replay protections (extended to the
new fields), privacy behavior, default redaction profile, and the
one-consented-pose retention limit.

Starting and ending branch: `main`; HEAD:
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. No commit, stage, or push was
made: the changes are left uncommitted for the pending independent review.

Remaining gate: **GPT review is pending.** It is not performed, delegated, or
claimed here. Proposed next step: run that independent review against
`artifacts/proof/assignment-02/assignment-02-diffs/` and this handoff, then
check the assignment 2 box only on its acceptance. Stop here until selected.



### 2026-11-21: Independent assignment 2 review and bounded repair handoff

Review-only working-tree review completed with separate independent Standards
and Spec agents. **Changes required:** Standards **0 blocking, 0 advisory**;
Spec **1 blocking**. Assignment 2 remains unchecked; parent ticket 01 remains
`ready-for-agent` and open. No attributable runtime defect was confirmed.

Report: `artifacts/proof/assignment-02/independent-review-report.md`.
Pinned snapshot: `artifacts/proof/assignment-02/independent-review/review-snapshot.zip`,
SHA-256 `90a5091e9b964950010d7fafe1d69cc0357c8ae68718821448e06e838d5d1630`.
Before/final hashes, assignment-only patch hunks, starting/current Git state,
and untracked delta match current files. Journey/test before-copies also match
assignment 1's accepted pinned review files. Pre-existing untracked work is
context only; unchanged untracked files have no complete historical content
snapshot, so attribution is limited to the verified delta.

**SPEC-1 (Blocking):** `ProofJourneyTests.cs:441` tests the full VPS outcome
matrix only through mapping helpers. The journey case at line 293 manually
constructs authorization/unknown/network evidence; quota/internal never traverse
asserted journey persistence, cold replay, and export. Its cold-export checks
assert network rawResult and count, rather than every raw/normalized pair.
This is a confirmed required regression-evidence gap, not a runtime failure.

Bounded next step for GLM: extend the parameterized matrix using actual mapped
SDK outcomes as external observations, real `ProofJourney.Observe`, temporary-
disk journal, fresh cold reconstruction, and redacted export. Assert each raw
result, normalized cause, capability classification, and tracking context,
including Unknown distinct from Failed. Keep existing Earth/dedup coverage;
script only external observations and the clock. Preserve the repair's before-
copies/delta, rerun focused checks, append evidence, then stop for re-review.
Do not repair runtime code without a demonstrated assignment-2 defect.

Independent verification: pinned standalone journey/mapping suite **57 passed,
0 failed**; full Runtime standalone compilation **exit 0**. Vendored SDK enum
and pinned cache source match exactly. These are not Unity or device passes.
The supplied Unity EditMode log confirms licensing exit **198**, no results
XML: environmental blocker, not a code finding. No licensing repair or Unity
rerun was attempted. All implementation files remain unchanged and uncommitted;
only review artifacts and this appended handoff were written. No staging,
commit, push, APK build, phone control, or later assignment was performed.

### 2026-11-21: SPEC-1 repair handoff (VPS outcome matrix through the real journey)

The user selected this repair explicitly. Review finding SPEC-1 is addressed
with a test-only change; assignment 2 remains unchecked pending independent
re-review, and ticket 01 remains `ready-for-agent` and open. No runtime,
licensing, build, APK, device, or other-assignment work was performed, and no
assignment-2 runtime defect was found.

Changed file:

- `native/skymark-unity/Assets/Proof/Tests/EditMode/ProofJourneyTests.cs`: new
  parameterized journey case
  `PinnedVpsOutcomeTraversesTheRealJourneyColdReplayAndRedactedExport` covering
  all seven pinned Extensions 1.57.0 outcomes (Available, Unavailable, Unknown,
  ErrorInternal, ErrorNetworkConnection, ErrorNotAuthorized,
  ErrorResourceExhausted). Each case scripts only the external SDK outcome and
  the clock: the actual enum value is normalized by the real `VpsResultMap`
  seam, delivered through the real `ProofJourney.Observe` with a
  SessionTracking/EarthTracking delivery context, persisted to the real
  temporary-disk journal, cold-reconstructed in a fresh `ProofJourney`, and
  exported through the real redacted export. Both the replayed review record
  and the exported record are asserted: raw result, normalized cause, tracking
  context, observation time, `vpsResults` count, and no spatial leakage;
  `VpsResultMap.CapabilityOf` is asserted per pinned outcome. Unknown is
  explicitly asserted distinct from `Capability.Failed` and from every
  failed-class cause. Quota (`ErrorResourceExhausted`) and internal
  (`ErrorInternal`) outcomes now have asserted journey-to-disk-to-cold-replay-
  to-export coverage. The existing helper matrix, Earth-status independence,
  deduplication, privacy, one-consented-pose, and assignment 1 replay
  regression cases are retained unchanged.
- This ticket: this handoff only.

Checks and evidence (preserved under ignored
`artifacts/proof/assignment-02/repair/`, README summarizing):

- Red run with the VPS retention append temporarily disabled in
  `ProofJourney.Observe`: **55 passed, 9 failed** (`repair-red.txt`). All
  seven new cases fail, including quota and internal, while the pre-existing
  helper-only matrix still passes, reproducing the reviewed coverage gap
  directly. The temporary runtime edit was then reverted; `ProofJourney.cs`
  is byte-identical to the reviewed state (SHA-256 re-verified against the
  saved before-copy and `final-changed-hashes.txt`), so the review's runtime
  compilation evidence remains valid and no runtime repair was needed.
- Focused standalone suite after restore: **64 passed, 0 failed**
  (`repair-green.txt`), the 57 reviewed cases plus the 7 new journey cases.
  Standalone Roslyn/Mono execution with the pinned Newtonsoft/NUnit/Extensions
  assemblies only; it does not establish Unity, PlayMode, Android, or device
  correctness.
- Unity EditMode remains an environmental verification blocker (licensing
  exit 198, no results XML). It is not a pass and not a code defect; no
  licensing repair or Unity rerun was attempted.
- Baseline and attribution: start/end Git state, before-copies, hashes, the
  empty untracked delta, and the assignment-only patch
  (`diffs/ProofJourneyTests.cs.repair.patch`) are preserved under `repair/`.
  The independent review report and its read-only snapshot are untouched
  (snapshot SHA-256 re-verified). Tracked files are untouched by this repair.

Starting and ending branch: `main`; HEAD:
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. Nothing was staged, committed, or
pushed. Proposed next step: independent re-review of the SPEC-1 repair delta
(`artifacts/proof/assignment-02/repair/`) and this handoff; check the
assignment 2 box only on its acceptance. Stop here until selected.

### 2026-11-21: Independent SPEC-1 repair re-review

Working-tree re-review with independent Standards and Spec agents completed.
**Standards: 0 blocking, 0 advisory. Spec: 1 blocking.** Previous SPEC-1 is
partially repaired and remains open. Assignment 2 stays unchecked; parent
ticket 01 stays open with `ready-for-agent` status.

The repair-only hashes/patches match current files. Runtime and all 93 other
source/context files match the prior review snapshot. New pinned snapshot:
`artifacts/proof/assignment-02/independent-rereview/review-snapshot.zip`, SHA-256
`a5c626236db00e2634c3e655d14fd3823ae834d4b18fcc02f9722e4a8bd99c92`.
Report: `artifacts/proof/assignment-02/independent-rereview-report.md`.

All seven raw VPS results, normalized causes, and tracking contexts now pass
through real journey persistence, cold replay, and redacted export. Remaining
**SPEC-1 (Blocking)** at `ProofJourneyTests.cs:361`: the new test leaves
`Capabilities.Vps` default Unknown and checks its expected classification only
through the helper. An independent standalone probe confirms all seven new
fixture inputs cold-export Unknown capability. This is a test-evidence gap,
not a confirmed runtime defect; the production adapter sets mapped capability.

Bounded GLM repair: populate the observation capability profile using actual
`VpsResultMap.CapabilityOf(result)`, then assert the cold-replayed and exported
provider-observation `capabilities.Vps` against the parameterized expectation.
Assert Unknown-versus-Failed on exported evidence. Keep other assertions and
runtime implementation unchanged. Preserve the repair-only delta, run focused
checks, append evidence, then stop for independent re-review.

Independent pinned standalone suite: **64 passed, 0 failed**, exit 0. This is
not a Unity/device pass. Unity licensing exit **198** remains an environmental
blocker; no Unity rerun or licensing repair was attempted. No product source
was edited, staged, committed, or pushed in this review. No APK/device/later-
assignment work was performed. Only review evidence and this handoff changed.

### 2026-11-22: SPEC-1 capability-assertion repair handoff

The user selected this repair explicitly. The remaining SPEC-1 test-evidence
gap is closed with one bounded test-only change; assignment 2 remains
unchecked pending the final targeted verification, and ticket 01 remains
`ready-for-agent` and open. No runtime, licensing, build, APK, device, or
other-assignment work was performed, and no runtime defect was found.

Changed file:

- `native/skymark-unity/Assets/Proof/Tests/EditMode/ProofJourneyTests.cs`,
  only inside
  `PinnedVpsOutcomeTraversesTheRealJourneyColdReplayAndRedactedExport`:
  the external `ProviderObservation` now populates its capability profile
  through the real mapping (`Capabilities = new CapabilityProfile { Vps =
  VpsResultMap.CapabilityOf(result) }`), exactly as `AndroidSpatialAdapter`
  does; after cold reconstruction the replayed `provider-observation` record's
  numerically serialized `capabilities.Vps` is asserted equal to the
  parameterized expected capability; the redacted export's
  `provider-observation` record is asserted to carry the same capability; and
  the Unknown case additionally asserts the exported capability is
  `Capability.Unknown` and not `Capability.Failed`. All existing raw-result,
  normalized-cause, tracking-context, count, privacy, helper-classification,
  and regression assertions are retained across all seven parameterized
  outcomes, and persistence, cold replay, and export remain the real
  implementations.
- This ticket: this handoff only.

Checks and evidence (preserved under ignored
`artifacts/proof/assignment-02/repair-capability/`, README summarizing):

- Focused standalone pinned suite after the change: **64 passed, 0 failed**,
  exit 0 (`capability-green.txt`), the same 64 reviewed cases with the
  strengthened assertions. Standalone Roslyn/Mono execution with the pinned
  Newtonsoft/NUnit/Extensions assemblies only; it does not establish Unity,
  PlayMode, Android, or device correctness.
- Unity EditMode remains an environmental verification blocker (licensing
  exit 198, no results XML). No Unity rerun or licensing repair was attempted.
- Attribution: before-copies, before/final hashes, start/end Git state, an
  empty untracked delta, and the repair-only patch
  (`diffs/ProofJourneyTests.cs.repair.patch`) are preserved. All four runtime
  and asmdef files are byte-identical to the re-reviewed state
  (`72a9b2f2…`, `062c10a9…`, `2263018e…`, `3a94730a…` re-verified), so the
  existing runtime compilation evidence remains valid. Prior evidence,
  reports, and review snapshots, including
  `independent-rereview/review-snapshot.zip`
  (`a5c62623…` re-verified), are untouched. Tracked files are untouched by
  this repair.

Starting and ending branch: `main`; HEAD:
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. Nothing was staged, committed, or
pushed. Proposed next step: the targeted re-review checks only these
capability assertions and the focused suite result to close the existing
SPEC-1; check the assignment 2 box only on its acceptance. Stop here until
selected.

### 2026-11-22: Assignment 2 final targeted verification passed

Previous review SPEC-1 is CLOSED. Independent Standards: **0 blocking,
0 advisory**; independent Spec: **0 blocking**. Verified only the requested
capability fixture and cold-replay/export assertions. All seven cases remain;
`ProofJourneyTests.cs:340` uses the real capability mapper, line 355 asserts
the replayed classification, line 367 asserts exported classification, and
lines 375–376 distinguish exported Unknown from Failed.

Independent pinned standalone rerun: **64 passed, 0 failed**, exit 0. This
is not a Unity/PlayMode/Android/device pass. Unity licensing exit **198**
remains an environmental verification blocker; no Unity rerun or licensing
repair was attempted. No runtime code changed during this verification.

Report: `artifacts/proof/assignment-02/final-verification-report.md`.
Pinned snapshot: `artifacts/proof/assignment-02/final-verification/snapshot.zip`,
SHA-256 `a06ff43e33cffb9fd7f5cf4b35a969d7a41335efd45f24c5ec84f2f9ec42d0e4`.
Before/final hashes, repair patches, unchanged context/source, and Git state
were independently verified. Existing evidence and implementation are preserved.

Assignment 2 is now checked complete. Parent ticket 01 stays open with
`ready-for-agent` status and original acceptance criteria unchanged. Nothing
was staged, committed, pushed, built as an APK, or run on a phone. Stop here.
Recommended next bounded step: separately select assignment 4 (omission-preview
wording), before assignment 3's final build verification, which depends on it.

### 2026-11-23: Assignment 4 repair and handoff (omission preview readability)

The user selected assignment 4 explicitly in this chat. Its bounded scope is
complete; the assignment 4 checkbox is checked above. Parent ticket 01 remains
`ready-for-agent` and open with its original acceptance criteria unchecked.
No other assignment, build, APK, phone, or licensing work was started.

Changed file (audit finding STD-1):

- `native/skymark-unity/Assets/Proof/Runtime/ProofInstrument.cs`, preview
  branch of `OnGUI()` only: the two dense inclusion/omission paragraphs were
  replaced with short one-idea-per-line statements under `Included:`,
  `Omitted:`, and `Limits:` headings; "through transaction N" was reworded to
  "up to journal transaction N" because `journalBoundary` is a count that
  equals the last journal sequence, not an opaque identifier; and "All proof
  gates are marked not-tested." was added, since the bundle's six-gate
  `gates` object was a limitation the old preview omitted.
- This ticket: this handoff and the assignment 4 checkbox only.

Preserved: the captured export snapshot (`journey.ExportRedacted()` still
taken once at the preview button), redaction behavior (`ProofJourney.cs` is
untouched and byte-identical to the assignment-02 reviewed hash
`72a9b2f2…`), the explicit "Save redacted JSON…" action, cancellation
semantics (`preview = null`, return to review), and the existing UI block
order and control set (labels and spacing only, no new controls).

Verification (evidence under ignored `artifacts/proof/assignment-04/`,
README.md containing the full wording-to-bundle cross-check tables):

- Wording inspected line by line against the actual `ExportRedacted()`/
  `Redact()` fields: every Included line maps to surviving allowlisted fields
  (labels, device/build versions, capability/permission states, provider
  result codes incl. the exported `rawResult`, timing/counts/outcomes, pose
  accuracy estimates with no coordinates); every Omitted line matches the
  bundle's own `omissions` array and manifest flags (`mediaIncluded: false`,
  `preciseEvidenceIncluded: false`, per-record `spatialRedaction`); the
  Limits line mirrors the bundle `limitation` field verbatim and the
  not-tested `gates` object. The old phrase "raw provider payloads", which
  could be misread as contradicting the exported `rawResult` field, was
  resolved by naming "Provider result codes" as an explicit inclusion.
- Existing standalone runtime compile check (assignment-02 script, output
  path adapted): whole Runtime assembly including `ProofInstrument.cs`
  compiles against the pinned editor and ScriptAssemblies; exit 0, no
  diagnostics.
- Existing pinned standalone journey suite: **64 passed, 0 failed**, exit 0.
  Confirms the runtime the preview renders from is intact; the suite does
  not exercise instrument wording itself, and no new test suite was added
  for wording.
- `git diff --check` untested against this file because the native
  implementation remains pre-existing untracked work; attribution is the
  saved before-copy plus the `git diff --no-index` patch
  (`diffs/ProofInstrument.cs.assignment-04.patch`), which shows the preview
  wording as the only change. Final SHA-256 of the file and the unchanged
  sibling runtime files are recorded in `final-hashes.txt`.

Limitations: standalone compile and Mono test execution only; this is not a
Unity EditMode/PlayMode, Android, or device pass, and Unity licensing exit
198 remains the known environmental blocker. Phone layout is explicitly
assignment 5's check; a logical-height estimate (~680 px at 430-wide scaling)
fits typical phone heights but is unverified on the device.

Starting and ending branch: `main`; HEAD:
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. Nothing was staged, committed,
or pushed; tracked files and all prior evidence are untouched.

Proposed next bounded step: separately authorize assignment 3 (close build
provenance and repeatability gaps), whose final validation and APK should now
include the completed assignments 1, 2, and 4. Stop here until selected.

### 2026-11-23: Assignment 4 independent review passed

Independent working-tree review of the assignment-only wording delta passed:
**Standards: 0 blocking, 0 advisory. Spec: 0 blocking.** Included/omitted/limit
statements match the actual ExportRedacted/Redact fields. Snapshot capture,
redaction, explicit save and cancel behavior are unchanged. Assignment 4 stays
checked; parent ticket 01 remains open with `ready-for-agent` status.

Report: `artifacts/proof/assignment-04/independent-review-report.md`.
Pinned snapshot: `artifacts/proof/assignment-04/independent-review/snapshot.zip`,
SHA-256 `b22035f9b744c4e746bcf2576d4f27e1ecb7024c02a26e432439e2a060e7de62`.
Before-copy matches the prior independent snapshot; fresh assignment-only patch
hunks and supplied hashes match current files. Other inspected sources/inputs
and tracked Git changes are preserved. Historical untracked attribution limits
are recorded in the report.

Independent standalone full Runtime compilation: **exit 0**. GLM's supplied
64/0 standalone journey result is recorded as implementer evidence, not a new
independent suite run. No new tests were needed for wording alone. No Unity or
device pass is claimed; licensing exit **198** remains a known environmental
blocker, and actual phone layout remains assignment 5's check.

No implementation source was changed, staged, committed or pushed in this
review. No Unity/licensing repair, APK build, phone control or next assignment
was performed. Recommended next bounded step: separately select assignment 3
(build provenance and repeatability). Stop here until authorized.

### 2026-11-23: Assignment 3 handoff (build provenance and repeatability; licence-blocked)

The user selected assignment 3 explicitly in this chat. The input/provenance
scope is implemented and standalone-verified; the Unity-dependent completion
evidence is **blocked by the known licensing failure**, so the assignment 3
checkbox above remains **unchecked** and ticket 01 remains `ready-for-agent`
and open with all original acceptance criteria unchanged. No other assignment,
phone, install, launch, or licensing change was performed.

Changed files (assignment-only diffs and before-copies under ignored
`artifacts/proof/assignment-03/`, README.md summarizing):

- `native/skymark-unity/Assets/Plugins/Android/mainTemplate.gradle` (SPEC-6):
  the EDM4U-injected floating specs (`play-services-auth-base:16+`,
  `play-services-location:17+`) are pinned to the exact artifacts the verified
  2026-11-20 build resolved (16.0.0 and 17.1.0, proven by the gradle cache
  evidence), and a gradle `resolutionStrategy.force` block outside the
  resolver-managed markers constrains resolution even if External Dependency
  Manager regeneration rewrites the block with its registered floats.
- `native/skymark-unity/Assets/Proof/Editor/ProofBuild.cs` (STD-2, SPEC-5
  build gaps): `DeriveBuildIdentity` replaces every hardcoded identity string
  with values read from resolved inputs (packages-lock.json, vendored
  Extensions tarball name/SHA-256, bundled NDK/JDK metadata, actual
  PlayerSettings, template force constraints recorded as `androidMaven`), and
  `PinnedAndroidMavenDependencies` fails the build when a resolver-block
  dynamic spec lacks an exact force constraint or any provenance input is
  missing. Entry point, pinned-editor guard, `SKYMARK_SOURCE_REVISION`,
  signing mechanism and password-clearing `finally` unchanged.
- `native/skymark-unity/Assets/Proof/Runtime/ProofInstrument.cs` (STD-2):
  runtime version fields now come from the generated build identity resource;
  DeviceProfile defaults remain only an editor-unbuilt fallback.
- `native/skymark-unity/.gitignore`: `/.utmp/` added so generated build debris
  is excluded from intended source delivery; the existing `.utmp` directory
  was preserved, not deleted.

Checks and evidence:

- Standalone (pinned Roslyn/Mono, not Unity passes): whole Runtime compile
  exit 0; Runtime+Editor compile exit 0 (first standalone compile of the
  Editor assembly; references concrete Unity module DLLs, not the facades);
  journey suite **64 passed, 0 failed** on current sources.
- Lock enforcement validated value-level against the original template (would
  fail: two unconstrained floating specs), the new template (passes), and a
  simulated EDM4U regeneration (passes with both resolutions still pinned).
- Derivation cross-check: every identity input verified against the recorded
  pins; the vendored Extensions tarball hashes to `7aea00cf…` as pinned.
- Unity licensing check via the established batch route: **blocked, exit code
  198** before compilation ("No valid Unity Editor license found"), licensing
  client reporting zero entitlements; CLI echoes "License: none active". This
  is the known environmental blocker, not a test pass and not a code defect.
  No licensing repair, account change, or activation was attempted.
- Consequently **not executed** (not passed): current-source Unity EditMode,
  graphics-enabled PlayMode, the signed ARM64 development APK build (including
  the first real execution of the new derivation/validation code), the repeat
  dependency resolution/build with recorded inputs, APK hash comparison, and
  independent certificate/ABI/application-ID/manifest inspection. No
  byte-identical reproducibility claim is made.

Preserved: pinned Unity route and package set, the existing build entry point,
the original signing identity and credential handling (outside source, logs
and exports), free-only constraint, all prior evidence and review snapshots
(re-verified by hash), and pre-existing tracked PWA and untracked work.
`ProofJourney.cs`, `VpsResultMap.cs` and `AndroidSpatialAdapter.cs` remain
byte-identical to the accepted assignment-02 hashes.

Starting and ending branch `main`; HEAD
`8f52a3963cfd85ceeb566f53a80a9a9ba880f298`. Nothing staged, committed, or
pushed. The phone was not used; reconnection is needed only for separately
authorized assignment 5, after assignment 3 passes review.

Exact blocker to close assignment 3: Unity Editor licence activation requires
user participation (interactive sign-in/activation through Unity Hub or the
Unity CLI). Once activation is restored, rerun this assignment's remaining
verification: EditMode, PlayMode (graphics enabled), two
`ProofBuild.BuildAndroid` runs with recorded inputs, APK hash comparison, and
independent APK inspection. Proposed next bounded step: independent
assignment-3 review of `artifacts/proof/assignment-03/` and this handoff.
Stop here until selected.

### 2026-11-23: Assignment 3 independent review and bounded repair handoff

Independent working-tree review: **Standards 0 blocking, 0 advisory;
Spec 1 blocking.** Assignment 3 remains unchecked; ticket 01 stays open with
`ready-for-agent` status. The known licensing blocker is separate from the
confirmed source defect below.

**SPEC-1 (Blocking)** at `ProofBuild.cs:131`: the actual package-lock entry
`file:arcore-1.57.0-arf6.tgz` is combined with Packages without removing the
file: prefix. The existing artifact is therefore rejected as missing before
BuildPlayer. An independent invocation of the actual compiled private
DeriveBuildIdentity reproduced the exact missing-path BuildFailedException.

Smallest bounded GLM repair: resolve the lock's local-tarball reference to its
package-relative filesystem path before existence/hash operations. Keep the
original lock reference separately if useful. Verify the actual pinned entry
resolves the existing artifact and expected SHA-256. Preserve repair-only
before-copies/diff; stop after this correction and focused verification.
Do not change signing, package versions or build architecture for this repair.

Independent standalone checks: Runtime compilation exit 0; Runtime+Editor
compilation exit 0; journey suite **64 passed, 0 failed**. These are not Unity,
PlayMode, Android or device passes and do not clear the build-path defect.
GLM's lock simulation mirrors source logic; actual repeated Gradle/EDM
resolution remains unverified. Unity exit **198** is confirmed in the supplied
log, not a code defect. Required Unity tests, new APK/repeat builds/comparison
and APK inspection remain unexecuted; assignment 3 cannot close yet.

Report: `artifacts/proof/assignment-03/independent-review-report.md`.
Pinned snapshot: `artifacts/proof/assignment-03/independent-review/snapshot.zip`,
SHA-256 `ef07702cc5b9d99f7a098315bb746e35f69ac732b11d5f107127a836b5c703db`.
Hashes, all five assignment-only patches, Git state and untracked inventory
were independently verified. Implementation and prior evidence are preserved.
Only review evidence and this handoff were written; no code repair, staging,
commit, push, Unity/licensing change, APK build or device work was performed.

Next step: the bounded SPEC-1 repair above. User-restored licensed-editor
access is a separate prerequisite for the unfinished Unity/build checks.
Keep the phone disconnected; reconnection belongs only to separately
authorized assignment 5 after assignment 3 is verified and reviewed. Stop here.

### 2026-11-23: Assignment 3 completed, path repair and real build verification

Assignment 3 is now complete and checked. Parent ticket 01 remains open with
`ready-for-agent` status. The user authorized the repair and completion work.

Fixed SPEC-1 in ProofBuild.cs by resolving the lock's file: artifact reference
before existence/hash operations; actual compiled C# checks verify the pinned
SHA-256 and reject a missing file. Actual Gradle inspection also exposed that
the library-local force rules did not constrain the launcher; mainTemplate now
applies those exact rules to rootProject.allprojects outside EDM markers.
Real EDM regeneration and launcher dependencyInsight confirm both exact pins
remain forced in the final APK consumer.

Existing signed-in account refreshed successfully; free Unity Personal
activation succeeded. The prior licensing198 blocker is resolved for this run.
Current-source Unity EditMode: **64 passed,0 failed**. Graphics-enabled
PlayMode: **1 passed,0 failed** (existing Editor-refusal journey, not a device
or spatial pass). Standalone compilation and 64 journey cases also passed.

Final two signed ARM64 builds succeeded, exit0. Their authored source and
metadata are identical; Gradle resolution records identical versions/hashes
for all38 unique dependency artifacts across76 project/artifact rows. APK
bytes differ only in Unity build-identifier ZIP payloads, with signature bytes
also changing; byte-identical APK reproducibility is not claimed.

Final APK SHA-256:
`1aa7c0c2086b858470425be6de8de45915caae90697223bf05b450f0a663ad0c`.
Independent inspection verifies the original certificate, ARM64-only ELF,
org.skymark.proof, ProofActivity, development/debuggable, API29/36, AR Optional,
and disabled backup/transfer of proof data. Embedded metadata matches the
recorded final build identity. No phone, install, camera or provider work ran.

Report: `artifacts/proof/assignment-03/completion-report.md`.
Evidence/before-copies/repair diffs/scripts: `artifacts/proof/assignment-03/repair-path/`.
Final native snapshot SHA-256:
`f706bc56600a1aa8b79984b824168a87cc30f7417b4e73915af4ff764b8e7788`.
Independent review: **Standards0 blocking,0 advisory; Spec0 blocking**.
Prior evidence is preserved. Implementation remains uncommitted; no staging
or push was performed, because whole untracked files also contain prior work.

Next: separately authorize assignment5. The phone will need reconnecting for
that supervised session/export. Do not begin it automatically. Stop here.

### 2026-11-30: Assignment 5 partial run and handoff

The user selected assignment 5. Most of the path was demonstrated on the real
phone, but the assignment is **not complete** and stays unchecked: the Geospatial
pose failed for an environmental reason, and consented evidence was not
exercised. Two new app defects were found and recorded, not repaired. No other
assignment, repair, rebuild, staging, commit or push was performed.

Changed files: this ticket and the queue lines in `map.md` and
`execution-plan.md` only. No source changed. Evidence and a full case table are
in ignored `artifacts/proof/assignment-05/` (`README.md`).

Build and device: the assignment 3 final APK (`1aa7c0c2…`) matches the working
tree on all 85 authored inputs and was installed on the Galaxy A35 5G (Android
17, ARCore 1.57.262640293); the installed bytes hash identically. The app was not
previously installed for user 0. The recorded adb path no longer exists; the
working binary is `G:\SkymarkToolchain\sdk-staging\SDK\platform-tools\adb.exe`.

Case results:

- **Passed:** permission refusal with camera and location denied; refusal with
  approximate location only; refusal report without acknowledgement (recorded
  `provider-acknowledgement-refused`, completed, zero observations); camera
  session start with precise location (ARCore loaded, session tracking reached
  Tracking); Stop Google session (4 sessions `provider-consent-revoked`);
  interruption by Home and by swipe-away mid-session (`interrupted`); cold
  reopen and replay in two new processes (29 and 37 records); preview
  readability on the phone; cancel without a saved file; save through the
  document picker; export consistency and redaction.
- **Failed:** real Geospatial pose. Earth state moved to `ErrorInternal` about
  five seconds into each live session; no pose was produced.
- **Not tested:** VPS availability; consented local precise evidence; "Stop
  precise evidence recording"; an unfinished session marked interrupted after
  cold reopen (Android delivered pause before both kills, so the end record was
  already written). The cancel status text was not observed.
- **Unsupported:** unsupported-device refusal, since ARCore is supported here.

Export: `skymark-redacted-proof.json` (SHA-256 `a2b429cf…`, 38243 bytes, equal
on phone and host), schema `skymark-proof-redacted/1`, 29 records to journal
transaction 29, matching the device journal one to one. No coordinates,
orientation, keys, passwords, IP addresses or phone serial. Pose entries carry
availability and reason only. Observation: timestamps drop a trailing zero on
export.

**D1 (new defect, not repaired): stale controls stay on screen.** The scene has
no camera outside a running session, so a refused start draws the live status
over the previous screen and the old buttons are dead. Evidence
`screen-refusal-stale-ui.png`. Smallest repair: a persistent camera that clears
to black.

**D2 (new defect, not repaired): the camera never opens after the first session
in a process.** Later sessions show a black screen; ARCore logs
`camera was passed NULL` continuously and tracking never starts. A dozen such
lines in the first second of a healthy start are normal. Cause is not
established, because the log of the first stop was lost in a USB drop.
Hypothesis: the next session starts before the previous AR objects are
destroyed. Proposed repair: diagnose, then keep one AR session for the app
lifetime or delay restart until destruction completes. Workaround: swipe the app
away between sessions.

**Blocker: Google is unreachable from the phone.** `arcore.googleapis.com` times
out in the phone browser and Google Play services logged 115 network errors. The
APK certificate matches the Android OAuth client, so app authorisation is
consistent. That the Geospatial failure is purely network is my hypothesis,
unconfirmed until a session runs with Google reachable. ARCore also logs that no
API key could be obtained; whether that is expected for the keyless setup is
unconfirmed.

Next step: once the phone can reach Google, rerun only the remaining cases on
this build with the D2 workaround (swipe away between sessions): an
unconsented live session for the Earth pose and VPS result, then a consented
session. Decide separately whether to repair D1 and D2 first; a repair needs a
rebuild, reinstall and a short repeat of the camera and preview checks. Stop
here until selected.
