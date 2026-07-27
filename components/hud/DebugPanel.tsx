"use client";

import type { BeaconConfidence, BeaconRecord, HeadingStability } from "@/lib/beacons/beacon-types";
import type { LocationFix } from "@/lib/sensors/use-geolocation";
import type { CameraStatus } from "@/lib/sensors/use-camera-stream";
import type { OrientationStatus } from "@/lib/sensors/use-orientation";
import {
  projectBeaconScene,
  type SavedBeaconInstruction,
} from "@/lib/beacons/beacon-scene-projection";

export interface DebugBeaconView {
  beacon: Pick<BeaconRecord, "id" | "name" | "anchorSource" | "anchorConfidence" | "confidence">;
  /** Projection outcome for this Beacon (visible / offscreen / unavailable). */
  kind: SavedBeaconInstruction["kind"];
  /** Live continuous bottom offset (% of overlay), when visible. */
  bottomPercent: number;
  /** Continuous 0..1 base glow strength, when visible. */
  baseStrength: number;
  /** Machine-readable unavailable reason, when unavailable. */
  reason?: string;
  /** Off-screen edge, when off-screen. */
  edge?: "left" | "right" | "center";
}

interface DebugPanelProps {
  cameraStatus: CameraStatus;
  location: LocationFix | null;
  heading: number | null;
  pitch: number | null;
  orientationStatus: OrientationStatus;
  stability: HeadingStability;
  accuracyLabel?: string;
  confidence: BeaconConfidence;
  beacons: BeaconRecord[];
}

/**
 * Local-only diagnostic overlay, gated by the `?debug=1` URL flag. Covers the
 * reusable sensor + beacon set so the pitch-model spike and future device QA
 * share one panel. Nothing here is transmitted (NFR-001). See Addendum 1
 * scope addition.
 *
 * Per-beacon framing is now derived from the same Beacon scene projection the
 * camera overlay consumes (SPEC-005), so the debug readout can never describe
 * a different scene from the camera overlay.
 */
export function DebugPanel({
  cameraStatus,
  location,
  heading,
  pitch,
  orientationStatus,
  stability,
  accuracyLabel,
  confidence,
  beacons,
}: DebugPanelProps) {
  const projection = projectBeaconScene({
    beacons,
    preview: null,
    pose: { location, heading, pitch },
  });

  const views: DebugBeaconView[] = projection.saved.map((instruction) => {
    const beacon = beacons.find((b) => b.id === instruction.beaconId);
    if (beacon === undefined) {
      // Defensive: the projection always echoes one instruction per input
      // Beacon, so this should never trigger. Fail safe rather than crash.
      return {
        beacon: {
          id: instruction.beaconId,
          name: "?",
          anchorSource: instruction.provenance.source,
          anchorConfidence: instruction.provenance.confidence,
          confidence: instruction.provenance.confidence,
        },
        kind: instruction.kind,
        bottomPercent: 0,
        baseStrength: 0,
      };
    }

    if (instruction.kind === "visible") {
      return {
        beacon,
        kind: "visible",
        bottomPercent: instruction.bottomPercent,
        baseStrength: instruction.baseStrength,
      };
    }
    if (instruction.kind === "offscreen") {
      return {
        beacon,
        kind: "offscreen",
        bottomPercent: 0,
        baseStrength: 0,
        edge: instruction.edge,
      };
    }
    return {
      beacon,
      kind: "unavailable",
      bottomPercent: 0,
      baseStrength: 0,
      reason: instruction.reason,
    };
  });

  return (
    <div
      className="debug-panel"
      role="status"
      aria-label="Debug sensor and beacon readout"
    >
      <div className="debug-section">
        <span className="debug-title">SENSORS</span>
        <dl>
          <div>
            <dt>camera</dt>
            <dd>{cameraStatus}</dd>
          </div>
          <div>
            <dt>orientation</dt>
            <dd>{orientationStatus}</dd>
          </div>
          <div>
            <dt>heading</dt>
            <dd>{heading === null ? "null" : `${heading.toFixed(1)}°`}</dd>
          </div>
          <div>
            <dt>beta (pitch)</dt>
            <dd>{pitch === null ? "null" : pitch.toFixed(1)}</dd>
          </div>
          <div>
            <dt>stability</dt>
            <dd>{stability}</dd>
          </div>
          <div>
            <dt>accuracy</dt>
            <dd>{accuracyLabel ?? "—"}</dd>
          </div>
          <div>
            <dt>confidence</dt>
            <dd>{confidence}</dd>
          </div>
        </dl>
      </div>

      <div className="debug-section">
        <span className="debug-title">GPS</span>
        <dl>
          <div>
            <dt>lat</dt>
            <dd>{location ? location.latitude.toFixed(5) : "—"}</dd>
          </div>
          <div>
            <dt>lon</dt>
            <dd>{location ? location.longitude.toFixed(5) : "—"}</dd>
          </div>
          <div>
            <dt>accuracy</dt>
            <dd>{location?.accuracy != null ? `±${location.accuracy.toFixed(0)}m` : "—"}</dd>
          </div>
        </dl>
      </div>

      <div className="debug-section">
        <span className="debug-title">BEACONS ({beacons.length})</span>
        {views.length === 0 ? (
          <p className="debug-empty">none</p>
        ) : (
          <ul>
            {views.map((view) => (
              <li key={view.beacon.id}>
                <span className="debug-beacon-name">{view.beacon.name}</span>
                <span className="debug-beacon-segment">
                  {view.kind === "visible"
                    ? `y ${view.bottomPercent.toFixed(0)} b ${view.baseStrength.toFixed(2)}`
                    : view.kind === "offscreen"
                      ? `off ${view.edge ?? ""}`.trim()
                      : `n/a ${view.reason ?? ""}`.trim()}
                </span>
              </li>
            ))}
          </ul>
        )}
      </div>

      <p className="debug-hint">
        Pitch spike (Addendum A): log beta at horizon / aim down / aim up.
      </p>
    </div>
  );
}
