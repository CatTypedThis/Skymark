# Choose the Android proof field and device matrix

Type: grilling
Status: resolved
Blocked by: 05, 06

## Question

Which accessible urban sites, supported Android device classes, VPS and
Streetscape coverage conditions, target ranges, obstacle cases, and independent
ground-truth methods form the minimum practical field matrix for judging the
selected Unity and ARCore route against the agreed proof gates without relying
on paid tools or services unless a substantial cost-benefit analysis justifies
them?

## Answer

Choose a portable, coverage-classified Android field matrix rather than a
fixed test-site matrix. The proof must work from ordinary public-access
locations, beginning with the tester's own street, because neither the first
tester nor future outside testers can rely on exclusive test space, prepared
markers, or a shared city course.

### Tiers

**Tier 1: own-street feasibility proof**

The tester's own ordinary street is the mandatory first proof environment. It
tests every target range, obstacle case, and recovery case that is safely and
repeatably available there. Missing long sightlines, missing VPS coverage,
missing Streetscape Geometry, or weak ground truth are recorded as known gaps
rather than hidden or replaced by artificial setup.

An own-street result may be `supported`, `partial`, `unsupported`, or
`inconclusive`. `Unsupported here` is acceptable only when the failure is
diagnosed precisely. If the environment is supportable but Skymark confidently
places the Beacon on the wrong target, recovers the wrong spot, draws a clean
Beacon through a major obstacle, silently guesses a fixed distance, or declares
arrival from degraded evidence, the route has failed that trial.

**Tier 2: portable tester proof**

Outside testers use the same protocol in their own ordinary locations. The
proof aggregates across their streets, cities, devices, coverage conditions,
target classes, and available distance bands. A successful Tier 1 result is not
a product-wide accuracy claim; it only justifies broader portable testing.

### Preflight environment classifier

Every session begins with a preflight classifier that records the actual device
and environment before placement:

- Android device model, OS version, ARCore version, Unity/ARCore Extensions
  build, thermal state, and camera frame-rate mode where available.
- ARCore support, Geospatial mode support, Depth API support, and whether
  Geospatial Depth can run.
- Camera, network, and precise-location permission state. Approximate location
  is not sufficient for the precise proof.
- VPS availability near the current coordinate, while treating availability as
  coverage evidence rather than a success guarantee.
- Runtime Streetscape Geometry presence, mesh type or quality where exposed,
  local depth behavior, Earth tracking state, horizontal accuracy, vertical
  accuracy, yaw accuracy, time to first usable pose, and stabilization time.
- The target distance bands and target classes the tester can safely see from
  that ordinary location.

The classifier routes the session instead of filtering evidence. Good support
runs full Targeted placement and recovery. Partial support runs the cases that
can be judged and marks missing capabilities. Unsupported conditions test
honest refusal or visibly degraded guidance. Inconclusive conditions log why
the route could not be judged.

### Locations and targets

The matrix must not rely on prepared markers, survey markers, staged objects,
or exclusive spaces. The target set is made of ordinary visible street features
a user would naturally select:

- building corner, facade, wall section, roofline, or entrance;
- gate, doorway, fence line, curb, sidewalk edge, or ground patch;
- street sign, lamp post, pole, bench, or other stable street furniture;
- tree trunk, hedge, or major vegetation feature;
- distant landmark-scale feature where safely visible and judgeable.

Buildings, terrain, ground, facades, rooflines, and corners form the primary
pass class for the selected Unity and ARCore route because they align with the
documented Streetscape and Geospatial capability family. Trees, poles, signs,
vehicles, small details, and vegetation are conditional classes: they may pass
through local depth, visual refinement, or other later evidence, but they may
also correctly produce degraded or unresolved states.

### Distance bands

The matrix keeps the existing 20-200 m requirement as the minimum credible
proof that Skymark is more than near-range AR:

- 20-50 m;
- over 50-100 m;
- over 100-200 m.

It also actively seeks more ambitious evidence wherever ordinary user
locations permit:

- over 200-500 m;
- over 500 m-1 km;
- kilometre-plus exploratory trials.

