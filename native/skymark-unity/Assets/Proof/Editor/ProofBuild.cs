using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Management;

namespace Skymark.Proof.Editor
{
    public static class ProofBuild
    {
        public static void Configure()
        {
            if (Application.unityVersion != "6000.3.29f1") throw new BuildFailedException("Use the pinned LTS editor.");
            Directory.CreateDirectory("Assets/Proof/Generated");
            AssetDatabase.Refresh();
            PlayerSettings.companyName = "Skymark";
            PlayerSettings.productName = "Skymark Proof";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "org.skymark.proof");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.stripEngineCode = false;
            var player = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            player.FindProperty("activeInputHandler").intValue = 2;
            player.ApplyModifiedPropertiesWithoutUndo();

            const string xrPath = "Assets/Proof/Generated/XRSettings.asset";
            var perBuild = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(xrPath);
            if (perBuild == null)
            {
                perBuild = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perBuild, xrPath);
                var general = ScriptableObject.CreateInstance<XRGeneralSettings>();
                var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                AssetDatabase.AddObjectToAsset(general, perBuild);
                AssetDatabase.AddObjectToAsset(manager, perBuild);
                general.Manager = manager;
                general.InitManagerOnStart = false;
                manager.automaticLoading = false;
                manager.automaticRunning = false;
                perBuild.SetSettingsForBuildTarget(BuildTargetGroup.Android, general);
            }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perBuild, true);
            var xr = perBuild.SettingsForBuildTarget(BuildTargetGroup.Android);
            if (!XRPackageMetadataStore.AssignLoader(xr.Manager, "UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android))
                throw new BuildFailedException("ARCore loader assignment failed.");
            var arcore = ARCoreSettings.GetOrCreateSettings();
            arcore.requirement = ARCoreSettings.Requirement.Optional;
            arcore.depth = ARCoreSettings.Requirement.Optional;
            if (string.IsNullOrEmpty(AssetDatabase.GetAssetPath(arcore))) AssetDatabase.CreateAsset(arcore, "Assets/Proof/Generated/ARCoreSettings.asset");
            ARCoreSettings.currentSettings = arcore;
            EditorUtility.SetDirty(perBuild);
            EditorUtility.SetDirty(xr);
            EditorUtility.SetDirty(xr.Manager);
            EditorUtility.SetDirty(arcore);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Proof instrument").AddComponent<ProofInstrument>();
            EditorSceneManager.SaveScene(scene, "Assets/Proof/Generated/Proof.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Proof/Generated/Proof.unity", true) };
            AssetDatabase.SaveAssets();
        }

        public static void BuildAndroid()
        {
            try
            {
                Configure();
                string output = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../artifacts/proof"));
                Directory.CreateDirectory(output);
                string source = Environment.GetEnvironmentVariable("SKYMARK_SOURCE_REVISION");
                if (string.IsNullOrWhiteSpace(source)) throw new BuildFailedException("SKYMARK_SOURCE_REVISION must identify the build input.");
                var identity = DeriveBuildIdentity(source);
                Directory.CreateDirectory("Assets/Proof/Resources");
                File.WriteAllText("Assets/Proof/Resources/build-identity.json", JsonConvert.SerializeObject(identity, Formatting.Indented));
                AssetDatabase.Refresh();
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Required("SKYMARK_SIGNING_KEYSTORE");
                PlayerSettings.Android.keyaliasName = Required("SKYMARK_SIGNING_ALIAS");
                PlayerSettings.Android.keystorePass = Required("SKYMARK_SIGNING_PASSWORD");
                PlayerSettings.Android.keyaliasPass = PlayerSettings.Android.keystorePass;
                EditorUserBuildSettings.buildAppBundle = false;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(), target = BuildTarget.Android,
                    locationPathName = Path.Combine(output, "skymark-proof.apk"), options = BuildOptions.Development
                });
                if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Android build failed: " + report.summary.result);
                File.Copy("Assets/Proof/Resources/build-identity.json", Path.Combine(output, "build-identity.json"), true);
            }
            finally
            {
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasPass = "";
                PlayerSettings.Android.keystoreName = "";
                PlayerSettings.Android.keyaliasName = "";
                PlayerSettings.Android.useCustomKeystore = false;
                AssetDatabase.SaveAssets();
            }
        }

        // Derives every version in the build identity from the actual resolved
        // inputs: the package lock, the vendored Extensions tarball, the
        // toolchain metadata files and the gradle template's provenance lock.
        // Nothing is hardcoded, so the identity cannot drift from the inputs.
        static JObject DeriveBuildIdentity(string source)
        {
            var packageLock = JObject.Parse(File.ReadAllText("Packages/packages-lock.json"));
            string arFoundation = LockedPackageVersion(packageLock, "com.unity.xr.arfoundation");
            string arcore = LockedPackageVersion(packageLock, "com.unity.xr.arcore");
            string extensionsArtifact = LockedPackageVersion(packageLock, "com.google.ar.core.arfoundation.extensions");
            string extensions = ExtensionsVersion(extensionsArtifact);
            string tarball = ResolvePackageArtifact(extensionsArtifact);
            string ndk = ToolchainMetadata(BundledAndroidPlayer(), "NDK", "source.properties", "Pkg.Revision");
            string jdk = ToolchainMetadata(BundledAndroidPlayer(), "OpenJDK", "release", "JAVA_RUNTIME_VERSION");
            var maven = PinnedAndroidMavenDependencies();
            return new JObject {
                ["schema"] = "skymark-build/1",
                ["source"] = source,
                ["unity"] = Application.unityVersion,
                ["arFoundation"] = arFoundation,
                ["arcore"] = arcore,
                ["extensions"] = extensions,
                ["extensionsArtifact"] = extensionsArtifact,
                ["extensionsSha256"] = Sha256File(tarball),
                ["api"] = (int)PlayerSettings.Android.targetSdkVersion,
                ["minApi"] = (int)PlayerSettings.Android.minSdkVersion,
                ["ndk"] = ndk,
                ["jdk"] = jdk,
                ["architecture"] = PlayerSettings.Android.targetArchitectures.ToString(),
                ["graphics"] = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).First().ToString(),
                ["androidMaven"] = new JObject(maven.Select(kv => new JProperty(kv.Key, kv.Value)))
            };
        }

        static string LockedPackageVersion(JObject packageLock, string packageId)
        {
            var version = (string)packageLock["dependencies"]?[packageId]?["version"];
            if (string.IsNullOrWhiteSpace(version))
                throw new BuildFailedException("Package " + packageId + " is not resolved in packages-lock.json.");
            return version;
        }

        // The Extensions package resolves from a vendored tarball whose lock
        // entry is "file:arcore-1.57.0-arf6.tgz"; the version is the artifact
        // stem, so the identity stays tied to the exact vendored bytes.
        static string ExtensionsVersion(string lockVersion)
        {
            string filename = lockVersion.StartsWith("file:") ? lockVersion.Substring("file:".Length) : lockVersion;
            string stem = filename.EndsWith(".tgz", StringComparison.OrdinalIgnoreCase)
                ? filename.Substring(0, filename.Length - 4) : filename;
            if (!stem.StartsWith("arcore-"))
                throw new BuildFailedException("Unexpected Extensions artifact name: " + filename);
            return stem.Substring("arcore-".Length);
        }

        static string ResolvePackageArtifact(string reference)
        {
            string filename = reference.StartsWith("file:", StringComparison.Ordinal)
                ? reference.Substring("file:".Length) : reference;
            string path = Path.Combine("Packages", filename);
            if (!File.Exists(path)) throw new BuildFailedException("Vendored Extensions artifact is missing: " + path);
            return path;
        }

        static string Sha256File(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(path))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        // The pinned route uses the Android toolchain bundled with the selected
        // editor, so provenance is read from the editor's own AndroidPlayer
        // directory rather than user-configured external tool paths.
        static string BundledAndroidPlayer()
        {
            string player = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines", "AndroidPlayer");
            if (!Directory.Exists(player))
                throw new BuildFailedException("The pinned editor has no bundled AndroidPlayer toolchain at " + player);
            return player;
        }

        // Reads a "key = value" or key="value" entry from a bundled toolchain
        // metadata file (NDK source.properties, JDK release), failing the build
        // when provenance is unavailable.
        static string ToolchainMetadata(string playerRoot, string tool, string file, string key)
        {
            string path = Path.Combine(playerRoot, tool, file);
            if (!File.Exists(path)) throw new BuildFailedException("Missing toolchain metadata: " + path);
            foreach (var line in File.ReadAllLines(path))
            {
                int eq = line.IndexOf('=');
                if (eq < 0 || line.Substring(0, eq).Trim() != key) continue;
                return line.Substring(eq + 1).Trim().Trim('"');
            }
            throw new BuildFailedException("Key " + key + " not found in " + path + ".");
        }

        // Collects the exact Android Maven versions from the gradle template's
        // force constraints and fails the build when a resolver-block spec is
        // floating without an exact matching force, so External Dependency
        // Manager regeneration cannot reintroduce floating inputs unnoticed.
        static Dictionary<string, string> PinnedAndroidMavenDependencies()
        {
            const string template = "Assets/Plugins/Android/mainTemplate.gradle";
            string[] lines = File.ReadAllLines(template);
            var forced = new Dictionary<string, string>();
            foreach (var line in lines)
            {
                var force = Regex.Match(line, "force\\s+'([^':]+):([^':]+):([^']+)'");
                if (force.Success) forced[force.Groups[1].Value + ":" + force.Groups[2].Value] = force.Groups[3].Value;
            }
            if (forced.Count == 0)
                throw new BuildFailedException("No pinned Android Maven force constraints in " + template + ".");
            bool inBlock = false;
            foreach (var line in lines)
            {
                if (line.Contains("Android Resolver Dependencies Start")) { inBlock = true; continue; }
                if (line.Contains("Android Resolver Dependencies End")) { inBlock = false; continue; }
                if (!inBlock) continue;
                var dep = Regex.Match(line, "implementation\\s+'([^':]+):([^':]+):([^']+)'");
                if (!dep.Success) continue;
                string key = dep.Groups[1].Value + ":" + dep.Groups[2].Value;
                if (dep.Groups[3].Value.Contains("+") &&
                    (!forced.TryGetValue(key, out var pinned) || pinned.Contains("+")))
                    throw new BuildFailedException("Dynamic Maven spec " + key + ":" + dep.Groups[3].Value +
                        " has no exact force constraint in " + template + ".");
            }
            return forced;
        }

        static string Required(string key)
        {
            string value = Environment.GetEnvironmentVariable(key);
            if (string.IsNullOrEmpty(value)) throw new BuildFailedException("Missing process-local setting: " + key);
            return value;
        }
    }
}
