# Feature: Stage 1 Instrumented Proof Spine

Status: ready-for-agent
Authority: derived implementation specification
Canonical handoff: STRATEGY.md, especially sections 3-7 and 9-15
Vocabulary authority: CONTEXT.md
Created: 2026-10-20
Scope: Stage 1 specification authorizing the integrated Stage 2-4 Android proof app

## Problem Statement

A Skymark user needs to select a visible real-world spot, save its Beacon,
leave, and later identify that same spot through the camera. The current PWA
demonstrates the interaction with an approximate GPS-and-heading model. It
cannot establish which distant surface the user selected, reconstruct the
intended base after a later return, or mask the Beacon behind real obstacles.

The selected Unity and ARCore route has not yet proved those capabilities in
this repository. Successful SDK initialization or an attractive demonstration
would leave the most important questions unanswered: whether the selected
physical feature is correct, whether it survives an independent session, and
whether uncertainty and occlusion remain honest.

The developer and field tester therefore need one small, instrumented Android
application that exercises the complete real journey and retains unsuccessful
attempts. They must be able to distinguish an application defect, unsupported
coverage, an unresolved target, insufficient ground truth, and a failed spatial
claim without reconstructing what happened from memory.

## Solution

Build an Android-first Unity camera instrument using AR Foundation and ARCore
Extensions. Start with the smallest real path from camera and environment
classification to Targeted placement, preview, confirmation, local persistence,
application restart, recovery or honest degradation, and local evidence export.
Extend that same path with obstacle-aware rendering, refinement, removal, and
explicit Beacon arrival. Measurement, review, and export are part of every
slice, rather than a final instrumentation phase.

The camera remains dominant. A faint reticle and off-centre tap support
placement; a small anchored label shows the resolved base; perimeter controls
confirm or cancel it. Navigation removes the reticle. A distinct coarse cue
never impersonates a world-space Beacon. Missing hits remain unresolved, and
missing spatial or occlusion evidence produces a visible recovery, degraded,
or unavailable state.

The deliverable is an instrumented feasibility app, not an accuracy claim or a
production launch. It must produce enough evidence to run the own-street proof
and decide whether to broaden testing, diagnose a specific gap, redirect the
framework, or stop. Completing this specification does not complete the later
field proof.

## User Stories

1. As a tester, I want to start a local proof session, so that its environment,
   attempts, and results can be evaluated together.
2. As a tester, I want the actual device and build profile recorded, so that
   results remain attributable to the hardware and software that produced them.
3. As a tester, I want preflight to distinguish supported, partial, unsupported,
   and inconclusive conditions, so that missing coverage becomes evidence.
4. As a user, I want camera and precise-location permission recovery, so that
   a refusal or permission change has an understandable next action.
5. As a tester, I want authorization, quota, network, tracking, and geometry
   failures distinguished, so that I can identify the blocked capability.
6. As a user, I want to consent separately to provider processing and local
   precise spatial evidence, so that I understand what using the proof retains.
7. As a user, I want the camera to remain visually dominant, so that selecting
   and recognizing the real place stays central.
8. As a user, I want a faint central reticle during placement, so that I can
   quickly aim at a visible target.
9. As a user, I want to tap an off-centre target, so that I can select the place
   I mean without forcing it into the centre of the view.
10. As a user, I want a preview of the selected point and Beacon base, so that
    I can see the placement interpretation before accepting it.
11. As a user, I want the preview to explain provenance and uncertainty, so
    that a plausible but weak solution does not look established.
12. As a user, I want to confirm the preview explicitly, so that an aim or tap
    alone never creates an Active Beacon.
13. As a user, I want to cancel a preview, so that an abandoned selection does
    not occupy the saved Beacon collection.
14. As a tester, I want a missing hit to remain unresolved, so that arbitrary
    fixed-distance guesses cannot inflate the resolution rate.
15. As a user, I want guided rescan, re-aim, or viewpoint refinement, so that an
    uncertain target gets another evidence-based attempt.
16. As a tester, I want initial aim and refinement linked, so that repeated
    attempts do not masquerade as independent first-aim successes.
17. As a user, I want stale preview confirmation refused, so that tracking
    changes cannot save a different or outdated point silently.
18. As a user, I want a stable Skymark Beacon identity, so that recovery and
    refinements continue to refer to the place I originally saved.
19. As a user, I want confirmed Beacons to survive application termination and
    device reboot, so that a later return does not depend on the old AR session.
20. As a tester, I want the selected point and derived base stored separately,
    so that errors in interpretation can be distinguished from localization.
21. As a developer, I want reconstructable provider-neutral Anchor revisions,
    so that provider handles are optional evidence rather than durable identity.
22. As a user, I want a proposed refinement shown before acceptance, so that
    recovery cannot silently move the saved Beacon.
23. As a tester, I want failed, inconclusive, and abandoned attempts retained as
    Anchor observations, so that the proof includes honest denominators.
24. As a user, I want to select a saved Beacon for return navigation, so that
    the camera instrument follows the correct saved identity.
25. As a user, I want an immediate honest recovery state and a timely coarse
    cue when location supports it, so that I can begin Beacon approach.
26. As a user, I want coarse guidance to look different from world alignment,
    so that I understand what the application currently knows.
27. As a user, I want world rendering withheld until alignment is stable, so
    that a temporary pose does not look like a recovered place.
28. As a user, I want loss of reliable alignment to change the presentation
    promptly, so that a frozen Beacon does not imply continuing precision.
29. As a user, I want rotation and lateral movement to change perspective
    consistently, so that the Beacon behaves like a place in the world.
30. As a user, I want off-screen and fully hidden guidance to remain distinct,
    so that an edge cue cannot be mistaken for the Beacon itself.
31. As a user, I want buildings and terrain to mask the hidden lower column,
    so that the Beacon respects intervening world geometry.
32. As a user, I want the skyward portion visible when it clears an obstacle,
    so that an Occluded Beacon remains useful at a distance.
33. As a tester, I want missing or unreliable foreground-occluder evidence to
    produce degradation, so that a large obstacle is not treated as transparent.
34. As a user, I want the same Beacon after moving behind an obstacle and
    returning to visibility, so that reacquisition does not create a new place.
35. As a user, I want arrival confirmation offered only after sustained nearby
    world alignment, so that reaching a coarse GPS area cannot declare arrival.
36. As a user, I want to identify and explicitly confirm the intended spot,
    so that Beacon arrival means more than an inferred distance.
37. As a user, I want to reject a wrong arrival candidate, so that the app
    records the mismatch without moving or deleting the Beacon.
38. As a user, I want arrival to leave the Beacon active, so that I can return
    to the same place again.
39. As a tester, I want to label correct, wrong, unresolved, and unjudgeable
    previews, so that coordinate proximity cannot hide a wrong physical feature.
40. As a tester, I want actual distance bands and target classes recorded, so
    that short-range success cannot stand in for 20-200 m targeting.
41. As a tester, I want recovery viewpoints and session relationships recorded,
    so that restart, reboot, later-day, and different-direction returns are clear.
42. As a tester, I want measured error and ground-truth quality kept separate
    from SDK estimates, so that the proof evaluates end-to-end behavior.
