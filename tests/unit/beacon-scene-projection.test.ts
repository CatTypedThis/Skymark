/**
 * Public-interface coverage for the Beacon scene projection (SPEC-005).
 *
 * The projection is the single deep seam that turns a complete Beacon scene
 * (all saved Beacons, an optional preview Beacon, and the available phone
 * pose) into plain display instructions. These tests assert observable
 * scene outcomes — never call order, helper invocation, or intermediate
 * values — so they survive any refactor of the internal geometry seams.
 *
 * Fixtures are built from the real projection math (`destinationPoint`) so
 * they stay valid as the underlying bearing/distance formulas are refined.
 */
import { describe, expect, it } from "vitest";
import type {
  AnchorSource,
  BeaconColorId,
  BeaconConfidence,
  BeaconRecord,
} from "@/lib/beacons/beacon-types";
import type { LocationFix } from "@/lib/sensors/use-geolocation";
import { bearingBetween } from "@/lib/geospatial/bearing";
import { destinationPoint } from "@/lib/geospatial/destination";
import { haversineDistanceMeters } from "@/lib/geospatial/distance";
import { angularDifference } from "@/lib/geospatial/angles";
import {
  OFFSCREEN_STAGGER_STEP_VH,
} from "@/lib/geospatial/offscreen-guidance";
import {
  projectBeaconScene,
  type BeaconScene,
  type PreviewBeacon,
} from "@/lib/beacons/beacon-scene-projection";

// --- Shared geometry -----------------------------------------------------

const PLACEMENT_ORIGIN = { latitude: 0, longitude: 0 };
const PLACEMENT_HEADING = 0; // due north
const PLACEMENT_DISTANCE = 100; // meters

const destination = destinationPoint(
  PLACEMENT_ORIGIN.latitude,
  PLACEMENT_ORIGIN.longitude,
  PLACEMENT_HEADING,
  PLACEMENT_DISTANCE,
);

// 1 degree of longitude at the equator, in meters.
const METERS_PER_DEGREE_LON = haversineDistanceMeters(0, 0, 0, 1);

function shiftEast(meters: number): LocationFix {
  return {
    latitude: PLACEMENT_ORIGIN.latitude,
    longitude: PLACEMENT_ORIGIN.longitude + meters / METERS_PER_DEGREE_LON,
    accuracy: 5,
    timestamp: 0,
  };
}

const originFix: LocationFix = {
  latitude: 0,
  longitude: 0,
  accuracy: 5,
  timestamp: 0,
};

// Default pose: at origin, facing north, looking at the horizon. Saved
// Beacons placed due north land dead-center; Beacons placed east/west land
// outside the 60deg FOV.
const horizonPose = { location: originFix, heading: 0, pitch: 90 } as const;

// --- Beacon builders -----------------------------------------------------

interface BuildBeaconOptions extends Partial<BeaconRecord> {
  /** Override the saved latitude/longitude by eastward meters from origin. */
  eastMeters?: number;
  /** Override the saved latitude/longitude by northward meters from origin. */
  northMeters?: number;
}

function makeCameraBeacon(overrides: BuildBeaconOptions = {}): BeaconRecord {
  const { eastMeters = 0, northMeters = 0, ...rest } = overrides;
  return {
    id: "b1",
    slot: 1,
    name: "Trailhead",
    color: "cyan",
    latitude: destination.latitude + northMeters / METERS_PER_DEGREE_LON,
    longitude: destination.longitude + eastMeters / METERS_PER_DEGREE_LON,
    confidence: "high",
    anchorSource: "camera",
    placementHeading: PLACEMENT_HEADING,
    placementDistanceMeters: PLACEMENT_DISTANCE,
    created: "2026-01-01T00:00:00.000Z",
    updated: "2026-01-01T00:00:00.000Z",
    ...rest,
  };
}

function makeBeacon(overrides: Partial<BeaconRecord> = {}): BeaconRecord {
  return {
    id: "b1",
    slot: 1,
    name: "Trailhead",
    color: "cyan" as BeaconColorId,
    latitude: 0,
    longitude: 0,
    confidence: "high",
    placementDistanceMeters: 10,
    created: "2026-01-01T00:00:00.000Z",
    updated: "2026-01-01T00:00:00.000Z",
    ...overrides,
  };
}

function scene(
  beacons: BeaconRecord[],
  preview: PreviewBeacon | null,
  pose: BeaconScene["pose"],
): BeaconScene {
  return { beacons, preview, pose };
}

// =========================================================================
// 1. Saved-Beacon instruction completeness
// =========================================================================

