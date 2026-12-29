> Historical record from November 2026. The later [device run](../../evidence/android-session.md) and [issue #3](https://github.com/CatTypedThis/Skymark/issues/3) supersede the status and next steps below.

# Ticket 01: paused implementation handoff

Recorded: 2026-11-21 (Asia/Shanghai).

## Latest handoff: independent audit comes next

The user explicitly paused implementation and requested preservation of the
current work. The next step is an independent audit from a fresh context,
followed by the user's decision about what to retain or repair. Do not resume
implementation, apply the review suggestions, install or launch the APK, or
resolve the ticket merely because earlier handoffs say to continue.

Ticket 01 remains `ready-for-agent`, with all eight acceptance boxes unchecked.
The existing tracker has no pause status; its status line was left unchanged.
No commits, staging, pushes, or ticket-completion edits were made. No durable
personal-preference or agent-configuration file was changed.

## Repository and preserved baseline

- Workspace: `G:\Skymark`.
- Branch: `main`.
- Starting and current HEAD: `8f52a3963cfd85ceeb566f53a80a9a9ba880f298`.
- The staged diff is empty. Implementation files remain untracked.
- Pre-existing tracked modifications remain in `app/page.tsx` and
  `next-env.d.ts`. They were not edited for this implementation.
- Pre-existing untracked work remains in the Stage 1 scratch tickets/spec,
  `AGENTS.md`, `_killnode.bat`, `components/prototypes/`, `docs/agents/`,
  `docs/evidence/ticket-01-prerequisites.md`, `scripts/https-dev.mjs`,
  `specs/SPEC-003-stage-1-instrumented-proof-spine.md`, and `tmp/`.
- Task-created repository paths: `native/skymark-unity/`,
  `artifacts/.gitignore`, `docs/evidence/ticket-01-implementation.md`, and this
  handoff. Build/test output under `artifacts/proof/` is ignored.
- At the pause check, no Unity Editor build, Java/Gradle build, IL2CPP/compiler,
  or Bee process remained running. The read-only review agents had finished.
  Existing Unity Hub/licensing services were not stopped.

No application-source repair was performed after the first review. The last
pre-build changes added `ARInputManager` to the runtime AR Session and corrected
the build output's repository-relative path. Both were compiled into the APK,
but the recorded EditMode/PlayMode suite was run immediately before these
changes. The final tests did include the export redaction and durable-write-
failure cases described below.

## Changes made

### Native project and build inputs

Created a separate Unity project at `native/skymark-unity/` alongside the PWA.
It includes the package manifest and lock file, the original Extensions
tarball, Unity-generated metadata/settings, and a generated scene.

- Editor: Unity **6000.3.29f1 LTS**, revision **96d2fe17529c**.
- AR Foundation, ARCore XR Plugin, and ARKit dependency override: **6.3.5**.
- ARCore Extensions: **1.57.0 arf6**, vendored unmodified as
  `Packages/arcore-1.57.0-arf6.tgz`.
- Extensions tarball SHA-256:
  `7aea00cf6341d149e8383c5f46454b0915ab53da5272260b0ba168b5e338c3a8`.
- Input System **1.17.0**, XR Management **4.5.3**, Newtonsoft JSON **3.2.2**,
  Unity Test Framework **1.4.6**. The lock file records transitive resolutions.
- Build configuration: package `org.skymark.proof`, ARM64, IL2CPP,
  development APK, OpenGL ES 3, Activity entry point, portrait orientation,
  minimum API 29, target API 36, AR Optional and optional depth.
- `Assets/Proof/Editor/ProofBuild.cs` provides `Configure` and the required
  `Skymark.Proof.Editor.ProofBuild.BuildAndroid` entry point. Configure creates
  `Assets/Proof/Generated/Proof.unity` and XR settings. The scene contains the
  instrument component; that component creates the AR hierarchy at runtime.
- The build requires process-local signing settings and
  `SKYMARK_SOURCE_REVISION`. Its `finally` block clears the project signing
  settings. No global editor or Android toolchain defaults were changed.

### Application code

- `Assets/Proof/Runtime/ProofJourney.cs`: the shared application boundary used
  by the camera shell, review/export actions, and scenario tests. It implements
  session identities, separate consent states, normalized provider input,
  one-second pose freshness, a 30-second preflight milestone, session completion
  and interruption, cold replay, and redacted export.
- The same file currently contains the DTOs, journal, and export logic.
  The journal is newline-delimited version-1 transactions with increasing
  sequence numbers, transaction/record identities, SHA-256 checksums over
  metadata and payload, and `Flush(true)` before reporting a write as committed.
  A final incomplete write is copied into a private quarantine file before
  truncation back to the valid boundary. Replay closes unfinished sessions as
  interrupted. Some malformed-field cases are still unsafe; see SPEC-1 below.
- Precise pose retention is limited to one consented pose per session. Repeated
  input and capability transitions do not deliberately retain a coordinate
  trajectory. Earlier consented evidence is retained after consent revocation;
  diagnostic purge is not implemented in this ticket.
- `Assets/Proof/Runtime/AndroidSpatialAdapter.cs`: permission requests, manual
  XR initialization after acknowledgement, AR availability checks, runtime
  AR Session/XR Origin/camera/background/input driver creation, Earth support
  and tracking observations, optional depth and Streetscape observation,
  and one VPS-availability request after a valid Earth pose. It normalizes
  Earth authorization/quota/service failures. VPS error detail is currently
  lost; see SPEC-3.
- `Assets/Proof/Runtime/ProofInstrument.cs`: immediate-mode GUI for provider
  acknowledgement, separate local precise consent, the peripheral live status,
  session stop/revocation, local evidence review, omission preview, and save.
  Android journals use the app's internal `getNoBackupFilesDir()` directory.
  A random stored device label is used instead of a hardware identifier.
- `Assets/Plugins/Android/ProofActivity.java`: a custom Unity Activity that
  opens Android `ACTION_CREATE_DOCUMENT` only when the tester requests save.
  It writes the captured redacted JSON snapshot and reports save/cancel/error
  status back to Unity. No picker interaction has been tested on the phone.
- Android manifest and library XML declare permissions, AR Optional support,
  the custom Activity, package visibility for ARCore, and cloud-backup/device-
  transfer exclusions. These source declarations have not been independently
  inspected in the compiled APK.
- `Assets/Proof/link.xml` preserves the application assembly for JSON/reflection
  use in IL2CPP builds. Tests and generated XR assets are also present.

## External setup and decisions

The prior prerequisite investigation remains the source for account setup and
the user's confirmations. This implementation did not recreate OAuth setup,
link billing, start a trial, add paid APIs, or regenerate signing material.

Installed the previously downloaded LTS editor and matching Android support
silently under `G:\SkymarkToolchain\Unity`. Also installed the matching iOS
build-support module because Extensions 1.57.0 unconditionally imports
`UnityEditor.iOS.Xcode` in an editor postprocessor. This resolved the actual
Android-project compilation dependency without patching the SDK. It is not an
iOS application implementation.

The editor's AndroidPlayer directory now contains the downloaded toolchain:
Temurin **17.0.21+9**, NDK **27.2.12479018/r27c**, SDK build tools **36.0.0**,
platform **API 36 revision 2**, platform tools **37.0.1**, command-line tools
**21.0**, and CMake **3.22.1**. Source properties and Java output were read.
SDK licenses were accepted with the task-local Java executable. Downloaded
Google ZIPs lacked cached vendor checksums except where the release metadata
provided one; do not describe all those archives as vendor-hash-verified.

The original prerequisite folder was rediscovered in Codex's Windows app cache:

`C:\Users\dream\AppData\Local\Packages\OpenAI.Codex_2p2nqsd0c76g0\LocalCache\Local\Skymark`

Signing files remain outside the repository under that folder's `signing/`
directory: `proof-development.p12` and `proof-development.password`, alias
`skymark-proof-development`. A keytool check reproduced SHA-1
`AE:26:AC:FA:79:FA:E0:4E:11:20:5F:8F:78:70:F1:B2:86:8B:D2:D3` and the prerequisite
SHA-256. Passwords were passed through task-local environment variables and
were not printed. Do not regenerate the key. The resulting APK certificate has
not yet been checked against it.

Explicit tool paths:

- Unity: `G:\SkymarkToolchain\Unity\Editor\Unity.exe`.
- Android tools root:
  `G:\SkymarkToolchain\Unity\Editor\Data\PlaybackEngines\AndroidPlayer`.
- ADB: that root's `SDK\platform-tools\adb.exe`.
- Java/keytool: that root's `OpenJDK\bin`.

The phone returned `device` on read-only ADB rechecks. The old non-virtualized
ADB/signing paths in the prerequisite report were not visible from the resumed
process. No APK was installed, no phone app or camera was launched, and no phone
force-stop or reboot was performed.

Vendor setup, terms and quota pages were rechecked on 2026-11-20. Sources and
qualifications are in `ticket-01-implementation.md`. Previous evidence showed
API enablement, OAuth-client creation and no linked billing. Neither those
facts nor the successful build prove runtime access without billing, independent
spatial accuracy, or permanently free hosted service usage.

## Validation actually run

### Final automated test results

| Check | Result | Artifact |
| --- | --- | --- |
| Unity EditMode | 12 passed, 0 failed | `artifacts/proof/editmode.xml` and `.log` |
| Unity PlayMode, graphics enabled | 1 passed, 0 failed | `artifacts/proof/playmode.xml` and `.log` |
| Android Configure entry point | Batch exit code 0 | `artifacts/proof/configure.log` |
| First Android development build | Build result Success; batch exit code 0 | `artifacts/proof/build-android.log` |
| Java compile of custom Activity with Unity Activity source and Android API 36 | Exit code 0; vendor-source deprecation note | `artifacts/proof/java-check/` classes |
| Original signing-keystore fingerprint | Matches prerequisite fingerprint | Tool output in this conversation; no password output |
| APK certificate, ABI and compiled manifest inspection | Not run | None |
| APK install and real-device application behavior | Not run | None |

The EditMode tests exercise the real Proof journey, temporary-disk journal,
serialization, cold reconstruction and export. They script provider observations
and the clock. Covered behaviors are refused-session persistence; local-consent
pose retention; stale-pose handling; interrupted-tail preservation; committed
checksum corruption; blocked durable writes; consent revocation; a late pose
after timeout; background interruption; avoiding a precise trajectory during
capability changes; snapshot counts/boundaries; and unexpected nested-data
redaction. They do not establish physical camera or provider correctness.

The sole PlayMode test exercises the adapter's **Editor refusal** through the
real journey and cold export. Its evidence is labelled as Editor refusal. It
is not a real unsupported-phone result, successful Android session, camera
background test, pixel/depth rendering test, or spatial proof.

Commands were run with the explicit editor executable in hidden batch mode,
using the prescribed project, test-platform and result/log arguments. The
Android invocation added `-buildTarget Android -executeMethod
Skymark.Proof.Editor.ProofBuild.BuildAndroid`. It used the original key through
environment variables. The exact command forms are documented in SPEC-003;
the artifact logs preserve the invocations. No PWA files were changed for this
task, so the PWA lint/unit/e2e/build commands were not run.

### Produced APK, not yet device-validated

- File: `G:\Skymark\artifacts\proof\skymark-proof.apk`.
- Bytes: **69,026,936**.
- SHA-256 read at pause:
  `0716A3E02CA92DF3EC44161721C9CDA008E56A37591D5DD03AD826B91C69A144`.
- Build finished on 2026-11-20 at approximately 23:09, Asia/Shanghai, in about
  nine minutes. The build completed in the background before the pause check.
- Configured source label in `artifacts/proof/build-identity.json`:
  `8f52a3963cfd85ceeb566f53a80a9a9ba880f298+working-7f4e32582ee2eabcc26f4a659bb90643e745f14e53732078f0cf131727c5daef`.
- `artifacts/proof/build-inputs.sha256` records the pre-build source inventory.
  Build Configure subsequently regenerates scene/settings and writes build
  identity. This inventory is not proof of byte-for-byte APK reproducibility or
  an exact post-generation source snapshot. No second build was compared.
- The build identity declares the pinned versions and ARM64/API/graphics
  settings. Several version strings are hardcoded, not introspected. Actual
  APK certificate, ABI, application ID and merged manifest remain unverified.

### Failures encountered and their disposition

- An initial editor launch occurred before installation had finished and failed
  because Package Manager files were not yet present. A later launch worked
  after extraction completed. That attempt was not an application-test pass.
- Early compilation failed because the Extensions editor code required the
  missing iOS/Xcode library. Installing matching iOS support resolved it.
- Initial test assembly configuration did not reference Newtonsoft correctly.
  The test asmdef was corrected; final tests passed.
- Android SDK ZIP extraction initially assumed a common top directory for the
  CMake ZIP, which actually has root-level entries. The extractor was corrected
  and completed. Scripts/logs and SDK staging remain under
  `G:\SkymarkToolchain`; no source archive was deleted.
- A freshness test initially failed because its shared deterministic clock was
  not reset between tests. SetUp now resets it; the rerun passed.
- Deliberate red tests exposed absent APIs, missing timeout/export summary,
  nested-data leakage and repeated precise pose retention during capability
  changes. Their corresponding implementations were changed and subsequent
  tests passed. Early logs remain beside final results. In particular,
  `corruption-red.xml` is misleadingly named: that characterization test already
  passed against the then-current journal implementation.
- An initial standalone Java check omitted Unity's Activity source, so it could
  not find `UnityPlayerActivity`. Compiling with that source succeeded.
- The successful Android build still emitted an obsolete permission-callback
  warning, duplicate INTERNET/ACCESS_NETWORK_STATE declarations, and a warning
  that ARCore/ARKit package test image-library assets were unexpectedly altered.
  Those package-cache changes were not manually authored or diagnosed. The
  original Extensions tarball was not patched. Do not call this warning-free.

Automatic command review rejected a proposed recursive cleanup command and a
combined background download command without a detailed reason. No approval was
requested. Safer subsequent commands continued without deleting the source
archives or changing machine execution-policy defaults.

## Independent review reports, not repaired

Two read-only reviewers examined the pinned source copy at
`artifacts/proof/review-01/` (`files.txt` lists 109 files). It was captured before
build completion and is not a complete post-build audit snapshot. No review
finding below was fixed, no new regression test for these findings was run,
and no follow-up review passed. The fresh audit should independently verify
these code-inspection findings and may identify more.

### Standards

- **STD-1, Blocking:** `Assets/Proof/Runtime/ProofInstrument.cs:214`.
  Export inclusion/omission preview text uses dense comma-separated inventories,
  contrary to the user's prose-list preference. The reviewer proposed separate
  short lines.
- **STD-2, Advisory:** `Assets/Proof/Editor/ProofBuild.cs:88` and
  `ProofJourney.cs:21`. Package versions are duplicated in the manifest,
  generated build identity and runtime DTO defaults. The reviewer proposed
  deriving identity from resolved metadata and using that identity at runtime.
- **STD-3, Advisory:** `ProofInstrument.cs:15`. View states are unchecked
  strings, with the catch-all branch treated as export preview. The reviewer
  proposed a private enum with explicit states.

Standards: **1 blocking, 2 advisory**.

### Spec

- **SPEC-1, Blocking:** `ProofJourney.cs:109` and the replay catch filter.
  Direct casts of malformed JSON schema/sequence/record fields can throw
  ArgumentException, InvalidCastException or OverflowException outside the
  handled set. This can prevent valid-prefix review/export. The reviewer
  proposed type/range validation or normalized storage errors and regression
  tests. This case was not reproduced with a new executed test.
- **SPEC-2, Blocking:** `ProofJourney.cs:174`. The observation deduplication key
  omits SessionTracking and EarthTracking. A change between tracking states can
  be discarded when outcome/provider code/capabilities stay unchanged.
- **SPEC-3, Blocking:** `AndroidSpatialAdapter.cs:208`. VPS availability results
  collapse Unknown and every error into Failed. Raw VPS result and distinct
  authorization/quota/network/service cause are not retained. The Earth status
  code does not substitute for a VPS request result.
- **SPEC-4, Blocking:** `ProofJourney.cs:140`. Session starts do not record the
  required proof-policy version. Journal and bundle schema versions do not
  identify the one-second/30-second behavioral policy.
- **SPEC-5, Blocking, validation:** Required APK and real-device evidence was
  incomplete at review time. The APK has since built successfully, but certificate
  verification, install, real provider access, phone consent/refusal, cold reopen,
  picker save and inspection of a real-device export are still absent.

Spec: **5 blocking**, including the partly advanced validation finding.

## Placeholders and explicitly unimplemented behavior

- No Beacon placement, accepted Anchor revisions, navigation, world-space Beacon
  renderer, recovery, occlusion masking, arrival, refinement, removal or purge.
  These later-ticket features were not implemented by ticket 01.
- Full environment classification and bounded stability measurement are deferred
  to ticket 02. Exports explicitly mark those gates as not tested. Do not infer
  that a valid Earth pose proves stability, feature identity or accuracy.
- `GeospatialDepthContribution` remains `unknown-not-separable`.
- `StreetscapeTypeAndQuality` remains `unknown-not-observed`; observed range is
  null. Current presence reporting uses the geometry collection, not a completed
  view/range/quality classifier.
- Thermal state and ARCore version have explicit unknown fallbacks when Android
  calls fail. Camera frame rate is initially null and may later be supplied by
  the adapter's camera configuration.
- No runtime Anchor exists in this ticket, so its tracking field is explicitly
  not requested. Null uncertainty values mean unavailable/invalid, not zero.
- Network reachability is Unity's heuristic, not verified service connectivity.
  Earth failure mapping and the currently lossy VPS mapping need independent
  evaluation.
- Default export is redacted-only. Coarse-location selection, exact export,
  optional media and editable notes are not implemented here.
- No photo, screenshot, video, continuous sensor stream, account, backend, or
  automatic Skymark upload was implemented. This statement concerns authored
  behavior; a compiled-dependency/network/privacy audit was not performed.

Additional audit questions were considered but not tested or repaired: whether
device-label storage failure can block an otherwise possible export in Awake;
whether startup/background/permission/provider teardown races are fully handled;
and whether build-source identity should be regenerated after Configure while
excluding its own generated output. Treat these as audit leads, not diagnosed
runtime defects.

## Remaining ticket acceptance criteria

Every original checkbox remains unchecked. The following summarizes evidence
and gaps without changing that status.

| Original criterion | Current evidence | Remaining gap |
| --- | --- | --- |
| Reproducible pinned ARM64 development APK and entry points | Project pins, test/build entry points, first successful build, APK and configured identity exist | Audit build provenance; independently inspect certificate/ABI/manifest; establish repeatable rebuild |
| Free eligibility, terms, setup, authorization and quotas | Prior user/account evidence plus current vendor-source record; original key fingerprint matched | Verify actual provider access with no linked billing; retain any failure; audit cost qualifications |
| One real camera scene and shared journey with timings and AR Optional refusal | Runtime scene construction and application boundary exist; scripted and Editor-refusal tests pass | Real Android camera/provider/refusal behavior and peripheral UI are untested |
| Separate consents, permitted evidence without consent, backup disabled | Source implementation and consent/redaction tests exist; manifest rules declared | Audit lifecycle/privacy behavior and compiled manifest; demonstrate on phone |
| Valid Earth evidence, unknown fields, actual versions, failures and completion/interruption | DTO/journal code and scripted tests exist | Repair or assess review findings; obtain real provider/device evidence; audit hardcoded/placeholder metadata |
| Real transaction journal, durable writes, cold replay and preserved interrupted data | Real-disk tests pass for selected corruption/interruption/write-failure cases | Assess SPEC-1 and missing cases; validate on Android cold process/reboot as applicable |
| Consistent redacted user-initiated local export with omission preview | Snapshot/redaction tests and Java Activity compile pass | Assess STD-1; verify actual Android picker save/cancel/failure and inspect saved output |
| Real-device complete journey and refusal demonstration | No application field evidence | Tester-participated session/refusal, cold reopen, export; classify unavailable cases honestly |

The user requested an audit before choosing any repair path. Do not treat this
remaining-work table as approval to resume implementation. Preserve the existing
work and the unresolved findings for that decision.

## Preservation artifacts

The working tree, downloaded installers, external SDK staging, Unity Library
cache, original signing files and all existing logs were retained. No cleanup
or package-cache reset was performed at pause.

A separate pause checkpoint under `artifacts/proof/pause-2026-11-21/` preserves
the non-ignored native project source/settings plus handoff documents, a file
hash inventory, Git state/attribution inventories and a copy of the original
tracked diff. It contains **158 source/document files** and copies of **41
evidence files**, including the APK, root-level logs, XML results and build
identity/input inventory. The original build/test artifacts also remain at
their paths above. Source and evidence hash inventories are included; source
copies were compared to the working files. A preservation-only check found no
match for the original signing password in the selected source or copied text
evidence. This was not a broader credential or privacy audit.

This checkpoint is a preservation copy, not a reviewed or approved
implementation. It excludes signing files, the ignored Unity cache, and the
large external toolchain. Those existing external files were retained in place.