43. As a tester, I want bounded stability and occlusion measurement windows,
    so that jitter, see-through duration, and flicker can be judged.
44. As a tester, I want exclusions and interrupted trials retained with reasons,
    so that selective logging cannot improve the apparent success rate.
45. As a tester, I want a review panel outside the live camera hierarchy, so
    that I can annotate evidence without crowding navigation.
46. As a tester, I want a local portable evidence export, so that I can inspect
    the results without an account, backend, or automatic upload.
47. As a tester, I want a redacted sharing preview, so that exact coordinates,
    imagery, and detailed viewpoints are shared only when I choose them.
48. As a user, I want removal to stop active recovery while retaining diagnostic
    history, so that deleting a Beacon cannot erase proof failures.
49. As a user, I want a separate deliberate diagnostic purge, so that I can
    erase retained local evidence without confusing it with ordinary removal.
50. As a developer, I want repeatable tests through the real application journey
    and persistence, so that integration defects are caught before street tests.
51. As a developer, I want early Android checks through real providers and camera
    rendering, so that scripted success cannot postpone spatial integration risk.
52. As a project owner, I want explicit continuation and stop decisions, so that
    framework friction or failed spatial claims cannot quietly change the goal.

## Implementation Decisions

### 1. Authority and completed vertical slice

- Implement strategy sections 3-7 (destination, principles, journey, proof
  gates, selected route), 9-12 (instrument, lifecycle, recovery, field matrix),
  13 (revised stories), 14 (Stage 2-4 continuation and stop gates), and 15
  (implementation-spec contract). Section 8 fixes the PWA's reference-only role.
- Stage 1 produces this specification. The authorized implementation completes
  the integrated Stage 2-4 proof spine. Stage 5 and Stage 6 campaigns remain
  subsequent execution and promotion work.
- The smallest successful vertical slice is: start an actual Android camera
  session, classify its environment, select a real target, preview and confirm
  a reconstructable base, durably save its identity and first revision, terminate
  the application, reopen it, attempt recovery of that identity, render only
  evidence-supported guidance, annotate the outcome, and export all evidence.
- Also exercise an unresolved placement and a recovery failure through that
  same path. A successful-only demonstration is incomplete.
- Maintain multiple persisted Beacons and select one for active navigation.
  Rendering one selected Beacon is enough for the proof. Do not inherit the
  PWA's three-Beacon storage limit; later proof needs at least 30 persisted
  Beacons and retained removed history.

### 2. Delivery order and gates

Every increment extends the same application, persistent record model, review
surface, and export. These are implementation increments, not new Wayfinder
tickets or isolated SDK spikes.

| Increment | Integrated behavior and emitted evidence | Continuation gate | Stop or repair gate |
| --- | --- | --- | --- |
| A: live classified session, strategy Stage 2 | Native camera shell, real capability adapter, session journal, one bounded pose-stability measurement, review and local export. Record the capability profile, unknown fields, timings, and refusal paths. | A real Android device exports a complete, explicitly qualified support profile outdoors. | Required capabilities cannot initialize or expose actionable diagnostics, required setup cannot stay free, or the toolchain cannot produce a usable device build. Diagnose before extending placement. |
| B: selected-target persistence, strategy Stage 3 | In the same app, reticle or tap, real geometry hit or unresolved attempt, preview, confirmation, first revision, durable save, cold reopen, attempted recovery or honest degradation, review, and export. | At least one supported ordinary setting produces both accepted and unsuccessful real attempts, with a saved identity readable after process termination. | Eligible distant targets cannot resolve, a confident wrong target appears, or any no-hit path manufactures a position. Diagnose range, geometry, or resolver behavior before recovery polish. |
| C: complete return journey, strategy Stage 4 | Same identity through rotation, lateral movement, restart, controlled occlusion or explicit degradation, recovery timing, five-second arrival eligibility, refinement, removal, and export. | Same identity survives restart; coarse and world-aligned states differ; recovery and arrival outcomes are logged; at least one controlled occlusion or honest degraded case is demonstrated. | Saved revisions mutate on failure, coarse evidence enables arrival, or false world alignment appears through a major obstacle. Repair before Tier 1 promotion. |

Increment A begins measurement inside the future journey, with the same
orchestrator, storage, and export used by B and C. Increment B is the earliest
mandatory full target-to-restart-to-export tracer bullet. Do not wait for
complete rendering or all anchor types before performing this integration.

The strategy's framework stop gate applies throughout: if Unity cannot expose
required ARCore capabilities, cannot remain free for the project's circumstances,
or creates unresolved unacceptable build friction, document the concrete blocker
and write a native Android fallback specification before further framework work.
A coverage failure is not by itself evidence that changing Unity will fix it.

### 3. Runtime and dependency baseline

- Create a separate Unity Android project alongside the existing PWA. Use a
  stable Unity 6 LTS editor, AR Foundation 6, the matching ARCore XR Plugin,
  and the corresponding ARCore Extensions AR Foundation 6 release. Pin exact
  compatible editor, package, Android SDK/NDK/JDK, graphics, and build versions
  in the first increment. Never depend on a moving extension branch.
- Use the Android toolchain bundled with the selected editor, ARM64, and a
  reproducible development APK. Choose its supported Android API levels from
  the pinned package requirements, then record them in build evidence. An
  emulator or Editor simulation cannot satisfy the real-device gate.
- Use one camera scene with AR Session, XR Origin, camera background,
  Geospatial/Earth integration, Streetscape Geometry, depth integration, and
  the peripheral instrument. Avoid a second placement scene with different
  spatial rules.
- Configure the proof shell to run without initializing unsupported AR
  functionality. Use AR Optional capability handling so compatible Android
  devices without usable ARCore can still display a support report and export
  refusal evidence. This does not authorize precise placement on those devices.
- Verify Unity Personal eligibility, applicable terms, ARCore setup obligations,
  service cost, and quotas when implementation starts. Record source, date,
  versions, and conclusion in build evidence. A quota page alone does not prove
  that every service or project circumstance is free.
- Enable only the selected ARCore capability family. Prefer supported keyless
  Android authorization; any supported alternative must remain free and keep
  credentials outside source control and exports. Authorization failure and
  resource exhaustion are explicit provider outcomes, not no-hit results.
- Local-first means local product persistence and no Skymark account or backend.
  It does not mean VPS or server-resolved anchors work offline or that Google
  processes no device data. Present the provider disclosure before enabling
  Geospatial processing.

### 4. One primary application journey seam

- The primary public boundary is the Proof journey application API. The camera
  shell, review surface, and scenario tests invoke the same semantic actions:
  start session, begin target attempt, select, refine aim, confirm or cancel,
  select saved Beacon, recover, confirm or reject arrival, propose or accept
  refinement, remove, review, and export.
- The Proof journey owns lifecycle policy, product recovery states, freshness
  and stability rules, command validation, persistence transactions, and evidence
  correlation. Its observable results are the presentation state, durable
  records, and exported evidence. It does not expose provider objects as domain
  records.
- A cohesive spatial capability adapter converts real ARCore observations,
  asynchronous hit and anchor results, depth/geometry validity, and errors into
  normalized application input. Scripted adapters substitute only this external
  input in repeatable journey tests. Use an injectable monotonic clock for
  timing; do not recreate application policy in the scripted adapter.
