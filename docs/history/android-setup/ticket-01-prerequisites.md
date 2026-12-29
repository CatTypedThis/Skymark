> Historical record from November 2026. The later [device run](../../evidence/android-session.md) and [issue #3](https://github.com/CatTypedThis/Skymark/issues/3) supersede the status and next steps below.

# Ticket 01 prerequisite investigation

Date: 2026-11-20 (Asia/Shanghai)
Ticket: [01: live Android session and export](https://github.com/CatTypedThis/Skymark/issues/3)
Contract: [SPEC-003](../../../specs/SPEC-003-stage-1-instrumented-proof-spine.md), increment A.
Outcome: phone connection, Unity Personal activation, ARCore API enablement, Android OAuth client creation, development signing identity, and absence of linked project billing verified. Official Unity/Android downloads are complete; editor/toolchain installation and application implementation remain pending. No application or spatial proof evidence was produced. Read the latest handoff immediately below first; earlier observations are historical.

## Latest handoff: resume here

Updated: 2026-11-20 (Asia/Shanghai), after credential setup and final local checks. This section supersedes all earlier pending/setup instructions below. The user asked to save this handoff and continue ticket 01 in another conversation. Implementation was paused at the user's request to guide Google Cloud setup one screen at a time. Do not resume implementation in this chat.

### Completed and verified

- Galaxy A35 5G (`SM-A356B`) remains ADB-authorized: final `adb get-state` returned `device`. Earlier device checks confirmed Android 17 / API 37 and ARCore `1.57.262640293`. Recheck connection next time; do not repeat phone setup unnecessarily.
- Unity Personal eligibility/account steps were confirmed by the user, and the prior CLI license check reported signed in, active, and Personal assigned. Working CLI: `C:\Users\dream\AppData\Local\Skymark\tools\unity.exe`, version 1.0.1. Do not ask for activation again without a new failure.
- Google Cloud project display name: **Skymark Proof**, under **No organisation**. Project ID remains unverified. ARCore API (`arcore.googleapis.com`) was already shown Enabled.
- User completed Google Auth Platform configuration: app name **Skymark Proof**, user-selected support/contact email, **External** audience. The overview then offered client creation. Do not redo this configuration. No scopes, test-user list, or publishing/verification status was independently inspected.
- User created an **Android OAuth client** after being instructed to enter name **Skymark Proof development**, package **`org.skymark.proof`**, and the SHA-1 below. Screenshot explicitly showed **OAuth client created**. The final dialog did not display the package/fingerprint, so those entered field values are supported by the guided workflow rather than an independently inspected client-details page. No credential JSON download is needed for this Android keyless route. The generic dialog mentioned OAuth access restricted to test users; do not infer that Google sign-in or a Skymark account flow is required. Investigate only if actual provider authorization fails.
- User opened the project's Billing page. Screenshot explicitly showed **This project has no billing account** and **This project is not linked to a billing account**. The screenshot crop did not include the project selector; it was supplied in response to the instruction to inspect Skymark Proof. Do not ask the user to link billing, activate a trial, or add a payment card.

### Development signing identity: reuse exactly

A new task-specific development key was generated with the official Unity-distributed OpenJDK, after checking that neither target key nor password file already existed. It is outside the repository. Do not regenerate or overwrite it.

- Keystore: `C:\Users\dream\AppData\Local\Skymark\signing\proof-development.p12`
- Password file: `C:\Users\dream\AppData\Local\Skymark\signing\proof-development.password`
- Alias: `skymark-proof-development`
- Type: PKCS12; RSA 3072; validity 3,650 days from 2026-11-20.
- SHA-1 supplied for the Android OAuth client: `AE:26:AC:FA:79:FA:E0:4E:11:20:5F:8F:78:70:F1:B2:86:8B:D2:D3`
- SHA-256: `B1:C3:EF:52:71:E8:FB:61:2F:30:65:4A:87:32:8C:0D:49:CF:E9:E5:35:DD:71:F0:6B:7A:AB:CA:CD:71:5E:A2`
- Password is randomly generated and has not been printed or committed. Read it locally only when configuring the build, preferably pass it through a task-local environment variable, then clear that variable. Never serialize it into tracked settings, logs, or evidence exports. Ensure the APK is signed with this exact certificate and verify the resulting APK certificate before runtime authorization checks.
- Working keytool: `C:\Users\dream\AppData\Local\Skymark\tools\openjdk17\bin\keytool.exe`. `java -version` at that same explicit JDK path reports Temurin **17.0.21+9**. The Java executable on PATH is a broken Oracle shim; use the explicit tool path.

### Unity and Android downloads: actual current state

- Rediscovery found an editor installed separately since the earlier handoff: `C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe`. Final `unity editors -i --json` lists only this version, with **Web** support. Its PlaybackEngines directory contains WebGL and Windows support, not Android. Do not confuse it with the selected **6000.3.29f1 LTS candidate**, and do not silently switch the contract to it.
- Retried CLI 1.0.1 installation of `6000.3.29f1` with Android/child modules. It again emitted dependency resolution without creating the destination or showing download progress. The task-owned CLI process (PID 20536) was stopped. No successful CLI install occurred.
- Switched to official direct download URLs from the cached release metadata. Downloads completed while the user worked through credentials. Final process inventory found **no task-owned installer, CLI install, curl, or downloader process running**. Unity Hub and its licensing client remain running; no foreground UI was controlled.
- Download directory: `G:\SkymarkToolchain\downloads`. Editor and Android installers are fully downloaded and their MD5 hashes match the cached official release metadata:

| File | Bytes | Verified MD5 |
| --- | ---: | --- |
| `UnitySetup64-6000.3.29f1.exe` | 4,205,154,408 | `3968A480713B12BC004F1BB6985FAAFE` |
| `UnitySetup-Android-6000.3.29f1.exe` | 1,553,353,992 | `AF181FAE7AAF2731E57444BD44393761` |

- These installers have **not been run**. No installed editor exists yet at `G:\SkymarkToolchain\Unity`. Next chat should install the downloaded LTS editor and matching Android support in the background using verified vendor installation arguments. Do not restart multi-gigabyte downloads or tell the user merely to wait for installation.
- Additional downloaded archives in the same directory (not yet installed or integrity-verified): `android-ndk-r27c.zip` (781,511,249 bytes), `cmake-3.22.1.zip` (16,116,742), `android-sdk-build-tools-36.0.0.zip` (58,699,878), `android-sdk-platform-tools-37.0.1.zip` (8,044,989), `android-sdk-platforms-36.zip` (65,878,410), and `android-sdk-command-line-tools-21.0.zip` (151,965,705). API 34, 35, and 37 platform archives were deliberately skipped in this download loop; choose supported build API levels explicitly. Exact module URLs are also saved in `sdk-modules.json`.
- OpenJDK was downloaded separately and extracted to `C:\Users\dream\AppData\Local\Skymark\tools\openjdk17`; its archive is `tools\openjdk17.zip`. Use the release metadata's destination layout when installing the bundled toolchain. A functioning keytool is not proof of a complete Unity Android installation.
- Release metadata: `C:\Users\dream\AppData\Local\Skymark\tools\unity-6000.3.29f1-release.json`; revision `96d2fe17529c`. Official editor URL: `https://download.unity3d.com/download_unity/96d2fe17529c/Windows64EditorInstaller/UnitySetup64-6000.3.29f1.exe`.
- ARCore Extensions **1.57.0 arf6** tarball remains at `C:\Users\dream\AppData\Local\Skymark\tools\arcore-1.57.0-arf6.tgz`; extracted inspection copy at `G:\SkymarkToolchain\arcore-inspect\package`. Metadata still declares AR Foundation/ARCore/ARKit 4.1.5. Explicit compatible package overrides and actual compilation remain required; the selected stack has not been tested. Earlier AR Foundation/ARCore 6.3.5 candidates are not installed pins.

### Immediate next steps for the next conversation

1. Use the **implement** skill, original ticket 01, SPEC-003, STRATEGY.md, CONTEXT.md, and applicable repository instructions. Preserve existing PWA/prototype changes. Complete the downloaded LTS editor/Android toolchain installation, verify actual versions, and set task-local `SKYMARK_UNITY_EDITOR` to the discovered editor executable without changing global defaults.
2. Create `native/skymark-unity/` and implement ticket 01's integrated camera-to-session-to-journal-to-cold-reopen-to-redacted-export path. Pin compatible packages and build identity. Reuse the signing material above with application ID `org.skymark.proof` and Android keyless authorization. Do not request another OAuth client, API key, JSON secret, or billing setup unless new evidence establishes a concrete need.
3. Use **tdd** at the contract's confirmed Proof journey boundary. The implement and TDD skills were read in this chat, but no tests or implementation were written. Invoke independent **code-review** for executable changes as required by implement; no implementation review has yet occurred.
4. Provider processing acknowledgement and local precise-evidence consent are separate app features still to implement. Google Auth Platform configuration does not satisfy either consent. Disable cloud backup of precise proof data and keep signing material/credentials outside exports and source control.
5. Build and verify the signed ARM64 APK, then make a real provider request without billing linked. API enablement, OAuth client creation, and confirmed absence of linked billing establish setup progress, **not successful runtime access or a perpetual hosted-pricing guarantee**. Preserve actual authorization/service failures. Do not enable Places, Map Tiles, paid services, or a trial to bypass a failure.
6. Run required automated checks and tester-participated real-phone session, refusal, cold replay, and export checks. Do not unexpectedly open/control the phone camera, force-stop, or reboot it. Ticket 02 separately completes classification/stability measurement. Keep ticket 01 open until all its acceptance criteria are evidenced.

### Repository and completion state

- Branch `main`; HEAD still `8f52a3963cfd85ceeb566f53a80a9a9ba880f298`; no commits or pushes.
- Ticket 01 remains `ready-for-agent`, every acceptance box unchecked. No native project, application code, tests, APK, build, Unity test run, Geospatial session, cold replay, or application export was created or executed. Signing material is external prerequisite work, not app implementation.
- This existing handoff is the only repository file edited in this chat; it remains untracked and uncommitted. Downloaded installers, SDKs, extracted packages, and signing material are all outside the repository. The pre-existing status is preserved below, with `docs/evidence/` additionally untracked. No ticket was added or resolved and no durable preference/configuration file was edited.
- The framework stop gate remains **inconclusive**, not triggered solely by the CLI stall: direct downloads succeeded, editor installation and device builds remain untested. Diagnose concrete installation/build friction before deciding whether the required native Android fallback specification is necessary.

## Preserved baseline

- Branch: `main`.
- HEAD: `8f52a3963cfd85ceeb566f53a80a9a9ba880f298`.
- Existing tracked modifications: `app/page.tsx`, `next-env.d.ts`.
- Existing untracked paths: `.scratch/stage-1-instrumented-proof-spine/`, `AGENTS.md`, `_killnode.bat`, `components/prototypes/`, `docs/agents/`, `scripts/https-dev.mjs`, `specs/SPEC-003-stage-1-instrumented-proof-spine.md`, and `tmp/`.
- Staged diff was empty. Existing staged/unstaged differences and the untracked file inventory were inspected before any write. These paths are outside this investigation's change set.

## Local observations

| Check | Result | Limit |
| --- | --- | --- |
| `Get-Command Unity,adb -ErrorAction SilentlyContinue` | Neither executable resolved. | This checks PATH only. |
| Standard Unity/Unity Hub and Android install locations | No installation found in the inspected locations. | Nonstandard installation paths have not been ruled out. |
| Windows uninstall registry entries matching Unity, Android, or Studio | No matching registered toolchain found. | Portable installations need not register. |
| Unity local/roaming settings and ProgramData directories | No matching installation or activation artifacts found in inspected locations. | This does not establish licensing ineligibility. |
| `SKYMARK_UNITY_EDITOR` and Unity/Android/Java environment variable inventory | No configured Unity/Android paths. | An editor executable must be discovered or supplied before assigning the task-specific variable. |
| Present PnP devices matching Android, ADB, Pixel, Samsung, MTP, OnePlus, or Xiaomi | No matches. | This is not an `adb devices -l` result and does not exclude a disconnected or wireless phone. |
| `Test-Path native/skymark-unity` | `False`. | The project is an implementation deliverable. |
| `Test-Path artifacts/proof` | `False`. | No APK or Unity results produced by this attempt. |

No phone was force-stopped, rebooted, or controlled. No foreground application was opened.

## Vendor checks and remaining uncertainty

Sources were retrieved on 2026-11-20. These findings concern prerequisites, not spatial proof.

- [Unity Personal](https://unity.com/products/unity-personal) advertises free use below its revenue/funding threshold. [Editor Software Terms](https://unity.com/legal/editor-terms-of-service/software) define the USD 200,000 financial threshold over the most recent twelve months and different finance scopes for individuals, entities, and client work. The user's applicable circumstances are unknown; project eligibility remains unconfirmed.
- [Unity 6.3 license documentation](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/licenses-and-activation/managing-your-unity-license) directs Personal users to sign in through Unity Hub. Background installation alone cannot establish activation. No account credentials or license contents were requested or read.
- [Google's AR Foundation 6 guide](https://developers.google.com/ar/develop/unity-arf/upgrade-to-ar-foundation-6) supports the selected integration family and specifies input-system and Activity configuration. [Setup guidance](https://developers.google.com/ar/develop/unity-arf/getting-started-ar-foundation) calls for matching AR Foundation and ARCore XR Plugin versions. No exact editor/package/toolchain combination has been selected or tested in this attempt.
- [Geospatial Android setup](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android) requires ARCore API configuration, device-data acknowledgement, compatibility checks, and location permission handling. This provider acknowledgement is separate from the contract's local precise-evidence consent.
- [ARCore authorization](https://developers.google.com/ar/develop/authorization?platform=unity-arf) requires a Google Cloud project with the ARCore API enabled and an applicable authorization method. No connected project or configured Android authorization was verified. Android-specific keyless setup must be checked before implementation; the generic page may default to another platform.
- [Geospatial quotas](https://developers.google.com/ar/develop/unity-arf/geospatial/api-usage-quota) document 1,000 session starts or 100,000 requests per minute per project and resource-exhaustion failures. This establishes rate limits only. Service pricing and the actual project's free-only setup remain unresolved; no billing or paid services were enabled.

## Gate assessment

All eight ticket acceptance criteria remain unchecked. Unity EditMode, PlayMode, Android build, installation, real-camera session, cold replay, refusal, and export validation were not run. No independent implementation review was run because executable changes were not made. This report was checked directly against the ticket and strategy.

The framework stop gate is **inconclusive**. Missing local tooling does not establish an ARCore capability failure, Unity licensing ineligibility, or unacceptable build friction. Do not switch frameworks on that evidence alone. If the user confirms that Unity cannot remain free or that the activation/build burden is unacceptable, write the native Android fallback specification required by STRATEGY section 14 and SPEC-003 decision 2 before further framework work. A fallback still needs Android tooling, authorization, and real-device evidence.

Next step: confirm available phone and any nonstandard installation paths, establish Unity Personal eligibility and Hub activation, then resume ticket 01 on the selected Unity route. Exact version pins, build identity, real journey/persistence/export implementation, and required tests remain implementation work. Keep ticket 01 open until its real-device acceptance criteria are demonstrated.

## Resumption handoff, 2026-11-20

The user requested continuing ticket 01 in another conversation. The following supersedes the initial prerequisite status above.

### Verified setup

- User confirmed completing the requested Unity eligibility/account/activation and phone steps. Unity CLI `license status --json` subsequently reported signed in, active, and Unity Personal assigned. Do not request eligibility or activation again unless a new failure requires it.
- Phone is connected and ADB-authorized. Windows identifies model `SM-A356B`; read-only ADB checks returned Android `17`, API `37`, and ABI list `arm64-v8a,armeabi-v7a,armeabi`.
- `com.google.ar.core` is installed, version `1.57.262640293`, version code `262640293`. These are actual device properties, not a successful Geospatial session.
- Google's [supported-device list](https://developers.google.com/ar/devices) lists Galaxy A35 5G with Depth API support. Runtime Geospatial/VPS/Depth behavior is still untested.
- ADB executable: `C:\Users\dream\AppData\Local\Skymark\tools\platform-tools\adb.exe`. Use the explicit path; it is not on this shell's PATH. `get-state` returned `device` at handoff. No foreground camera control, force-stop, reboot, or app installation occurred.
- Unity Hub 4.0.1 is installed via MSIX and is running. Its executable path, discovered from Hub metadata, is `C:\Program Files\WindowsApps\UnityTechnologies.UnityHub_4.0.1.65535_x64__2vrhnee42bhxm\app\Unity Hub.exe`.
- Hub's bundled `unity.exe` could be read but execution at its WindowsApps path failed with Access denied. Copying this CLI to the task-local tool directory worked without changing permissions or global settings.
- Working CLI executable: `C:\Users\dream\AppData\Local\Skymark\tools\unity.exe`. It initially reported 1.0.0; `self-update --target 1.0.1 --yes --non-interactive --json` completed successfully and reported installed version 1.0.1. The next process should use the updated binary.

### Installation attempt and next action

1. `unity editors -i --json` initially returned an empty list. No editor executable was selected; `SKYMARK_UNITY_EDITOR` remains unset.
2. A dry-run succeeded for `install 6000.3.29f1 -m android --cm -d G:\SkymarkToolchain\Unity --dry-run --json`. It selected the LTS editor and about 7.15 GB of downloads. This is a candidate pin, not a tested compatible stack.
3. Actual install with the same version/modules/destination plus `--accept-eula --yes --non-interactive --no-elevate --json` emitted module dependency resolution, then remained running for several minutes without download progress or creating the target directory. The task-owned install process was stopped before handoff. No installer success was reported. Diagnose with the updated CLI before calling this unacceptable framework friction.
4. The update to CLI 1.0.1 completed after the first install was stopped. Retry the install using the updated CLI. Keep installation/background work invisible and preserve global defaults. If it still stalls, examine the task's CLI/Hub logs or use the vendor's verified direct installer route. Do not treat the initial stall as proof that native Android is required.
5. Candidate bundled toolchain from Unity's release feed: OpenJDK `17.0.21+9`, NDK `r27c`, build tools `36.0.0`, platforms through `37`, command-line tools `21.0`, and platform tools `37.0.1`. Record actual installed versions before claiming the build baseline.
6. Vendor release metadata is cached outside the repo at `C:\Users\dream\AppData\Local\Skymark\tools\unity-6000.3.29f1-release.json`. Source: `https://services.api.unity.com/unity/editor/release/v1/releases?version=6000.3.29f1&limit=1`. It identifies revision `96d2fe17529c` and contains exact official download URLs and module destinations.
7. ARCore Extensions artifact cached at `C:\Users\dream\AppData\Local\Skymark\tools\arcore-1.57.0-arf6.tgz`, downloaded from [Google's 1.57.0 release](https://github.com/google-ar/arcore-unity-extensions/releases/tag/1.57.0). Its package metadata still declares AR Foundation/XR/ARKit 4.1.5 dependencies despite the arf6 artifact name. Inspect integration requirements and explicitly override/pin compatible packages before use. Unity's registry has matching AR Foundation/ARCore candidates in the 6.3 series; 6.3.5 AR Foundation metadata was inspected but not installed or compiled.
8. At this earlier stage the Google Cloud project was unresolved. The latest handoff above supersedes that: project creation and ARCore API enablement are now confirmed by user evidence. Android authorization, complete free-only verification, and runtime provider disclosure remain pending. Do not enable paid services, put credentials into source/export, or claim field success.

### Task and repository state

- Original implementation request remains active in scope: execute ticket 01 using the implement skill, with TDD at the specified Proof journey seam and independent code review for executable changes. No new project, application code, tests, APK, or app export has been created yet.
- Ticket 01 remains `ready-for-agent`, with every acceptance criterion unchecked. Do not mark it done until implemented and real-device evidence exists.
- The only repository artifact authored by this chat is this report. It is untracked and uncommitted. All other baseline changes listed above remain pre-existing and must stay outside implementation commits. No commits or pushes were made; HEAD remains `8f52a3963cfd85ceeb566f53a80a9a9ba880f298` on `main`.
- Read the child ticket, SPEC-003, STRATEGY.md, CONTEXT.md, and repository/skill instructions before implementation. Maintain the same session-to-journal-to-reopen-to-redacted-export vertical slice. Ticket 02 separately completes classification/stability measurement.
- Next-chat ordering is superseded by the latest handoff above: signing-key/fingerprint preparation can proceed independently of Unity installation. Use the explicit ADB path to recheck the phone and the updated CLI to finish the toolchain. User participation will still be required for credentials and the outdoor camera/session/export checks.

## ARCore cost investigation, 2026-11-20

The user saw Google Cloud's trial promotion and requested verification independent of Unity. No trial, billing account, API, or credential was activated by this investigation.

Findings from primary sources:

- [Android ARCore authorization](https://developers.google.com/ar/develop/authorization?platform=android) documents project creation, enabling ARCore API, and Android keyless authorization via package name and signing-certificate fingerprint. It does not list a free-trial or billing-enablement step. Its rendered summary incorrectly discusses iOS while the Android-specific body gives the correct Android procedure; use the body.
- [Unity Android Geospatial setup](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android) likewise requires ARCore API enablement and authorization, without listing trial or billing activation.
- Google's [Geospatial Depth codelab](https://developers.google.com/codelabs/arcore-scene-semantics-geospatial-depth), section 4, uses a Google Cloud project and ARCore API. Its complete cloud setup sequence does not include billing or a trial.
- Google's [Geospatial Creator and Places codelab](https://developers.google.com/codelabs/arcore-geospatial-creator-api), section 2, explicitly requires billing and also enables Map Tiles and Places. That tutorial includes services excluded by Skymark. It does not establish a billing requirement for ARCore alone.
- Google's [2022 Geospatial launch post](https://developers.googleblog.com/make-the-world-your-canvas-with-the-arcore-geospatial-api/) describes the API as available at no cost to download. That historical wording is evidence about download availability, not a current guarantee of free hosted usage forever.
- The [current Geospatial quota page](https://developers.google.com/ar/develop/unity-arf/geospatial/api-usage-quota), updated 2026-09-04, specifies 1,000 session starts or 100,000 requests per minute per project, with excess requests potentially refused. It does not publish a price or promise perpetual free usage.
- [Google's API billing help](https://support.google.com/googleapi/answer/6158867) distinguishes billable APIs and states that billing is enabled at project level. This is general guidance, not an ARCore-specific pricing statement.
- The public ARCore API library page could not be inspected through the web fetch because the Cloud console requires JavaScript. No authenticated project billing status or actual unbilled service access was verified. Third-party pricing claims conflict and were not accepted as proof.

Decision: do not require the user to activate a trial just because its promotion is visible. The documented ARCore-only setup supports attempting API enablement and authorization in a project with no billing account linked. This is an inference from setup instructions, not verified account behavior. Confirm the project remains unbilled, then check whether enabling only `arcore.googleapis.com` succeeds without requesting billing. Do not enable Map Tiles, Places, or Geospatial Creator dependencies. If ARCore itself requires billing, preserve the exact requirement and leave the free-only gate unresolved rather than accepting a trial or changing the constraint. Even successful enablement is not proof of runtime access; later validate a real provider request from the authorized build without linking billing.

Current confidence: the trial screen alone is not evidence that the selected ARCore route costs money. A current explicit ARCore hosted-usage pricing guarantee and project-specific billingless runtime success remain unverified. Unity installation is not needed to inspect console enablement/billing requirements, although a built application is needed for the final runtime check.
