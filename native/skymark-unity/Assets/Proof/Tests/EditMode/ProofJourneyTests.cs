using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Skymark.Proof.Tests
{
    public class ProofJourneyTests
    {
        string directory;
        readonly TestClock clock = new TestClock();

        [SetUp] public void SetUp() { clock.ElapsedSeconds = 0; directory = Path.Combine(Path.GetTempPath(), "skymark-test-" + Guid.NewGuid()); Directory.CreateDirectory(directory); }
        [TearDown] public void TearDown() { Directory.Delete(directory, true); }

        [Test] public void RefusedSessionSurvivesColdReopenAndExportsWithoutSpatialData()
        {
            var journey = new ProofJourney(directory, clock);
            string session = journey.StartSession(false, false, new DeviceProfile { Model = "test-phone", Build = "test-build" });
            Assert.That(journey.CanProcessProvider, Is.False);
            Assert.That(journey.Status, Is.EqualTo("provider-acknowledgement-refused"));
            journey.FinishSession();

            var reopened = new ProofJourney(directory, clock);
            var bundle = JObject.Parse(reopened.ExportRedacted());
            Assert.That((string)bundle["schema"], Is.EqualTo("skymark-proof-redacted/1"));
            Assert.That(bundle["records"].Count(), Is.EqualTo(2));
            Assert.That((string)bundle["records"][0]["sessionId"], Is.EqualTo(session));
            Assert.That((string)bundle["records"][1]["outcome"], Is.EqualTo("completed"));
            Assert.That(bundle.ToString(), Does.Not.Contain("latitude").And.Not.Contain("longitude"));
        }

        [Test] public void LivePoseRequiresTrackingAndLocalConsentWhileFailuresRemainExportable()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile { Model = "test-phone", Build = "test-build" });
            clock.ElapsedSeconds = 2;
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 2,
                Pose = new EarthPose { Latitude = 31.123456789, Longitude = 121.987654321, Altitude = 47.125,
                    HorizontalAccuracy = 0.8, VerticalAccuracy = 1.2, YawAccuracy = 0.3 } });
            Assert.That(journey.Status, Is.EqualTo("earth-tracking"));
            Assert.That(journey.ReviewJson(), Does.Not.Contain("31.123456789"));
            journey.FinishSession();

            journey.StartSession(true, true, new DeviceProfile { Model = "test-phone", Build = "test-build" });
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 2,
                Pose = new EarthPose { Latitude = 31.123456789, Longitude = 121.987654321, Altitude = 47.125 } });
            Assert.That(journey.ReviewJson(), Does.Contain("31.123456789"));
            clock.ElapsedSeconds = 3;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 3,
                Failure = ProviderFailure.Authorization, Pose = new EarthPose { Latitude = 99 } });
            Assert.That(journey.Status, Is.EqualTo("authorization-failed"));
            Assert.That(journey.CurrentPose, Is.Null);
            var bundle = journey.ExportRedacted();
            Assert.That(bundle, Does.Contain("authorization-failed").And.Not.Contain("31.123456789")
                .And.Not.Contain("latitude").And.Not.Contain("longitude").And.Not.Contain("47.125"));
            Assert.That(JObject.Parse(bundle)["records"].Last["pose"]["availability"].Value<string>(), Is.EqualTo("unavailable"));
        }

        [Test] public void TornFinalWritePreservesCommittedSessionAndClosesItAsInterruptedOnColdReplay()
        {
            var journey = new ProofJourney(directory, clock);
            string session = journey.StartSession(true, false, new DeviceProfile { Model = "test-phone" });
            File.AppendAllText(Path.Combine(directory, "proof-journal-v1.jsonl"), "{\"schema\":1,\"sequence\":2");

            var reopened = new ProofJourney(directory, clock);
            var records = JArray.Parse(reopened.ReviewJson());
            Assert.That(records.Any(r => (string)r["kind"] == "journal-recovery" && (string)r["outcome"] == "incomplete-tail-preserved"), Is.True);
            Assert.That(records.Any(r => (string)r["sessionId"] == session && (string)r["outcome"] == "interrupted"), Is.True);
            Assert.That(reopened.CanProcessProvider, Is.False);
            Assert.That(reopened.StorageError, Is.Null);
            reopened.StartSession(false, false, new DeviceProfile());
            reopened.FinishSession();
            var secondReopen = new ProofJourney(directory, clock);
            Assert.That(JArray.Parse(secondReopen.ReviewJson()).Count(r => (string)r["outcome"] == "interrupted"), Is.EqualTo(1));
        }

        [Test] public void RepeatedLiveUpdatesDoNotRetainATrajectoryAndStalePoseBecomesUnavailable()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            for (int i = 0; i < 120; i++)
            {
                clock.ElapsedSeconds = i / 10.0;
                journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = clock.ElapsedSeconds,
                    Pose = new EarthPose { Latitude = 31 + i / 10000.0, Longitude = 121, Altitude = 40 } });
            }
            Assert.That(JArray.Parse(journey.ReviewJson()).Count(r => r["precise"] != null), Is.EqualTo(1));
            clock.ElapsedSeconds = 13.1;
            journey.Tick();
            Assert.That(journey.Status, Is.EqualTo("pose-stale"));
            Assert.That(journey.CurrentPose, Is.Null);
            journey.FinishSession();
            var ending = JArray.Parse(journey.ReviewJson()).Last;
            Assert.That((int)ending["summary"]["providerObservationCount"], Is.EqualTo(120));
            Assert.That((double)ending["summary"]["firstEarthPoseElapsedSeconds"], Is.EqualTo(0));
        }

        [Test] public void CorruptCommittedTransactionStopsRecordingButPreservesExportablePrefix()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(false, false, new DeviceProfile());
            journey.FinishSession();
            string path = Path.Combine(directory, "proof-journal-v1.jsonl");
            var lines = File.ReadAllLines(path);
            var damaged = JObject.Parse(lines[1]);
            damaged["transactionId"] = "11111111111111111111111111111111";
            lines[1] = damaged.ToString(Newtonsoft.Json.Formatting.None);
            File.WriteAllLines(path, lines);
            byte[] original = File.ReadAllBytes(path);

            var reopened = new ProofJourney(directory, clock);
            Assert.That(reopened.StorageError, Is.EqualTo("journal-corruption"));
            Assert.Throws<IOException>(() => reopened.StartSession(true, true, new DeviceProfile()));
            Assert.That(JArray.Parse(reopened.ReviewJson()).Count, Is.EqualTo(1));
            Assert.That(reopened.ExportRedacted(), Does.Contain("journal-corruption"));
            Assert.That(File.ReadAllBytes(path), Is.EqualTo(original));
        }

        [TestCase("schema", "{}")]
        [TestCase("schema", "[]")]
        [TestCase("schema", "true")]
        [TestCase("schema", "\"1\"")]
        [TestCase("schema", "1.5")]
        [TestCase("schema", "2")]
        [TestCase("schema", "9223372036854775808")]
        [TestCase("schema", null)]
        [TestCase("sequence", "{}")]
        [TestCase("sequence", "[]")]
        [TestCase("sequence", "true")]
        [TestCase("sequence", "\"3\"")]
        [TestCase("sequence", "3.5")]
        [TestCase("sequence", "-1")]
        [TestCase("sequence", "9223372036854775808")]
        [TestCase("sequence", null)]
        [TestCase("transactionId", "{}")]
        [TestCase("transactionId", "\"not-a-guid\"")]
        [TestCase("payload", "[]")]
        [TestCase("payload", "null")]
        [TestCase("checksum", "{}")]
        [TestCase("record:journalSequence", "{}")]
        [TestCase("record:journalSequence", "9223372036854775808")]
        [TestCase("record:journalSequence", "\"3\"")]
        [TestCase("record:journalSequence", "-1")]
        [TestCase("record:journalSequence", null)]
        [TestCase("record:transactionId", "[]")]
        [TestCase("record:transactionId", "\"not-the-envelope-transaction\"")]
        [TestCase("record:kind", "{}")]
        [TestCase("record:sessionId", "[]")]
        [TestCase("record:outcome", "{}")]
        public void MalformedLaterTransactionPreservesReviewExportAndOriginalEvidence(string field, string json)
        {
            var journey = new ProofJourney(directory, clock);
            string session = journey.StartSession(false, false, new DeviceProfile());
            journey.FinishSession();
            string prefix = journey.ReviewJson();
            journey.StartSession(false, false, new DeviceProfile());
            string path = Path.Combine(directory, "proof-journal-v1.jsonl");
            var lines = File.ReadAllLines(path);
            var damaged = JObject.Parse(lines[2]);
            if (field.StartsWith("record:"))
            {
                var record = JObject.Parse((string)damaged["payload"]);
                string recordField = field.Substring("record:".Length);
                if (json == null) record.Remove(recordField);
                else record[recordField] = JToken.Parse(json);
                string payload = record.ToString(Newtonsoft.Json.Formatting.None);
                damaged["payload"] = payload;
                // Keep the envelope valid so replay must examine the damaged record.
                using (var sha = System.Security.Cryptography.SHA256.Create())
                    damaged["checksum"] = Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(
                        "1\n3\n" + (string)damaged["transactionId"] + "\n" + payload)));
            }
            else if (json == null) damaged.Remove(field);
            else damaged[field] = JToken.Parse(json);
            lines[2] = damaged.ToString(Newtonsoft.Json.Formatting.None);
            File.WriteAllLines(path, lines);
            byte[] original = File.ReadAllBytes(path);

            for (int reopen = 0; reopen < 2; reopen++)
            {
                var reopened = new ProofJourney(directory, clock);
                Assert.That(reopened.Status, Is.EqualTo("storage-failed"));
                Assert.That(reopened.StorageError, Is.Not.Null.And.Not.Empty);
                Assert.That(reopened.CanProcessProvider, Is.False);
                Assert.That(JToken.DeepEquals(JArray.Parse(reopened.ReviewJson()), JArray.Parse(prefix)), Is.True);
                var bundle = JObject.Parse(reopened.ExportRedacted());
                Assert.That((string)bundle["storageError"], Is.EqualTo(reopened.StorageError));
                Assert.That((int)bundle["journalBoundary"], Is.EqualTo(2));
                Assert.That((int)bundle["counts"]["sessionsCompleted"], Is.EqualTo(1));
                Assert.That((string)bundle["records"][0]["sessionId"], Is.EqualTo(session));
                Assert.Throws<IOException>(() => reopened.StartSession(true, true, new DeviceProfile()));
                Assert.That(File.ReadAllBytes(path), Is.EqualTo(original));
            }
        }

        [Test] public void RevokingConsentsStopsFurtherPreciseRetentionAndProviderProcessing()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            journey.SetLocalPreciseEvidenceConsent(false);
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 0,
                Pose = new EarthPose { Latitude = 31.123456789, Longitude = 121, Altitude = 40 } });
            Assert.That(journey.ReviewJson(), Does.Not.Contain("31.123456789"));
            journey.RevokeProviderAcknowledgement();
            Assert.That(journey.CanProcessProvider, Is.False);
            Assert.Throws<InvalidOperationException>(() => journey.Observe(new ProviderObservation()));
            Assert.That(journey.ExportRedacted(), Does.Contain("provider-consent-revoked"));
        }

        [Test] public void ThirtySecondTimeoutRemainsInEvidenceWhenEarthTrackingArrivesLate()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile());
            clock.ElapsedSeconds = 30;
            journey.Tick();
            Assert.That(journey.ExportRedacted(), Does.Contain("preflight-timed-out"));
            clock.ElapsedSeconds = 31;
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 31,
                Pose = new EarthPose { Latitude = 31, Longitude = 121, Altitude = 40 } });
            journey.FinishSession();
            var records = JArray.Parse(journey.ReviewJson());
            Assert.That((double)records.Last["summary"]["firstEarthPoseElapsedSeconds"], Is.EqualTo(31));
            Assert.That(records.Count(r => (string)r["outcome"] == "preflight-timed-out"), Is.EqualTo(1));
        }

        [Test] public void BackgroundingClosesTheSessionAsInterruptedAndNeverRestartsProviderProcessingOnReplay()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            clock.ElapsedSeconds = 5;
            journey.InterruptSession();
            Assert.That(journey.CanProcessProvider, Is.False);
            var reopened = new ProofJourney(directory, clock);
            Assert.That(JArray.Parse(reopened.ReviewJson()).Count(r => (string)r["outcome"] == "interrupted"), Is.EqualTo(1));
            Assert.That(reopened.CanProcessProvider, Is.False);
        }

        [Test] public void TrackingOnlyTransitionsRemainMaterialObservations()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            var pose = new EarthPose { Latitude = 31.123456789, Longitude = 121, Altitude = 40 };
            var capabilities = new CapabilityProfile();
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 0,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.Tracking,
                Capabilities = capabilities, Pose = pose });
            clock.ElapsedSeconds = 1;
            journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 1,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.Limited,
                Capabilities = capabilities, Pose = pose });
            clock.ElapsedSeconds = 2;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 2,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.None,
                Capabilities = capabilities, Pose = pose });
            clock.ElapsedSeconds = 3;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 3,
                SessionTracking = ProviderTrackingState.None, EarthTracking = ProviderTrackingState.None,
                Capabilities = capabilities, Pose = pose });
            clock.ElapsedSeconds = 4;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 4,
                SessionTracking = ProviderTrackingState.None, EarthTracking = ProviderTrackingState.None,
                Capabilities = capabilities, Pose = pose });
            var records = JArray.Parse(journey.ReviewJson());
            var transitions = records.Where(r => (string)r["kind"] == "provider-observation")
                .Select(r => (string)r["sessionTracking"] + "/" + (string)r["earthTracking"]).ToArray();
            Assert.That(transitions, Is.EqualTo(new[] { "Tracking/Tracking", "Tracking/Limited", "Tracking/None", "None/None" }));
            Assert.That(records.Count(r => r["precise"] != null), Is.EqualTo(1));
            var bundle = JObject.Parse(journey.ExportRedacted());
            Assert.That(bundle["records"].Count(r => (string)r["kind"] == "provider-observation"), Is.EqualTo(4));
        }

        [Test] public void ProofPolicyIdentitySurvivesColdReplayAndRedactedExport()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile());
            Assert.That((string)JArray.Parse(journey.ReviewJson()).First(r => (string)r["kind"] == "session-start")["proofPolicy"],
                Is.EqualTo("skymark-proof-policy/1"));
            journey.FinishSession();
            journey.StartSession(true, false, new DeviceProfile());

            var reopened = new ProofJourney(directory, clock);
            var replayed = JArray.Parse(reopened.ReviewJson());
            Assert.That(replayed.Count(r => (string)r["kind"] == "session-start" && (string)r["proofPolicy"] == "skymark-proof-policy/1"),
                Is.EqualTo(2));
            var bundle = JObject.Parse(reopened.ExportRedacted());
            Assert.That((string)bundle["manifest"]["proofPolicy"], Is.EqualTo("skymark-proof-policy/1"));
            Assert.That(bundle["records"].Count(r => (string)r["kind"] == "session-start" && (string)r["proofPolicy"] == "skymark-proof-policy/1"),
                Is.EqualTo(2));
        }

        [Test] public void VpsResultsAreRetainedIndependentlyOfEarthStatusAndObservationDeduplication()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile());
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 0,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.None,
                Vps = new VpsAvailabilityResult { Outcome = "vps-authorization-failed", RawResult = "ErrorNotAuthorized", ObservedAt = 0 } });
            clock.ElapsedSeconds = 1;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 1,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.None,
                Vps = new VpsAvailabilityResult { Outcome = "vps-unknown", RawResult = "Unknown", ObservedAt = 1 } });
            clock.ElapsedSeconds = 2;
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 2, Failure = ProviderFailure.Service,
                SessionTracking = ProviderTrackingState.None, EarthTracking = ProviderTrackingState.None,
                Vps = new VpsAvailabilityResult { Outcome = "vps-network-unavailable", RawResult = "ErrorNetworkConnection", ObservedAt = 2 } });
            var records = JArray.Parse(journey.ReviewJson());
            var vps = records.Where(r => (string)r["kind"] == "vps-availability")
                .Select(r => (string)r["outcome"] + "/" + (string)r["rawResult"]).ToArray();
            Assert.That(vps, Is.EqualTo(new[] { "vps-authorization-failed/ErrorNotAuthorized", "vps-unknown/Unknown", "vps-network-unavailable/ErrorNetworkConnection" }));
            Assert.That(records.Count(r => (string)r["kind"] == "provider-observation"), Is.EqualTo(2));
            journey.FinishSession();

            var reopened = new ProofJourney(directory, clock);
            var bundle = JObject.Parse(reopened.ExportRedacted());
            Assert.That(bundle["records"].Count(r => (string)r["kind"] == "vps-availability" && (string)r["rawResult"] == "ErrorNetworkConnection"), Is.EqualTo(1));
            Assert.That((int)bundle["counts"]["vpsResults"], Is.EqualTo(3));
            Assert.That(bundle.ToString(), Does.Not.Contain("latitude").And.Not.Contain("longitude"));
        }

        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Available, "vps-available", Capability.Supported)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Unavailable, "vps-unavailable", Capability.Unsupported)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Unknown, "vps-unknown", Capability.Unknown)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorInternal, "vps-service-failed", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorNetworkConnection, "vps-network-unavailable", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorNotAuthorized, "vps-authorization-failed", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorResourceExhausted, "vps-quota-exhausted", Capability.Failed)]
        public void PinnedVpsOutcomeTraversesTheRealJourneyColdReplayAndRedactedExport(
            Google.XR.ARCoreExtensions.VpsAvailability result, string outcome, Capability capability)
        {
            // Script only the external SDK observation and the clock: the pinned enum
            // outcome is normalized by the real VpsResultMap seam exactly as the adapter
            // delivers it, then travels through the real journey, journal, cold replay,
            // and redacted export.
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile());
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 1,
                SessionTracking = ProviderTrackingState.Tracking, EarthTracking = ProviderTrackingState.None,
                Capabilities = new CapabilityProfile { Vps = VpsResultMap.CapabilityOf(result) },
                Vps = VpsResultMap.Result(result, 1) });
            journey.FinishSession();

            var reopened = new ProofJourney(directory, clock);
            Assert.That(reopened.StorageError, Is.Null);
            var replay = JArray.Parse(reopened.ReviewJson());
            var replayed = replay.Where(r => (string)r["kind"] == "vps-availability").ToArray();
            Assert.That(replayed.Length, Is.EqualTo(1));
            Assert.That((string)replayed[0]["rawResult"], Is.EqualTo(result.ToString()));
            Assert.That((string)replayed[0]["outcome"], Is.EqualTo(outcome));
            Assert.That((string)replayed[0]["sessionTracking"], Is.EqualTo("Tracking"));
            Assert.That((string)replayed[0]["earthTracking"], Is.EqualTo("None"));
            var replayedObservation = replay.Where(r => (string)r["kind"] == "provider-observation").ToArray();
            Assert.That(replayedObservation.Length, Is.EqualTo(1));
            Assert.That((Capability)(int)replayedObservation[0]["capabilities"]["Vps"], Is.EqualTo(capability));

            var bundle = JObject.Parse(reopened.ExportRedacted());
            var exported = bundle["records"].Where(r => (string)r["kind"] == "vps-availability").ToArray();
            Assert.That(exported.Length, Is.EqualTo(1));
            Assert.That((string)exported[0]["rawResult"], Is.EqualTo(result.ToString()));
            Assert.That((string)exported[0]["outcome"], Is.EqualTo(outcome));
            Assert.That((string)exported[0]["sessionTracking"], Is.EqualTo("Tracking"));
            Assert.That((string)exported[0]["earthTracking"], Is.EqualTo("None"));
            Assert.That((double)exported[0]["observedAtMonotonicSeconds"], Is.EqualTo(1));
            var exportedObservation = bundle["records"].Where(r => (string)r["kind"] == "provider-observation").ToArray();
            Assert.That(exportedObservation.Length, Is.EqualTo(1));
            Assert.That((Capability)(int)exportedObservation[0]["capabilities"]["Vps"], Is.EqualTo(capability));
            Assert.That((int)bundle["counts"]["vpsResults"], Is.EqualTo(1));
            Assert.That(VpsResultMap.CapabilityOf(result), Is.EqualTo(capability));
            if (result == Google.XR.ARCoreExtensions.VpsAvailability.Unknown)
            {
                // Unknown is coverage evidence, not a failure verdict: it must stay
                // distinct from every failed-class cause and classification.
                Assert.That(VpsResultMap.CapabilityOf(result), Is.Not.EqualTo(Capability.Failed));
                Assert.That((Capability)(int)exportedObservation[0]["capabilities"]["Vps"], Is.EqualTo(Capability.Unknown));
                Assert.That((Capability)(int)exportedObservation[0]["capabilities"]["Vps"], Is.Not.EqualTo(Capability.Failed));
                Assert.That(new[] { "vps-service-failed", "vps-network-unavailable", "vps-authorization-failed", "vps-quota-exhausted" },
                    Does.Not.Contain((string)exported[0]["outcome"]));
            }
            Assert.That(bundle.ToString(), Does.Not.Contain("latitude").And.Not.Contain("longitude"));
        }

        [TestCase("proofPolicy", "{}")]
        [TestCase("rawResult", "[]")]
        public void MalformedAssignment2FieldsStopReplayWhilePreservingTheValidPrefix(string field, string json)
        {
            string path;
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, false, new DeviceProfile());
            journey.Observe(new ProviderObservation { Tracking = false, ObservedAt = 0,
                Vps = new VpsAvailabilityResult { Outcome = "vps-available", RawResult = "Available", ObservedAt = 0 } });
            journey.FinishSession();
            path = Path.Combine(directory, "proof-journal-v1.jsonl");
            var lines = File.ReadAllLines(path);
            int damagedIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                var envelope = JObject.Parse(lines[i]);
                var record = JObject.Parse((string)envelope["payload"]);
                if (record[field] == null) continue;
                record[field] = JToken.Parse(json);
                string payload = record.ToString(Newtonsoft.Json.Formatting.None);
                envelope["payload"] = payload;
                using (var sha = System.Security.Cryptography.SHA256.Create())
                    envelope["checksum"] = Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(
                        "1\n" + ((long)envelope["sequence"]).ToString(System.Globalization.CultureInfo.InvariantCulture) +
                        "\n" + (string)envelope["transactionId"] + "\n" + payload)));
                lines[i] = envelope.ToString(Newtonsoft.Json.Formatting.None);
                damagedIndex = i;
                break;
            }
            Assert.That(damagedIndex, Is.GreaterThanOrEqualTo(0));
            File.WriteAllLines(path, lines);
            byte[] original = File.ReadAllBytes(path);

            for (int reopen = 0; reopen < 2; reopen++)
            {
                var reopened = new ProofJourney(directory, clock);
                Assert.That(reopened.StorageError, Is.EqualTo("journal-corruption"));
                Assert.That(reopened.Status, Is.EqualTo("storage-failed"));
                Assert.That(reopened.CanProcessProvider, Is.False);
                Assert.That(JArray.Parse(reopened.ReviewJson()).Count, Is.EqualTo(damagedIndex));
                Assert.That(reopened.ExportRedacted(), Does.Contain("journal-corruption"));
                Assert.Throws<IOException>(() => reopened.StartSession(true, true, new DeviceProfile()));
                Assert.That(File.ReadAllBytes(path), Is.EqualTo(original));
            }
        }

        [Test] public void CapabilityChangesPreserveFailureTransitionsWithoutRecordingAPreciseTrajectory()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            for (int i = 0; i < 10; i++)
            {
                clock.ElapsedSeconds = i;
                journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = i,
                    Capabilities = new CapabilityProfile { NetworkReachable = i % 2 == 0 },
                    Pose = new EarthPose { Latitude = 31 + i / 1000.0, Longitude = 121, Altitude = 40 } });
            }
            var records = JArray.Parse(journey.ReviewJson());
            Assert.That(records.Count(r => r["precise"] != null), Is.EqualTo(1));
            Assert.That(records.Count(r => (string)r["kind"] == "provider-observation"), Is.EqualTo(10));
        }

        [Test] public void ExportSnapshotKeepsAConsistentBoundaryAndReconcilesSessionOutcomes()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(false, false, new DeviceProfile());
            journey.FinishSession();
            string snapshot = journey.ExportRedacted();
            journey.StartSession(true, false, new DeviceProfile());
            var bundle = JObject.Parse(snapshot);
            Assert.That((int)bundle["manifest"]["recordCount"], Is.EqualTo(2));
            Assert.That((int)bundle["counts"]["sessionsStarted"], Is.EqualTo(1));
            Assert.That((int)bundle["counts"]["sessionsCompleted"], Is.EqualTo(1));
            Assert.That((int)bundle["counts"]["providerAcknowledgementRefusals"], Is.EqualTo(1));
            Assert.That((string)bundle["gates"]["spatialAccuracy"], Is.EqualTo("not-tested"));
            Assert.That(bundle["records"].Count(), Is.EqualTo(2));
        }

        [Test] public void DefaultExportExcludesUnexpectedNestedProviderAndSpatialFields()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(false, false, new ExtendedDeviceProfile { Model = "test-phone",
                ProviderPayload = new JObject { ["camera"] = new JObject { ["latitude"] = 31.123456789 },
                    ["credential"] = "DO-NOT-EXPORT-TEST-TOKEN" } });
            var exported = journey.ExportRedacted();
            Assert.That(journey.ReviewJson(), Does.Not.Contain("31.123456789").And.Not.Contain("DO-NOT-EXPORT-TEST-TOKEN"));
            Assert.That(exported, Does.Not.Contain("31.123456789").And.Not.Contain("DO-NOT-EXPORT-TEST-TOKEN")
                .And.Not.Contain("ProviderPayload"));
        }

        [Test] public void FailedDurableWriteStopsRecordingAndKeepsPriorEvidenceAvailable()
        {
            var journey = new ProofJourney(directory, clock);
            journey.StartSession(true, true, new DeviceProfile());
            using (var locked = new FileStream(Path.Combine(directory, "proof-journal-v1.jsonl"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.Throws<IOException>(() => journey.Observe(new ProviderObservation { Tracking = true, ObservedAt = 0,
                    Pose = new EarthPose { Latitude = 31, Longitude = 121, Altitude = 40 } }));
            Assert.That(journey.Status, Is.EqualTo("storage-failed"));
            Assert.That(journey.CanProcessProvider, Is.False);
            Assert.That(journey.CurrentPose, Is.Null);
            Assert.That(JObject.Parse(journey.ExportRedacted())["records"].Count(), Is.EqualTo(1));
            Assert.Throws<IOException>(() => journey.FinishSession());
            var reopened = new ProofJourney(directory, clock);
            Assert.That(reopened.StorageError, Is.Null);
            Assert.That(reopened.ExportRedacted(), Does.Contain("interrupted"));
        }
    }

    public class ExtendedDeviceProfile : DeviceProfile { public JObject ProviderPayload; }

    public class VpsResultMapTests
    {
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Available, "vps-available", Capability.Supported)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Unavailable, "vps-unavailable", Capability.Unsupported)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.Unknown, "vps-unknown", Capability.Unknown)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorInternal, "vps-service-failed", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorNetworkConnection, "vps-network-unavailable", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorNotAuthorized, "vps-authorization-failed", Capability.Failed)]
        [TestCase(Google.XR.ARCoreExtensions.VpsAvailability.ErrorResourceExhausted, "vps-quota-exhausted", Capability.Failed)]
        public void PinnedVpsOutcomeSetIsDistinguished(Google.XR.ARCoreExtensions.VpsAvailability result, string outcome, Capability capability)
        {
            var evidence = VpsResultMap.Result(result, 12.5);
            Assert.That(evidence.Outcome, Is.EqualTo(outcome));
            Assert.That(evidence.RawResult, Is.EqualTo(result.ToString()));
            Assert.That(evidence.ObservedAt, Is.EqualTo(12.5));
            Assert.That(VpsResultMap.CapabilityOf(result), Is.EqualTo(capability));
        }

        [Test] public void ThePinnedSdksOutcomeSetIsExactlyTheMappedOne()
        {
            var raw = ((Google.XR.ARCoreExtensions.VpsAvailability[])Enum.GetValues(typeof(Google.XR.ARCoreExtensions.VpsAvailability)))
                .Select(v => v.ToString()).OrderBy(name => name).ToArray();
            Assert.That(raw, Is.EqualTo(new[] { "Available", "ErrorInternal", "ErrorNetworkConnection",
                "ErrorNotAuthorized", "ErrorResourceExhausted", "Unknown", "Unavailable" }.OrderBy(name => name)));
            var outcomes = ((Google.XR.ARCoreExtensions.VpsAvailability[])Enum.GetValues(typeof(Google.XR.ARCoreExtensions.VpsAvailability)))
                .Select(v => VpsResultMap.Result(v, 0).Outcome).ToArray();
            Assert.That(outcomes.Distinct().Count(), Is.EqualTo(outcomes.Length));
        }

        [Test] public void AnUnmappedOutcomeIsUnknownRatherThanAFailureAndRetainsRawEvidence()
        {
            var evidence = VpsResultMap.Result((Google.XR.ARCoreExtensions.VpsAvailability)999, 4);
            Assert.That(evidence.Outcome, Is.EqualTo("vps-unknown"));
            Assert.That(evidence.RawResult, Is.EqualTo("999"));
            Assert.That(VpsResultMap.CapabilityOf((Google.XR.ARCoreExtensions.VpsAvailability)999), Is.EqualTo(Capability.Unknown));
        }
    }

    public class TestClock : IProofClock
    {
        public double ElapsedSeconds { get; set; }
        public DateTime UtcNow => new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc).AddSeconds(ElapsedSeconds);
    }
}
