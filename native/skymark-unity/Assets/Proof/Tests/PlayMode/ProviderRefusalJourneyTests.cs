using System;
using System.Collections;
using System.IO;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Skymark.Proof.Tests
{
    public class ProviderRefusalJourneyTests
    {
        [UnityTest] public IEnumerator EditorProviderRefusalFlowsThroughTheRealJourneyAndColdExport()
        {
            string directory = Path.Combine(Path.GetTempPath(), "skymark-playmode-" + Guid.NewGuid());
            var host = new GameObject("Adapter test");
            try
            {
                var journey = new ProofJourney(directory, new RuntimeClock());
                journey.StartSession(true, false, new DeviceProfile { EvidenceSource = "editor-refusal-not-device-evidence" });
                var adapter = host.AddComponent<AndroidSpatialAdapter>();
                adapter.Begin(new RuntimeClock(), journey.Observe);
                yield return null;
                Assert.That(journey.Status, Is.EqualTo("unsupported"));
                Assert.That(journey.CurrentPose, Is.Null);
                journey.FinishSession();
                adapter.Stop();
                var reopened = new ProofJourney(directory, new RuntimeClock());
                var exported = JObject.Parse(reopened.ExportRedacted());
                Assert.That(exported.ToString(), Does.Contain("editor-refusal-not-device-evidence").And.Contain("unsupported"));
                Assert.That((int)exported["counts"]["sessionsCompleted"], Is.EqualTo(1));
            }
            finally
            {
                UnityEngine.Object.Destroy(host);
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }
    }
}
