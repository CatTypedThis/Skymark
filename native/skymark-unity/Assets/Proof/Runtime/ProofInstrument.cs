using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Skymark.Proof
{
    public sealed class ProofInstrument : MonoBehaviour
    {
        ProofJourney journey;
        readonly RuntimeClock clock = new RuntimeClock();
        AndroidSpatialAdapter adapter;
        string view = "consent", preview, exportStatus, fatalError;
        bool providerAcknowledged, localPreciseConsent, sessionActive;
        Vector2 reviewScroll;
        DeviceProfile device;

        void Awake()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            try
            {
                string directory = PrivateDirectory();
                journey = new ProofJourney(directory, clock);
                device = ReadDeviceProfile(directory);
                if (journey.StorageError != null) view = "review";
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            { fatalError = "Private evidence storage is unavailable. Recording cannot start."; }
        }

        static string PrivateDirectory()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var files = activity.Call<AndroidJavaObject>("getNoBackupFilesDir"))
                return Path.Combine(files.Call<string>("getAbsolutePath"), "proof");
#else
            return Path.Combine(Application.persistentDataPath, "proof");
#endif
        }

        static DeviceProfile ReadDeviceProfile(string directory)
        {
            var build = Resources.Load<TextAsset>("build-identity");
            var identity = build == null ? null : JObject.Parse(build.text);
            var profile = new DeviceProfile { Model = SystemInfo.deviceModel, Android = SystemInfo.operatingSystem,
                Unity = Application.unityVersion, Build = identity == null ? "editor-unbuilt" : (string)identity["source"],
                Arcore = "unknown-not-installed-or-not-exposed" };
            // Package versions come from the generated build identity derived at
            // build time; the DeviceProfile defaults are only an editor-unbuilt fallback.
            if (identity != null)
            {
                profile.ArFoundation = (string)identity["arFoundation"] ?? profile.ArFoundation;
                profile.XRPlugin = (string)identity["arcore"] ?? profile.XRPlugin;
                profile.Extensions = (string)identity["extensions"] ?? profile.Extensions;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            profile.EvidenceSource = "real-android-provider";
#else
            profile.EvidenceSource = "editor-refusal-not-device-evidence";
#endif
            Directory.CreateDirectory(directory);
            string labelPath = Path.Combine(directory, "device-label.txt");
            if (!File.Exists(labelPath)) File.WriteAllText(labelPath, Guid.NewGuid().ToString("N"));
            profile.DeviceLabel = File.ReadAllText(labelPath).Trim();
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                try
                {
                    using (var packages = activity.Call<AndroidJavaObject>("getPackageManager"))
                    using (var info = packages.Call<AndroidJavaObject>("getPackageInfo", "com.google.ar.core", 0))
                        profile.Arcore = info.Get<string>("versionName") + " (" + info.Call<long>("getLongVersionCode") + ")";
                }
                catch (AndroidJavaException) { profile.Arcore = "unknown-not-installed-or-not-visible"; }
                try
                {
                    using (var power = activity.Call<AndroidJavaObject>("getSystemService", "power"))
                        profile.ThermalState = "android-thermal-status:" + power.Call<int>("getCurrentThermalStatus");
                }
                catch (AndroidJavaException) { profile.ThermalState = "unknown-not-exposed"; }
            }
#endif
            return profile;
        }

        void StartSession()
        {
            Guard(() => {
                journey.StartSession(providerAcknowledged, localPreciseConsent, device);
                sessionActive = true;
                if (!providerAcknowledged) { journey.FinishSession(); sessionActive = false; view = "review"; return; }
                view = "live";
                adapter = gameObject.AddComponent<AndroidSpatialAdapter>();
                adapter.Begin(clock, observation => Guard(() => journey.Observe(observation)));
            });
        }

        void Update()
        {
            if (journey == null) return;
            Guard(() => journey.Tick());
            if (journey.StorageError != null && adapter != null) StopProvider();
        }

        void StopProvider()
        {
            if (adapter == null) return;
            adapter.Stop();
            Destroy(adapter);
            adapter = null;
        }

        void EndSession(bool interrupted)
        {
            StopProvider();
            Guard(() => { if (interrupted) journey.InterruptSession(); else journey.FinishSession(); });
            sessionActive = false;
            view = "review";
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && sessionActive && !(adapter != null && adapter.IsRequestingPermissions)) EndSession(true);
        }

        void OnApplicationQuit() { if (sessionActive) EndSession(true); }

        void Guard(Action action)
        {
            try { action(); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidOperationException)
            { exportStatus = "Recording stopped. Review the retained evidence and save a redacted report."; StopProvider(); }
        }

        public void OnExportResult(string status) { exportStatus = status; }

        void SavePreview()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity")) activity.Call("saveProof", preview);
            }
            catch (AndroidJavaException) { exportStatus = "export-picker-unavailable"; }
#else
            exportStatus = "Android document save is available on the phone.";