- The renderer consumes the application's world-render permission, reconstructed
  base, and occlusion evidence. UI controls do not independently decide that a
  provider pose is good enough, and diagnostics cannot override arrival rules.
- Persistence, serialization, and export remain real in these tests. Separate
  internal helpers are allowed where useful, but there is no requirement for
  a mockable service or separate test entry point for every SDK component.
- The user confirmed this seam on 2026-10-20: target selection, preview,
  confirmation, local save, application restart, recovery or honest degradation,
  and evidence export. Early Android field checks exercise the same journey
  through real providers and camera rendering.

### 5. Preflight and normalized provider contract

At session start, collect a capability profile without discarding sessions that
cannot run the full journey. Reclassify when permissions, tracking, services,
or available geometry materially change.

| Evidence group | Required fields |
| --- | --- |
| Session and device | Session identity; UTC start; monotonic origin; app build and source revision; exact Unity, AR Foundation, XR Plugin, and Extensions versions; pseudonymous device identity; model; Android version; installed ARCore version; thermal state and camera frame-rate mode when exposed. |
| Capability and setup | ARCore support and installation/update state; Geospatial support; Depth support and requested/enabled/observed state; Geospatial Depth prerequisites and observed behavior; VPS availability result; Streetscape presence, type, quality, and observed range; authorization, network reachability, and service error categories. |
| Permission and consent | Camera; location denied/approximate/precise; Android network permission and actual connectivity separately; provider disclosure acceptance; local precise-evidence consent; optional media and exact-export consent. Network reachability is not a runtime permission prompt. |
| Pose and timing | Earth/session/anchor tracking states; current horizontal, vertical, and yaw estimates with units and source; observation time and age; first usable Earth pose time; stable alignment time; failure-detection and presentation-transition times. |
| Field context | Pseudonymous site; available distance bands and target classes; lighting/weather notes; placement and return viewpoint descriptions; safe-to-run and ground-truth assessments; classifier result and explicit reasons. |

- Capability values distinguish supported, unsupported, not requested, pending,
  failed, and unknown as applicable. Missing numeric values are null with an
  availability reason, never zero or a guessed positive capability.
- Classification is `supported`, `partial`, `unsupported`, or `inconclusive`,
  with per-capability reasons. Supported means the planned cases can be
  attempted under current conditions, not that accuracy or target resolution
  has passed. Partial runs supported cases and identifies gaps. Unsupported
  permits refusal/degradation tests and export. Inconclusive records what could
  not be determined.
- VPS availability is coverage evidence, not successful localization. Requested
  Geospatial Depth is not proof that it contributed to a given hit or frame;
  when its contribution cannot be separated by the SDK, record it as unknown.
- Check Earth tracking before consuming its pose. Keep provider status codes as
  optional evidence alongside normalized reasons. Do not reuse stale last-good
  coordinates or meshes as current measurements after a session reset.
- Use explicit timeouts: record a preflight or recovery milestone still pending
  at 30 seconds as timed out for that measurement. The user may continue seeking
  alignment; a later result stays attached to the original attempt with its
  actual elapsed time. A timeout is not silently excluded or reset by retries.
- Permission refusal, approximate-only location, missing ARCore, incompatible
  hardware, authorization failure, offline services, resource exhaustion, and
  unavailable geometry all remain reviewable and exportable. On permission
  recovery, restart the affected provider session when required, preserve saved
  data, and run preflight again.

### 6. Targeted placement and the selected-point/base contract

- Start a durable attempt before requesting target resolution. Reticle selection
  and an off-centre tap use the actual camera projection and selected screen
  point. Store the calibrated camera pose, aim ray, selection mode, target class,
  distance evidence, and provider observation time needed to interpret the hit.
- Resolve real terrain or building geometry using Streetscape hit testing;
  use trustworthy local or Geospatial depth-backed hits where available. Resolve
  the nearest credible physical surface on the selected ray. Do not prefer a
  farther building through an evidenced nearer obstacle. If evidence conflicts,
  expose uncertainty or an unresolved result and ask for refinement.
- Target distance is the observed camera-to-hit distance, with its source and
  uncertainty. Independent field distance and band judgement remain separate.
  Attempt the required 20-50 m, over 50-100 m, and over 100-200 m bands. Neither
  20 m nor 200 m is an artificial runtime boundary.
- Geospatial Depth has a documented mapped-depth range of approximately 65 m.
  The required 100-200 m cases must exercise direct delivered Streetscape
  geometry hits; their availability and accuracy are hypotheses to measure.
  An encoded depth value, a drawn column length, or a distant compass bearing
  cannot establish targeting range.
- The first proof's default base is the selected surface point itself. Persist
  the selected point and base as separate fields with an explicit identity
  derivation. A Terrain or Rooftop interpretation may derive another base only
  if that real reference is resolved, its derivation is recorded, and the
  changed base is clearly previewed and explicitly confirmed. Never silently
  project a wall or roof selection down to a guessed ground point.
- A preview shows the candidate base, selected feature, anchor semantics,
  provenance, and confidence. The UI may show the selected point separately
  when it differs from the base. Confirmation binds to that exact candidate
  and evidence version. Cancel creates an abandoned observation but no Beacon.
- At confirmation, revalidate tracking, candidate version, and reconstruction
  validity. Reject a candidate that changed since preview or uses pose/hit
  evidence older than one second. Re-resolution must show a fresh preview
  rather than silently accepting new coordinates.
- A no-hit, unsupported range, ambiguous geometry, invalid altitude, or
  unreconstructable base cannot become an Active Beacon. Preserve the attempt
  and its reason. A weak but concrete, reconstructable result may be confirmed
  with a Low or Unknown warning; saving it does not authorize precise rendering
  or arrival.
- Guided refinement means rescan, re-aim, or move to another safe Placement
  vantage point and retry through the same resolver. Keep the original trial
  identity and sequence each aim. Do not add triangulation, new geometry
  providers, or visual recognition implicitly.
- Elevated or inaccessible bases remain valid placement/recovery test targets
  if judgeable. They do not become reachable arrival targets by flattening the
  altitude. Record arrival as not attempted or not safely testable for that case.

### 7. Durable identities, revisions, and observations

Use a versioned provider-neutral local record model. Geographic coordinates
use double precision; distances are metres, angles are degrees, and every
timestamp has a declared clock. Store UTC for correlation and monotonic elapsed
time for durations.

