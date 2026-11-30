# Skymark Android proof

Ticket 01 implements the live-session increment of SPEC-003. Placement,
classification and stability scoring belong to subsequent tickets. A live
Earth pose is provider evidence, never an independently measured accuracy pass.

## Pinned inputs

- Unity 6000.3.29f1 LTS, revision 96d2fe17529c.
- AR Foundation, ARCore XR Plugin and ARKit dependency override: 6.3.5.
- ARCore Extensions 1.57.0 AR Foundation 6 release, vendored unmodified as
  `Packages/arcore-1.57.0-arf6.tgz`. SHA-256:
  `7aea00cf6341d149e8383c5f46454b0915ab53da5272260b0ba168b5e338c3a8`.
  Source: https://github.com/google-ar/arcore-unity-extensions/releases/tag/1.57.0.
  Its old 4.1.5 package dependency declarations are explicitly overridden by
  the manifest. See `Packages/packages-lock.json` for resolved dependencies.
- Unity-distributed OpenJDK 17.0.21+9, NDK r27c (27.2.12479018), Android build
  tools 36.0.0, SDK API 36, platform tools 37.0.1, command-line tools 21.0.
- ARM64, IL2CPP, OpenGL ES 3, Android Activity, AR Optional, minimum API 29,
  target API 36, package `org.skymark.proof`.

## Background verification

Set process-local `SKYMARK_UNITY_EDITOR` to the verified editor executable.
Use the commands in SPEC-003 for EditMode, PlayMode and
`Skymark.Proof.Editor.ProofBuild.BuildAndroid`. Outputs go to
`artifacts/proof/` at the repository root, outside source control.

The build requires process-local `SKYMARK_SIGNING_KEYSTORE`,
`SKYMARK_SIGNING_ALIAS` and `SKYMARK_SIGNING_PASSWORD`. Pass the existing
development identity from the prerequisite handoff. Passwords never belong in
project settings, evidence or command arguments. Build settings clear signing
passwords in a `finally` block. A build must be certificate-verified before
testing Android keyless authorization.

## Field participation

Install the signed APK without launching its camera. The tester opens the app,
reviews provider processing and separate local precise-evidence consent, and
starts the session. Provider refusal remains locally reviewable and exportable.
Review the omission preview before using Android's document-save picker.
Cold reopen must use a fresh process and replay the journal. Coordinate-bearing
journals remain private; shared evidence defaults to the redacted bundle.

Force-stop, reboot, permissions and outdoor testing require the tester's
participation. Do not infer completion of these checks from scripted tests.
