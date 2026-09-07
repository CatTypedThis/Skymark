# Skymark Product and Technical Strategy

Authority: canonical
Status: active
Scope: Product destination, proof gates, platform route, Beacon anchor
lifecycle, field validation, and implementation-specification contract for the
accurate camera-placed Beacon effort.
Supersedes: `docs/history/fixed-distance-pwa/PRD.md`,
`docs/history/fixed-distance-pwa/SRS.md`,
`docs/history/fixed-distance-pwa/USER_STORIES.md`,
`docs/history/fixed-distance-pwa/technical-specification.md`, and the archived
fixed-distance PWA RFC and implementation specifications.

## 1. Purpose

Skymark is a camera-first spatial wayfinding application for placing a
persistent Beacon on an intended real-world location, then later rediscovering
and navigating to that same spot through the camera.

This strategy is the governing product and technical authority for the accurate
Skymark route. It replaces the earlier fixed-distance PWA planning canon as
active direction. The existing web app remains valuable as an approximate demo
and interaction reference, but it is no longer the primary application route
for the defining Skymark product.

## 2. Canon

`CONTEXT.md` is the vocabulary authority. Use its definitions for Skymark,
Beacon, Camera-only navigation, Targeted placement, Beacon anchor, Anchor
revision, Anchor observation, Placement vantage point, Occluded Beacon, Beacon
approach, and Beacon arrival.

This file is the product and technical authority. Future implementation
specifications are derived authorities with narrow scope. They must cite the
strategy sections and proof gates they implement, and they may not weaken the
destination, proof gates, or domain language without an explicit strategy
revision.

Historical plans explain how the project got here. They do not direct future
work unless a current derived specification explicitly cites a reusable part.
The archived planning set lives in `docs/history/fixed-distance-pwa/`.

## 3. Destination

The destination is an evidence-backed Skymark proof in which a user can:

1. Open a camera instrument outdoors.
2. Select a currently visible real-world surface, landmark, or spot.
3. Confirm the resolved Beacon base before saving.
4. Leave, return later, and recover the same Beacon identity.
5. Navigate through the camera into Beacon approach.
6. Identify the particular intended spot and explicitly confirm Beacon arrival.

The destination is not a fixed point placed at an arbitrary distance along the
phone heading. It is also not a conventional map pin, turn-by-turn navigation
feature, or survey-grade positioning tool.

## 4. Product Principles

- Camera first: the world in front of the user is the primary interface.
- Intended spot over coordinate convenience: a Beacon represents the user's
  selected real-world point, not merely a plausible latitude and longitude.
- World-respecting rendering: Skymark must distinguish a world-space Beacon
  from a coarse guidance cue, and it must not draw a hidden lower column through
  buildings, terrain, vegetation, or other major obstacles.
- Honest uncertainty: degraded, unresolved, and unsupported evidence remains
  visible to the user and preserved in test evidence.
- Local-first proof: the first proof does not require accounts, cloud sync, or
  paid services by default.
- Evidence before production hardening: early work must produce field evidence,
  not polish a route whose core spatial claims are still unknown.

## 5. Defining Journey

From a Placement vantage point, the user aims at a visible static target. The
target may be a building corner, doorway, roofline, wall section, ground patch,
street sign, lamp post, tree trunk, or other stable feature that a person can
recognize again.

Skymark resolves the apparent selected surface or landmark under the reticle,
or at a tapped point in the camera view. It previews the resolved base and
provenance. If the target cannot be resolved, Skymark asks for refinement or
records an unresolved attempt. It must not substitute a fixed-distance guess.

Once confirmed, an Active Beacon stores a stable Skymark identity and an
accepted Anchor revision. During recovery, Skymark may first show coarse
approach guidance. It shows a world-space Beacon only after the selected route
has enough stable spatial evidence. When world geometry hides the base or lower
column, the hidden portion is masked while the skyward portion remains visible
when it genuinely clears the obstacle.

Beacon arrival happens only when the recovered base is within the proof gate,
stable, and identifiable as the intended spot. Arrival requires explicit user
confirmation. Coarse location, transient tracking, or degraded evidence cannot
declare arrival.

