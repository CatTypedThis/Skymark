> Historical record from November 2026. The later [device run](../../evidence/android-session.md) and [issue #3](https://github.com/CatTypedThis/Skymark/issues/3) supersede the status and next steps below.

# Ticket 01 implementation evidence

Current control state, 2026-11-21: implementation is paused at the user's
request for an independent fresh-context audit. Read
[the paused handoff](ticket-01-paused-handoff.md) before using this historical
report. The APK subsequently built successfully, but review findings and phone
validation remain unresolved. Do not resume work from the pending steps below.

Updated: 2026-11-20, Asia/Shanghai. Ticket remains open until its real-device
acceptance criteria are demonstrated. This report records implementation work,
not a spatial proof result.

## Baseline and attribution

Started on `main` at `8f52a3963cfd85ceeb566f53a80a9a9ba880f298`.
Pre-existing PWA changes, prototype, tracker/specification files, agent guidance,
prerequisite report and temporary images remain outside the implementation
change set. Task-created paths are `native/skymark-unity/`,
`artifacts/.gitignore`, and this report. Build and test output is ignored under
`artifacts/proof/`. No foreground application or phone camera was automated.

## Verified toolchain

- Installed Unity **6000.3.29f1 LTS**, revision **96d2fe17529c**, from the
  previously verified official editor installer. Task-local executable:
  `G:\SkymarkToolchain\Unity\Editor\Unity.exe`. Its batch log identifies that
  exact version and reports entitlement resolution. Personal eligibility and
  activation were already confirmed in the prerequisite investigation.
- Installed matching Android support. Installed matching iOS build support
  because Extensions 1.57.0's editor postprocessor unconditionally imports
  `UnityEditor.iOS.Xcode`. This resolves an observed compilation failure without
  modifying the vendor SDK. The iOS installer matched the official metadata MD5
  `6BB97507DDAFE6DC259F67269D174AAF`. This does not add iOS application scope.
- Resolved AR Foundation **6.3.5**, ARCore XR Plugin **6.3.5**, ARKit dependency
  override **6.3.5**, Extensions **1.57.0 arf6**. The unmodified vendor tarball is
  checked into the Unity project's Packages directory, with its hash recorded
  in the project README. The old dependency declarations are explicitly
  overridden; actual EditMode compilation passed.
- Installed toolchain under the editor's AndroidPlayer directory: Temurin
  **17.0.21+9**, NDK **27.2.12479018 / r27c**, build tools **36.0.0**, platform
  **API 36 revision 2**, platform tools **37.0.1**, command-line tools **21.0**,
  and CMake **3.22.1**. Verified source properties and Java output. SDK licenses
  were accepted using the task-local Java executable.
- The original `AppData\Local\Skymark` prerequisites were found in Codex's
  Windows package cache at
  `C:\Users\dream\AppData\Local\Packages\OpenAI.Codex_2p2nqsd0c76g0\LocalCache\Local\Skymark`.
  The signing identity was not regenerated. A keytool check of the recovered
  original key reproduced SHA-1
  `AE:26:AC:FA:79:FA:E0:4E:11:20:5F:8F:78:70:F1:B2:86:8B:D2:D3`.
  Passwords were passed through a process-local variable and cleared.
- The phone remained ADB-authorized when rechecked using the installed
  platform-tools executable. No camera session has yet been demonstrated.

## Current vendor and free-only check

Primary sources were rechecked on 2026-11-20:

- [Unity Personal](https://unity.com/products/unity-personal) and
  [Editor terms](https://unity.com/legal/editor-terms-of-service/software)
  retain eligibility-dependent free use. The prior user confirmation applies;
  no additional paid license was selected.
- [Unity silent installation](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/installing-unity)
  documents the `/S` and final `/D=...` arguments used for installation.
- [Google's AR Foundation 6 guidance](https://developers.google.com/ar/develop/unity-arf/upgrade-to-ar-foundation-6)
  supports this integration family and requires the Activity entry point.
- [Geospatial Android setup](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android)
  requires API enablement, authorization, device-data acknowledgement, support
  checks and precise location. The project uses Android keyless authorization.
- [ARCore authorization](https://developers.google.com/ar/develop/authorization?platform=android)
  binds the Android package and signing fingerprint. The prerequisite report
  records the created OAuth client and unlinked project billing. Runtime access
  without billing is still to be verified from the signed APK.
- [Quotas](https://developers.google.com/ar/develop/unity-arf/geospatial/api-usage-quota)
  remain 1,000 session starts or 100,000 requests per minute per project, with
  resource exhaustion reported as a provider failure. These limits do not
  establish perpetual free hosted pricing.
- [Privacy requirements](https://developers.google.com/ar/develop/privacy-requirements)
  require disclosure of ARCore and device-data processing. The app presents the
  required session notice with its learn-more link, separately from local
  precise-evidence consent.

No trial, linked billing, Map Tiles, Places, paid spatial service, Skymark
account or backend was added. The framework stop gate has not been triggered:
the selected editor and SDK now compile. Device-build and runtime evidence
remain the next gates.

## Validation and remaining field evidence

EditMode tests use the public Proof journey API with real temporary-disk
journals, serialization, cold replay and redacted exports. Only provider input
and the monotonic/UTC clock are scripted. Test results are in
`artifacts/proof/`; final totals and device/build evidence will be recorded here
after verification.

Still required before ticket completion: signed ARM64 APK and certificate
verification; real camera/provider session or exact provider refusal;
tester-participated consent/refusal, cold reopen and Android document-save
checks; inspection of exported redaction; independent implementation review.
Ticket 02 separately completes environment classification and stability
measurement. No targeting, measured accuracy, recovery, occlusion or arrival
gate is claimed by ticket 01.
