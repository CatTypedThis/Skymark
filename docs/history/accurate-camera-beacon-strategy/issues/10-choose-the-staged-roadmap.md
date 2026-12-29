# Choose the staged strategy and specification handoff

Type: grilling
Status: resolved
Blocked by: 05, 06, 07, 08, 09, 11

## Question

What sequence of technical spikes, interaction prototypes, field proofs, architecture decisions, planning-document changes, and implementation specifications provides the shortest evidence-producing route from the current repository to a build-ready accurate Skymark plan, with explicit continuation and stop gates at each stage?

## Answer

### Roadmap posture

Use an aggressive **instrumented proof spine** as the first implementation
route. The roadmap is evidence-gated, but it is not slow caution. Each phase
must be a tracer bullet or vertical slice that exercises the real camera,
spatial, persistence, recovery, degradation, logging, and export path as early
as possible.

Do not start with a thin SDK capability checklist that postpones integration.
The first serious implementation specification should build the smallest
end-to-end Skymark that can answer the hard questions:

- Can a real Android device classify its ARCore, Geospatial, VPS, Streetscape,
  Depth, permission, and tracking conditions?
- Can Targeted placement resolve the apparent surface or landmark the user
  selects, including eligible targets at 20-200+ m, without falling back to
  fixed-distance guessing?
- Can the saved Beacon anchor persist across process termination, reboot, and
  later return?
- Can Skymark render a recovered Beacon as world-aligned, distinguish coarse
  approach from true world alignment, and degrade honestly when evidence is
  insufficient?
- Can building or terrain geometry mask the hidden base or lower column while
  preserving the skyward part of an Occluded Beacon when it should remain
  visible?
- Can every success, failure, unresolved attempt, and exclusion be captured as
  exportable evidence before product polish makes failures harder to see?

The implementation roadmap should therefore prioritize data-producing system
spine over visual completeness, accounts, cloud sync, social features, map
placement, visual recognition, paid providers, or final production hardening.

### Stage 0: strategy and canon handoff

Publish `STRATEGY.md` as the complete product and technical authority selected
by this Wayfinder map. It must include the destination, terms, proof gates,
Android-first Unity and ARCore route, peripheral camera instrument, Beacon
anchor lifecycle, field matrix, roadmap, continuation gates, stop gates, and
implementation-spec contract.