## 6. Measurable Proof Gates

The proof gates are platform-neutral. SDK confidence numbers may inform the
logs, but observed end-to-end error decides whether a route is credible.

| Area | Gate |
| --- | --- |
| Actual targeting range | Resolve real targets across 20-50 m, over 50-100 m, and over 100-200 m. Shorter targets may still work. Kilometre-scale targets are a later tier. |
| Targeted-placement accuracy | Across accepted placements, median base error is no more than 1.5 m and 95th-percentile error is no more than 3 m. The correct physical point or landmark is mandatory. |
| Target-resolution rate | At least 80% of eligible visible urban targets resolve correctly from the first aim, and at least 95% resolve after guided refinement. Unresolved eligible attempts stay in the denominator. |
| World alignment | Rotation through at least 180 degrees makes the Beacon leave and re-enter view correctly. During at least 30 m of lateral movement, perspective changes consistently with a world location. |
| Heading stability | With the phone stationary for 30 seconds, 95% of rendered base movement stays within 0.5 degrees of view angle and no sudden jump exceeds 1 degree. |
| Continuous obstacle recovery | The same live session supports movement behind a building and later visibility recovery without recreating or moving the saved Beacon identity. |
| World-respecting occlusion | Controlled tests cover visible, lower-part-hidden, fully hidden, and emerging states. At least 95% of sampled frames have the correct visibility class, no lower-column see-through lasts longer than 0.25 seconds, and a stationary view does not flicker repeatedly. |
| Cross-session recovery | After process termination, at least one reboot trial, a later-day return, a start at least 100 m away, and an approach at least 90 degrees different from placement, the same Beacon is reconstructed with median recovered-base error no more than 1.5 m and 95th percentile no more than 3 m. |
| Recovery time | When basic location is available, a coarse approach cue appears within 2 seconds. In supported conditions, a stable world-aligned Beacon appears within 10 seconds median and 30 seconds at the 95th percentile. |
| Degraded operation | Loss of tracking, missing geometry, weak heading, service unavailability, denied precise location, or unsupported depth produces a degraded or recovering state within 1 second. False precision, fixed-distance fallback, and arrival from degraded evidence are failures. |
| Beacon arrival | Arrival candidate begins only while the base is inside the 3 m gate and stable for five continuous seconds. The user must identify and confirm the intended spot. |

Minimum evidence:

- 60 eligible placement attempts: 20 at 20-50 m, 20 at over 50-100 m, and 20 at
  over 100-200 m.
- At least 30 persisted Beacons recovered in two independent later sessions,
  producing at least 60 cross-session recovery trials.
- At least three accessible urban sites across at least three test days.
- At least two ordinary supported consumer Android phones before any broad
  route claim.
- Every attempt retained with target type, distance, placement and return
  viewpoints, device, provider state, reported confidence, measured error, time
  to stability, and failure or exclusion state.

## 7. Platform and Spatial Route

The selected proof route is an Android-first Unity application using AR
Foundation and ARCore Extensions. This is a conditional proof selection, not a
permanent production architecture decision.

Unity is selected because Skymark's defining surface is a 3D AR scene, the
proof needs mesh, ray, depth, shader, and diagnostic rendering work, no existing
native Android app creates a reuse advantage, and AR Foundation keeps the
clearest eventual iOS path. Native Android remains the fallback if Unity blocks
required ARCore access, creates unacceptable build friction, or stops fitting
the project's free-first dependency rule.

The first proof uses one coherent Google spatial frame:

1. ARCore Geospatial and VPS establish an Earth-relative camera pose and expose
   horizontal, vertical, and yaw accuracy.
2. Streetscape Geometry hit tests, supported by local and Geospatial Depth where
   available, resolve the camera reticle onto terrain or building geometry.
3. The accepted selected point is persisted as a provider-neutral Beacon anchor
   with optional provider evidence.
4. Terrain, WGS84, or Rooftop anchors reconstruct the Beacon base as the route
   requires.
5. Local Depth, Geospatial Depth, and Streetscape meshes provide occlusion.
6. Coarse approach uses lower-confidence location and direction only through a
   visually distinct cue, never as a world-space Beacon.