For Tier 1, the tester runs every band their own street safely and repeatably
permits. For Tier 2, the aggregate proof must broaden across all required
bands and should collect stretch-tier evidence whenever practical. No distance
band may be passed by fixed-distance guessing, unsupported geometry, or a
target whose ground truth is too weak to judge.

### Obstacle cases

Buildings and terrain are mandatory first-pass occlusion gates. The Beacon must
remain world-locked while a building or terrain feature hides its lower portion,
fully blocks it, or lets it re-emerge during movement.

Large foreground obstacles are also not allowed to look obviously false. Trees,
hedges, parked vans, walls, fences, and other major screen-covering obstacles
must either occlude the Beacon through local depth, segmentation, or another
validated method, or force a visibly degraded or uncertain state. Thin
branches, glass, reflective surfaces, moving people, and small clutter may be
imperfect in the first proof, but Skymark must not confidently render a clean
world-visible Beacon through a major foreground occluder.

The product rule is: a Beacon may fail to render precisely behind complex
obstacles, but it may not falsely claim clear line of sight through large
obvious obstacles.

### Practical ground truth

The field matrix uses free, user-repeatable ground truth rather than
survey-grade equipment. Evidence may include:

- tester judgement of the exact selected physical feature;
- pre-save preview screenshots or short clips;
- recovery screenshots or short clips;
- later-return photos from the approach and arrival viewpoints;
- map or aerial imagery checks;
- measured walking distance or paced distance;
- phone GNSS logs and ARCore-reported geospatial accuracy;
- repeated trials from different viewpoints and return directions.

Ground truth must be strong enough to decide whether Skymark found the same
doorway, tree, sign, corner, curb, or landmark and whether the result is
plausibly inside the 3 m gate. It does not need to prove centimetre accuracy.
If the target cannot be judged to that level, keep the attempt in the evidence
set as insufficient ground truth rather than counting it as a success.

### Required trial evidence

For every Targeted placement attempt, the proof records pre-save preview
correctness:

- correct intended feature;
- wrong surface or wrong feature;
- unstable or too uncertain to judge;
- no real surface resolved.

Recovery evidence must include immediate rotation or walk-away behavior,
recovery after application termination, a later leave-and-return session, and
where practical a next-day return. At least one recovery path should approach
from a materially different direction, ideally 90 degrees or more away from
the placement view.

Use progressive sample sizes. Tier 1 should run a small strict own-street set,
such as 12-18 eligible placement attempts across available target and distance
classes, with at least 6 persisted Beacons recovered after restart and later
return. Tier 2 aggregates toward the broader proof gate of 60 eligible
placement attempts and 60 cross-session recovery trials across users,
locations, devices, and coverage classes.

Unresolved valid attempts count in the denominator. Exclude only invalid
protocol cases such as unsafe location, moving target, target not actually
visible, interrupted session, missing required permission before the test
begins, or ground truth too weak to judge. Excluded cases still remain logged
with an exclusion reason.

### Device classes

The minimum personal proof must not require the first tester to own several
phones. Tier 1 may run on one available Android device if the log records its
full device and ARCore capability profile.

Tier 2 should broaden across capability classes:

- ARCore, Geospatial, and Depth supported Android;
- ARCore and Geospatial supported Android with weak, missing, or unreliable
  Depth behavior where such testers appear;
- unsupported or partially supported Android, used to prove honest refusal and
  degraded behavior rather than precise placement.

The proof must not become a flagship-only claim. Device-specific successes
and failures remain attached to the logged device class.

### Privacy and export posture

Because tests happen on real streets, logs should be local-first and exportable
by the tester. The proof needs enough evidence to debug spatial failures, but
outside-tester sharing should support redaction, coarse coordinates, and
selective omission of imagery unless the tester explicitly opts into exact
coordinates, raw camera imagery, or detailed location histories.

### Decision consequence

This matrix makes unsupported coverage, unresolved targets, wrong previews,
major-occluder failures, and insufficient ground truth first-class evidence.
The selected Unity and ARCore route advances only by showing that it can
perform the defining camera-only navigation journey in ordinary user
environments, or by diagnosing honestly where it cannot.
