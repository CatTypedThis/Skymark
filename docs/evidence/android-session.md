# Android camera session · 30 November 2026

[Live session and export issue](https://github.com/CatTypedThis/Skymark/issues/3) · [Android requirements](../../specs/SPEC-003-stage-1-instrumented-proof-spine.md)

The Android build exercised the camera, journal replay and local export. **No valid Earth pose was recorded.** The run establishes evidence about session handling and redaction only.

## Results

| Observation | Interpretation |
|---|---|
| ARCore reached tracking with precise location. Earth returned `ErrorInternal` about five seconds into each live session. | Tracking alone did not demonstrate Geospatial positioning. The phone could not reach Google's service. The cause remains unconfirmed. |
| Refusal, revocation, interruption and cold replay worked. The system recorded a pause before both process terminations. | Recovery of a genuinely unfinished session still needs evidence. |
| Preview was readable. Cancelling created no file. Saving produced a redacted bundle matching 29 journal records. | Cancellation status text was unobserved. The export omitted exact poses and device identifiers. |
| VPS availability, consented storage of precise evidence and stopping that recording were untested. | These cases remain open. The supported phone could not demonstrate an unsupported-device refusal. |

## Observed defects

**D1.** After a refused start, status text overlays the previous controls. The stale buttons do not respond.

**D2.** A subsequent session in the same process shows a black camera and never reaches tracking. Restarting the app between sessions worked around the symptom. The cause has not been confirmed.

## Sources

The [native foundation](https://github.com/CatTypedThis/Skymark/commit/2e8008f) includes the journal, observation policy, build tooling and export preview. The [original run record](https://github.com/CatTypedThis/Skymark/blob/cd4a639e5b7b6b3de71eb26600ca4a9f458cdd10/.scratch/stage-1-instrumented-proof-spine/issues/01-run-a-live-android-session-and-export-evidence.md#2026-11-30-assignment-5-partial-run-and-handoff) contains the detailed results. The [earlier setup notes](../history/android-setup/) predate the device run.