At the same time, amend `README.md`, archive or supersede the fixed-distance
PWA planning canon as decided in
[Reconcile Skymark's planning canon around the selected direction](09-reconcile-the-planning-canon.md),
repair links, and make every touched planning artifact's authority explicit.

**Continuation gate:** `STRATEGY.md` can stand alone as the governing source for
implementation planning, and no active root document still presents the
fixed-distance PWA as the product destination.

**Stop gate:** If the handoff cannot reconcile the legacy documents without
contradiction, do not begin implementation. Repair the canon first.

### Stage 1: instrumented proof spine specification

Write the first implementation specification for a Unity Android tracer bullet,
not a disconnected spike. The spec should define a rough but real proof app
that includes:

- native camera scene and peripheral camera instrument shell;
- ARCore Geospatial, VPS, Streetscape Geometry, Depth, and Earth-pose
  capability adapters;
- preflight environment classifier;
- Targeted placement preview and confirmation;
- local Beacon identity, Anchor revision, and Anchor observation storage;
- recovery states, degraded states, and honest refusal paths;
- local persistence across restart and reboot;
- privacy-conscious export of normalized evidence and optional provider
  payloads;
- field-review affordances for marking intended target, wrong target,
  unresolved attempt, occlusion result, recovery result, arrival result, and
  exclusion reason.

The spec may include crude UI where needed to drive the path. It should not
spend scope on production art, onboarding polish, account models, cloud sync,
or companion PWA behavior.

**Continuation gate:** The spec identifies exactly what evidence each feature
emits and how that evidence maps to the proof gates.

**Stop gate:** If Unity cannot expose required ARCore capabilities, cannot
remain free for the project circumstances, or creates unacceptable device-build
friction, write a native Android fallback spec before continuing.

### Stage 2: device and environment classifier slice

Build the first runnable Android proof slice around the preflight classifier.
It should run on a real Android device and export device model, OS, ARCore
version, Unity build, permission state, Geospatial support, VPS availability,
Depth support, Streetscape presence, Earth tracking state, horizontal accuracy,
vertical accuracy, yaw accuracy, time to first usable pose, and stabilization
time.

**Continuation gate:** A real device can produce a complete support profile and
export it locally in ordinary outdoor conditions.

**Stop gate:** If required services cannot initialize, are unavailable without
paid setup, or cannot expose actionable diagnostics, resolve the setup or
platform route before writing placement work.

### Stage 3: Targeted placement slice

Extend the same app into a rough end-to-end placement path. The user can aim
with the faint reticle or tap an off-centre target, see the resolved base and
provenance, confirm the Beacon, and persist a Beacon anchor with its first
Anchor revision and Anchor observations.

Unresolved and weak attempts remain valuable evidence. The app must never turn
a missing hit into fixed-distance placement.

**Continuation gate:** In at least one supported ordinary outdoor setting, the
slice can attempt real Targeted placement, record whether the preview selected
the intended feature, and preserve both successful and unsuccessful attempts in
the evidence export.

**Stop gate:** If eligible targets cannot be resolved at meaningful distance,
or if confident wrong previews appear, do not continue into recovery polish.
Diagnose the resolver, geometry coverage, and possible free or open geometry
fallbacks first.

### Stage 4: recovery, occlusion, and arrival slice

Extend the same saved Beacon through walk-away, rotation, process restart,
reboot where practical, later return, coarse approach, world-aligned recovery,
degraded recovery, Occluded Beacon rendering, and Beacon arrival candidate.

The proof UI should remain rough but must make each state visible and loggable.
The skyward Beacon may remain visible when geometry supports it. A fully
hidden or off-screen Beacon must use a distinct guidance cue rather than
drawing the Beacon through the world.

**Continuation gate:** The app can recover the same Beacon identity after
restart, distinguish coarse guidance from world alignment, log recovery and
arrival outcomes, and show at least one controlled occlusion or honest degraded
case.

**Stop gate:** If the app mutates the saved anchor during failure, declares
arrival from coarse evidence, or renders false world alignment through major
occluders, stop and repair the lifecycle or rendering evidence model.

### Stage 5: Tier 1 own-street proof

Run the strict own-street feasibility protocol from
[Choose the Android proof field and device matrix](11-choose-the-android-proof-field-matrix.md).
Use the tester's ordinary environment and all safely available target ranges,
obstacle cases, and recovery cases. A useful initial run is 12-18 eligible
placement attempts with at least 6 persisted Beacons recovered after restart
and later return.

**Continuation gate:** The result either passes enough of the core journey to
justify broader testing, or diagnoses precise capability, coverage, resolver,
ground-truth, device, or interaction gaps.

**Stop gate:** A confident wrong target, false fixed-distance substitute,
major-occluder see-through, wrong arrival, or unsupported coverage hidden as
success blocks promotion.

### Stage 6: Tier 2 portable tester proof

Broaden only after Tier 1 produces usable evidence. Outside testers run the
same protocol in ordinary locations, with privacy-conscious local export and
coverage classification. The aggregate goal is the broader proof sample:
60 eligible placement attempts, 60 cross-session recovery trials, at least
three materially different urban environments, and at least two ordinary
supported consumer Android phones.

**Continuation gate:** The Android route satisfies the proof gates across
devices, locations, coverage classes, and target bands well enough to justify
production architecture hardening.

**Stop gate:** If success depends on a narrow location, flagship device, manual
operator knowledge, hidden provider coverage, weak ground truth, or selective
logging, do not promote the route.

### Stage 7: promote, redirect, or stop

After Tier 2, make a fresh architecture decision:

- promote the Unity and ARCore route into production-oriented hardening specs;
- redirect to native Android if Unity is the blocker;
- compare free or open spatial-data layers if Google coverage is the blocker;
- add a measured visual-refinement layer if near-target identity is the
  blocker;
- consider paid spatial services only after explicit cost-benefit analysis;
- stop rather than ship false precision if no route can meet the defining
  gates.

Only after this decision should the project specify production privacy,
diagnostic retention, offline behavior, backend persistence, accounts, shared
Beacons, iOS parity, or visual-recognition identity as implementation work.

### Specification contract

Every implementation specification derived from `STRATEGY.md` must state:

- the strategy sections and proof gates it implements;
- the vertical slice it completes;
- the evidence it must emit;
- the continuation and stop gates it is authorized by;
- the out-of-scope work it must not pull forward;
- the commands, devices, and field checks needed to verify completion.

This keeps the project moving quickly without drifting into a subpar product.
The roadmap does not ask Skymark to wait for perfect certainty. It builds the
measurement spine first, learns from real field attempts, and only then spends
serious implementation effort on the route that has earned it.
