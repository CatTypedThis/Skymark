# Spatial techniques for distant targeting, durable recovery, and occlusion

Research date: 2026-08-27

## Question

Which current spatial techniques and first-party platform capabilities can resolve a camera reticle onto a real-world target tens or hundreds of metres away, persist that target across sessions, guide a returning user to the intended spot, and correctly mask a skyward Beacon behind terrain or structures?

## Executive answer

No single phone sensor or anchor type performs all four jobs. The credible designs are layered:

1. **Global camera pose:** localize the camera in an Earth-fixed frame with VPS plus GNSS and visual-inertial tracking.
2. **Target resolution:** intersect the reticle ray with observed depth or a georeferenced terrain/building model. A bearing plus an arbitrary distance is not target resolution.
3. **Persistence:** save the resolved real-world coordinate, altitude interpretation, provenance, and uncertainty; recreate a runtime anchor in later sessions.
4. **Return guidance:** use coarse geodesic guidance while far away, then gate camera guidance on sufficiently stable global localization and, if necessary, refine against a local visual map near the destination.
5. **Occlusion:** depth-test the Beacon against current camera depth and mapped world geometry. The Beacon must be rendered as world-space geometry so an obstacle can hide its lower pixels while the portion above the obstacle remains visible.

The strongest documented off-the-shelf combination is currently **ARCore Geospatial + Streetscape Geometry + Depth**, with Terrain/WGS84/Rooftop anchors for reconstruction. It is a credible first field-test candidate, not a proven winner:

