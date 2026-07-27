/**
 * Integration coverage proving the DebugPanel derives its per-Beacon framing
 * from the same Beacon scene projection the camera overlay consumes
 * (SPEC-005: "Debug presentation must use the Beacon scene projection result
 * or an equivalent view derived from that result").
 *
 * The debug readout and the camera overlay must never describe a different
 * scene. Rather than asserting on debug-internal call order, this test renders
 * DebugPanel and checks that its visible/invisible readout for each Beacon
 * matches what `projectBeaconScene` produces for the same inputs.
 */
import { describe, expect, it } from "vitest";
import { render, screen } from "@testing-library/react";
import { DebugPanel } from "@/components/hud/DebugPanel";
import { projectBeaconScene } from "@/lib/beacons/beacon-scene-projection";
import type { BeaconRecord } from "@/lib/beacons/beacon-types";
import type { LocationFix } from "@/lib/sensors/use-geolocation";

const origin: LocationFix = {
  latitude: 0,
  longitude: 0,
  accuracy: 5,
  timestamp: 0,
};

function makeBeacon(overrides: Partial<BeaconRecord> = {}): BeaconRecord {
  return {
    id: "b1",
    slot: 1,
    name: "Trailhead",
    color: "cyan",
    latitude: 0,
    longitude: 0,
    confidence: "high",
    placementDistanceMeters: 10,
    created: "2026-01-01T00:00:00.000Z",
    updated: "2026-01-01T00:00:00.000Z",
    ...overrides,
  };
}

describe("DebugPanel — derives framing from Beacon scene projection", () => {
  it("matches projectBeaconScene outcomes for a mixed scene", () => {
    const beacons = [
      // Dead-ahead, in frame.
      makeBeacon({ id: "ahead", name: "Ahead", latitude: 0.0001 }),
      // East of FOV, off-screen right.
      makeBeacon({ id: "east", name: "East", longitude: 0.0005 }),
    ];

    render(
      <DebugPanel
        cameraStatus="ready"
        location={origin}
        heading={0}
        pitch={90}
        orientationStatus="ready"
        stability="stable"
        accuracyLabel="±5m"
        confidence="high"
        beacons={beacons}
      />,
    );

    const projection = projectBeaconScene({
      beacons,
      preview: null,
      pose: { location: origin, heading: 0, pitch: 90 },
    });

    for (const instruction of projection.saved) {
      const name = beacons.find((b) => b.id === instruction.beaconId)?.name;
      if (name === undefined) continue;
      const row = screen.getByText(name).closest("li");
      const segment = row?.querySelector(".debug-beacon-segment");
      expect(segment, `debug row for ${name}`).not.toBeNull();
      const text = segment?.textContent ?? "";

      if (instruction.kind === "visible") {
        expect(text).toMatch(/^y -?\d+ b [\d.]+$/);
        expect(text).toContain(`y ${instruction.bottomPercent.toFixed(0)}`);
      } else if (instruction.kind === "offscreen") {
        expect(text.startsWith("off")).toBe(true);
        expect(text).toContain(instruction.edge);
      } else {
        expect(text.startsWith("n/a")).toBe(true);
        expect(text).toContain(instruction.reason);
      }
    }
  });

  it("marks Beacons unavailable when location is missing", () => {
    const beacon = makeBeacon({ id: "b", name: "Lost" });
    render(
      <DebugPanel
        cameraStatus="ready"
        location={null}
        heading={0}
        pitch={90}
        orientationStatus="ready"
        stability="stable"
        confidence="high"
        beacons={[beacon]}
      />,
    );
    const row = screen.getByText("Lost").closest("li");
    expect(row?.querySelector(".debug-beacon-segment")?.textContent).toContain(
      "n/a",
    );
  });
});