| Record | Minimum durable contract |
| --- | --- |
| Beacon | Application-generated stable identity; creation time; display name and colour; active/removed state; current accepted revision link; removal time when applicable. Identity is never a coordinate or SDK identifier. |
| Anchor revision | Revision identity, Beacon identity, increasing sequence, creation and acceptance times, prior revision link, selected point and separate derived base, coordinate reference, explicit altitude datum/interpretation, selected-to-base derivation, camera pose and aim ray, available surface normal and target distance, normalized resolver/geometry/anchor provenance, High/Medium/Low/Unknown product confidence, available horizontal/vertical uncertainty, evidence time, build/device/session references, and optional versioned provider evidence. |
| Anchor observation | Observation and attempt identities; phase; session and timestamps; optional Beacon and revision links; parent attempt and aim number; normalized capability/provider/tracking context; candidate point/base and pose evidence where available and consented; numeric uncertainty; outcome and reason; evaluated or proposed revision; review and measurement links. Beacon/revision links are absent before confirmation, not fabricated. |
| Session and trial | Environment profile, proof-policy version, consent state, target eligibility and distance/class, placement/return relationship, restart/reboot/later-day declarations, viewpoints, and trial start/end/interruption status. |
| Measurement and review | Measurement method, window, clock and sample count; computed summaries; tester judgement; ground-truth method/uncertainty; applicable errors; exclusion reason; reviewer/time; and a correction link when superseding a prior review. |

- For the first complete tracer bullet, persist the concrete hit/base as a
  WGS84 latitude/longitude and ellipsoid altitude and reconstruct it with the
  corresponding WGS84 semantics. Do not store a Unity world transform as the
  only durable placement.
- Support normalized WGS84, Terrain-relative, and Rooftop-relative meanings at
  the adapter boundary. Terrain or Rooftop use requires successful real
  resolution and preservation of the relevant offset, resolved absolute base
  when available, provider state, and previewed interpretation. It must not
  block the first WGS84 end-to-end slice. No general pass for an untested anchor
  type may be inferred from another type.
- Keep coordinate orientation conventions explicit, including the provider's
  east-up-south frame and conversion into the Unity session frame. Unknown
  altitude is not zero. Do not mix ellipsoid, terrain-relative, rooftop-relative,
  or mean-sea-level heights without a documented conversion and evidence.
- Product confidence is distinct from current recovery state. Initially use
  Unknown when evidence is absent, Low for concrete weak solutions, and at most
  Medium for usable provider-supported but field-unvalidated solutions. High
  requires linked independent evidence of the intended feature and acceptable
  measured base error for that revision. SDK confidence alone never assigns High.
- Anchor observations are append-only, including successful, wrong, unresolved,
  rejected, failed, inconclusive, timed-out, and abandoned outcomes. Later review
  corrects through a new linked observation; it does not rewrite the old record.
- Candidate refinement does not replace the current accepted revision. Accepting
  a previewed candidate requires user confirmation and atomically appends a new
  revision, its observation, and the current-revision link update. Rejecting or
  abandoning it preserves the accepted revision. Better live evidence may change
  the session presentation without becoming a durable refinement.
- A refinement improves the interpretation of the same intended physical spot.
  Selecting a different destination creates a new Beacon rather than silently
  repurposing an existing identity.
- Arrival is an observation, not a terminal Beacon lifecycle state. Removal
  appends a removal observation and deactivates normal recovery while retaining
  the identity, revisions, and evidence. Diagnostic purge is a separate deliberate
  action and must explain that purging reconstructive data also removes affected
  active Beacons. An archive-only purge cannot leave active revision links broken.

### 8. Local persistence and interrupted operations

- Use one local, versioned append-only transaction journal in application-private
  storage, with checksums, transaction identities, and increasing sequence
  numbers. A complete transaction is the durable unit; derive active-Beacon and
  revision views by replay. A snapshot is optional, never the only copy.
- Confirmation commits the Beacon, first accepted revision, and confirmation
  observation together. Refinement and removal have equivalent atomic units.
  Report success only after durable write completion. Duplicate command retries
  with the same operation identity cannot create duplicate Beacons or revisions.
- On cold start, replay committed transactions before offering saved Beacons.
  Detect an incomplete final write, preserve it as diagnostic corruption evidence,
  and recover the last valid committed state. Do not silently clear the store
  or treat invalid coordinates as usable Beacons.
- Persist attempt start before provider work and append its terminal outcome.
  On restart, close an unfinished attempt as interrupted/abandoned with unknown
  outcome. Do not infer that it succeeded because the app stopped recording.
- Session restart creates a fresh runtime provider context and session identity.
  Rebuild from accepted provider-neutral records; never rely on a surviving
  runtime anchor or previous process memory.
- Surface storage exhaustion, schema incompatibility, and export-write failures.
  If observations cannot be retained, stop accepting instrumented trial results
  and further durable changes until recording recovers. Preserve valid existing
  records and expose a diagnostic/export path where possible.
- Preserve persistence across force-stop and reboot. Uninstall, clearing Android
  app data, cross-device migration, and full backup/restore are outside the proof
  guarantee. Disable automatic OS cloud backup of precise proof data.

### 9. Recovery, stability, and arrival policy

Represent Beacon lifecycle, current recovery state, and visibility separately.
A World-aligned Beacon may be off-screen or fully occluded; that is not the same
as losing alignment. One state's failure must not mutate durable lifecycle data.

| Recovery state | Entry and allowed presentation |
| --- | --- |
| Coarse approach | Fresh basic location and trustworthy bearing support a distinct directional/proximity cue. No world-space column or arrival confirmation. |
| Recovering | The app is seeking or re-establishing spatial alignment. Show recovery status and any separately qualified coarse cue. |
| World-aligned | The accepted revision is reconstructed, required tracking and occlusion evidence are usable, and the operational stability window is satisfied. Permit depth-tested world rendering only where visibility evidence supports it. |
| Degraded | Previously usable spatial or occlusion evidence is lost. Suppress unsupported world rendering; retain only independently trustworthy coarse guidance. |
| Unavailable | Neither world alignment nor coarse guidance is trustworthy. Explain the actionable reason; preserve the saved Beacon. |
| Arrival candidate | World alignment remains usable and the reconstructed three-dimensional base is within 3 m of the current camera position for five continuous seconds. Offer direct wording such as “Confirm this spot.” User identification and explicit confirmation are still required. |

- Open the camera into an honest state immediately. Start timing at camera
  opening and also record when basic location and other prerequisites become
  available. The coarse cue must appear within two seconds when basic location
  is available and bearing is trustworthy; missing bearing is a logged reason,
  not a fabricated direction. The supported-condition recovery target remains
  10 seconds median and 30 seconds at the 95th percentile.
- Use a versioned initial operational profile: Earth, AR session, and runtime
  anchor tracking valid; live pose evidence no older than one second; reported
  horizontal and vertical uncertainties each no greater than 1.5 m; yaw
  uncertainty no greater than 0.5 degrees and producing no more than 1.5 m of
  lateral uncertainty at the current base range. These are conservative runtime
  guardrails, not measured accuracy or a replacement proof gate. Missing
  estimates prevent qualifying world alignment.
- Require five continuous seconds of qualifying evidence before entering or
  re-entering World-aligned. During that window, track reconstructed-base
  movement after compensating for actual camera motion: at least 95% within
  0.5 degrees and no jump greater than 1 degree. Any invalid observation resets
  the window. A separate stationary 30-second field measurement evaluates the
  canonical heading-stability gate; it must not delay every recovery by 30 seconds.
- Log the operational profile with every measurement. Field evidence may justify
  a later documented adjustment of runtime guardrails; it may not weaken the
  strategy's error, timing, visibility, degradation, or arrival gates. Do not
  silently relax guardrails to make unsupported sessions look successful.
