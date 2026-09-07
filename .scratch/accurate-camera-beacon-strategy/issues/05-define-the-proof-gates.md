# Define measurable gates for a credible Skymark proof

Type: grilling
Status: resolved
Blocked by: 01, 02, 03, 04

## Question

What observable scenarios and measurable thresholds must the first credible proof pass for targeted placement, distant alignment, cross-session recovery, Beacon arrival, heading stability, world-respecting occlusion, degraded operation, and user trust?

## Answer

### Proof posture

These gates are platform-neutral. They decide whether a candidate spatial route
is credible; they do not encode ARCore, Unity, native Android, a PWA, or any
other candidate's documented limits as Skymark product limits. Provider-reported
confidence may be logged, but it cannot replace observed end-to-end error.

The proof is urban-first because accessible urban sites can exercise elevation,
mapped obstacles, materially different approaches, and repeat sessions without
waiting for wilderness access. Wilderness targeting and semantic recognition or
cross-referencing of trees, boulders, ponds, and other natural landmarks remain
later validation tiers that the selected architecture must not foreclose.

The primary metric is whether a user can select a visible real-world point or
landmark and later recover that same point. A coordinate close to the wrong
landmark is a failure. Test ground truth must be independently accurate enough
to resolve the 3 m gate; report horizontal, vertical, and combined base error
separately where the reference method permits.

### Defining proof journey

1. From an elevated urban **Placement vantage point**, the user aims at a
   clearly visible, static, human-recognizable target at its actual distance.
2. Skymark resolves and previews the physical base it believes the reticle
   selects. It never substitutes an arbitrary fixed-distance point.
3. The user confirms and persists the Beacon, then rotates and walks at least
   30 m laterally, including behind a substantial building.
4. The Beacon leaves view, is partially or fully masked by the building as the
   geometry requires, and reappears at the same world location when visible.
5. The app is terminated; at least one trial also reboots the phone. On a later
   day, the user starts at least 100 m away and approaches from a direction at
   least 90 degrees different from the placement view.
6. Camera-only navigation brings the user into **Beacon approach**, then lets
   them identify and explicitly confirm the original spot as **Beacon arrival**.

An initially uncertain shallow or flat-ground aim starts guided refinement; it
is not immediately rejected. The candidate may ask the user to move, scan, take
a second sightline, or use another trustworthy cross-reference. It may not hide
uncertainty by guessing a distance. Whether an unresolved attempt can be saved
as a draft belongs to the anchor-lifecycle decision.

### Measurable gates

