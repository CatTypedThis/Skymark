# Platform ceiling for accurate camera-placed Beacons

Research date: 2026-08-27
Scope: installable web/PWA, native Android with ARCore, Unity with AR Foundation and ARCore Extensions, and directly relevant alternatives
Evidence rule: factual claims below cite current first-party specifications, platform documentation, or platform source. Conclusions explicitly marked **Inference** are deductions from those facts and Skymark's agreed product gates.

## Executive conclusion

An installable web application cannot currently provide Skymark's defining experience as a dependable product contract. Installing the existing web app does not supply a missing Earth-relative camera pose, ARCore Geospatial anchors, Streetscape Geometry, or Chrome persistent anchors. Chrome on supported Android devices can give WebXR pages local six-degree-of-freedom tracking, surface hit-tests, session anchors, and depth. That is enough for near-range AR inside one session, but not enough to resolve an arbitrary reticle onto a target tens or hundreds of metres away, store it in a durable Earth-relative frame, return later, and recover it accurately with building/terrain occlusion.

This is not a claim that JavaScript or WebGL are intrinsically incapable. It is an API-exposure and implementation ceiling in the mobile browsers that can run the app today. A bespoke browser or native bridge could expose more capability, but then the defining experience would no longer be delivered by a standalone PWA.

Native Android ARCore and Unity AR Foundation plus ARCore Extensions are both credible routes to a proof. They expose the missing family of capabilities: an Earth-relative camera pose with accuracy estimates, geospatial anchors, Streetscape Geometry meshes and raycasts, and geospatial depth. Neither route proves the complete vision by documentation alone. ARCore's ordinary depth is most accurate at roughly 0.5–5 m; its geospatial depth is capped at 65.535 m and depends on VPS plus Streetscape Geometry; Streetscape meshes describe buildings and terrain, not every tree, vehicle, entrance detail, or arbitrary visible object; and Google's typical VPS claim is about 5 m positional and 5° rotational accuracy. The intended-spot and 100 m placement requirements therefore remain field-test gates, not guaranteed SDK properties.

For the first Android proof, the strongest default is **Unity AR Foundation with ARCore Extensions**, because Google exposes Geospatial anchors and Streetscape Geometry through that stack on both Android and iOS, while Unity supplies a capable 3D/shader pipeline for the Beacon column and occlusion. **Native Android (Kotlin/Java plus ARCore and a rendering layer)** is equally capable at the ARCore API level and is preferable if minimal runtime overhead, Android platform integration, direct access to newly shipped ARCore features, or avoiding Unity is more important than sharing the AR scene implementation with iOS. This is a framework tradeoff, not an accuracy tradeoff: both depend on the same ARCore Geospatial service and environmental coverage on Android.

The PWA should therefore remain only as a companion, onboarding/list-management surface, or explicitly approximate demo unless a future browser implementation passes all field gates. A hybrid app may reuse web UI, but the camera experience would need a native AR surface and would not establish that the PWA itself has met the requirement.

## What installation changes—and what it does not

An installed PWA is still a web origin executing APIs exposed by its browser engine. Installation improves launch, display, caching, and integration; it does not grant access to arbitrary native SDKs. The relevant question is therefore not whether the site is installable, but whether shipping browser APIs expose every spatial primitive Skymark needs.

On Android, Chrome's WebXR implementation uses ARCore and currently implements WebXR augmented reality, hit-test, anchors, depth sensing, lighting, and plane detection. Google's own comparison warns that not all ARCore features are available through WebXR; Chromium's current WebXR module list contains no Geospatial or Streetscape Geometry module. [Google: WebXR compared with ARCore](https://developers.google.com/ar/develop/webxr/arcore-comparison) [Chromium WebXR module source](https://chromium.googlesource.com/chromium/src/+/HEAD/third_party/blink/renderer/modules/xr/)