#endif
        }

        void OnGUI()
        {
            float scale = Screen.width / 430f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float height = Screen.height / scale;
            GUI.skin.label.fontSize = 16;
            GUI.skin.label.wordWrap = true;
            GUI.skin.button.fontSize = 16;
            GUI.skin.toggle.fontSize = 16;
            if (fatalError != null) { GUI.Label(new Rect(20, 40, 390, 180), fatalError); return; }
            if (journey == null) return;
            if (view == "live")
            {
                GUI.Box(new Rect(10, 20, 410, 100), "");
                GUI.Label(new Rect(24, 30, 382, 30), "Skymark Proof · " + journey.Status);
                GUI.Label(new Rect(24, 62, 382, 50), "Provider evidence only. Stability and spatial accuracy remain untested.");
                if (GUI.Button(new Rect(14, height - 156, 194, 48), "End and review")) EndSession(false);
                if (GUI.Button(new Rect(222, height - 156, 194, 48), "Stop Google session"))
                { StopProvider(); Guard(() => journey.RevokeProviderAcknowledgement()); sessionActive = false; view = "review"; }
                if (localPreciseConsent && GUI.Button(new Rect(14, height - 98, 402, 48), "Stop precise evidence recording"))
                { localPreciseConsent = false; Guard(() => journey.SetLocalPreciseEvidenceConsent(false)); }
                return;
            }
            GUI.Box(new Rect(0, 0, 430, height), "");
            GUILayout.BeginArea(new Rect(20, 30, 390, height - 60));
            GUILayout.Label("Skymark Proof");
            GUILayout.Space(16);
            if (view == "consent")
            {
                GUILayout.Label("This proof uses Google's ARCore service under Google's privacy policy.");
                if (GUILayout.Button("Google Privacy Policy", GUILayout.Height(40))) Application.OpenURL("https://policies.google.com/privacy");
                GUILayout.Space(12);
                GUILayout.Label("To power this session, Google will process sensor data (e.g., camera and location).");
                if (GUILayout.Button("Learn more about Google's processing", GUILayout.Height(40)))
                    Application.OpenURL("https://support.google.com/ar?p=how-google-play-services-for-ar-handles-your-data");
                providerAcknowledged = GUILayout.Toggle(providerAcknowledged, " I acknowledge and allow this processing", GUILayout.Height(52));
                GUILayout.Space(12);
                GUILayout.Label("Local precise evidence records an Earth pose in this app's private storage for later comparison. Camera images and video are never collected automatically. Existing consented evidence remains until deliberately purged.");
                localPreciseConsent = GUILayout.Toggle(localPreciseConsent, " Allow local precise evidence", GUILayout.Height(52));
                GUILayout.Label("Without local consent, this session retains capability, timing and refusal evidence only. Shared exports omit precise data.");
                GUILayout.Space(16);
                GUI.enabled = journey.StorageError == null;
                if (GUILayout.Button(providerAcknowledged ? "Start camera session" : "Keep refusal report", GUILayout.Height(54))) StartSession();
                GUI.enabled = true;
                if (GUILayout.Button("Review previous evidence", GUILayout.Height(46))) view = "review";
            }
            else if (view == "review")
            {
                GUILayout.Label("Local session evidence");
                if (journey.StorageError != null) GUILayout.Label("Recording unavailable: " + journey.StorageError + ". Existing valid evidence is preserved.");
                var records = JArray.Parse(journey.ReviewJson());
                GUILayout.Label(records.Count + " committed records. Unfinished sessions are marked interrupted after cold reopen.");
                reviewScroll = GUILayout.BeginScrollView(reviewScroll, GUILayout.MinHeight(120));
                foreach (var record in records.Reverse().Take(80))
                    GUILayout.Label((string)record["kind"] + ": " + ((string)record["outcome"] ?? "recorded"));
                GUILayout.EndScrollView();
                if (GUILayout.Button("Preview redacted export", GUILayout.Height(54))) { preview = journey.ExportRedacted(); view = "preview"; }
                if (GUILayout.Button("New session", GUILayout.Height(46))) { providerAcknowledged = false; localPreciseConsent = false; view = "consent"; }
            }
            else
            {
                var bundle = JObject.Parse(preview);
                GUILayout.Label("Redacted export preview");
                GUILayout.Label(bundle["records"].Count() + " committed records from all local sessions, up to journal transaction " + bundle["journalBoundary"] + ".");
                GUILayout.Space(14);
                GUILayout.Label("Included:");
                GUILayout.Label("- Pseudonymous session and device labels");
                GUILayout.Label("- Device and build versions");
                GUILayout.Label("- Capability and permission states");
                GUILayout.Label("- Provider result codes and failures");
                GUILayout.Label("- Timing, counts, and session outcomes");
                GUILayout.Label("- Pose availability and accuracy estimates");
                GUILayout.Space(10);
                GUILayout.Label("Omitted:");
                GUILayout.Label("- Exact locations and camera viewpoints");
                GUILayout.Label("- Provider payloads");
                GUILayout.Label("- Free-text notes");
                GUILayout.Label("- Imagery and other media");
                GUILayout.Label("- Credentials");
                GUILayout.Space(10);
                GUILayout.Label("Limits: cannot reconstruct places or independently score spatial error. All proof gates are marked not-tested.");
                GUILayout.Space(18);
                if (GUILayout.Button("Save redacted JSON…", GUILayout.Height(54))) SavePreview();
                if (GUILayout.Button("Cancel preview", GUILayout.Height(46))) { preview = null; view = "review"; }
            }
            if (exportStatus != null) GUILayout.Label(exportStatus);
            GUILayout.EndArea();
        }
    }

    public sealed class RuntimeClock : IProofClock
    {
        readonly Stopwatch stopwatch = Stopwatch.StartNew();
        public double ElapsedSeconds => stopwatch.Elapsed.TotalSeconds;
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