describe("projectBeaconScene — saved Beacons each receive exactly one instruction", () => {
  it("returns one saved instruction per Beacon and preserves stable identity", () => {
    const beacons = [
      makeBeacon({ id: "a" }),
      makeBeacon({ id: "b" }),
      makeBeacon({ id: "c" }),
    ];
    const result = projectBeaconScene(scene(beacons, null, horizonPose));
    expect(result.saved).toHaveLength(3);
    expect(result.saved.map((s) => s.beaconId)).toEqual(["a", "b", "c"]);
  });

  it("returns preview: null when no preview is supplied", () => {
    const result = projectBeaconScene(scene([makeBeacon()], null, horizonPose));
    expect(result.preview).toBeNull();
  });

  it("returns a single preview instruction when a preview is supplied", () => {
    const preview: PreviewBeacon = { color: "amber", confidence: "high" };
    const result = projectBeaconScene(scene([], preview, horizonPose));
    expect(result.preview).not.toBeNull();
    expect(result.preview?.beaconId).toBe("preview");
  });

  it("every saved instruction has exactly one kind", () => {
    const beacons = [
      makeBeacon({ id: "visible", latitude: 0.0001 }),
      makeBeacon({ id: "off", longitude: 0.0005 }), // east of FOV
    ];
    const result = projectBeaconScene(scene(beacons, null, horizonPose));
    for (const instruction of result.saved) {
      const kinds = ["visible", "offscreen", "unavailable"] as const;
      const matched = kinds.filter((k) => instruction.kind === k);
      expect(matched).toHaveLength(1);
    }
  });
});

// =========================================================================
// 2. Preview: centered horizontally, shared framing & guidance
// =========================================================================

describe("projectBeaconScene — preview shares framing policy", () => {
  const preview: PreviewBeacon = { color: "amber", confidence: "high" };

  it("stays horizontally centered at the horizon (visible column)", () => {
    const result = projectBeaconScene(scene([], preview, horizonPose));
    expect(result.preview?.kind).toBe("visible");
    if (result.preview?.kind !== "visible") return;
    expect(result.preview.xPercent).toBe(50);
  });

  it("follows the same vertical frame as saved Beacons at a shared pitch", () => {
    // Two saved Beacons dead-ahead at the same pitch should share the preview's
    // bottomPercent and baseStrength.
    const beacons = [
      makeCameraBeacon({ id: "saved", eastMeters: 0 }), // dead-ahead, in FOV
    ];
    const pose = { location: originFix, heading: 0, pitch: 120 };
    const result = projectBeaconScene(scene(beacons, preview, pose));
    expect(result.preview?.kind).toBe("visible");
    expect(result.saved[0].kind).toBe("visible");
    if (result.preview?.kind !== "visible" || result.saved[0].kind !== "visible")
      return;
    expect(result.preview.bottomPercent).toBeCloseTo(
      result.saved[0].bottomPercent,
      5,
    );
    expect(result.preview.baseStrength).toBeCloseTo(
      result.saved[0].baseStrength,
      5,
    );
  });

  it("routes the preview to off-screen guidance when panned past the top", () => {
    const pose = { location: originFix, heading: 0, pitch: 180 };
    const result = projectBeaconScene(scene([], preview, pose));
    expect(result.preview?.kind).toBe("offscreen");
    if (result.preview?.kind !== "offscreen") return;
    // Horizontally centered (no turn), but vertically out of frame → raise.
    expect(result.preview.edge).toBe("center");
    expect(result.preview.verticalCue).toBe("raise");
    // Preview is not part of any edge stack — no stagger offset.
    expect(result.preview.staggerOffsetVh).toBe(0);
  });

  it("falls back to the heading-only vertical frame when pitch is unavailable", () => {
    const pose = { location: originFix, heading: 0, pitch: null };
    const result = projectBeaconScene(scene([], preview, pose));
    expect(result.preview?.kind).toBe("visible");
  });
});

// =========================================================================
// 3. Incomplete phone pose
// =========================================================================