- Within one second of detecting invalid/stale tracking, weak heading, required
  geometry loss, unavailable service evidence, or permission loss, move to
  Degraded, Recovering, or Unavailable as appropriate and stop unsupported world
  rendering. Where unaffected evidence remains valid, record why it remains
  sufficient. Network loss alone is not permission to fabricate a new pose.
- Coarse location and bearing require current valid measurements with recorded
  age and uncertainty. Initially expire coarse measurements after five seconds;
  distinguish them visibly from the world-space Beacon. No cue means no trusted
  direction, not a cached pointer frozen on screen.
- Reconstruct using the accepted revision's semantics, even if the provider
  returns different transient geometry or an improved candidate. Record runtime
  offsets and proposed refinements; never update the saved base automatically.
- Arrival's 3 m runtime distance is a provisional eligibility calculation, not
  independent proof of actual spot accuracy. A missing vertical component,
  Low/Unknown spatial evidence, an occluded/unidentifiable base, or degraded
  state prevents arrival eligibility. The tester separately judges true base
  error and intended-feature identity.
- Reset arrival eligibility immediately when distance exceeds 3 m, alignment
  fails, the base becomes unidentifiable, or the selected revision changes.
  Explicit confirmation requires current valid eligibility. Rejection appends
  a wrong/unconfirmed arrival observation and offers recovery or refinement.

### 10. World rendering and occlusion

- Render a world-space, skyward Beacon with a stable reconstructed base in the
  same Earth-relative frame used for placement. A camera-facing screen overlay
  cannot substitute for the column. Record column dimensions and rendering
  configuration in build evidence so visual tests are comparable.
- Streetscape building/terrain meshes and usable Depth provide occlusion in
  camera space. Write occluders to depth before the column and ensure glow or
  compositing does not redraw hidden lower portions on top of the camera image.
  Preserve the genuinely visible skyward part; do not hide the whole column
  merely because its base is hidden.
- Track visible, lower-part-hidden, fully hidden, emerging, and unknown visibility
  outcomes. Emerging records a transition, not a change in Beacon identity.
  Off-screen guidance is an independent display condition. Fully hidden and
  off-screen cases may use a visually distinct edge cue.
- Validate mesh/depth timestamps, tracking, source, and coverage for the relevant
  view. Removed or invalid meshes cannot continue occluding as though current.
  Missing Depth does not invalidate a building case already supported by usable
  mapped geometry, but it does leave unsupported foreground-obstacle cases.
- Large nearby vegetation, parked vehicles, fences, and other major foreground
  obstacles need validated occlusion evidence or visible degradation and
  suppression of the unsupported column. Do not claim that Streetscape meshes
  detect such objects. Provide a tester action to flag an unmodelled occluder
  and immediately degrade the view; that manual intervention records a failure
  or limitation and does not count as an automatic occlusion pass.
- Unknown visibility is not clear line of sight. Record blind spots and test
  actual rendering against physical obstacles. Internal evidence-valid flags
  cannot establish the correctness of a real-world silhouette.
- Validate the full tall-column perspective during rotation and lateral motion;
  do not assume that extending a mesh arbitrarily far above one runtime anchor
  is stable. Any segmentation or Earth-relative rendering optimization must
  preserve one logical Beacon and a single accepted base.
- Use the canonical occlusion gates: at least 95% of independently judged
  sampled frames correctly classified, no lower-column see-through interval
  longer than 0.25 seconds, and no repeated stationary flicker. Record edge
  mismatch as diagnostic evidence without silently adding a new canonical gate.

### 11. Peripheral instrument and field review

- Translate the accepted peripheral instrument direction into native controls.
  Keep persistent status and contextual actions at the edges. Show the faint
  reticle only while authoring; support off-centre selection, a small base label,
  explicit edge confirmation/cancel, and an optional thin proximity signal.
- Include a small saved-Beacon drawer with select, display name/colour,
  refinement, and removal controls. Keep controls contextual rather than all
  visible at once. Do not rebuild the PWA shell or import its spatial math.
- Show product recovery state and a concise actionable reason, with permission
  retry, rescan, or return-to-setup actions where relevant. Provider codes and
  measurement detail belong in an expandable diagnostic/review surface.
- Let the tester register a target and eligibility before resolution; record
  actual range evidence, target class, viewpoint, and intended feature without
  requiring a photograph. The review surface records correct feature, wrong
  surface/feature, unstable/unjudgeable, or no real surface resolved.
- Provide equivalent recovery, visibility, arrival, and refinement judgements;
  measured horizontal, vertical, and combined error where available; ground-truth
  method and uncertainty; and explicit exclusion reasons. A missing judgement
  remains pending or unjudgeable, not success.
- Permit later review corrections through linked append-only evidence. Keep
  original provider output, initial judgement, and correction distinguishable.
- Review actions annotate what happened; they cannot force World-aligned,
  confirm an ineligible arrival, or replace coordinates behind the user's back.

### 12. Evidence emission and proof-gate traceability

Each feature emits the following evidence through the same session/trial/
observation envelope. This table is the Stage 1 continuation contract.

| Feature and strategy gate | Emitted evidence and independent judgement | Completion assertion |
| --- | --- | --- |
| Preflight and supported conditions, sections 7 and 12 | Full capability profile; classification/reasons; permission and consent state; provider errors; first-pose and stability timings. | Every attempted session exports a qualified profile, including refused and unsupported sessions. |
| Actual targeting range, section 6 | Original target/trial identity; target class; independently judged range and band; measured hit distance; aim sequence; ray and hit provenance; delivered geometry range or no-hit reason. | Real targets attempted in all available required bands; unavailable bands remain explicit gaps. Depth limits cannot be disguised as long-range hits. |
| Target-resolution rate, section 6 | First aim and refinement sequence; eligibility decision; correct/wrong/unresolved/unjudgeable preview review; confirmation/cancel outcome. | At least 80% correct first aim and 95% after refinement for the broad proof, using eligible unresolved attempts in the denominator. Re-aims do not multiply eligible trials. |
| Targeted-placement accuracy, section 6 | Accepted revision; intended-feature judgement; independent reference and uncertainty; horizontal, vertical, and combined base error where measurable. | Median no more than 1.5 m and 95th percentile no more than 3 m across judgeable accepted placements; wrong feature is failure regardless of distance. Report unjudgeable accepted placements beside the metric. |
| Identity and persistence, sections 10-11 | Confirmation/refinement/removal transactions; revision chain; restart session linkage; reconstructed identity and revision; corruption/interruption observations. | Accepted identity and revision survive force-stop/reboot; no recovery failure mutates them. |
| World alignment, section 6 | Rotation extent; lateral distance and method; fixed-reference base/perspective measurements; recovered error; tester judgement. | At least 180 degrees rotation and 30 m lateral movement behave like a world location; a screen-fixed or compass-following column fails. |
| Heading stability, section 6 | Explicit stationary 30-second window; sample count and cadence; angular reference; 95th-percentile displacement; maximum consecutive jump; invalid/missing intervals. | At least 95% of rendered-base movement within 0.5 degrees and no sudden jump over 1 degree. Suppression or missing frames cannot be counted as stable rendering. |
| Continuous obstacle recovery, section 6 | Same-session identity/revision; obstacle and visibility transitions; reacquisition time; intervention, relocation, or identity-change evidence. | Movement behind an obstacle and return to visibility retain the saved identity and base. |
| Occlusion, section 6 | Building/terrain/foreground category; occluder and target distances; source validity; predicted and independently judged visibility samples; correct-class rate; longest lower-column see-through; stationary toggles; optional consented captures. | At least 95% correct sampled frames, no see-through over 0.25 seconds, and no repeated flicker. Building, terrain, and foreground results remain separate. |
| Cross-session recovery, section 6 | Source placement session; return session; process termination/reboot/later-day declarations; start distance and approach-angle evidence; identity/revision; intended-feature review; measured base error. | Same identity after required independent returns; median no more than 1.5 m and 95th percentile no more than 3 m. A wrong feature always fails. |
| Recovery time, section 6 | Camera-open, first basic location, cue display, first usable pose, start/end/reset of stability window, world-render time, timeout, and late completion. | Coarse cue within 2 seconds when basic location is available; stable world alignment within 10 seconds median and 30 seconds at the 95th percentile in supported conditions. Report failures and censoring separately. |
| Degraded operation, section 6 | Failure occurrence when known; detection time; normalized cause; presentation transition; last world-render time; coarse-cue validity; arrival-block result; recovery-window reset. | Change within 1 second of detection, no unsupported precise rendering, no fixed-distance substitute, and no arrival from coarse or degraded evidence. |
| Beacon arrival, section 6 | Distance and uncertainty; continuous five-second eligibility interval; base visibility/identifiability; intended-feature judgement; explicit confirmation or rejection; actual error where judgeable. | Eligibility requires the 3 m gate and stability; confirmation is explicit and identifies the intended spot. Arrival leaves the Beacon active. |
| Local export and field review, sections 10 and 12 | Export schema and build; selected sessions; complete attempt counts; redaction profile; omitted-field reasons; referenced review and measurement records; optional provider/media evidence inventory. | Reviewer can reconcile all attempted trials and determine pass, fail, unsupported, pending, or insufficient ground truth without relying on a successful demo. |

