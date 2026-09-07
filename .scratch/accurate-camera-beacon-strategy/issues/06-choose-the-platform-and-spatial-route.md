# Choose the platform and spatial anchoring route

Type: grilling
Status: resolved
Blocked by: 03, 04, 05

## Question

Which platform and combination of spatial capabilities best meet the agreed proof gates, and should the existing PWA remain the primary application, become a companion or demo surface, or be superseded by an Android-first route with an eventual iOS path?

## Answer

### Platform decision

Select an **Android-first Unity application using AR Foundation and ARCore
Extensions** as Skymark's instrumented proof route. This is a conditional proof
selection, not a declaration that ARCore is already the production
architecture. Promotion requires observed field results to pass every gate in
[Define measurable gates for a credible Skymark proof](05-define-the-proof-gates.md),
including 100–200+ m Targeted placement, 3 m intended-spot recovery, stable
world alignment, and world-respecting occlusion.

Unity is preferred over native Android because Skymark's defining surface is a
3D AR scene, the proof needs strong mesh, ray, depth, shader, and diagnostic
rendering, no existing native Android codebase creates a reuse advantage, and
AR Foundation preserves the clearest eventual iOS path. This is not an
accuracy advantage: Unity and native Android depend on the same ARCore
capabilities and environmental coverage on Android.

Native Android remains the first framework fallback if Unity prevents direct
access to a required ARCore capability, introduces unacceptable runtime or
tooling constraints, or ceases to be free for the project's circumstances.
That change would trade shared iOS AR work for tighter Android control and must
be justified by evidence rather than preference alone.

### Spatial capability route

The first proof uses one coherent Google spatial frame:

1. **ARCore Geospatial and VPS** establish an Earth-relative camera pose and
   expose horizontal, vertical, and yaw accuracy estimates.
2. **Streetscape Geometry hit tests**, supported by available local and
   Geospatial Depth, resolve the camera reticle onto actual terrain or building
   geometry. The preview must expose the resolved base and provenance before
   confirmation. No missing hit may become a fixed-distance placement.
3. The selected transform is persisted as a geospatial record and reconstructed
   with the appropriate **Terrain, WGS84, or Rooftop anchor**. The exact record,
   evidence states, and promotion lifecycle belong to
   [Decide the minimum durable Beacon anchor lifecycle](08-decide-the-minimum-anchor-lifecycle.md).
4. **Local Depth, Geospatial Depth, and Streetscape meshes** provide occlusion.
   Missing or unreliable geometry produces a visibly degraded state, not a
   Beacon drawn through the world.
5. Coarse approach or recovery guidance may use lower-confidence location and
   direction evidence only when it is visually distinct from the world-aligned
   Beacon and cannot declare Beacon arrival.

This integrated route is deliberately tested before adding a second VPS or 3D
data provider. It keeps placement, recovery, and occlusion in one coordinate
system so failures can be attributed and measured.

### Free-first dependency rule

Only open-source or otherwise free dependencies may be selected by default.
For this proof:

- Unity Personal is acceptable only while the project satisfies its current
  free-plan eligibility; Unity remains a proprietary dependency.
- AR Foundation and ARCore Extensions supply the application integration.
- ARCore Geospatial, VPS, Streetscape Geometry, and Depth are the initial
  spatial services. Their current documented quotas and terms must be verified
  again when implementation begins.
- Google Photorealistic 3D Tiles, Places, Lightship, Cesium ion, or another
  potentially paid spatial service is not part of the first proof.

If Streetscape Geometry fails because mapped range or coverage is inadequate,
the next comparison starts with legally usable open building, terrain, and
elevation data behind a replaceable target-resolution boundary. If only a paid
source can supply sufficient coverage or capability, it cannot be adopted
without a substantial cost-benefit analysis covering measured gate improvement,
coverage, accuracy, licensing and redistribution rights, expected usage cost,
operational limits, privacy, lock-in, and the value of the capability gained.

The current official terms describe Unity Personal as free below its financial
eligibility threshold and document ARCore Geospatial service quotas rather than
a per-call price on the quota page. These are time-sensitive vendor conditions,
not permanent architectural guarantees. See the [Unity Personal terms](https://unity.com/products/unity-personal)
and [ARCore Geospatial quota documentation](https://developers.google.com/ar/develop/c/geospatial/api-usage-quota).

### Evidence branches and stop conditions

- If direct Streetscape hits cannot resolve eligible 100–200+ m targets, do not
  shorten or hide the range gate. Evaluate compatible free or open geometry
  sources before any paid provider.
- If the selected point cannot be recovered inside the 3 m gate, do not weaken
  Beacon arrival. Investigate near-target visual refinement as a separate,
  measurable layer; do not assume landmark recognition already works.
- If VPS, geometry, or supported-device coverage is too narrow, report the
  unsupported condition honestly. A paid coverage expansion requires the cost
  analysis above.
- If no free route can meet the defining gates and no paid route has a compelling
  measured benefit relative to cost, stop rather than ship false precision.

### PWA and eventual iOS

The existing PWA is superseded as Skymark's primary application. Preserve it as
an explicitly approximate demo and product-reference surface, not as an
authoritative placement client and not yet as a committed companion product.
Assigning it a true companion role would prematurely require shared identity,
synchronization, backend persistence, and two maintained product surfaces.

Android remains the first implementation and validation target. If the Android
proof passes, the eventual iOS route should reuse the Unity scene, product
states, anchor contract, and portable logic through AR Foundation, with the
ARKit provider and ARCore Extensions Geospatial support where available.
Platform-specific permissions, feature availability, and field results remain
separate iOS gates; shared Unity code does not establish capability parity.