describe("projectBeaconScene — incomplete pose", () => {
  it("marks every saved Beacon unavailable when location is missing", () => {
    const beacons = [makeBeacon({ id: "a" }), makeBeacon({ id: "b" })];
    const result = projectBeaconScene(
      scene(beacons, null, { location: null, heading: 0, pitch: 90 }),
    );
    expect(result.saved.every((s) => s.kind === "unavailable")).toBe(true);
    expect(
      result.saved.every(
        (s) => s.kind === "unavailable" && s.reason === "missing-location",
      ),
    ).toBe(true);
  });

  it("marks every saved Beacon unavailable when heading is missing", () => {
    const beacons = [makeBeacon({ id: "a" })];
    const result = projectBeaconScene(
      scene(beacons, null, { location: originFix, heading: null, pitch: 90 }),
    );
    expect(result.saved[0].kind).toBe("unavailable");
    if (result.saved[0].kind !== "unavailable") return;
    expect(result.saved[0].reason).toBe("missing-heading");
  });

  it("keeps saved Beacons VISIBLE (heading-only fallback) when only pitch is missing", () => {
    const beacons = [makeCameraBeacon({ id: "a" })];
    const result = projectBeaconScene(
      scene(beacons, null, { location: originFix, heading: 0, pitch: null }),
    );
    expect(result.saved[0].kind).toBe("visible");
  });

  it("still produces a preview instruction even when the pose is incomplete", () => {
    // Preview never depends on location/heading (it is centered), so a missing
    // location must not suppress the preview.
    const preview: PreviewBeacon = { color: "amber", confidence: "high" };
    const result = projectBeaconScene(
      scene([makeBeacon()], preview, { location: null, heading: null, pitch: 90 }),
    );
    expect(result.preview).not.toBeNull();
  });

  it("marks the saved Beacon unavailable under combined missing location + heading", () => {
    // Location is checked first, so a combined-null pose resolves to the
    // missing-location reason deterministically.
    const result = projectBeaconScene(
      scene([makeBeacon({ id: "a" })], null, {
        location: null,
        heading: null,
        pitch: 90,
      }),
    );
    expect(result.saved[0].kind).toBe("unavailable");
    if (result.saved[0].kind !== "unavailable") return;
    expect(result.saved[0].reason).toBe("missing-location");
  });

  it("marks the saved Beacon unavailable when location is present but heading and pitch are missing", () => {
    // Heading is the second gate; its absence yields missing-heading even when
    // pitch is also null.
    const result = projectBeaconScene(
      scene([makeBeacon({ id: "a" })], null, {
        location: originFix,
        heading: null,
        pitch: null,
      }),
    );
    expect(result.saved[0].kind).toBe("unavailable");
    if (result.saved[0].kind !== "unavailable") return;
    expect(result.saved[0].reason).toBe("missing-heading");
  });
});

// =========================================================================
// 4. Unavailable results: machine-readable reasons, no user-facing copy
// =========================================================================

describe("projectBeaconScene — unavailable reasons", () => {
  it("carries a machine-readable reason and no display text", () => {
    const beacon = makeBeacon({ id: "a" });
    const result = projectBeaconScene(
      scene([beacon], null, { location: null, heading: 0, pitch: 90 }),
    );
    const instruction = result.saved[0];
    expect(instruction.kind).toBe("unavailable");
    if (instruction.kind !== "unavailable") return;
    // Reason is one of a closed, machine-readable set.
    expect([
      "missing-location",
      "missing-heading",
      "unusable-beacon",
    ]).toContain(instruction.reason);
    // No user-facing copy lives on the projection result.
    expect(instruction).not.toHaveProperty("message");
    expect(instruction).not.toHaveProperty("label");
    expect(instruction).not.toHaveProperty("statusLabel");
  });

  it("an unavailable saved Beacon does not block other Beacons or the preview", () => {
    const good = makeCameraBeacon({ id: "good" });
    const unusable = makeBeacon({
      id: "bad",
      latitude: Number.NaN,
      longitude: 0,
    });
    const preview: PreviewBeacon = { color: "amber", confidence: "high" };
    const result = projectBeaconScene(
      scene([good, unusable], preview, horizonPose),
    );
    // The good Beacon still gets a visible instruction.
    expect(result.saved.find((s) => s.beaconId === "good")?.kind).toBe(
      "visible",
    );
    // The unusable Beacon fails safely.
    const bad = result.saved.find((s) => s.beaconId === "bad");
    expect(bad?.kind).toBe("unavailable");
    if (bad?.kind !== "unavailable") return;
    expect(bad.reason).toBe("unusable-beacon");
    // The preview is unaffected.
    expect(result.preview).not.toBeNull();
  });
});

// =========================================================================
// 5. Off-screen staggering (collection-wide spacing)
// =========================================================================