### 13. Measurement, denominators, and field protocol

- Register one trial per intended target before the first aim. A guided refinement
  is another aim in that trial; a durable refinement of an existing Beacon is
  a separate lifecycle attempt. Preserve both relationships.
- Establish eligibility independently of the resolver result: safe location,
  visible static intended target, usable protocol, and judgeable reference.
  Missing VPS, geometry, Depth, or a correct hit does not retroactively exclude
  an otherwise eligible urban target. Separate primary and conditional target
  classes, but report all of them and their eligibility counts.
- Retain invalid or excluded protocol cases, including unsafe conditions, moving
  or invisible targets, permission missing before trial start, interruption,
  and insufficient ground truth, with reasons. Permission loss or service failure
  during an eligible attempt is a failed/degraded outcome, not an automatic
  exclusion. Ground truth found insufficient later is explicitly unjudgeable;
  it never becomes a passed placement or recovery.
- Use the first aim per eligible trial for first-aim resolution. Use the final
  judged result after guided refinement for refined resolution, with every
  unresolved eligible trial still in the denominator. Show numerator,
  denominator, exclusions, and pending reviews, not just percentages.
- Compute measured-error medians and 95th percentiles using a declared consistent
  method, initially nearest-rank percentiles, and retain count and worst case.
  Keep horizontal, vertical, and combined error separate. Missing altitude or
  weak reference cannot be converted to a zero error or a 3D pass. SDK estimates
  and phone GNSS alone do not establish independent 3 m ground truth.
- Record every accepted placement and every scheduled recovery even when error
  cannot be measured. Report judgeable-error statistics with the number of
  unjudgeable/wrong/unresolved cases alongside them. A good percentile on a
  selected subset cannot authorize broad promotion.
- Start measurement windows explicitly. Compute per-frame or per-update
  aggregates in memory; persist window summaries, validity counts, state
  transitions, worst intervals, and review evidence. Do not automatically
  retain a continuous sensor stream, camera recording, or detailed trajectory.
- For stationary stability, record angular movement through a fixed reference
  view with the phone stationary for 30 seconds. For moving alignment checks,
  compensate for actual camera movement; ordinary screen motion is not jitter.
  A materially interrupted or under-sampled window is inconclusive.
- Score visibility against independently reviewed samples. Optional screenshots
  or a bounded short capture require explicit consent. Without media, live
  tester-labelled samples may support a limited result; if timing or class
  correctness cannot be judged, mark that gate inconclusive. Renderer-reported
  visibility is not its own ground truth.
- Track lower-column see-through duration at rendering cadence. A low-rate
  manual sample cannot prove the 0.25-second gate; use a consented adequately
  timed capture or independently timed controlled review. Record predicted
  class counts separately from judged correctness.
- Before Tier 1, make the app usable for 12-18 eligible own-street placements
  across safely available bands/classes and at least 6 persisted Beacons
  recovered after restart and later return. One available Android phone is
  sufficient for this feasibility step; gaps remain explicit.
- Preserve the broader sample requirement for Stage 6: 60 eligible placements,
  20 per required band; at least 30 persisted Beacons each recovered in two
  independent later sessions, yielding at least 60 recovery trials; at least
  three accessible urban sites across three days; and at least two ordinary
  supported consumer Android phones. Include process termination, at least
  one reboot, later-day return, a start at least 100 m away, and an approach
  at least 90 degrees different from placement. The proof spine enables these
  cases but does not claim they have been executed.

### 14. Privacy-conscious local export

- Obtain explicit local precise-evidence consent before retaining reconstructive
  coordinates, precise camera viewpoints, or other detailed location evidence.
  Explain that these are needed for saving and comparing the selected place.
  Without consent, allow capability/refusal reporting without retaining those
  fields; do not claim a complete persisted-placement proof.
- Keep provider-required processing consent distinct from local recording and
  export consent. Optional target photos, screenshots, video, or visual
  descriptors are never automatic or necessary Beacon identity.
- Produce a versioned local bundle with a manifest, normalized Beacon records,
  revisions, observations, session profiles, reviews, measurement summaries,
  and readable gate/count summaries. Include optional provider evidence and
  media only when selected and consented. Export from a consistent committed
  journal boundary so concurrent app activity cannot break references.
- Default sharing to a redacted bundle: pseudonymous device/site/session labels,
  omitted exact coordinates and camera poses, no detailed location history or
  imagery, no credentials, and explicit redaction markers. A tester may choose
  coarse geographic context, initially rounded to 0.01 degrees, or explicitly
  opt into exact reconstructive data. Rounding is a disclosure choice, not a
  guarantee of anonymity; review notes and optional payloads for location leaks.
- Exclude unstructured provider payloads, names, notes, and media from default
  sharing unless they can be safely reviewed/redacted. Never leave precise
  coordinates hidden in aim origins, runtime transforms, filenames, or metadata
  while claiming the bundle is redacted.
- Show a content/omission preview and use an Android save/share action initiated
  by the tester. Cancelling sharing or failing to write a bundle changes no
  Beacon or observation. Sharing is not an automatic upload by Skymark.