Only open-source or otherwise free options are selected by default. Unity
Personal, AR Foundation, ARCore Extensions, and ARCore Geospatial capabilities
are acceptable only while their terms, quotas, and setup obligations remain
compatible with the project's circumstances. Verify vendor terms and quotas
again before implementation.

The first proof does not include Google Photorealistic 3D Tiles, Places,
Lightship, Cesium ion, map tiles, accounts, backend sync, paid spatial data, or
visual-recognition identity.

## 8. PWA Role

The current Next.js PWA is superseded as the primary Skymark application. It
remains an explicitly approximate demo and product-reference surface.

The PWA may still help with:

- explaining the visual Beacon concept;
- preserving working camera, permission, local persistence, drawer, color, and
  status interaction ideas;
- comparing native camera-instrument decisions against an existing interface;
- demonstrating the older GPS and compass approximation honestly.

The PWA must not be treated as an authoritative placement client. Its 100 m
GPS-and-heading model does not satisfy Targeted placement, 20-200 m selected
surface resolution, Beacon arrival, or world-respecting occlusion. A future
companion PWA role requires a separate decision because it would introduce
shared identity, synchronization, backend persistence, and two maintained
product surfaces.

## 9. Camera Instrument Direction

Use the peripheral camera instrument direction from the resolved prototype.
The camera and real world stay visually dominant. Persistent UI belongs at the
edges, with contextual controls appearing only when needed.

During placement:

- show a faint central reticle for quick aiming;
- allow tap-anywhere off-centre selection;
- show the chosen base with a small anchored label;
- require explicit confirmation at the perimeter;
- show uncertainty and unresolved states without blocking the world view.

After placement:

- remove the reticle during navigation unless the user starts a new placement;
- preserve the same Beacon identity through occlusion, reacquisition, approach,
  and arrival;
- use a thin edge distance or proximity signal only as optional guidance;
- make coarse guidance visually distinct from a world-space Beacon.

The Legend of Zelda: Breath of the Wild is a product-reference pattern for
camera-authored landmarks and distant visual navigation. Skymark must not copy
Nintendo names, visual assets, UI, glyphs, sounds, branding, or protected
expression.

## 10. Beacon Anchor Lifecycle

The minimum proof uses a local-first lifecycle around one stable Skymark-owned
Beacon identity.

| State | Meaning |
| --- | --- |
| Placement preview | Ephemeral. It disappears if the user cancels. Unresolved attempts are retained only as diagnostic Anchor observations. |
| Active Beacon | Begins after Skymark resolves a concrete selected point and reconstructable base, and the user confirms placement. |
| Candidate refinement | Records a proposed improvement without replacing the accepted Anchor revision. Durable refinement requires user confirmation and creates a new accepted revision. |
| Removed Beacon | No longer active or recoverable in normal use, but identity, revisions, observations, and removal event remain in the diagnostic archive during the proof. |

Each accepted Anchor revision must preserve:

- revision identity, sequence, creation time, and current-revision link;
- selected surface or landmark point;
- derived Beacon base as a separate point;
- coordinate reference, altitude value and interpretation, and derivation from
  selected point to base;
- camera pose and aim ray, plus surface normal and target distance when
  available;
- normalized provenance for resolver, geometry, and anchor semantics;
- product anchor confidence: High, Medium, Low, or Unknown;
- horizontal and vertical uncertainty when available;
- evidence time, app build, device context, and optional provider payload.

Provider-specific anchor identifiers and state codes may be retained as
evidence. They must not become Beacon identity or the only durable
representation.

Anchor observations are append-only evidence. They record successful, failed,
inconclusive, and abandoned placement, recovery, refinement, arrival, and
removal attempts. They may evaluate or propose an Anchor revision, but they do
not mutate the accepted revision without user confirmation.

The minimum proof does not retain raw camera frames, video, or continuous sensor
streams automatically. Target photographs, visual descriptors, exact
coordinates, or detailed location histories require explicit user consent.

## 11. Recovery States

Skymark translates provider and sensor states into product-level recovery
states:

- Coarse approach: basic location and bearing support a distinct directional
  cue, but not a world-space Beacon.
- Recovering: Skymark is seeking stable spatial alignment.
- World-aligned: alignment meets the stability gate and may render the Beacon
  in world space.
- Degraded: previously usable alignment is lost, so only evidence-supported
  fallback guidance remains.
- Unavailable: neither world alignment nor coarse guidance is trustworthy.
- Arrival candidate: the base is inside the 3 m gate and stable for five
  continuous seconds, but the user has not confirmed the intended spot.

A temporary failure never overwrites, deletes, or downgrades the saved Anchor
revision. It appends an Anchor observation and changes only the current
presentation.

## 12. Field Matrix

Use a portable, coverage-classified Android field matrix.

Tier 1 is the own-street feasibility proof. It runs in the tester's ordinary
street, with every safe and repeatable distance band, target class, obstacle
case, and recovery case available there. A Tier 1 result may be supported,
partial, unsupported, or inconclusive.

Tier 2 is the portable tester proof. Outside testers use the same protocol in
their ordinary locations, with local export and privacy-conscious sharing.

Every session starts with a preflight environment classifier recording:

- Android device model, OS version, ARCore version, Unity and ARCore Extensions
  build, thermal state, and camera frame-rate mode where available;
- ARCore support, Geospatial support, Depth support, Geospatial Depth behavior,
  VPS availability, and Streetscape Geometry presence;
- camera, network, and precise-location permission state;
- Earth tracking state, horizontal accuracy, vertical accuracy, yaw accuracy,
  time to first usable pose, and stabilization time;
- available target distance bands and target classes.

Primary target classes are buildings, terrain, ground, facades, rooflines, and
corners. Conditional classes include trees, poles, signs, vehicles, small
details, and vegetation.

Obstacle cases must include building and terrain occlusion when available. Major
foreground obstacles must either occlude the Beacon through validated evidence
or force a visibly degraded state.

Ground truth uses free, repeatable evidence: tester judgement, preview and
recovery screenshots, later-return photos, map or aerial imagery checks, paced
distance, phone GNSS logs, ARCore-reported accuracy, and repeated viewpoints.
If the target cannot be judged well enough for the 3 m gate, the attempt is
logged as insufficient ground truth rather than counted as success.

## 13. Revised User Stories

Destination stories:

- As a Skymark user, I want to select a visible real-world spot through the
  camera so the Beacon belongs to the place I mean.
- As a Skymark user, I want to confirm the resolved base before saving so I can
  reject a wrong or uncertain target.
- As a Skymark user, I want the saved Beacon to keep one identity across leave,
  return, recovery, refinement, and removal.
- As a Skymark user, I want the skyward Beacon to remain useful at distance
  while hidden lower portions respect buildings, terrain, and other obstacles.
- As a Skymark user, I want coarse guidance and world-aligned Beacon rendering
  to look different so I understand what the app knows.
- As a Skymark user, I want Beacon arrival to mean I have found the particular
  intended spot, not just reached a general GPS area.

Proof-stage stories:

- As a tester, I want every placement attempt to record whether the selected
  physical feature was correct, wrong, unresolved, or unjudgeable.
- As a tester, I want preflight capability classification so unsupported
  devices or environments are evidence rather than hidden failures.
- As a tester, I want recovery, occlusion, degraded-state, and arrival outcomes
  logged so the proof cannot rely on successful demonstrations only.
- As a tester, I want local export with privacy controls so real street testing
  can be reviewed without creating accounts or automatic uploads.
- As a developer, I want provider-neutral Anchor revisions and observations so
  ARCore evidence can be compared with future routes.

## 14. Roadmap

Stage 0, strategy and canon handoff: publish this strategy, amend `README.md`,
archive the fixed-distance PWA planning canon, repair links, and resolve the
Wayfinder map.

Continuation gate: no active root document presents fixed-distance PWA
placement as the product destination.

Stage 1, instrumented proof spine specification: write the first Unity Android
implementation specification as a tracer bullet. It must cover camera scene,
peripheral instrument shell, ARCore capability adapters, preflight classifier,
Targeted placement, local Beacon identity, Anchor revisions, Anchor
observations, recovery states, degraded states, local persistence, export, and
field-review affordances.

