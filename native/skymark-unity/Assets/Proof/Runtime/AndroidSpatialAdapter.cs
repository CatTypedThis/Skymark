using System;
using System.Collections;
using System.Collections.Generic;
using Google.XR.ARCoreExtensions;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Management;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace Skymark.Proof
{
    // Converts SDK observations only. Consent, persistence and lifecycle policy live in ProofJourney.
    public sealed class AndroidSpatialAdapter : MonoBehaviour
    {
        IProofClock clock;
        Action<ProviderObservation> deliver;
        GameObject providerRoot;
        AREarthManager earth;
        ARCoreExtensionsConfig configuration;
        ARCameraManager cameraManager;
        AROcclusionManager occlusion;
        CapabilityProfile capabilities = new CapabilityProfile();
        bool running, geospatialConfigured, vpsRequested;
        double lastFrameAt = double.NegativeInfinity;
        long? lastCameraTimestamp;
        VpsAvailabilityResult pendingVps;
        readonly Dictionary<TrackableId, ARStreetscapeGeometry> geometries = new Dictionary<TrackableId, ARStreetscapeGeometry>();
        public double? CameraFrameRateHz { get; private set; }
        public bool IsRequestingPermissions { get; private set; }

        public void Begin(IProofClock sourceClock, Action<ProviderObservation> observer)
        {
            clock = sourceClock;
            deliver = observer;
            StartCoroutine(InitializeProvider());
        }

        IEnumerator InitializeProvider()
        {
#if !UNITY_ANDROID || UNITY_EDITOR
            Report(ProviderFailure.Unsupported);
            yield break;
#else
            capabilities.NetworkPermission = Permission.HasUserAuthorizedPermission("android.permission.INTERNET") ? Capability.Supported : Capability.Unsupported;
            var pending = new HashSet<string>();
            foreach (string permission in new[] { Permission.Camera, Permission.FineLocation, Permission.CoarseLocation })
                if (!Permission.HasUserAuthorizedPermission(permission)) pending.Add(permission);
            if (pending.Count > 0)
            {
                IsRequestingPermissions = true;
                var callbacks = new PermissionCallbacks();
                callbacks.PermissionGranted += p => pending.Remove(p);
                callbacks.PermissionDenied += p => pending.Remove(p);
                callbacks.PermissionDeniedAndDontAskAgain += p => pending.Remove(p);
                var requested = new List<string>(pending).ToArray();
                Permission.RequestUserPermissions(requested, callbacks);
                double requestedAt = clock.ElapsedSeconds;
                while (pending.Count > 0 && clock.ElapsedSeconds - requestedAt < 30) yield return null;
                IsRequestingPermissions = false;
            }
            UpdatePermissions();
            if (!PermissionsReady()) { Report(ProviderFailure.Permission); yield break; }
            if (XRGeneralSettings.Instance == null || XRGeneralSettings.Instance.Manager == null)
            { Report(ProviderFailure.Service); yield break; }
            var manager = XRGeneralSettings.Instance.Manager;
            yield return manager.InitializeLoader();
            if (manager.activeLoader == null)
            { capabilities.ARCore = Capability.Unsupported; Report(ProviderFailure.Unsupported); yield break; }
            yield return ARSession.CheckAvailability();
            if (ARSession.state == ARSessionState.Unsupported)
            { capabilities.ARCore = Capability.Unsupported; Report(ProviderFailure.Unsupported); yield break; }
            if (ARSession.state == ARSessionState.NeedsInstall)
            { capabilities.ARCore = Capability.Pending; capabilities.ARCoreInstallation = "installation-or-update-required"; Report(ProviderFailure.PackageTooOld); yield break; }
            capabilities.ARCore = Capability.Supported;
            capabilities.ARCoreInstallation = "installed";
            CreateCameraScene();
            manager.StartSubsystems();
            providerRoot.SetActive(true);
            running = true;
#endif
        }

        void CreateCameraScene()
        {
            providerRoot = new GameObject("AR provider context");
            providerRoot.SetActive(false);
            var sessionObject = Child("AR Session", providerRoot.transform);
            var session = sessionObject.AddComponent<ARSession>();
            sessionObject.AddComponent<ARInputManager>();
            session.attemptUpdate = false;
            var originObject = Child("XR Origin", providerRoot.transform);
            var origin = originObject.AddComponent<XROrigin>();
            var offset = Child("Camera Offset", originObject.transform);
            var cameraObject = Child("AR Camera", offset.transform);
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 1000;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            cameraManager = cameraObject.AddComponent<ARCameraManager>();
            cameraManager.requestedFacingDirection = CameraFacingDirection.World;
            cameraManager.frameReceived += OnCameraFrame;
            cameraObject.AddComponent<ARCameraBackground>();
            var driver = cameraObject.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(new InputAction("Position", InputActionType.Value, "<XRHMD>/centerEyePosition"));
            driver.rotationInput = new InputActionProperty(new InputAction("Rotation", InputActionType.Value, "<XRHMD>/centerEyeRotation"));
            driver.trackingStateInput = new InputActionProperty(new InputAction("Tracking State", InputActionType.Value, "<XRHMD>/trackingState"));
            origin.CameraFloorOffsetObject = offset;
            origin.Camera = camera;
            earth = originObject.AddComponent<AREarthManager>();
            originObject.AddComponent<ARAnchorManager>();
            occlusion = cameraObject.AddComponent<AROcclusionManager>();
            occlusion.requestedEnvironmentDepthMode = EnvironmentDepthMode.Fastest;
            capabilities.DepthRequested = true;
            var streetscape = originObject.AddComponent<ARStreetscapeGeometryManager>();
            streetscape.StreetscapeGeometriesChanged += changes => {
                foreach (var geometry in changes.Added) geometries[geometry.trackableId] = geometry;
                foreach (var geometry in changes.Updated) geometries[geometry.trackableId] = geometry;
                foreach (var geometry in changes.Removed) geometries.Remove(geometry.trackableId);
            };
            configuration = ScriptableObject.CreateInstance<ARCoreExtensionsConfig>();
            configuration.GeospatialMode = GeospatialMode.Disabled;
            configuration.StreetscapeGeometryMode = StreetscapeGeometryMode.Disabled;
            var extensions = originObject.AddComponent<ARCoreExtensions>();
            extensions.Session = session;
            extensions.Origin = origin;
            extensions.CameraManager = cameraManager;
            extensions.ARCoreExtensionsConfig = configuration;
        }

        static GameObject Child(string name, Transform parent)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            return child;
        }

        void OnCameraFrame(ARCameraFrameEventArgs frame)
        {
            if (frame.timestampNs.HasValue && frame.timestampNs != lastCameraTimestamp)
            {
                lastCameraTimestamp = frame.timestampNs;
                lastFrameAt = clock.ElapsedSeconds;
            }
            if (cameraManager.currentConfiguration.HasValue) CameraFrameRateHz = cameraManager.currentConfiguration.Value.framerate;
            capabilities.CameraFrameRateHz = CameraFrameRateHz;
        }

        void Update()
        {
            if (!running) return;
            UpdatePermissions();
            if (!PermissionsReady())
            {
                Report(ProviderFailure.Permission);
                Stop();
                return;
            }
            var support = earth.IsGeospatialModeSupported(GeospatialMode.Enabled);
            capabilities.Geospatial = support == FeatureSupported.Supported ? Capability.Supported :
                support == FeatureSupported.Unsupported ? Capability.Unsupported : Capability.Pending;
            if (support == FeatureSupported.Unsupported) { Report(ProviderFailure.Unsupported); Stop(); return; }
            if (!geospatialConfigured && support == FeatureSupported.Supported)
            {
                configuration.GeospatialMode = GeospatialMode.Enabled;
                configuration.StreetscapeGeometryMode = StreetscapeGeometryMode.Enabled;
                geospatialConfigured = true;
            }
            capabilities.NetworkReachable = Application.internetReachability != NetworkReachability.NotReachable;
            if (occlusion.subsystem != null)
                capabilities.Depth = occlusion.subsystem.subsystemDescriptor.environmentDepthImageSupported == Supported.Supported ? Capability.Supported :
                    occlusion.subsystem.subsystemDescriptor.environmentDepthImageSupported == Supported.Unsupported ? Capability.Unsupported : Capability.Unknown;
            capabilities.DepthObserved = clock.ElapsedSeconds - lastFrameAt <= 1 && occlusion.currentEnvironmentDepthMode != EnvironmentDepthMode.Disabled && occlusion.TryGetEnvironmentDepthTexture(out _);
            capabilities.Streetscape = geometries.Count > 0 ? Capability.Supported : geospatialConfigured ? Capability.Pending : Capability.NotRequested;
            if (!geospatialConfigured) { Report(ProviderFailure.None); return; }
            var observation = new ProviderObservation { ObservedAt = lastFrameAt, Capabilities = capabilities, ProviderCode = (int)earth.EarthState };
            observation.SessionTracking = ARSession.state == ARSessionState.SessionTracking ? ProviderTrackingState.Tracking : ProviderTrackingState.None;
            observation.EarthTracking = earth.EarthTrackingState == TrackingState.Tracking ? ProviderTrackingState.Tracking :
                earth.EarthTrackingState == TrackingState.Limited ? ProviderTrackingState.Limited : ProviderTrackingState.None;
            switch (earth.EarthState)
            {
                case EarthState.ErrorNotAuthorized: observation.Failure = ProviderFailure.Authorization; break;
                case EarthState.ErrorResourcesExhausted: observation.Failure = ProviderFailure.Quota; break;
                case EarthState.ErrorPackageTooOld: observation.Failure = ProviderFailure.PackageTooOld; break;
                case EarthState.ErrorInternal: observation.Failure = ProviderFailure.Service; break;
            }
            if (earth.EarthState == EarthState.Enabled && earth.EarthTrackingState == TrackingState.Tracking && ARSession.state == ARSessionState.SessionTracking)
            {
                var pose = earth.CameraGeospatialPose;
                observation.Tracking = true;
                observation.Pose = new EarthPose { Latitude = pose.Latitude, Longitude = pose.Longitude, Altitude = pose.Altitude,
                    HorizontalAccuracy = pose.HorizontalAccuracy, VerticalAccuracy = pose.VerticalAccuracy,
                    YawAccuracy = pose.OrientationYawAccuracy,
                    EastUpNorthRotation = new double[] { pose.EunRotation.x, pose.EunRotation.y, pose.EunRotation.z, pose.EunRotation.w } };
                if (!vpsRequested) { vpsRequested = true; capabilities.Vps = Capability.Pending; StartCoroutine(CheckVps(pose.Latitude, pose.Longitude)); }
            }
            observation.Vps = TakePendingVps();
            deliver(observation);
        }

        IEnumerator CheckVps(double latitude, double longitude)
        {
            var promise = AREarthManager.CheckVpsAvailabilityAsync(latitude, longitude);
            yield return promise;
            capabilities.Vps = VpsResultMap.CapabilityOf(promise.Result);
            pendingVps = VpsResultMap.Result(promise.Result, clock.ElapsedSeconds);
        }

        // The completed VPS result is delivered once, with whatever Earth and session
        // tracking state happens to be current; it never depends on Earth tracking.
        VpsAvailabilityResult TakePendingVps()
        {
            var result = pendingVps;
            pendingVps = null;
            return result;
        }

        void Report(ProviderFailure failure) => deliver(new ProviderObservation {
            ObservedAt = clock.ElapsedSeconds, Failure = failure, Capabilities = capabilities, Vps = TakePendingVps() });

        void UpdatePermissions()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            capabilities.CameraPermission = Permission.HasUserAuthorizedPermission(Permission.Camera) ? Capability.Supported : Capability.Unsupported;
            capabilities.LocationPermission = Permission.HasUserAuthorizedPermission(Permission.FineLocation) ? LocationPermission.Precise :
                Permission.HasUserAuthorizedPermission(Permission.CoarseLocation) ? LocationPermission.Approximate : LocationPermission.Denied;
#endif
        }

        bool PermissionsReady() => capabilities.CameraPermission == Capability.Supported && capabilities.LocationPermission == LocationPermission.Precise;

        public void Stop()
        {
            running = false;
            StopAllCoroutines();
            if (cameraManager != null) cameraManager.frameReceived -= OnCameraFrame;
            if (providerRoot != null) { providerRoot.SetActive(false); Destroy(providerRoot); providerRoot = null; }
            var manager = XRGeneralSettings.Instance?.Manager;
            if (manager != null && manager.isInitializationComplete) { manager.StopSubsystems(); manager.DeinitializeLoader(); }
            if (configuration != null) Destroy(configuration);
        }

        void OnDestroy() { Stop(); }
    }
}