- Redacted bundles preserve attempt identities and outcomes for rate analysis
  but may be insufficient to re-evaluate spatial error. Label that limitation;
  do not recompute precise error from rounded coordinates or pretend a redacted
  bundle can reconstruct the Beacon.
- Diagnostic purge is explicit, reports its scope, and closes the old recording
  epoch. Do not erase failed attempts through ordinary removal, replacement,
  or export filtering. An export of selected sessions states its selection;
  it is not the full campaign denominator by default.

## Testing Decisions

### Primary seam and prior art

Test externally observable behavior through the user-confirmed application
journey seam: target selection, preview, confirmation, local save, application
restart, recovery or honest degradation, and evidence export. Use real domain
logic, real journal persistence in temporary application storage, real
serialization/export, and scripted provider observations plus a deterministic
clock. Restart tests reconstruct a fresh application instance and replay disk
records; they must not preserve the old object graph in memory.

Tests assert presentation state, allowed/refused actions, stable identities,
accepted revision history, retained outcomes, and export content. Avoid tests
of private helper calls, exact class topology, SDK invocation counts, or a mock
application that repeats the implementation. Add narrow math/codec tests only
when a meaningful coordinate, datum, timing, or corruption boundary cannot be
observed sufficiently through a journey scenario.

Existing PWA prior art includes `tests/e2e/sky-beacon.smoke.spec.ts` for
user-visible permission, placement, and persistence behavior;
`tests/unit/beacons.test.ts` for stored identity and removal behavior;
`tests/unit/beacon-scene-projection.test.ts` for a complete scene boundary;
and `tests/unit/anchor-presentation.test.ts` for provenance/confidence language.
These are test-design references, not evidence that Unity, ARCore, or Targeted
placement already works. Do not port the PWA's fixed-distance fixtures, compass
confidence thresholds, or browser spatial calculations into the proof.

### Required repeatable scenarios

1. A supported session selects an off-centre target, previews the correct base,
   confirms once, durably stores one identity/revision, cold-restarts, recovers
   that identity, and exports a complete linked evidence set.
2. The same sequence with unavailable spatial evidence after restart produces
   an honest coarse/recovering/degraded/unavailable state and unchanged accepted
   revision. The export includes the failure, not just the saved placement.
3. No-hit, unsupported geometry, wrong-feature rejection, cancellation, and a
   low-confidence concrete solution produce their distinct retained outcomes;
   no unresolved attempt creates an Active Beacon.
4. Central reticle and off-centre selection use their actual camera rays. Stale
   confirmation or changed preview cannot accept a different point silently.
5. Initial aim and guided refinements retain one eligible target denominator;
   unresolved targets and later exclusions remain visible in counts.
6. WGS84 round-trip and provider coordinate-frame conversion preserve selected
   point, derived base, altitude meaning, and identity. Unknown altitude is
   refused. Terrain/Rooftop cases, when enabled, cannot change semantics silently.
7. Duplicate confirmation/refinement operations and a forced interrupted journal
   write cannot duplicate or half-create accepted state. Cold replay retains
   the last valid state and reports incomplete operations.
8. Proposed, rejected, and accepted durable refinements respectively preserve,
   preserve, and advance the current revision while keeping Beacon identity and
   earlier evidence. Provider improvement alone never advances a revision.
9. Scripted five-second stability qualifies rendering; a reset at 4.9 seconds,
   stale pose, weak yaw, missing required geometry, or provider failure prevents
   it. Actual clock windows, not frame counts, decide eligibility.
10. Failure detection to presentation change is no more than one second; the
    saved revision is byte-equivalent before/after failure. Resume requires
    a fresh qualifying stability window.
11. Arrival cannot be confirmed before five continuous qualifying seconds,
    beyond 3 m, with missing vertical evidence, with an unidentifiable base,
    or from coarse/degraded guidance. A current eligible explicit confirmation
    appends arrival evidence and leaves the Beacon active.
12. Removal stops active recovery while retaining the archive. Review corrections
    append rather than rewrite. Purge cannot leave surviving active records with
    missing revisions.
13. Consents refused or revoked produce the appropriate non-recording/refusal
    behavior. Default export omits sensitive nested/provider data and media;
    explicit exact export includes only selected consented content. Cancelled
    or failed export does not mutate application state.
14. Aggregate summaries reconcile eligible trials, first/refined outcomes,
    accepted placements, unjudgeable results, and recovery attempts. Known
    fixtures verify nearest-rank percentiles and missing-data behavior without
    treating SDK uncertainty as measured error. A wrong-feature review remains
    a failed trial even when its numeric coordinate error is below 3 m.
15. Capability, authorization, quota, permission, storage, and service errors
    stay distinguishable in both presentation and export. Interrupted trials
    close honestly on the next launch.

### Renderer and early Android verification

- Use Unity PlayMode tests with controlled synthetic meshes/depth to exercise
  the same renderer for visible, lower-part-hidden, fully hidden, emerging,
  and invalid-evidence cases. Judge pixels/depth and output state, including
  glow leakage, rather than just checking that an occlusion option is enabled.
- Early Android field checks use the real camera and real providers through
  the same journey. Test center/off-centre selection, actual hit distance,
  selected-feature correctness, pose stability, cold restart, recovered base,
  occlusion, and export. Scripted observations cannot pass a spatial proof gate.
- On one accessible supported phone, run a stationary 30-second window, at
  least 180 degrees rotation, at least 30 m lateral movement, a building hide
  and reappearance, and terrain where available. Include a major foreground
  obstacle to expose missing Depth/geometry. Record absent cases as gaps.
- Force-stop after a committed placement, reopen, and inspect identity/revision
  and recovery evidence. Include one actual reboot before closing implementation
  validation, plus a later return where practical. A single restart does not
  establish the broad cross-session gate.
- Exercise denied/approximate location, tracking loss, weak heading, absent
  geometry, offline or failed services, and unsupported depth. Use real device
  conditions where available and labelled debug injection otherwise. A debug
  injection cannot be exported as a real unsupported-hardware result.
- If the environment cannot yield a correct real hit, preserve and export the
  failure, diagnose its cause, and apply the relevant stop gate. Neither a mock
  target nor a shorter unreported range can substitute for the missing evidence.

### Verification commands and completion evidence

Implementation must establish `native/skymark-unity/` as the Unity project,
`artifacts/proof/` as ignored build/test output, a repeatable Android build
entry point `Skymark.Proof.Editor.ProofBuild.BuildAndroid`, and application ID
`org.skymark.proof`. These are implementation deliverables, not existing tools
in the current PWA repository. Record the selected editor executable in a
task-specific `SKYMARK_UNITY_EDITOR` environment variable; do not guess an
installed editor path or modify global machine defaults.

Run these commands from the repository root after implementation. Create the
output directory first. Keep graphics enabled for rendering tests. The test
runner must finish and report nonzero failures; successful process launch or
an empty result file does not pass.