| Area | Pass gate |
| --- | --- |
| **Actual targeting range** | Resolve real targets across 20–50 m, over 50–100 m, and over 100–200+ m. Neither 20 m nor 200 m is a runtime boundary: closer targets are not excluded, the upper range is uncapped, and kilometre-scale placement is a later validation tier. |
| **Targeted-placement accuracy** | Across all accepted placements, median base error is no more than 1.5 m and 95th-percentile error is no more than 3 m. The correct physical point or landmark is required; a confidently accepted wrong landmark or fabricated fixed-distance point is a critical failure that blocks promotion until understood and corrected. |
| **Target-resolution rate** | At least 80% of eligible, clearly visible urban targets resolve correctly from the initial aim and at least 95% resolve after guided refinement. Every eligible attempt—including unresolved attempts—stays in the denominator. The pre-confirmation camera preview must show where Skymark believes the base lies. |
| **World alignment and navigation** | Rotating the phone through at least 180 degrees makes the Beacon leave and correctly re-enter the view. During at least 30 m of lateral movement, its perspective changes consistently with a world location and its base remains inside the overall 3 m error gate. A screen-fixed image or compass-following overlay fails. |
| **Heading stability** | With the phone stationary for 30 seconds, 95% of rendered base movement stays within 0.5 degrees of view angle and no sudden jump exceeds 1 degree. At 100 m and 200 m, 0.5 degrees represents approximately 0.9 m and 1.75 m of lateral motion respectively. |
| **Continuous obstacle recovery** | In the same live session, the user can move behind a building and later regain visibility. The Beacon preserves identity and world location throughout; it is not recreated at a new point when it reappears. |
| **World-respecting occlusion** | A controlled urban building test covers visible, lower-part-hidden, fully hidden, and emerging states. At least 95% of sampled frames have the correct visibility class; occlusion-edge mismatch is no more than 1 degree in 95% of frames; no lower-column see-through lasts longer than 0.25 seconds; and a stationary view does not repeatedly flicker between visible and hidden. The skyward portion remains visible whenever it genuinely clears the obstacle. Building success does not imply terrain or vegetation success. |
| **Cross-session recovery** | After process termination, a next-day return, at least one reboot trial, a start at least 100 m away, and an approach differing by at least 90 degrees, Skymark reconstructs the same persisted Beacon. Median recovered-base error is no more than 1.5 m and the 95th percentile no more than 3 m. Every accepted trial recovers the correct landmark. |
| **Recovery time** | On opening the camera, Skymark immediately shows an honest recovery state. When basic location is available, a clearly differentiated coarse approach cue appears within 2 seconds. In supported test conditions, a stable world-aligned Beacon appears within 10 seconds median and 30 seconds at the 95th percentile. Recovery completes only after alignment remains inside the stability gate for 5 continuous seconds. |
| **Degraded operation** | Inject loss of tracking, missing geometry, weak heading, network or spatial-service unavailability, denied precise location, and unsupported depth. Within 1 second of detecting the failure, Skymark visibly enters a degraded or recovering state and stops presenting the Beacon as precisely world-aligned. It may offer coarse guidance and refinement actions, but it never silently uses fixed-distance placement or declares arrival from degraded evidence. World rendering resumes only after the stability gate holds for 5 seconds. Every injected failure must preserve the saved Beacon and avoid false precision. |
| **Beacon arrival** | Enter an arrival-candidate state only while the recovered base is inside the 3 m gate and stable for 5 continuous seconds. Near-field presentation emphasizes the base, and the user must identify and explicitly confirm the intended spot or landmark. Coarse location, a transient reading, or degraded guidance cannot declare arrival. Automatic semantic confirmation is a later option only after landmark identity is independently proven reliable. |

When the Beacon is fully hidden or off-screen, any directional or recovery cue
must be visually distinct from the world-space Beacon. Drawing the Beacon
through an obstacle to preserve guidance fails the occlusion gate.

### Minimum evidence sample

- Run 60 eligible placement attempts: 20 at 20–50 m, 20 at over 50–100 m,
  and 20 at over 100–200+ m.
- Persist at least 30 Beacons and recover each in two independent later
  sessions, producing at least 60 cross-session recovery trials.
- Use at least three accessible urban sites with materially different building
  geometry and visibility conditions, across at least three test days.
- Use at least two ordinary supported consumer phones, including the lower-bound
  device class for whichever platform is later selected; do not validate only
  on a flagship device.
- Retain every attempt with target type, actual distance, placement and return
  viewpoints, elevation difference, view angle, environmental conditions,
  device, resolver provenance, reported confidence, measured error, time to
  stability, and failure state. Do not publish a successful-demonstrations-only
  subset.

These are proof-sample minimums, not production reliability claims.

### User-trust gate

At least eight participants each complete three urban journeys: normal recovery,
building occlusion, and deliberately degraded recovery. This is a feasibility
and calibrated-trust study, not a representative market study.

- At least 90% of normal journeys end at the correct landmark and inside the
  3 m arrival zone without a map or facilitator correction.
- No participant is told they have arrived at the wrong landmark.
- At least 90% of participants correctly distinguish world-aligned, coarse,
  and recovering guidance and do not mistake an off-screen or fully-occluded
  directional cue for the Beacon itself.
- At least 80% rate the Beacon as attached to one real-world location rather
  than behaving like a static screen overlay.
- Record hesitation, mistrust, misunderstood states, and facilitator
  intervention even when the participant technically completes the journey.

### Decision consequences

- The next platform decision must compare candidates against these outcomes;
  it cannot select a route merely because its SDK exposes anchors, depth, or a
  confidence number.
- The interaction prototype owns the exact visual treatment for refinement,
  coarse guidance, loss of line of sight, approach, and arrival, but it must make
  every state in these gates observable.
- The anchor-lifecycle decision owns draft saving, evidence and provenance,
  refinement history, and promotion from unresolved or degraded evidence.
- Landmark recognition and cross-referencing may improve accuracy later, but
  they are not assumed capabilities and cannot mask a failed first spatial proof.