describe("projectBeaconScene — collection-wide off-screen spacing", () => {
  function beaconsEastOfFov(count: number): BeaconRecord[] {
    return Array.from({ length: count }, (_, i) =>
      makeBeacon({
        id: `b${i}`,
        name: `B${i}`,
        // Place well east of origin so all fall outside the 60deg FOV.
        longitude: 0.001 * (i + 1),
        latitude: 0,
      }),
    );
  }

  it("a lone off-screen Beacon sits at the base line (no stagger)", () => {
    const result = projectBeaconScene(
      scene(beaconsEastOfFov(1), null, horizonPose),
    );
    expect(result.saved[0].kind).toBe("offscreen");
    if (result.saved[0].kind !== "offscreen") return;
    expect(result.saved[0].staggerOffsetVh).toBe(0);
  });

  it("two off-screen Beacons on one edge get symmetric distinct offsets", () => {
    const result = projectBeaconScene(
      scene(beaconsEastOfFov(2), null, horizonPose),
    );
    const offsets = result.saved
      .filter((s): s is Extract<typeof s, { kind: "offscreen" }> => s.kind === "offscreen")
      .map((s) => s.staggerOffsetVh);
    expect(offsets).toHaveLength(2);
    expect(offsets[0]).toBe(-OFFSCREEN_STAGGER_STEP_VH / 2);
    expect(offsets[1]).toBe(OFFSCREEN_STAGGER_STEP_VH / 2);
    expect(offsets[0] + offsets[1]).toBe(0); // symmetric about the base line
  });

  it("several off-screen Beacons on one edge all get distinct offsets", () => {
    const result = projectBeaconScene(
      scene(beaconsEastOfFov(4), null, horizonPose),
    );
    const offsets = result.saved
      .filter((s): s is Extract<typeof s, { kind: "offscreen" }> => s.kind === "offscreen")
      .map((s) => s.staggerOffsetVh);
    expect(new Set(offsets).size).toBe(4);
  });

  it("distributes Beacons across left, right, and center guidance groups", () => {
    // Dead-ahead Beacon (center, vertically out), east Beacon (right), west Beacon (left).
    const beacons = [
      makeBeacon({ id: "center", latitude: 0.0001, longitude: 0 }),
      makeBeacon({ id: "east", longitude: 0.001 }),
      makeBeacon({ id: "west", longitude: -0.001 }),
    ];
    // Panned fully to the sky so the dead-ahead Beacon is a vertical miss.
    const result = projectBeaconScene(
      scene(beacons, null, { location: originFix, heading: 0, pitch: 180 }),
    );
    const byEdge = new Map<string, string>();
    for (const instruction of result.saved) {
      if (instruction.kind !== "offscreen") continue;
      byEdge.set(instruction.edge, instruction.beaconId);
    }
    expect(byEdge.get("center")).toBe("center");
    expect(byEdge.get("right")).toBe("east");
    expect(byEdge.get("left")).toBe("west");
  });
});

// =========================================================================
// 6. Provenance, confidence, and approximation facts (semantic only)
// =========================================================================

describe("projectBeaconScene — provenance, confidence, approximation", () => {
  const cases: Array<[BeaconConfidence, AnchorSource]> = [
    ["high", "camera"],
    ["medium", "map-created"],
    ["low", "arcore-geospatial"],
    ["unknown", "visual-refined"],
  ];

  for (const [confidence, source] of cases) {
    it(`carries ${source}/${confidence} provenance without UI wording`, () => {
      const beacon = makeCameraBeacon({
        id: "p",
        anchorSource: source,
        anchorConfidence: confidence,
        confidence,
        eastMeters: 0,
      });
      const result = projectBeaconScene(scene([beacon], null, horizonPose));
      const instruction = result.saved[0];
      // Provenance is semantic — never a literal user-facing string here.
      expect(instruction.provenance.source).toBe(source);
      expect(instruction.provenance.confidence).toBe(confidence);
      expect(instruction).not.toHaveProperty("sourceLabel");
      expect(instruction).not.toHaveProperty("statusLabel");
    });
  }

  it("marks an approximate camera anchor as approximate", () => {
    const beacon = makeCameraBeacon({ id: "p", eastMeters: 0 });
    const result = projectBeaconScene(scene([beacon], null, horizonPose));
    expect(result.saved[0].approximate).toBe(true);
  });

  it("does not mark a non-camera anchor as approximate", () => {
    const beacon = makeCameraBeacon({
      id: "p",
      anchorSource: "arcore-geospatial",
      eastMeters: 0,
    });
    const result = projectBeaconScene(scene([beacon], null, horizonPose));
    expect(result.saved[0].approximate).toBe(false);
  });

  it("normalizes a legacy source-less record to camera/approximate", () => {
    const beacon = makeCameraBeacon({
      id: "p",
      anchorSource: undefined,
      anchorConfidence: undefined,
      eastMeters: 0,
    });
    const result = projectBeaconScene(scene([beacon], null, horizonPose));
    expect(result.saved[0].provenance.source).toBe("camera");
    expect(result.saved[0].approximate).toBe(true);
  });
});