```powershell
New-Item -ItemType Directory -Force -Path '.\artifacts\proof'
& $env:SKYMARK_UNITY_EDITOR -batchmode -projectPath '.\native\skymark-unity' -runTests -testPlatform EditMode -testResults '.\artifacts\proof\editmode.xml' -logFile '.\artifacts\proof\editmode.log'
& $env:SKYMARK_UNITY_EDITOR -batchmode -projectPath '.\native\skymark-unity' -runTests -testPlatform PlayMode -testResults '.\artifacts\proof\playmode.xml' -logFile '.\artifacts\proof\playmode.log'
& $env:SKYMARK_UNITY_EDITOR -batchmode -quit -projectPath '.\native\skymark-unity' -buildTarget Android -executeMethod Skymark.Proof.Editor.ProofBuild.BuildAndroid -logFile '.\artifacts\proof\build-android.log'
adb devices -l
adb install -r '.\artifacts\proof\skymark-proof.apk'
adb shell am force-stop org.skymark.proof
adb reboot
```

Unity's build entry point must write the documented APK and fail the process
when the build fails. Use the normal app icon for return sessions, with the
tester's participation; do not automate foreground camera control unexpectedly.
Force-stop and reboot are explicit device checks after a saved trial, not
unattended commands to run against the user's phone during specification work.

For shared PWA/tooling changes only, also run the existing `npm run lint`,
`npm run test`, `npm run test:e2e`, and `npm run build` as applicable. A PWA
test pass never substitutes for Unity or device evidence. This specification
does not require changing PWA product behavior.

Implementation completion requires passing journey and renderer checks, a
reproducible development APK, the exact build/cost/capability profile, and real
device exports covering the full successful tracer bullet and unsuccessful
paths. Include a reviewable placement-to-cold-recovery trial, an occlusion or
honest degraded case, an arrival-eligibility/confirmation check, and evidence
that revisions survive force-stop and reboot. List field gaps and each
strategy gate as passed, failed, unsupported, inconclusive, or not yet tested.
Do not mark an unexecuted field check passed because automated tests exist.

## Out of Scope

- Implementing the application during this specification task, creating another
  Wayfinder map, adding Wayfinder tickets, or reopening the completed strategy.
- Claiming the selected route already meets accuracy, range, occlusion, timing,
  or cross-session gates; completing the Stage 5/6 campaign as part of Stage 1.
- Product launch, app-store release, production art, polished onboarding,
  production reliability/retention guarantees, and general offline operation.
- Accounts, Skymark backend services, automatic uploads, cloud sync, shared
  Beacons, cross-device identity, or migration of approximate PWA Beacons.
- A companion PWA, map-authored or remotely placed Beacons, conventional
  turn-by-turn navigation, and broad multi-Beacon rendering.
- Paid services or assets, Photorealistic 3D Tiles, Places, Lightship, Cesium
  ion, independent map tiles, and new geometry/data providers. A failed Google
  coverage hypothesis authorizes diagnosis and a separate free-route proposal,
  not an unreviewed provider integration.
- Cloud Anchor hosting, automatic landmark recognition, visual descriptors,
  user triangulation algorithms, prepared markers, survey equipment, and
  survey-grade or semantic-identity guarantees.
- Indoor positioning, wilderness semantic recognition, kilometre-scale proof,
  iOS implementation/parity, and production architecture promotion.
- Copying Nintendo assets, names, glyphs, sounds, branding, or visual expression.

## Further Notes

### Handoff, publication, and next step

`STRATEGY.md` is the canonical handoff and governs any disagreement with this
derived spec. `CONTEXT.md` governs vocabulary. The completed map at
`.scratch/accurate-camera-beacon-strategy/map.md` and its resolved decisions
provide provenance; they are not a new active backlog. The peripheral prototype
under `components/prototypes/camera-journey/` is interaction evidence, not
production native code or spatial evidence. No Unity application or Unity test
suite existed in the inspected repository when this spec was written.

The numbered specification is
`specs/SPEC-003-stage-1-instrumented-proof-spine.md`. Publish the identical body
as `.scratch/stage-1-instrumented-proof-spine/spec.md` with the
`ready-for-agent` status. The numbering comes from the required helper scanning
the active `specs/` directory; archived fixed-distance specification numbers
do not change that result. This publication creates a local implementation
specification, not another Wayfinder decision ticket.

Stage 1 is complete when the seam is confirmed, the numbered and tracker copies
match, and every scoped feature has an evidence contract and proof-gate mapping.
The seam was confirmed by the user on 2026-10-20. Next, implement this spec in
its integrated increments, beginning with the live classified-session slice and
extending promptly into target, save, cold recovery/degradation, and export.
Create implementation tickets separately only if requested; this spec does not
require a further product interview before implementation.

Runtime uncertainty thresholds, the journal representation, initial WGS84 base
semantics, and exact export defaults above are implementation decisions made by
this derived spec. They do not claim to be vendor guarantees or independently
validated spatial results. Preserve their versions with evidence so later
field-driven changes remain reviewable.

### Primary technical sources checked on 2026-10-20

These sources validate integration constraints, not Skymark's end-to-end proof.
Recheck vendor terms, quotas, and supported version combinations when building.

- [Unity Personal](https://unity.com/products/unity-personal): currently describes
  a free plan for eligible individuals/small organizations below its stated
  revenue/funding threshold. Actual project eligibility still needs verification.
- [AR Foundation 6 upgrade guidance](https://developers.google.com/ar/develop/unity-arf/upgrade-to-ar-foundation-6)
  and [ARCore Extensions releases](https://github.com/google-ar/arcore-unity-extensions/releases):
  use the matching AR Foundation 6 integration and pin a compatible release.
- [Enable Geospatial on Unity Android](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android):
  ARCore authorization, device-data acknowledgement, compatibility checks, and
  precise-location requirements. Refused precision may require session restart.
- [AR Required and AR Optional](https://developers.google.com/ar/develop/unity-arf/enable-arcore):
  supports a diagnostic shell that checks capability before starting AR.
- [Geospatial pose](https://developers.google.com/ar/develop/unity-arf/geospatial/obtain-device-pose):
  consume pose while Earth tracking is valid. Reported yaw accuracy is an SDK
  estimate, not a measured end-to-end base error.
- [Streetscape Geometry](https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry):
  terrain/building meshes support hit testing and occlusion; mesh quality varies.
- [Geospatial Depth](https://developers.google.com/ar/develop/unity-arf/depth/geospatial-depth):
  mapped terrain/building depth reaches about 65 m under supported VPS and
  Streetscape conditions, without guaranteeing 100-200 m target resolution.
- [Geospatial anchors](https://developers.google.com/ar/develop/unity-arf/geospatial/anchors):
  WGS84, Terrain, and Rooftop anchors have different altitude meanings and
  resolution requirements; a hit pose can be converted into a geospatial pose.
- [ARCore usage quota](https://developers.google.com/ar/develop/unity-arf/geospatial/api-usage-quota):
  currently documents 1,000 session starts or 100,000 requests per minute per
  project and resource-exhaustion errors. Quotas are not proof of pricing.
- [ARCore user privacy requirements](https://developers.google.com/ar/develop/privacy-requirements):
  provider disclosure obligations remain distinct from Skymark's local evidence
  and sharing choices.
- [Unity Test Framework command line](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/reference-command-line.html):
  batch-mode test execution and explicit result artifacts support repeatable
  checks. Use the documentation matching the eventually pinned test framework.
