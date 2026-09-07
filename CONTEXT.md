# Skymark

Skymark is a camera-first spatial wayfinding application for placing and
rediscovering Beacons at real-world locations.

## Language

**Skymark**:
The application as a whole, not an individual visual column.
_Avoid_: Sky Beacon, Beacon

**Beacon**:
The sky-reaching visual column shown at a previewed or saved real-world
location in the camera view.
_Avoid_: Mark, marker, Skymark

**Camera-only navigation**:
The defining Skymark journey: a user marks an intended real-world spot through
the camera, then later reaches that spot by following its Beacon through the
camera without requiring a map.

**Targeted placement**:
Camera placement in which the user selects the apparent real-world surface or
landmark under the reticle. The target is not an arbitrary fixed distance
along the camera heading.
_Avoid_: Fixed-distance placement, heading-only placement

**Beacon anchor**:
The durable, provider-neutral placement interpretation that ties a Beacon to
its selected real-world point and derived base, together with uncertainty and
provenance.
_Avoid_: Provider anchor, runtime anchor

**Anchor revision**:
An accepted snapshot of a Beacon anchor. A refinement creates a new revision
without changing the Beacon's identity or erasing earlier revisions.
_Avoid_: Replacement Beacon, overwritten anchor

**Anchor observation**:
Timestamped evidence from an attempt to place, recover, refine, arrive at, or
remove a Beacon, including unsuccessful outcomes. An observation does not by
itself change the accepted Anchor revision.
_Avoid_: Successful result, current anchor

**Placement vantage point**:
A viewpoint from which the user can clearly see the intended real-world target
well enough to place a Beacon through the camera. It is often elevated, but
elevation is not part of the term's definition.
_Avoid_: Placement origin, fixed origin

**Occluded Beacon**:
A Beacon whose base or lower column is hidden from the recovery viewpoint by
terrain, buildings, vegetation, or other obstacles. Intervening world geometry
masks the hidden portion while the part rising above it remains visible and
continues to provide guidance.
_Avoid_: Hidden marker, lost Beacon

**Beacon approach**:
The phase of camera-only navigation in which the user has reached the Beacon's
general vicinity but has not yet identified the particular selected spot or
landmark.
_Avoid_: Arrival, general-area arrival

**Beacon arrival**:
The point at which camera-only navigation has brought the user close enough to
identify the particular real-world spot they originally intended, rather than
only its general area. It does not imply survey-grade positioning.
_Avoid_: General-area arrival, exact-coordinate arrival
