# Skymark

[GitHub Issues](https://github.com/CatTypedThis/Skymark/issues) · [Product overview](README.md) · [Vocabulary](CONTEXT.md)

## Android

| Question | Where to look |
|---|---|
| What counts as accurate placement and recovery? | [Strategy and field criteria](STRATEGY.md) |
| What must the Android proof demonstrate? | [SPEC-003](specs/SPEC-003-stage-1-instrumented-proof-spine.md) |
| How is the Unity build configured? | [Android setup](native/skymark-unity/README.md) and [build entry point](native/skymark-unity/Assets/Proof/Editor/ProofBuild.cs) |
| Where do camera observations enter the app? | [Android adapter](native/skymark-unity/Assets/Proof/Runtime/AndroidSpatialAdapter.cs) |
| Where are session state and controls implemented? | [Session logic and journal](native/skymark-unity/Assets/Proof/Runtime/ProofJourney.cs) and [camera controls](native/skymark-unity/Assets/Proof/Runtime/ProofInstrument.cs) |
| How do I run the automated checks? | [Verification commands](specs/SPEC-003-stage-1-instrumented-proof-spine.md#verification-commands-and-completion-evidence), [EditMode tests](native/skymark-unity/Assets/Proof/Tests/EditMode/) and [PlayMode tests](native/skymark-unity/Assets/Proof/Tests/PlayMode/) |
| What worked on a real phone? | [Device results, defects and untested cases](docs/evidence/android-session.md) |

## Web prototype

The browser demo uses approximate GPS and heading. A separate camera prototype shows the interaction designs considered for Android.

- [App entry](app/page.tsx) · [Main interface](components/SkyBeaconApp.tsx) · [Camera variants A–C](components/prototypes/camera-journey/) · [Mockups](UI.html)
- [Beacon logic](lib/beacons/) · [Geospatial calculations](lib/geospatial/) · [Sensors](lib/sensors/)
- [Development commands](package.json) · [Unit tests](tests/unit/) · [Browser tests](tests/e2e/)

## Background

- [Strategy decisions](docs/history/accurate-camera-beacon-strategy/map.md) · [Platform research](docs/history/accurate-camera-beacon-strategy/research/)
- [Earlier web plans](docs/history/fixed-distance-pwa/README.md) · [Completed web upgrade](docs/history/phased-core-pwa-upgrade/issues/) · [Scene projection](docs/history/beacon-scene-projection/spec.md)