// =========================================================================
// 7. Preserved bearing behavior (origin lock, transition, travel, fallback)
// =========================================================================

describe("projectBeaconScene — preserved bearing behavior", () => {
  it("holds the stored heading under a nearby shifted fix (origin lock)", () => {
    const beacon = makeCameraBeacon();
    const result = projectBeaconScene(
      scene([beacon], null, { location: shiftEast(20), heading: 0, pitch: 90 }),
    );
    expect(result.saved[0].kind).toBe("visible");
    if (result.saved[0].kind !== "visible") return;
    // Stored heading 0, user facing 0 → dead center.
    expect(result.saved[0].xPercent).toBeCloseTo(50, 1);
  });

  it("stays within the 10pp budget across a representative 55 m lateral fix", () => {
    const beacon = makeCameraBeacon();
    const result = projectBeaconScene(
      scene([beacon], null, { location: shiftEast(55), heading: 0, pitch: 90 }),
    );
    expect(result.saved[0].kind).toBe("visible");
    if (result.saved[0].kind !== "visible") return;
    expect(Math.abs(result.saved[0].xPercent - 50)).toBeLessThanOrEqual(10);
  });

  it("switches to the live-bearing off-screen presentation after material travel", () => {
    const beacon = makeCameraBeacon();
    const distant: LocationFix = {
      latitude: 0.001,
      longitude: 0.001,
      accuracy: 5,
      timestamp: 0,
    };
    const result = projectBeaconScene(
      scene([beacon], null, { location: distant, heading: 0, pitch: 90 }),
    );
    // Direct bearing from this fix is ~264 deg, well outside the 60 deg FOV.
    expect(result.saved[0].kind).toBe("offscreen");
    if (result.saved[0].kind !== "offscreen") return;
    expect(result.saved[0].edge).toBe("left");
  });

  it("uses the live coordinate bearing for a non-camera anchor", () => {
    const beacon = makeCameraBeacon({ anchorSource: "map-created" });
    const result = projectBeaconScene(
      scene([beacon], null, { location: shiftEast(30), heading: 0, pitch: 90 }),
    );
    expect(result.saved[0].kind).toBe("visible");
    if (result.saved[0].kind !== "visible") return;
    const live = bearingBetween(
      shiftEast(30).latitude,
      shiftEast(30).longitude,
      beacon.latitude,
      beacon.longitude,
    );
    // Expected overlay xPercent: 50 + (angularDifference(0, live) / 30) * 50.
    const expected = 50 + (angularDifference(0, live) / 30) * 50;
    expect(result.saved[0].xPercent).toBeCloseTo(expected, 0);
  });

  it("falls back to live bearing when placement metadata is unusable", () => {
    const beacon = makeCameraBeacon({ placementHeading: undefined });
    const result = projectBeaconScene(
      scene([beacon], null, { location: shiftEast(20), heading: 0, pitch: 90 }),
    );
    expect(result.saved[0].kind).toBe("visible");
    if (result.saved[0].kind !== "visible") return;
    const live = bearingBetween(
      shiftEast(20).latitude,
      shiftEast(20).longitude,
      beacon.latitude,
      beacon.longitude,
    );
    const expected = 50 + (angularDifference(0, live) / 30) * 50;
    expect(result.saved[0].xPercent).toBeCloseTo(expected, 0);
  });

  it("makes a truly unusable Beacon unavailable without throwing", () => {
    const beacon = makeBeacon({
      id: "broken",
      latitude: Number.NaN,
      longitude: Number.NaN,
    });
    expect(() =>
      projectBeaconScene(scene([beacon], null, horizonPose)),
    ).not.toThrow();
    const result = projectBeaconScene(scene([beacon], null, horizonPose));
    expect(result.saved[0].kind).toBe("unavailable");
    if (result.saved[0].kind !== "unavailable") return;
    expect(result.saved[0].reason).toBe("unusable-beacon");
  });
});

// =========================================================================
// 8. Determinism
// =========================================================================

describe("projectBeaconScene — determinism", () => {
  it("returns identical instructions for identical scenes", () => {
    const beacons = [
      makeCameraBeacon({ id: "a", eastMeters: 0 }),
      makeBeacon({ id: "b", longitude: 0.001 }),
    ];
    const preview: PreviewBeacon = { color: "amber", confidence: "high" };
    const first = projectBeaconScene(scene(beacons, preview, horizonPose));
    const second = projectBeaconScene(scene(beacons, preview, horizonPose));
    expect(second).toEqual(first);
  });
});
