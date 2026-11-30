using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Skymark.Proof
{
    public interface IProofClock
    {
        double ElapsedSeconds { get; }
        DateTime UtcNow { get; }
    }

    [Serializable] public class DeviceProfile
    {
        public string Model, Build, Android, Arcore, DeviceLabel;
        public string Unity, ArFoundation = "6.3.5", XRPlugin = "6.3.5", Extensions = "1.57.0-arf6";
        public string ThermalState = "unknown-not-exposed";
        public string EvidenceSource = "unknown";
        public double? CameraFrameRateHz;
    }

    public enum ProviderFailure { None, Authorization, Quota, Network, Service, Permission, Unsupported, Tracking, PackageTooOld }
    public enum Capability { Unknown, NotRequested, Pending, Supported, Unsupported, Failed }
    public enum LocationPermission { Unknown, Denied, Approximate, Precise }
    public enum ProviderTrackingState { Unknown, NotRequested, Tracking, Limited, None }

    [Serializable] public class CapabilityProfile
    {
        public Capability ARCore, Geospatial, Depth, Vps, Streetscape;
        public Capability CameraPermission, NetworkPermission;
        public LocationPermission LocationPermission;
        public bool NetworkReachable, DepthRequested, DepthObserved;
        public string GeospatialDepthContribution = "unknown-not-separable";
        public string NetworkReachabilitySource = "Unity-reachability-heuristic-not-service-verification";
        public string ARCoreInstallation = "unknown", StreetscapeTypeAndQuality = "unknown-not-observed";
        public double? StreetscapeObservedRangeMetres, CameraFrameRateHz;
    }

    [Serializable] public class EarthPose
    {
        public double? Latitude, Longitude, Altitude, HorizontalAccuracy, VerticalAccuracy, YawAccuracy;
        public double[] EastUpNorthRotation;
    }

    public sealed class ProviderObservation
    {
        public bool Tracking;
        public double ObservedAt;
        public EarthPose Pose;
        public ProviderFailure Failure;
        public int? ProviderCode;
        public ProviderTrackingState SessionTracking, EarthTracking;
        public CapabilityProfile Capabilities = new CapabilityProfile();
        public VpsAvailabilityResult Vps;
    }

    // Normalized VPS availability evidence. It is coverage evidence about a place,
    // independent of the Earth tracking state at delivery time.
    public sealed class VpsAvailabilityResult
    {
        public string Outcome, RawResult;
        public double ObservedAt;
    }

    // This is the application boundary used by the camera, review and scenario tests.
    // Provider input is external; storage and export are always the real implementation.
    public sealed class ProofJourney
    {
        // Versioned behavioural policy: one-second pose freshness, thirty-second preflight
        // milestone, one consented pose per session, material-observation deduplication,
        // and the default redaction profile. Bump the version when any of these change.
        public const string ProofPolicyId = "skymark-proof-policy/1";

        readonly IProofClock clock;
        readonly string path;
        readonly List<JObject> records = new List<JObject>();
        readonly string clockEpoch = Guid.NewGuid().ToString("N");
        string sessionId;
        bool preciseConsent;
        EarthPose currentPose;
        double sessionStarted, lastPoseAt;
        double? firstPoseElapsed;
        int observationCount;
        string lastContext;
        bool preflightTimedOut;
        bool precisePoseRetained;
        public bool CanProcessProvider { get; private set; }
        public string Status { get; private set; } = "ready";
        public string StorageError { get; private set; }
        public EarthPose CurrentPose => currentPose == null ? null : JsonConvert.DeserializeObject<EarthPose>(JsonConvert.SerializeObject(currentPose));

        public ProofJourney(string directory, IProofClock clock)
        {
            this.clock = clock;
            path = Path.Combine(directory, "proof-journal-v1.jsonl");
            try
            {
                Directory.CreateDirectory(directory);
                if (!File.Exists(path)) return;
                byte[] bytes = File.ReadAllBytes(path);
                int offset = 0;
                var transactions = new HashSet<string>();
                while (offset < bytes.Length)
                {
                    int newline = Array.IndexOf(bytes, (byte)10, offset);
                    if (newline < 0)
                    {
                        byte[] tail = bytes.Skip(offset).ToArray();
                        string quarantine = Path.Combine(directory, "incomplete-" + Guid.NewGuid().ToString("N") + ".bin");
                        using (var preserved = new FileStream(quarantine, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        { preserved.Write(tail, 0, tail.Length); preserved.Flush(true); }
                        using (var journal = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read))
                        { journal.SetLength(offset); journal.Flush(true); }
                        Append(new JObject { ["kind"] = "journal-recovery", ["outcome"] = "incomplete-tail-preserved",
                            ["preservedBytes"] = tail.Length, ["tailChecksum"] = Digest(Convert.ToBase64String(tail)) });
                        break;
                    }
                    JObject envelope = JObject.Parse(Encoding.UTF8.GetString(bytes, offset, newline - offset));
                    if (!TryJournalInteger(envelope["schema"], out long schema) || schema != 1)
                    { StorageError = "schema-incompatible"; break; }
                    string payload = JournalString(envelope["payload"]);
                    string transaction = JournalString(envelope["transactionId"]);
                    if (!TryJournalInteger(envelope["sequence"], out long sequence) || sequence != records.Count + 1 ||
                        payload == null || !Guid.TryParseExact(transaction, "N", out _) ||
                        !transactions.Add(transaction) || JournalString(envelope["checksum"]) != TransactionDigest(sequence, transaction, payload))
                    { StorageError = "journal-corruption"; break; }
                    var record = JObject.Parse(payload);
                    if (!TryJournalInteger(record["journalSequence"], out long recordSequence) || recordSequence != sequence ||
                        JournalString(record["transactionId"]) != transaction || JournalString(record["kind"]) == null ||
                        (record["sessionId"] != null && JournalString(record["sessionId"]) == null) ||
                        (record["proofPolicy"] != null && JournalString(record["proofPolicy"]) == null) ||
                        (record["rawResult"] != null && JournalString(record["rawResult"]) == null) ||
                        (record["outcome"] != null && JournalString(record["outcome"]) == null))
                    { StorageError = "journal-corruption"; break; }
                    records.Add(record);
                    offset = newline + 1;
                }
                if (StorageError == null)
                {
                    var unfinished = records.Where(r => (string)r["kind"] == "session-start")
                        .Select(r => (string)r["sessionId"])
                        .Except(records.Where(r => (string)r["kind"] == "session-end").Select(r => (string)r["sessionId"])).ToArray();
                    foreach (string unfinishedSession in unfinished)
                        Append(new JObject { ["kind"] = "session-end", ["sessionId"] = unfinishedSession,
                            ["outcome"] = "interrupted", ["reason"] = "previous-process-ended-without-session-completion" });
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is JsonException || error is FormatException)
            { StorageError = "journal-unreadable"; }
            if (StorageError != null) Status = "storage-failed";
        }

        public string StartSession(bool providerAcknowledged, bool preciseEvidenceConsent, DeviceProfile device)
        {
            EnsureWritable();
            if (sessionId != null) throw new InvalidOperationException("Finish the current session first.");
            string id = Guid.NewGuid().ToString("N");
            Append(new JObject { ["kind"] = "session-start", ["sessionId"] = id, ["proofPolicy"] = ProofPolicyId,
                ["providerAcknowledged"] = providerAcknowledged, ["preciseEvidenceConsent"] = preciseEvidenceConsent,
                ["device"] = SelectScalars(JObject.FromObject(device), DeviceFields),
                ["outcome"] = providerAcknowledged ? "pending" : "provider-acknowledgement-refused" });
            sessionId = id;
            preciseConsent = preciseEvidenceConsent;
            sessionStarted = clock.ElapsedSeconds;
            firstPoseElapsed = null;
            observationCount = 0;
            lastContext = null;
            preflightTimedOut = false;
            precisePoseRetained = false;
            currentPose = null;
            CanProcessProvider = providerAcknowledged;
            Status = providerAcknowledged ? "pending" : "provider-acknowledgement-refused";
            return id;
        }

        public void Observe(ProviderObservation observation)
        {
            if (!CanProcessProvider || sessionId == null) throw new InvalidOperationException("Provider processing has not been acknowledged.");
            bool valid = observation.Tracking && observation.Failure == ProviderFailure.None &&
                observation.ObservedAt <= clock.ElapsedSeconds && clock.ElapsedSeconds - observation.ObservedAt <= 1 && ValidPose(observation.Pose);
            string outcome = observation.Failure == ProviderFailure.None ? (valid ? "earth-tracking" : "pose-unavailable") : FailureName(observation.Failure);
            observationCount++;
            currentPose = valid ? JsonConvert.DeserializeObject<EarthPose>(JsonConvert.SerializeObject(observation.Pose)) : null;
            if (valid)
            {
                lastPoseAt = observation.ObservedAt;
                if (!firstPoseElapsed.HasValue) firstPoseElapsed = clock.ElapsedSeconds - sessionStarted;
            }
            if (observation.Vps != null)
                Append(new JObject { ["kind"] = "vps-availability", ["sessionId"] = sessionId,
                    ["outcome"] = observation.Vps.Outcome, ["rawResult"] = observation.Vps.RawResult,
                    ["observedAtMonotonicSeconds"] = Nonnegative(observation.Vps.ObservedAt),
                    ["sessionTracking"] = observation.SessionTracking.ToString(), ["earthTracking"] = observation.EarthTracking.ToString() });
            string context = outcome + ":" + observation.ProviderCode + ":" + observation.SessionTracking + ":" +
                observation.EarthTracking + ":" + JsonConvert.SerializeObject(observation.Capabilities);
            if (context == lastContext) { Status = outcome; return; }
            var record = new JObject { ["kind"] = "provider-observation", ["sessionId"] = sessionId,
                ["outcome"] = outcome, ["providerCode"] = observation.ProviderCode,
                ["sessionTracking"] = observation.SessionTracking.ToString(), ["earthTracking"] = observation.EarthTracking.ToString(),
                ["anchorTracking"] = "not-requested-no-beacon-in-ticket-01",
                ["observedAtMonotonicSeconds"] = Nonnegative(observation.ObservedAt),
                ["capabilities"] = SelectScalars(JObject.FromObject(observation.Capabilities), CapabilityFields),
                ["pose"] = new JObject { ["availability"] = valid ? "available" : "unavailable",
                    ["reason"] = valid ? "earth-tracking-provider-estimate" : outcome,
                    ["horizontalAccuracyMetres"] = valid ? Nonnegative(observation.Pose.HorizontalAccuracy) : null,
                    ["verticalAccuracyMetres"] = valid ? Nonnegative(observation.Pose.VerticalAccuracy) : null,
                    ["yawAccuracyDegrees"] = valid ? Nonnegative(observation.Pose.YawAccuracy) : null,
                    ["missingEstimateReason"] = "null-means-not-exposed-or-invalid" } };
            bool retainPose = valid && preciseConsent && !precisePoseRetained;
            if (retainPose)
                record["precise"] = new JObject { ["latitude"] = observation.Pose.Latitude, ["longitude"] = observation.Pose.Longitude,
                    ["ellipsoidAltitudeMetres"] = observation.Pose.Altitude,
                    ["coordinateReference"] = "WGS84", ["rotationFrame"] = "east-up-north (Unity Extensions convention)",
                    ["rotation"] = observation.Pose.EastUpNorthRotation == null ? JValue.CreateNull() : JArray.FromObject(observation.Pose.EastUpNorthRotation) };
            Append(record);
            if (retainPose) precisePoseRetained = true;
            lastContext = context;
            Status = outcome;
        }

        public void Tick()
        {
            if (sessionId != null && CanProcessProvider && !firstPoseElapsed.HasValue && !preflightTimedOut && clock.ElapsedSeconds - sessionStarted >= 30)
            {
                Append(new JObject { ["kind"] = "preflight-milestone", ["sessionId"] = sessionId,
                    ["outcome"] = "preflight-timed-out", ["thresholdSeconds"] = 30,
                    ["elapsedSeconds"] = clock.ElapsedSeconds - sessionStarted, ["reason"] = "no-valid-earth-pose-at-thirty-seconds" });
                preflightTimedOut = true;
                Status = "preflight-timed-out";
            }
            if (currentPose == null || clock.ElapsedSeconds - lastPoseAt <= 1) return;
            currentPose = null;
            lastContext = null;
            if (sessionId != null && StorageError == null)
                Append(new JObject { ["kind"] = "provider-observation", ["sessionId"] = sessionId,
                    ["outcome"] = "pose-stale", ["pose"] = new JObject { ["availability"] = "unavailable", ["reason"] = "older-than-one-second" } });
            Status = "pose-stale";
        }

        public string ReviewJson() => new JArray(records.Select(r => r.DeepClone())).ToString();

        public void SetLocalPreciseEvidenceConsent(bool consent)
        {
            if (sessionId == null) throw new InvalidOperationException("No session is active.");
            preciseConsent = consent;
            lastContext = null;
            Append(new JObject { ["kind"] = "local-consent", ["sessionId"] = sessionId, ["preciseEvidenceConsent"] = consent,
                ["outcome"] = consent ? "local-precise-consent-granted" : "local-precise-consent-revoked" });
        }

        public void RevokeProviderAcknowledgement()
        {
            CanProcessProvider = false;
            currentPose = null;
            FinishSession("provider-consent-revoked");
        }

        public void FinishSession() => FinishSession("completed");
        public void InterruptSession() => FinishSession("interrupted");

        void FinishSession(string outcome)
        {
            if (sessionId == null) return;
            Append(new JObject { ["kind"] = "session-end", ["sessionId"] = sessionId, ["outcome"] = outcome,
                ["summary"] = new JObject { ["providerObservationCount"] = observationCount,
                    ["firstEarthPoseElapsedSeconds"] = firstPoseElapsed,
                    ["elapsedSeconds"] = clock.ElapsedSeconds - sessionStarted,
                    ["stability"] = "not-measured-ticket-02", ["accuracyGate"] = "not-independently-tested" } });
            sessionId = null;
            CanProcessProvider = false;
            currentPose = null;
            Status = outcome;
        }

        public string ExportRedacted()
        {
            return new JObject { ["schema"] = "skymark-proof-redacted/1", ["journalBoundary"] = records.Count,
                ["storageError"] = StorageError,
                ["manifest"] = new JObject { ["bundleVersion"] = 1, ["journalSchemaVersion"] = 1,
                    ["proofPolicy"] = ProofPolicyId,
                    ["recordCount"] = records.Count, ["redactionProfile"] = "default-allowlisted-fields/1",
                    ["scope"] = "live-sessions-ticket-01", ["mediaIncluded"] = false, ["preciseEvidenceIncluded"] = false },
                ["counts"] = new JObject {
                    ["sessionsStarted"] = records.Count(r => (string)r["kind"] == "session-start"),
                    ["sessionsCompleted"] = records.Count(r => (string)r["kind"] == "session-end" && (string)r["outcome"] == "completed"),
                    ["sessionsInterrupted"] = records.Count(r => (string)r["kind"] == "session-end" && (string)r["outcome"] == "interrupted"),
                    ["providerAcknowledgementRefusals"] = records.Count(r => (string)r["outcome"] == "provider-acknowledgement-refused"),
                    ["providerConsentRevocations"] = records.Count(r => (string)r["outcome"] == "provider-consent-revoked"),
                    ["providerObservationTransitions"] = records.Count(r => (string)r["kind"] == "provider-observation"),
                    ["vpsResults"] = records.Count(r => (string)r["kind"] == "vps-availability"),
                    ["preflightTimeouts"] = records.Count(r => (string)r["outcome"] == "preflight-timed-out") },
                ["gates"] = new JObject { ["spatialAccuracy"] = "not-tested", ["stability"] = "not-tested-ticket-02",
                    ["targeting"] = "not-tested", ["crossSessionRecovery"] = "not-tested", ["occlusion"] = "not-tested", ["arrival"] = "not-tested" },
                ["selection"] = "all-local-sessions", ["records"] = new JArray(records.Select(Redact)),
                ["omissions"] = new JArray("exact spatial data", "media", "credentials", "free-text notes", "provider payloads"),
                ["limitation"] = "Cannot reconstruct places or independently score spatial error." }.ToString();
        }

        static JObject Redact(JObject source)
        {
            var result = SelectScalars(source, "kind", "sessionId", "proofPolicy", "providerAcknowledged", "preciseEvidenceConsent", "outcome",
                "utc", "monotonicSeconds", "clockEpoch", "recordId", "transactionId", "journalSequence", "providerCode",
                "sessionTracking", "earthTracking", "anchorTracking", "observedAtMonotonicSeconds", "rawResult", "preservedBytes", "tailChecksum",
                "reason", "thresholdSeconds", "elapsedSeconds");
            if (source["device"] is JObject device) result["device"] = SelectScalars(device, DeviceFields);
            if (source["capabilities"] is JObject capabilities) result["capabilities"] = SelectScalars(capabilities, CapabilityFields);
            if (source["pose"] is JObject pose) result["pose"] = SelectScalars(pose, "availability", "reason", "horizontalAccuracyMetres", "verticalAccuracyMetres", "yawAccuracyDegrees", "missingEstimateReason");
            if (source["summary"] is JObject summary) result["summary"] = SelectScalars(summary, "providerObservationCount", "firstEarthPoseElapsedSeconds", "elapsedSeconds", "stability", "accuracyGate");
            result["spatialRedaction"] = "exact-location-and-viewpoint-omitted";
            return result;
        }

        static readonly string[] DeviceFields = { "Model", "Build", "Android", "Arcore", "DeviceLabel", "Unity", "ArFoundation", "XRPlugin", "Extensions", "ThermalState", "CameraFrameRateHz", "EvidenceSource" };
        static readonly string[] CapabilityFields = { "ARCore", "Geospatial", "Depth", "Vps", "Streetscape", "CameraPermission", "NetworkPermission", "LocationPermission", "NetworkReachable", "DepthRequested", "DepthObserved", "GeospatialDepthContribution", "NetworkReachabilitySource", "ARCoreInstallation", "StreetscapeTypeAndQuality", "StreetscapeObservedRangeMetres", "CameraFrameRateHz" };

        static JObject SelectScalars(JObject source, params string[] fields)
        {
            var selected = new JObject();
            foreach (string field in fields)
                if (source.TryGetValue(field, out JToken value)) selected[field] = value is JValue ? value.DeepClone() : JValue.CreateNull();
            return selected;
        }

        static bool ValidPose(EarthPose pose) => pose != null && Finite(pose.Latitude) && Math.Abs(pose.Latitude.Value) <= 90 &&
            Finite(pose.Longitude) && Math.Abs(pose.Longitude.Value) <= 180 && Finite(pose.Altitude);
        static bool Finite(double? value) => value.HasValue && !double.IsNaN(value.Value) && !double.IsInfinity(value.Value);
        static double? Nonnegative(double? value) => Finite(value) && value >= 0 ? value : null;
        static string FailureName(ProviderFailure failure)
        {
            switch (failure)
            {
                case ProviderFailure.Authorization: return "authorization-failed";
                case ProviderFailure.Quota: return "quota-exhausted";
                case ProviderFailure.Network: return "network-unavailable";
                case ProviderFailure.Permission: return "permission-refused";
                case ProviderFailure.Unsupported: return "unsupported";
                case ProviderFailure.Tracking: return "tracking-unavailable";
                case ProviderFailure.PackageTooOld: return "provider-update-required";
                default: return "service-failed";
            }
        }

        void Append(JObject record)
        {
            EnsureWritable();
            string transaction = Guid.NewGuid().ToString("N");
            long sequence = records.Count + 1;
            record["utc"] = clock.UtcNow.ToString("O");
            record["monotonicSeconds"] = clock.ElapsedSeconds;
            record["clockEpoch"] = clockEpoch;
            record["recordId"] = Guid.NewGuid().ToString("N");
            record["transactionId"] = transaction;
            record["journalSequence"] = sequence;
            string payload = record.ToString(Formatting.None);
            var envelope = new JObject { ["schema"] = 1, ["sequence"] = sequence,
                ["transactionId"] = transaction, ["payload"] = payload, ["checksum"] = TransactionDigest(sequence, transaction, payload) };
            byte[] bytes = Encoding.UTF8.GetBytes(envelope.ToString(Formatting.None) + "\n");
            try
            {
                using (var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read))
                { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                StorageError = "journal-write-failed";
                CanProcessProvider = false;
                currentPose = null;
                Status = "storage-failed";
                throw;
            }
            records.Add(record);
        }

        void EnsureWritable()
        {
            if (StorageError != null) throw new IOException("Recording is stopped: " + StorageError);
        }

        static string JournalString(JToken token) => token != null && token.Type == JTokenType.String ? (string)token : null;

        static bool TryJournalInteger(JToken token, out long value)
        {
            value = 0;
            return token != null && token.Type == JTokenType.Integer &&
                long.TryParse(token.ToString(Formatting.None), System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture, out value);
        }

        static string TransactionDigest(long sequence, string transaction, string payload) =>
            Digest("1\n" + sequence.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\n" + transaction + "\n" + payload);

        static string Digest(string payload)
        {
            using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(payload)));
        }
    }
}