On iPhone, the portability situation is worse. WebKit states that WebXR first shipped in Safari for **visionOS**, and its current WebXR announcements remain specific to visionOS rather than iOS. A PWA cannot use immersive mobile WebXR as a common Android/iPhone foundation. [WebKit: Safari 26.2 WebXR support](https://webkit.org/blog/17640/webkit-features-for-safari-26-2/)

## Requirement-by-requirement web assessment

| Product gate | What the web exposes now | Result |
| --- | --- | --- |
| Reticle selects a visible real-world surface/landmark | Chrome WebXR hit-test can intersect geometry known to the local XR runtime. WebXR depth exposes a per-frame depth buffer when the runtime supports it. Neither WebXR nor ordinary browser sensors expose ARCore Streetscape Geometry or an Earth-relative scene mesh. | **Partial only.** Credible for locally observed surfaces, not a dependable tens-to-hundreds-of-metres contract. |
| Store the selected point durably | Web Geolocation supplies device latitude/longitude and an accuracy radius, not the geographic coordinate hit by the camera ray. WebXR local coordinates are initialized near the viewer and are not Earth coordinates. | **Fails as a general web primitive.** The app cannot robustly convert an arbitrary XR hit into a globally recoverable point without another geospatial resolver. |
| Leave, return, and recover the same spot | The WebXR Anchors draft defines persistent handles, but Chrome's current compatibility data marks `requestPersistentHandle()` unsupported. Chrome's shipped anchors stabilize content within the runtime's tracked space; they are not a shipped cross-session geospatial persistence system. | **Fails on the target browser.** Draft specification text is not an implemented product dependency. |
| Stable world-space camera rendering while moving | Chrome WebXR supplies tracked viewer poses and local anchors and is materially better than GPS/compass DOM overlay math within an active session. However, a `local` reference-space origin is near the viewer at creation and is not an Earth-fixed frame. | **Passes locally, fails across return sessions and long-range Earth navigation.** |
| Building/terrain/obstacle occlusion | WebXR Depth Sensing supports manual occlusion shaders using depth understood by the runtime. The AR compositor does not automatically occlude against real geometry, and the WebXR AR specification does not grant camera geometry or intrinsics merely because the session is immersive. Chrome does not expose ARCore Geospatial Depth or Streetscape Geometry to the page. | **Partial only.** Nearby observed geometry may occlude; durable building-scale and terrain occlusion is not available as a web contract. |
| Eventual Android and iOS | Chrome Android has immersive AR WebXR. Safari's announced WebXR support is on visionOS, not iPhone. | **Fails the eventual-phone-portability gate.** |

### Supporting facts

- A WebXR `local` reference space initializes its origin near the viewer; it is not specified as a latitude/longitude/altitude frame. The same spatial-tracking guidance identifies `unbounded` spaces as suitable for large movement but also allows tracking recovery into an unrelated map fragment. [WebXR spatial tracking explainer](https://immersive-web.github.io/webxr/spatial-tracking-explainer.html)
- The Geolocation specification gives the hosting device's WGS84 position and a 95%-confidence accuracy radius, explicitly provides no guarantee that it is the device's actual location, and does not describe a camera pose or target-ray intersection. [W3C Geolocation](https://www.w3.org/TR/geolocation/)
- Device Orientation can expose an Earth-relative magnetometer-derived orientation, but its source is deliberately abstract and `deviceorientationabsolute` has limited implementation experience. It is not visual localization and provides no position correction against mapped imagery. [W3C Device Orientation and Motion](https://w3c.github.io/deviceorientation/)
- WebXR depth is optional, may return invalid values, and exposes only geometry understood by the native runtime. It provides a useful occlusion input, not a geospatial database. [WebXR Depth Sensing Module](https://immersive-web.github.io/depth-sensing/)
- The WebXR AR module says the compositor must not perform real-world depth occlusion itself and does not automatically grant camera intrinsics, media streams, or real-world geometry. [WebXR Augmented Reality Module](https://immersive-web.github.io/webxr-ar-module/)
- The current WebXR Anchors editor's draft includes origin-scoped persistent handles, but permits the user agent to delete stored entries. More decisively for Skymark, Chromium's current browser-compatibility source records basic Chrome anchors from version 85 while recording `requestPersistentHandle` as unsupported in Chrome/Chrome Android. [WebXR Anchors draft](https://immersive-web.github.io/anchors/) [Chromium-hosted compatibility data](https://chromium.googlesource.com/external/github.com/mdn/browser-compat-data/+/HEAD/api/XRAnchor.json)

### Web verdict

**Inference:** A PWA can produce a materially better *near-range, current-session* AR demo than Skymark's present GPS/compass overlay, but it cannot satisfy the defining round trip. Combining WebXR local tracking with DOM Geolocation and absolute orientation would recreate a more sophisticated sensor fusion approximation, not a supported geospatial localization system. It would remain vulnerable to position and yaw error, would not create a reliable world coordinate for the camera target, and would not unlock mapped building/terrain geometry.

The PWA should be reconsidered as the primary camera platform only if a shipping Android browser exposes all of the following together: Earth-relative visual localization with accuracy estimates; raycasts into suitable long-range terrain/building geometry; durable cross-session anchors; per-frame camera transforms in that same Earth frame; and occlusion depth/meshes. No current standard/browser combination documented above does so.

## Credible Android-capable routes

### 1. Native Android with ARCore

**Facts**

- ARCore Geospatial provides a camera pose expressed as latitude, longitude, altitude, and Earth-relative orientation, plus horizontal, vertical, and yaw accuracy estimates. The accuracy numbers are confidence estimates rather than guarantees. [ARCore `GeospatialPose`](https://developers.google.com/ar/reference/java/com/google/ar/core/GeospatialPose)
- Google's setup documentation says typical VPS conditions can provide approximately 5 m positional accuracy and 5° rotational accuracy; the API can fall back to GPS where VPS is unavailable. [Enable Geospatial API on Android](https://developers.google.com/ar/develop/java/geospatial/enable)
- Geospatial anchors support WGS84, Terrain, and Rooftop placement. Coordinates can be stored in application data and resolved again; Terrain and Rooftop altitude are server-resolved. [Geospatial anchors](https://developers.google.com/ar/develop/java/geospatial/anchors)
- Streetscape Geometry supplies polygon meshes for terrain and buildings derived from Google imagery. Native Android can hit-test those meshes, attach an anchor to a hit, and use the mesh for rendering or occlusion. Mesh quality may be LOD1 (extruded footprint; height may be inaccurate) or LOD2 (closer roof/wall shape but still omitting small features). [Streetscape Geometry on Android](https://developers.google.com/ar/develop/java/geospatial/streetscape-geometry)
- Ordinary ARCore depth is most accurate at about 0.5–5 m. Depth from motion can represent values up to 65.535 m, but ordinary observations are typically 20–30 m and become sparser/less accurate with distance. Geospatial Depth uses VPS and Streetscape data to produce dense building/terrain depth out to the same 65.535 m maximum. [ARCore Depth](https://developers.google.com/ar/develop/depth) [Geospatial Depth](https://developers.google.com/ar/develop/c/depth/geospatial-depth)
- Depth and Geospatial support vary by device and place and must be checked at runtime. VPS availability itself can be queried for a coordinate. [Check VPS availability](https://developers.google.com/ar/develop/c/geospatial/check-vps-availability)

**Inference**

Native ARCore is the most direct Android route and removes every *API category* missing from the PWA. A likely placement pipeline is: localize Earth; obtain a calibrated camera ray from the reticle; raycast first against Streetscape Geometry and depth; convert the hit pose to a geospatial transform; save coordinate, altitude mode, orientation, provider/mesh provenance, and measured accuracy; recreate a geospatial anchor on return; render the column in AR world space; depth-test it against local depth plus Streetscape meshes.

That pipeline is credible for mapped buildings and terrain. It is not yet credible for every target in the product language. At more than 65.535 m, depth cannot resolve the point. Streetscape raycast documentation does not promise a minimum loaded radius or a 100 m hit. Cars, trees, vegetation, small street furniture, and precise entrance details are not guaranteed Streetscape geometry. A saved anchor may recover within Google's reported multi-metre uncertainty yet still miss the “particular intended spot” bar. Those are reasons to prototype and measure, not reasons to claim ARCore has already solved the journey.

### 2. Unity AR Foundation with ARCore Extensions

**Facts**

- AR Foundation is a cross-platform interface; ARCore and ARKit provider plug-ins implement its platform features. Google describes it as supporting Android and iOS builds from one Unity project. [AR Foundation setup](https://developers.google.com/ar/develop/unity-arf/getting-started-ar-foundation)
- ARCore Extensions expose the Geospatial API, Geospatial anchors, Streetscape Geometry manager, geometry raycasts, and Geospatial Depth through Unity. [Unity Geospatial developer guide](https://developers.google.com/ar/develop/unity-arf/geospatial/developer-guide) [Unity Streetscape Geometry](https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry)
- The same ARCore Extensions Geospatial service can be enabled for an iOS Unity build, and Google requires runtime checks because not all devices support the feature. [Enable Unity Geospatial on iOS](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-ios)
- Unity's platform abstraction does not erase provider differences; the ARCore and ARKit plug-ins remain distinct implementations and optional support must be checked. [Unity AR Foundation platform support](https://docs.unity.cn/Packages/com.unity.xr.arfoundation%405.0/manual/index.html)

**Inference**

Unity has essentially the same Android positioning ceiling as native ARCore because ARCore Extensions provide the relevant Google capabilities. Its advantage is product fit: Skymark needs a tall rendered world object, controlled depth-writing occluders, transitions between directional guidance and world-space display, debugging views for meshes/rays/accuracy, and eventual iOS. Unity makes those scene/render tasks and shared Android/iOS implementation easier.

Its costs are a larger engine/toolchain, C# and Unity project ownership, provider-version coordination, and the possibility that a newly released ARCore feature reaches native Android before the Unity wrapper. If Skymark's non-AR interface remains substantial, a Unity-only app may also be less natural than a native application hosting an AR scene. These are engineering and maintenance tradeoffs; they do not change VPS coverage or raw geospatial accuracy.

### 3. Niantic Spatial / Lightship on Unity

**Facts**

- Niantic's Location AR can persist content at VPS-enabled Public or Private Locations, provides downloadable location meshes, and supports runtime discovery of covered locations. [Niantic VPS](https://lightship.dev/docs/ardk/3.11/features/lightship_vps/)
- Niantic meshing and occlusion work through AR Foundation on Android and iOS, including devices without LiDAR. [Niantic meshing](https://lightship.dev/docs/ardk/3.9/features/meshing/) [Niantic real-world occlusion](https://lightship.dev/docs/ardk/3.4/how-to/ar/setup_real_world_occlusion/)
- Public-location meshes can be downloaded and used for collision or rendering, but availability varies by location and some meshes are large. [Niantic mesh downloading](https://lightship.dev/docs/ardk/how-to/vps/mesh_download/)

**Inference**

Lightship is a credible fallback or comparison spike if Google's coverage/geometry fails at intended test sites, especially when Skymark can nominate or scan controlled locations. It is not a stronger default for the agreed arbitrary-visible-outdoor journey: its persistence model is centered on VPS-activated locations and downloaded location meshes, not globally available camera-target selection. It also keeps Skymark in Unity and adds another cloud/provider dependency. Test it only if field-site coverage evidence justifies the added dependency.

### Not recommended as the first proof

- **Cloud Anchors alone:** ARCore documents them as persistent, cross-platform, and best for room-scale experiences. Hosting uploads visual observations around an anchor. They are useful for later close-range refinement after a place has been observed, but do not solve selecting an unvisited point 100 m away through the camera. [ARCore Cloud Anchors](https://developers.google.com/ar/develop/cloud-anchors)
- **Apple ARKit as the first stack:** ARKit's `ARGeoAnchor` and scene reconstruction are relevant to a later native-iOS route, but they cannot build the requested Android-first proof. Apple also limits geotracking to regions with localization imagery, and high-fidelity scene reconstruction/occlusion depends on suitable hardware and locally observed geometry. [Apple geotracking](https://developer.apple.com/documentation/arkit/tracking-geographic-locations-in-ar) [Apple reconstructed-scene occlusion](https://developer.apple.com/documentation/arkit/visualizing-and-interacting-with-a-reconstructed-scene)
- **A WebView/Capacitor/React Native shell without a native AR view:** wrapping the PWA does not expose the missing ARCore scene and geospatial APIs. A custom native module plus native/Unity AR renderer could work, but it is a hybrid-native solution and should be evaluated on that basis.

## Eventual-iOS tradeoffs

| Route | iOS path | Meaningful tradeoff |
| --- | --- | --- |
| Native Android ARCore | Build a separate Swift/RealityKit or Objective-C ARCore Geospatial camera implementation; share only data contracts, backend, math, and product rules. | Maximum Android control; most duplicated AR UI/rendering work. Google's ARCore Geospatial SDK and Streetscape Geometry do exist on iOS, so provider semantics can remain similar. |
| Unity + AR Foundation + ARCore Extensions | Build Android with ARCore provider and iOS with ARKit provider plus ARCore Extensions Geospatial support from a shared scene/codebase. | Strongest code portability, but still requires platform-specific permissions, runtime feature checks, device testing, and occasional provider-specific paths. |
| Niantic Lightship + Unity | One Unity scene and Niantic's Android/iOS meshing/VPS abstraction. | Cross-platform but coverage is location-centric and provider lock-in broadens; does not remove the need to field-test each site. |
| PWA | No equivalent iPhone immersive AR route documented by WebKit. | Broad web UI portability, but the defining camera journey cannot use a shared phone-WebXR implementation. |

Google's native iOS ARCore SDK exposes Streetscape meshes and raycasts, and Unity ARCore Extensions can enable Geospatial on iOS. That makes an ARCore-centered data model more portable than the old RFC implied. However, “same provider API exists” is not “same observed behavior”: Android and iOS devices use different native tracking stacks, sensor packages, depth support, and rendering integrations. The field matrix must include both platforms before any eventual cross-platform accuracy claim. [ARCore Streetscape Geometry on iOS](https://developers.google.com/ar/develop/ios/geospatial/streetscape-geometry)

## Decisive feasibility gates

Documentation establishes candidates; it does not establish product success. The platform choice should use the following kill/advance gates.

1. **Earth localization gate**
   - At selected outdoor sites, the device must reach tracked Earth state within an agreed time budget.
   - Record horizontal, vertical, and yaw accuracy continuously, not only a success boolean.
   - Test VPS-covered and VPS-unavailable sites. If the intended-spot bar is not achievable in the target use environment, ARCore Geospatial alone is rejected regardless of visual polish.

2. **Distant reticle-resolution gate**
   - Test visible targets at approximately 20 m, 50–65 m, 100 m, and beyond 100 m.
   - Separate building, terrain, vegetation, vehicle, and small-detail targets.
   - Log which resolver produced the hit: local depth, Geospatial Depth, Streetscape mesh, plane/feature point, or none.
   - A 100 m building/terrain hit must be demonstrated; the 65.535 m depth cap means this cannot be assumed from depth documentation.

3. **Round-trip intended-spot gate**
   - Place from a distance, terminate the application/session, leave, return from materially different approaches, and recreate the Beacon.
   - Measure horizontal miss at the base, angular jitter at multiple viewing distances, time to stable recovery, and false-confidence cases.
   - Passing “within GPS area” is insufficient. The chosen numeric bar should be set by the accuracy research ticket, but results must distinguish the selected entrance/spot from adjacent plausible spots.

4. **Occlusion gate**
   - Demonstrate the lower column hidden by mapped building/terrain geometry while the skyward column remains visible.
   - Separately test nearby transient obstacles such as trees, parked vehicles, and people with local depth.
   - Record holes, late mesh loading, LOD mismatch, and incorrect occlusion. “Buildings work” must not be generalized to all obstacles.

5. **Coverage/degradation gate**
   - Query VPS before selecting field sites and record Streetscape availability/quality at runtime.
   - Define behavior for no mesh, no VPS, weak yaw, depth unsupported, offline/network failure, and resource exhaustion.
   - The product must refuse a falsely precise save or label it as approximate; it must not silently fall back to the current fixed-distance model.

6. **Device and thermal gate**
   - Use at least one ordinary Depth-capable Android phone and one lower-bound supported device; do not validate only on flagship/LiDAR-class hardware.
   - Measure frame time, thermal throttling, battery draw, geometry/depth latency, and memory while rendering the full-height column.

7. **Framework gate**
   - Implement the same narrow field scene in native Android and Unity only if team/tooling uncertainty is material.
   - Compare time to first stable frame, debugging instrumentation, shader/occlusion work, binary/runtime cost, and iOS reuse. Do not compare positioning accuracy as though Unity and native use different Android geospatial providers.

## Decision recommendation

1. Reject **PWA-primary** for the accuracy proof under current browser capabilities. Keep the existing PWA only where an explicitly approximate or non-AR companion surface is valuable.
2. Use **ARCore Geospatial + Streetscape Geometry + local/Geospatial Depth** as the first spatial capability bundle to field-test. Persist a geospatial anchor description and provenance, not a session-local anchor object.
3. Prefer **Unity AR Foundation + ARCore Extensions** for the first proof because it best matches Skymark's game-like world rendering and eventual iOS objective. Choose **native Android** instead if the team values direct Android integration/minimal runtime more than shared AR scene code; it remains a first-class route, not a fallback in accuracy.
4. Treat **Lightship** as a coverage-driven contingency, not a default dependency.
5. Do not approve a production migration until the 100 m reticle hit, round-trip intended-spot, and occluded-column gates pass on real devices. If ARCore passes only mapped-building/terrain scenarios, narrow the first product promise honestly rather than generalizing it to arbitrary visible objects.

## Facts versus conclusions summary

**Established by primary documentation/source**

- Chrome WebXR exposes local AR features but not ARCore Geospatial/Streetscape modules.
- Chrome does not currently implement the WebXR draft's persistent-handle method.
- Phone Safari does not provide the corresponding immersive WebXR route; Apple's shipped WebXR documentation is visionOS-specific.
- ARCore native and ARCore Extensions expose Earth-relative pose, geospatial anchors, Streetscape meshes/raycasts, and depth on Android; Google also supports its Geospatial stack on iOS.
- Geospatial Depth is limited to 65.535 m and is coverage-dependent.
- VPS, mesh quality, depth, and device support vary and have runtime checks.

**Inferences requiring field evidence**

- Unity is the best default framework for Skymark's first proof.
- A Streetscape raycast will resolve the selected building or terrain at 100 m at Skymark's actual sites.
- Recreated geospatial anchors will identify the particular intended spot rather than only its general area.
- Combined Streetscape and local depth will create convincing occlusion for the chosen obstacle mix.
- The experience can degrade honestly without becoming as lacklustre as the current overlay.

Those inferences are the work of the prototype and field-test plan; they must not be promoted into planning-file facts before measurement.