Continuation gate: the specification identifies exactly what evidence each
feature emits and how that evidence maps to the proof gates.

Stop gate: if Unity cannot expose required ARCore capabilities, cannot remain
free for the project circumstances, or creates unacceptable device-build
friction, write a native Android fallback specification before continuing.

Stage 2, device and environment classifier slice: build a runnable Android
slice that exports support profile and pose-stability evidence from a real
device.

Continuation gate: a real Android device can produce a complete support profile
and local export outdoors.

Stage 3, Targeted placement slice: extend the same app to resolve, preview,
confirm, persist, and log selected targets. Missing hits remain unresolved
evidence, never fixed-distance placements.

Continuation gate: in at least one ordinary supported outdoor setting, the app
can attempt real Targeted placement and export both successful and unsuccessful
evidence.

Stage 4, recovery, occlusion, and arrival slice: extend the same saved Beacon
through walk-away, restart, reboot where practical, later return, coarse
approach, world-aligned recovery, degraded recovery, Occluded Beacon rendering,
and arrival candidate.

Continuation gate: the app recovers the same Beacon identity, distinguishes
coarse guidance from world alignment, logs recovery and arrival outcomes, and
shows at least one controlled occlusion or honest degraded case.

Stage 5, Tier 1 own-street proof: run 12-18 eligible placement attempts and at
least 6 persisted Beacon recoveries in the tester's ordinary environment.

Continuation gate: the result either passes enough of the core journey to
justify broader testing or diagnoses precise gaps.

Stage 6, Tier 2 portable tester proof: broaden across testers, locations,
devices, coverage classes, target classes, and distance bands.

Continuation gate: the route satisfies the proof gates well enough to justify
production architecture hardening.

Stage 7, promote, redirect, or stop: promote Unity and ARCore, redirect to
native Android, compare free or open geometry sources, add measured visual
refinement, consider paid services only after cost-benefit analysis, or stop
rather than ship false precision.

## 15. Implementation-Spec Contract

Every derived implementation specification must state:

- the strategy sections and proof gates it implements;
- the vertical slice it completes;
- the evidence it emits;
- the continuation and stop gates authorizing the work;
- the work it explicitly keeps out of scope;
- the commands, device checks, and field checks needed to verify completion;
- how it preserves Beacon identity, Anchor revisions, Anchor observations, and
  honest degraded states.

The first implementation specification should build the smallest end-to-end
proof spine that exercises the real system and produces decision-grade
evidence. It should not begin with isolated SDK checks that postpone integration
risk.

## 16. Evidence and Decision History

Wayfinder map:

- `.scratch/accurate-camera-beacon-strategy/map.md`

Decision tickets:

- `.scratch/accurate-camera-beacon-strategy/issues/01-audit-the-planning-record.md`
- `.scratch/accurate-camera-beacon-strategy/issues/02-research-the-reference-interaction.md`
- `.scratch/accurate-camera-beacon-strategy/issues/05-define-the-proof-gates.md`
- `.scratch/accurate-camera-beacon-strategy/issues/06-choose-the-platform-and-spatial-route.md`
- `.scratch/accurate-camera-beacon-strategy/issues/07-prototype-the-defining-camera-journey.md`
- `.scratch/accurate-camera-beacon-strategy/issues/08-decide-the-minimum-anchor-lifecycle.md`
- `.scratch/accurate-camera-beacon-strategy/issues/09-reconcile-the-planning-canon.md`
- `.scratch/accurate-camera-beacon-strategy/issues/10-choose-the-staged-roadmap.md`
- `.scratch/accurate-camera-beacon-strategy/issues/11-choose-the-android-proof-field-matrix.md`

Research inputs:

- `.scratch/accurate-camera-beacon-strategy/research/02-reference-interaction.md`
- `.scratch/accurate-camera-beacon-strategy/research/03-platform-ceiling.md`
- `.scratch/accurate-camera-beacon-strategy/research/04-spatial-techniques-and-accuracy.md`