- ARCore documents typical VPS position accuracy better than 5 m and often around 1 m, with rotation better than 5 degrees under typical covered conditions. These are expectations, not a service-level guarantee. The API's per-pose accuracy values are 68th-percentile confidence radii, so a small displayed value is not proof that the intended spot will be recovered reliably. [ARCore `GeospatialMode`](https://developers.google.com/ar/reference/java/com/google/ar/core/Config.GeospatialMode), [ARCore `GeospatialPose`](https://developers.google.com/ar/reference/java/com/google/ar/core/GeospatialPose)
- Ordinary ARCore depth is most accurate from about 0.5–5 m and typically becomes sparse beyond 20–30 m. **Geospatial Depth** merges mapped terrain and buildings into the depth image out to **65 m** in VPS-supported locations. It is useful for long-range-by-AR standards, but it does not cover a 100–200 m placement requirement by itself. [ARCore Depth overview](https://developers.google.com/ar/develop/depth), [Geospatial Depth](https://developers.google.com/ar/develop/java/depth/geospatial-depth)
- A Streetscape `Frame.hitTest()` can intersect the camera ray with building or terrain polygons directly, and the mesh can be rendered for occlusion. However, Google's public documentation describes geometry in a radius around the device without specifying or guaranteeing that radius. The documented 65 m limit applies to its rasterization into Geospatial Depth, not explicitly to direct Streetscape hit tests. Therefore 100–200 m hit availability and mesh delivery are **open field-test questions**, not capabilities Skymark can plan as settled. [Streetscape Geometry guide](https://developers.google.com/ar/develop/java/geospatial/streetscape-geometry), [`StreetscapeGeometryMode`](https://developers.google.com/ar/reference/java/com/google/ar/core/Config.StreetscapeGeometryMode)
- Streetscape geometry contains terrain and buildings, not a complete live scene. Local depth may mask nearby people, trees, vehicles, and other observed objects; mapped geometry cannot be assumed to contain vegetation, temporary structures, street furniture, or recent changes.

The practical conclusion is to field-test this integrated ARCore route first while keeping an independent terrain/building-model route and a near-destination visual-refinement layer as explicit alternatives. Skymark should not claim “particular intended spot” performance until measured placement-to-return error meets a product gate across multiple sessions, days, devices, and environments.

## The essential distinction: near depth is not distant targeting

| Technique | What the ray intersects | Useful range supported by documentation | Persistent across sessions? | Main limit |
|---|---|---:|---|---|
| Plane / feature-point / instant-placement hit test | Locally inferred features or provisional depth | Nearby scene; no distant metric guarantee | No; produces a session-local anchor | Cannot resolve an arbitrary visible landmark tens or hundreds of metres away |
| Local Depth hit test | Per-frame depth inferred from camera motion and optional hardware depth | Best at 0.5–5 m; typically 20–30 m populated, 65.535 m representable maximum | No | Sparse or inaccurate at distance, requires movement, weak on featureless surfaces |
| Geospatial Depth hit test | Local observations merged with mapped terrain/buildings | Mapped contribution out to 65 m | The hit can be converted to a stored geospatial coordinate | Requires VPS and Streetscape support; no contribution beyond 65 m |
| Streetscape Geometry hit test | A camera ray against polygon meshes derived from Street View | Public docs specify only a surrounding radius, not a numeric guarantee | The hit pose can be converted and stored | Coverage, delivery radius, LOD, freshness, and target type determine success |
| Ray against an independent DEM/DSM/3D model | A camera ray against app-supplied terrain/building geometry | Potentially hundreds of metres or more, subject to tile/data coverage | Yes, if coordinate and datum are stored | Dataset alignment, licensing, bandwidth, and missing/dated geometry become Skymark's responsibility |
| Bearing plus fixed distance | Nothing in the world | Arbitrary | A coordinate can be stored | It guesses range and therefore does not select the apparent target |

ARCore's general hit-test documentation defines a hit test as a ray from the camera against estimated real-world geometry and distinguishes Depth, Plane, Feature Point, and Instant Placement results. None of those local result types alone establishes a durable Earth coordinate. [ARCore hit tests](https://developers.google.com/ar/develop/hit-test)

## What an ARCore-based end-to-end pipeline can actually do

### 1. Resolve the reticle

With Geospatial and Streetscape Geometry enabled, `Frame.hitTest()` can return a hit whose trackable is a `StreetscapeGeometry`; Google explicitly demonstrates a centre-of-viewport hit against a building polygon. The returned pose is in the current AR world frame. `Earth.getGeospatialPose(pose)` can convert such a pose into latitude, longitude, WGS84 altitude, and Earth-relative orientation. [Google Streetscape/Rooftop codelab](https://developers.google.com/codelabs/arcore-streetscape-geometry-rooftop-anchors), [`Earth` API](https://developers.google.com/ar/reference/java/com/google/ar/core/Earth)

This supports two materially different paths:

- **Near to medium distance:** prefer a Depth hit when it has valid confidence. With Geospatial Depth active, the depth image contains locally observed objects plus mapped terrain/buildings up to 65 m.
- **Beyond Geospatial Depth:** attempt a direct Streetscape Geometry hit. This is not the same as reading a 65 m depth pixel. It may reach a mesh farther away if ARCore has delivered that mesh, but neither the geometry radius nor hit availability at 100–200 m is promised publicly.

If neither path yields an eligible surface, the correct behavior is “target cannot be resolved from here,” not silent fixed-distance placement. A secondary technique could ask the user to change viewpoint, use an app-licensed terrain/building model, or confirm the point from a second position.

The product also needs a surface rule. A hit on a hillside naturally identifies terrain. A hit halfway up a building façade identifies a 3D façade point, while a navigation Beacon may need its base at the corresponding entrance/ground position. Preserve both the raw surface hit and the derived Beacon base instead of discarding that distinction in the anchor schema.

### 2. Persist the result

An ARCore `Anchor` is a runtime tracking object, not a durable application record. Geospatial persistence is achieved by saving enough information to recreate the anchor:

- latitude and longitude;
- altitude representation and value: WGS84 altitude, height above terrain, or height above rooftop;
- raw hit pose converted to a geospatial pose;
- selected/derived base coordinate and surface type;
- creation-time horizontal, vertical, and yaw accuracy;
- hit provenance: local Depth, Geospatial Depth, Streetscape building/terrain and mesh quality, or fallback dataset;
- optional target image crop and user label for later confirmation.

Google's own Unity Geospatial sample labels a local `PlayerPrefs` record as `PersistentGeospatialAnchors` and reconstructs saved anchors. This is evidence for the persistence pattern, not a claim that ARCore stores the application record automatically. [Official ARCore Extensions sample](https://github.com/google-ar/arcore-unity-extensions/blob/main/Samples~/Geospatial/Scripts/GeospatialController.cs)

For a ground Beacon, a Terrain anchor avoids manually reconciling GPS/WGS84 altitude with ground elevation. For a rooftop target, a Rooftop anchor uses Google's building height and falls back to terrain when no building is known. For a façade point or other non-ground height, a WGS84 anchor preserves explicit altitude but inherits vertical-position and datum error. Google recommends Terrain or Rooftop anchors over WGS84 where their semantics fit. Terrain and Rooftop anchors are server-resolved and can return unsupported-location, authorization, or internal errors. [Geospatial anchor types](https://developers.google.com/ar/develop/java/geospatial/anchors), [`TerrainAnchorState`](https://developers.google.com/ar/reference/java/com/google/ar/core/Anchor.TerrainAnchorState)

Cloud Anchors are a different persistence mechanism. They build a local 3D feature map around an anchor and require the user to map the environment from multiple positions; resolving later requires looking at the same physical environment. Google describes them as best for room-scale experiences, with a maximum 365-day TTL under keyless authorization. They therefore cannot create an arbitrary distant target that the user has never physically mapped, but they could become a later **near-destination refinement layer** after the user first visits the spot. [Cloud Anchors overview](https://developers.google.com/ar/develop/cloud-anchors), [Cloud Anchors developer guide](https://developers.google.com/ar/develop/unity-arf/cloud-anchors/developer-guide)

### 3. Guide a return

A credible return flow has accuracy phases:

1. **Far approach:** use the stored coordinate and current coarse location for distance/bearing and route-independent directional guidance. Do not imply that a screen-aligned Beacon is accurate while Earth tracking is unavailable or uncertain.
2. **Geospatial acquisition:** wait for `Earth` to be tracking and for horizontal/vertical/yaw accuracy to remain below tested thresholds for a stabilization window. ARCore exposes these values precisely so applications can gate behavior. [Obtaining camera Geospatial pose](https://developers.google.com/ar/develop/java/geospatial/obtain-device-pose)
3. **World-space guidance:** resolve the stored Terrain/WGS84/Rooftop anchor and render the Beacon in the Earth-aligned AR frame.
4. **Final approach:** evaluate repeatability, not only the reported confidence number. Where the product gate demands more than Geospatial localization delivers, use a target photograph/visual confirmation or a local visual anchor created after physically visiting the target.
5. **Arrival:** declare arrival from sustained spatial and visual evidence, not a single GPS radius crossing.

VPS availability can be checked for a coordinate before entering AR, but `AVAILABLE` is a coverage indication, not a guarantee that the current camera view, lighting, network, or unchanged scene will localize. ARCore can operate without VPS using GNSS in open-sky areas, but then the accuracy ceiling and yaw stability need separate treatment. [VPS availability](https://developers.google.com/ar/develop/java/geospatial/check-vps-availability)

An independent 2024 field study across urban, suburban, park, forest, indoor, daytime, and nighttime settings found substantial differences between ARCore's reported precision and measured precision, with lighting and Street View availability/freshness affecting results. Its ground-truth method was limited, so it is cautionary evidence rather than a replacement for Skymark's own test campaign. [Hakamäki, *Assessing Localization Accuracy of Google Geospatial API*](https://trepo.tuni.fi/bitstream/handle/10024/157627/Hakam%C3%A4kiSaku.pdf?isAllowed=y&sequence=2)

A separate small construction-oriented experiment reported sub-metre Geospatial results at its tested points, while noting stronger precision in feature-rich built environments than open areas. The sample was too small and task-specific to support a general product promise, but it reinforces that environment matters and that good outcomes are possible. [Stehlin et al., *Geospatial Positioning Using a Smartphone and the MS HoloLens*](https://openaccess-api.cms-conferences.org/articles/download/978-1-964867-34-2_17)

### 4. Occlude a skyward Beacon correctly

The correct rendering model is per-pixel depth testing:

- write local/Geospatial depth or explicit world meshes into the depth buffer;
- render the Beacon as a continuous or segmented world-space column;
- allow the lower pixels to fail the depth test while pixels above the obstacle pass;
- if every world-space portion is hidden, switch to a clearly distinct directional cue rather than drawing the Beacon through the obstacle.

The mapped and observed layers are complementary:

- **Local Depth** can capture currently visible people, trees, vehicles, and small structures, but is strongest nearby and needs device/camera movement.
- **Geospatial Depth** supplies terrain and building depth rapidly out to 65 m in VPS/Streetscape-supported locations. A nearby building 30 m away can therefore occlude a Beacon whose base is 200 m away; the occluder, not the Beacon, determines the required depth range.
- **Explicit Streetscape meshes** are documented for occlusion and rendering. If a mesh is delivered beyond 65 m, rendering it directly to depth may cover farther obstacles than the raster Geospatial Depth output. That is a reasonable implementation inference, but the available radius must be measured.
- **Terrain/building data outside ARCore** can cover distant ridgelines and structures if it is legally usable, sufficiently detailed, and accurately aligned. It will still miss live/dynamic obstacles unless combined with local depth.

Streetscape building quality is coarse by design. LOD 1 is an extruded footprint with a single flat top and potentially inaccurate building height. LOD 2 follows simple roof shapes with a rough height map, while chimneys and vents may protrude outside the mesh. It cannot promise pixel-perfect silhouettes. [Streetscape geometry quality](https://developers.google.com/ar/reference/java/com/google/ar/core/StreetscapeGeometry.Quality)

ARCore also recommends keeping rendered objects within 8 m of their anchor to avoid apparent rotational movement as world-space estimates update. A very tall Beacon should not be one huge child transform of a base anchor without validation; segmenting the column among nearby anchors or recomputing Earth-relative segment poses is safer. [ARCore anchor guidance](https://developers.google.com/ar/develop/anchors)

## Accuracy limits that become severe at distance

### Angular error grows into metres

For a target at range `R`, an angular error `θ` produces approximately `R × tan(θ)` lateral miss before adding position, mesh, and target-selection error.

| Range | 0.5° | 1° | 5° |
|---:|---:|---:|---:|
| 25 m | 0.22 m | 0.44 m | 2.19 m |
| 65 m | 0.57 m | 1.13 m | 5.69 m |
| 100 m | 0.87 m | 1.75 m | 8.75 m |
| 200 m | 1.75 m | 3.49 m | 17.50 m |

This geometric calculation explains why “GPS plus compass plus range” is not enough. ARCore's typical VPS rotation statement of better than 5 degrees may make an Earth-frame marker look directionally plausible yet still be many metres away from a 100–200 m reticle target. A ray hit against a co-registered Streetscape model may cancel some shared map-frame bias, but Google does not guarantee that cancellation; it must be measured as placement-to-return repeatability.

### Shallow terrain rays amplify vertical error

When the reticle is close to the horizon, a small camera-height, pitch, or terrain-height error can move a ray/terrain intersection a long horizontal distance. As an order-of-magnitude example, a 2 m vertical error at a 2-degree depression angle corresponds to roughly 57 m of range uncertainty (`2 / tan(2°)`). DEM intersection is therefore much more credible for a steeply viewed hillside than for apparently flat distant ground.

Google's Elevation API returns an elevation and, when known, a `resolution` equal to the maximum distance between source data points used for interpolation; batch/path requests can be coarser. It is terrain elevation, not a building/vegetation surface model, and its vertical datum is local mean sea level rather than ARCore's WGS84 ellipsoid. Any hybrid must perform explicit datum conversion and propagate resolution into target uncertainty. [Elevation API responses](https://developers.google.com/maps/documentation/elevation/requests-elevation)

### A maximum encoded range is not an accuracy promise

ARCore depth can encode values through 65.535 m, but Google says the most accurate depth is at approximately 0.5–5 m and featureless surfaces are imprecise. Geospatial Depth makes mapped values dense to 65 m; it does not turn all 65 m values into centimetre-accurate measurements. A placement gate must inspect hit provenance and distance rather than treating all depth pixels equally. [ARCore Depth](https://developers.google.com/ar/develop/depth)

## Credible technique combinations

| Combination | Distant reticle | Persistence / return | Occlusion | Assessment |
|---|---|---|---|---|
| **A. ARCore Geospatial + Geospatial Depth + Streetscape + Terrain/WGS84 anchors** | Documented through 65 m for mapped depth; direct Streetscape hit may extend farther | Store geospatial record and recreate anchor; VPS/GNSS localizes return | Local scene plus mapped terrain/buildings to 65 m | Best integrated first candidate; still needs 100–200 m geometry and repeatability tests |
| **B. A plus explicit Streetscape mesh raycast/rendering** | Potentially beyond 65 m when required meshes are delivered | Same as A | Explicit mesh depth can mask mapped obstacles; range not documented | High-value experiment, not yet a planning assumption |
| **C. Geospatial pose + independently licensed terrain/building mesh** | Hundreds of metres are technically possible | Store coordinate in app's own Earth model; use VPS/GNSS for return | Can mask distant mapped terrain/buildings; local depth handles live objects | Credible fallback, but datum/alignment, tile streaming, coverage, freshness, licensing, and GPU cost move into Skymark |
| **D. Geospatial approach + Cloud Anchor or Lightship VPS near target after a physical visit** | Does not solve arbitrary first-time remote placement | Can improve repeatability around a mapped site | Local/site mesh and depth can improve final occlusion | Optional final-approach refinement, not the core distant-placement method |
| **E. Two-view user triangulation using two reticle rays** | Geometry-independent in principle | Store triangulated coordinate | Needs another geometry source for occlusion | Useful fallback experiment; requires movement/baseline and becomes unstable when rays are nearly parallel |
| **F. GNSS + magnetometer/IMU + fixed range** | No real surface intersection | Stores a guessed coordinate | No world geometry | Reject for the defining journey |

### Independent 3D tiles are not automatically usable as a targeting database

Google Photorealistic 3D Tiles are an OGC 3D Tiles textured mesh and can be rendered through Cesium/other compatible renderers. Technically such a world model suggests camera-ray intersection and distant depth rendering. However, current Map Tiles policies describe the product as a visualization service and prohibit non-visual uses including machine interpretation, object identification, geodata extraction, and offline use; they also require live attribution and restrict caching. Skymark should not assume that deriving persistent coordinates by raycasting those tiles is permitted without a provider-specific legal/product decision. [Map Tiles overview](https://developers.google.com/maps/documentation/tile/overview), [Map Tiles policies](https://developers.google.com/maps/documentation/tile/policies), [renderer guidance](https://developers.google.com/maps/documentation/tile/use-renderer)

Other providers or open datasets may license runtime geometric queries, but their coverage, LOD, coordinate frame, update cadence, attribution, cost, and mobile streaming behavior need separate provider research. A terrain-only DEM is simpler and more widely available but cannot identify a building façade, entrance, tree, or other landmark surface.

### Lightship and other local VPS systems solve a narrower problem

Niantic Lightship VPS documents centimetre-level pose claims and persistent anchors relative to VPS-activated locations, with downloadable location meshes. Its map is built from submitted scans, users must point the camera at the mapped physical location to localize, and public/private coverage is location-specific. That makes it credible for a pre-mapped destination or a refinement map created after visiting, not arbitrary distant placement anywhere the user points. Its depth/meshing can provide local occlusion, but no published range in the cited overview establishes hundreds-of-metres targeting. [Lightship VPS](https://lightship.dev/docs/ardk/3.11/features/lightship_vps/), [Lightship mesh download](https://lightship.dev/docs/ardk/how-to/vps/mesh_download/), [Lightship occlusion](https://lightship.dev/docs/ardk/3.14/features/occlusion/)

### Eventual iOS portability is possible but not capability-equivalent

Apple's `ARGeoTrackingConfiguration` provides Earth-located anchors using GPS, compass, world tracking, and downloaded localization imagery, but only outdoors in supported geographic areas. Apple's imagery is principally from public streets and car-accessible routes and excludes many gated or pedestrian-only areas. Apple exposes low/medium/high accuracy states rather than ARCore's numeric confidence values and advises apps needing precise surface placement to wait for medium or high accuracy. [Apple geo tracking](https://developer.apple.com/documentation/arkit/ARGeoTrackingConfiguration), [Apple geo-tracking accuracy](https://developer.apple.com/documentation/arkit/argeotrackingstatus/accuracy-swift.enum)

Apple's Scene Depth requires a LiDAR-capable device, and the cited APIs do not expose an ARCore Streetscape-equivalent global terrain/building mesh for arbitrary ray hits and occlusion. An AR Foundation architecture can share product logic and rendering, but Skymark should treat distant target resolution and mapped occlusion as provider adapters, not assume feature parity. [Apple Scene Depth](https://developer.apple.com/documentation/arkit/arconfiguration/framesemantics-swift.struct/scenedepth)

## Coverage, sensors, services, and failure modes

| Dependency | Required or useful | Failure modes that must be designed visibly |
|---|---|---|
| Rear camera + IMU / ARCore VIO | Required | Fast motion, blur, low light, textureless/repetitive surfaces, tracking pause or jumps |
| Precise location | Required by ARCore Geospatial; coarse permission is insufficient | Permission denied/approximate only, GNSS multipath, urban canyon, poor sky view |
| Network + ARCore cloud authorization | Required for VPS and server-resolved Terrain/Rooftop anchors | Offline, timeout, invalid key/OAuth, service/internal error, resource exhaustion |
| VPS coverage and recognizable current view | Required for best pose and Geospatial Depth | No Street View coverage, stale/changed scene, night/weather/season difference, camera not aimed at persistent features |
| Depth support | Required for the integrated local-depth route; hardware ToF is not required | Unsupported device, sparse/low-confidence depth, featureless or reflective surfaces |
| Streetscape geometry | Required for mapped distant surfaces/occlusion in candidate A/B | No mesh returned, limited surrounding radius, LOD 1 height errors, missing small/dynamic/vegetated obstacles |
| App persistence | Required | Deleted local data, schema/version changes, coordinate/datum mistake; cross-device sync is a separate product decision |

Not all ARCore devices support Geospatial mode, and Depth support is also device-dependent. ARCore requires camera, internet, and precise-location permission plus a user-facing device-data consent prompt. The service collects precise location and temporarily processes video for Geospatial functionality; this must be reflected in privacy design. [Enable Geospatial API](https://developers.google.com/ar/develop/java/geospatial/enable), [ARCore privacy disclosures](https://developers.google.com/ar/develop/privacy-nutrition-label)

Current Geospatial service quota is 1,000 sessions started per minute or 100,000 requests per minute per project; excess can produce resource-exhausted errors. This is unlikely to constrain a field prototype but is an operational dependency. [Geospatial API quota](https://developers.google.com/ar/develop/java/geospatial/api-usage-quota)

## What must be measured before choosing a route

The next prototype should be an instrumented feasibility harness, not a polished product surface. It should record raw evidence for every placement and return:

1. **Geometry delivery and targeting range:** centre-reticle hit rate, hit provenance, mesh type/LOD, and target-coordinate repeatability at 25, 50, 65, 100, and 200 m. Test urban façades, open ground, hillsides, and rural/trail areas, with and without VPS.
2. **Placement-to-return spot error:** compare the selected physical spot with the recovered Beacon base across independent sessions, different approach directions, different days, and at least two representative Android devices. Report median, 90th/95th percentile, and worst-case error; do not substitute SDK-reported confidence.
3. **Localization convergence and integrity:** time to stable Earth tracking; reported horizontal/vertical/yaw accuracy; pose jumps after initial display; false confidence; and recovery after tracking loss.
4. **Occlusion correctness:** test a far Beacon behind a building, terrain ridge, tree/vegetation, and moving obstacle. Score lower-column masking, skyward visibility, edge error, flicker, and false occlusion. Separate obstacles within 65 m from those beyond 65 m.
5. **Anchor reconstruction:** recreate Terrain, WGS84, and Rooftop records after app restart; measure systematic vertical and horizontal shifts and unsupported-location rates.
6. **Fallback honesty:** verify that absent geometry, low localization, offline operation, and denied precise location never degrade into a falsely precise fixed-distance Beacon.

Two implementation questions deserve explicit falsification tests:

- **Does direct Streetscape hit testing reliably return eligible 100–200 m surfaces even though Geospatial Depth stops at 65 m?** If not, candidate A cannot meet the agreed range without an independent model or interaction change.
- **Does placement and return in the same VPS/Streetscape frame cancel enough shared map error to identify the same human-recognizable spot?** If not, Geospatial anchoring needs near-target visual refinement or a looser product promise.

## Planning conclusion

The evidence supports **ARCore Geospatial + Streetscape Geometry + Depth as the front-runner to test**, because it is the only evaluated current stack that natively joins Earth localization, camera hit tests against terrain/buildings, re-creatable geospatial anchors, and mapped-plus-observed occlusion. The evidence does **not** yet support selecting it as the final route or claiming that it meets hundreds-of-metres placement and particular-spot recovery.

The decision should remain conditional:

- select the integrated ARCore route if direct Streetscape hits and repeat returns pass the 100–200 m and intended-spot gates in representative environments;
- add a legally usable independent terrain/building model if Streetscape range/coverage fails but the model can meet alignment and mobile-performance gates;
- add local visual anchoring only as a final-approach refinement after a physical visit or for pre-mapped destinations;
- reject bare GNSS/heading and silent fixed-distance fallback for the defining experience;
- keep a visibly approximate/directional mode for unsupported conditions instead of presenting uncertain data as a world-locked Beacon.

This conclusion also explains why field evidence is indispensable: provider-reported pose confidence, maximum depth encoding, and “VPS available” each describe only one component of the error chain. Skymark's product metric is the user's end-to-end ability to select a visible spot and identify that same spot later.
