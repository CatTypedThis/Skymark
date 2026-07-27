/**
 * Beacon scene projection (SPEC-005).
 *
 * One deep, pure, synchronous module that turns a complete Beacon scene — all
 * saved Beacons, an optional preview Beacon, and the currently available phone
 * pose — into plain display instructions. React adapters draw those
 * instructions; they do not reconstruct projection policy.
 *
 * The module owns saved-Beacon bearing resolution, screen position, vertical
 * framing, visible-versus-off-screen decisions, collection-wide indicator
 * spacing, incomplete-sensor behavior, semantic truthfulness information, and
 * safe legacy fallbacks. It does not own React elements, styling, wording,
 * selection, interactions, permission requests, persistence, or sensor
 * acquisition.
 *
 * The geometry itself stays behind the existing proven internal seams
 * (`beacon-render-bearing`, `overlay-position`, `beacon-frame`,
 * `offscreen-guidance`); this module orchestrates them into one observable
 * scene outcome and never exposes them to callers.
 */

import type {
  AnchorSource,
  BeaconColorId,
  BeaconConfidence,
  BeaconRecord,
  BaseVisibility,
} from "./beacon-types";
import type { LocationFix } from "@/lib/sensors/use-geolocation";
import type { VerticalHint } from "@/lib/geospatial/beacon-frame";
import { resolveBeaconRenderBearing } from "@/lib/geospatial/beacon-render-bearing";
import { mapBearingToOverlayX } from "@/lib/geospatial/overlay-position";
import { resolveBeaconFrame } from "@/lib/geospatial/beacon-frame";
import {
  resolveOffscreenGuidance,
  resolveStaggerOffset,
} from "@/lib/geospatial/offscreen-guidance";

// --- Scene inputs ---------------------------------------------------------

/**
 * A preview Beacon has no saved geographic anchor, so it carries only the
 * presentation facts shared with the future saved record. The projection keeps
 * it horizontally centered and applies the same vertical framing and off-screen
 * guidance policy as a saved Beacon.
 */
export interface PreviewBeacon {
  color: BeaconColorId;
  confidence: BeaconConfidence;
}

/**
 * The available phone pose. Location, heading, and pitch may each be absent;
 * the caller does not gate projection on sensor completeness.
 */
export interface PhonePose {
  location: LocationFix | null;
  heading: number | null;
  /** Raw DeviceOrientationEvent.beta, or null when unavailable. */
  pitch: number | null;
}

/**
 * The complete Beacon scene: every saved Beacon, an optional preview Beacon,
 * and the currently available phone pose.
 */
export interface BeaconScene {
  beacons: BeaconRecord[];
  preview: PreviewBeacon | null;
  pose: PhonePose;
}

// --- Provenance -----------------------------------------------------------

/**
 * Semantic anchor provenance for an instruction. Source and confidence are
 * carried as data; literal labels, CSS classes, colors, and wording remain
 * adapter concerns.
 */
export interface BeaconProvenance {
  source: AnchorSource;
  confidence: BeaconConfidence;
}

/**
 * The first PWA slice has no validated obstruction evidence, so the render base
 * visibility is always `approximated` (browser-approximated ground/base). It is
 * an internal policy fed to the frame resolver, not a per-Beacon fact exposed
 * on the public instruction. See SPEC-004 §8.1.
 */
const RENDER_BASE_VISIBILITY: BaseVisibility = "approximated";

/**
 * Resolve the semantic provenance facts for a Beacon. Legacy or partially
 * populated records normalize to the local PWA's approximate camera anchor
 * (SPEC-004 §8.1, §8.4). Mirrors the prior `renderable-anchor` policy so the
 * observable presentation is unchanged.
 */
function resolveProvenance(
  beacon: Pick<BeaconRecord, "anchorSource" | "anchorConfidence" | "confidence">,
): BeaconProvenance {
  return {
    source: beacon.anchorSource ?? "camera",
    confidence: beacon.anchorConfidence ?? beacon.confidence,
  };
}

/**
 * Whether the anchor is the approximate, camera-created kind whose bearing the
 * placement-heading lock may override. Mirrors the render-bearing eligibility
 * policy so the truthfulness bit stays in lockstep with bearing behavior.
 */
function isApproximateAnchor(source: AnchorSource): boolean {
  return source === "camera";
}

// --- Display instructions -------------------------------------------------

/**
 * Stable identity carried on every instruction so adapters can associate it
 * with the correct Beacon. The preview instruction uses the sentinel
 * `"preview"`, which cannot collide with the UUIDs the beacon service mints.
 */
export const PREVIEW_BEACON_ID = "preview";

/**
 * Machine-readable reasons a saved Beacon could not be positioned. These are
 * developer-facing diagnostics; they carry no user-facing copy and require no
 * adapter to display anything (SPEC-005 stories 13/14/15/22/32).
 */
export type UnavailableReason =
  | "missing-location"
  | "missing-heading"
  | "unusable-beacon";

/** Base fields shared by every display instruction. */
interface InstructionBase {
  beaconId: string;
  provenance: BeaconProvenance;
  /** Whether the anchor is the approximate, camera-created kind. */
  approximate: boolean;
}

/** A visible sky-reaching column inside the camera frame. */
export interface VisibleColumnInstruction extends InstructionBase {
  kind: "visible";
  /** Horizontal position as a percentage of the overlay width. */
  xPercent: number;
  /** Vertical offset of the column's bottom edge, as a percentage of the overlay height. */
  bottomPercent: number;
  /** Continuous 0..1 base glow strength. */
  baseStrength: number;
  /** Optional directional cue (raise/lower/center) from the frame resolver. */
  verticalHint: VerticalHint;
}

/** A directional indicator pinned to a screen edge. */
export interface OffscreenInstruction extends InstructionBase {
  kind: "offscreen";
  /** Which screen edge the indicator pins to. */
  edge: "left" | "right" | "center";
  /** Actionable raise/lower cue, or null when only a horizontal turn is needed. */
  verticalCue: "raise" | "lower" | null;
  /** Collection-derived vertical stagger offset (in viewport-height percent). */
  staggerOffsetVh: number;
}

/** A saved Beacon that could not be positioned safely. */
export interface UnavailableInstruction extends InstructionBase {
  kind: "unavailable";
  reason: UnavailableReason;
}

/** Exactly one outcome for a saved Beacon. */
export type SavedBeaconInstruction =
  | VisibleColumnInstruction
  | OffscreenInstruction
  | UnavailableInstruction;

/** The preview Beacon's outcome (never unavailable). */
export type PreviewInstruction = VisibleColumnInstruction | OffscreenInstruction;

/** The complete scene projection: one instruction per Beacon plus the preview. */
export interface BeaconSceneProjection {
  /** One instruction per saved Beacon, in scene order. */
  saved: SavedBeaconInstruction[];
  /** One instruction for the preview Beacon, or null when none was supplied. */
  preview: PreviewInstruction | null;
}

// --- Per-Beacon resolution ------------------------------------------------

/**
 * Resolve a single saved Beacon into its instruction. Returns an unavailable
 * instruction for any Beacon that cannot be positioned safely; never throws.
 */
function resolveSavedBeacon(
  beacon: BeaconRecord,
  pose: PhonePose,
): SavedBeaconInstruction {
  const provenance = resolveProvenance(beacon);
  const approximate = isApproximateAnchor(provenance.source);

  const unavailable = (reason: UnavailableReason): UnavailableInstruction => ({
    beaconId: beacon.id,
    kind: "unavailable",
    reason,
    provenance,
    approximate,
  });

  if (pose.location === null) {
    return unavailable("missing-location");
  }
  if (pose.heading === null) {
    return unavailable("missing-heading");
  }

  // Non-finite coordinates cannot be positioned: the render-bearing resolver
  // would silently fall back to a zero bearing and present missing data as a
  // definite visible column. Surface it as an explicit unavailable instruction
  // instead (SPEC-005 stories 13/14/19/21).
  if (
    !Number.isFinite(beacon.latitude) ||
    !Number.isFinite(beacon.longitude)
  ) {
    return unavailable("unusable-beacon");
  }

  // Wrap the whole geometry path so any other unexpected fault also fails safe
  // rather than breaking the scene.
  try {
    const bearing = resolveBeaconRenderBearing(beacon, {
      location: pose.location,
    });
    const overlay = mapBearingToOverlayX(bearing, pose.heading);
    const frame = resolveBeaconFrame({
      horizontalVisible: overlay.visible,
      pitchDegrees: pose.pitch,
      baseVisibility: RENDER_BASE_VISIBILITY,
    });

    if (!frame.inView) {
      const guidance = resolveOffscreenGuidance(
        overlay.direction,
        overlay.visible,
        frame.verticalHint,
      );
      return {
        beaconId: beacon.id,
        kind: "offscreen",
        edge: guidance.edge,
        verticalCue: guidance.verticalCue,
        // Stagger is assigned collection-wide after the per-Beacon pass.
        staggerOffsetVh: 0,
        provenance,
        approximate,
      };
    }

    return {
      beaconId: beacon.id,
      kind: "visible",
      xPercent: overlay.xPercent,
      bottomPercent: frame.bottomPercent,
      baseStrength: frame.baseStrength,
      verticalHint: frame.verticalHint,
      provenance,
      approximate,
    };
  } catch {
    return unavailable("unusable-beacon");
  }
}

// --- Collection-wide stagger ----------------------------------------------

/**
 * Assign distinct stagger offsets to off-screen saved instructions sharing an
 * edge, so multiple Beacons on one side stay readable. Mirrors the prior
 * BeaconOverlay counting pass, applied in scene order. Preview is intentionally
 * excluded — it has no collected peers and renders at the base line.
 */
function assignStaggerOffsets(
  saved: SavedBeaconInstruction[],
): void {
  const countsByEdge: Record<"left" | "right" | "center", number> = {
    left: 0,
    right: 0,
    center: 0,
  };
  for (const instruction of saved) {
    if (instruction.kind === "offscreen") {
      countsByEdge[instruction.edge] += 1;
    }
  }
  const seenByEdge: Record<"left" | "right" | "center", number> = {
    left: 0,
    right: 0,
    center: 0,
  };
  for (const instruction of saved) {
    if (instruction.kind !== "offscreen") continue;
    const total = countsByEdge[instruction.edge];
    const index = seenByEdge[instruction.edge];
    seenByEdge[instruction.edge] += 1;
    instruction.staggerOffsetVh = resolveStaggerOffset(index, total);
  }
}

// --- Preview resolution ----------------------------------------------------

/**
 * Resolve the preview Beacon. It has no saved geographic anchor, so it is
 * always horizontally visible and centered; the same vertical framing and
 * off-screen guidance policy as a saved Beacon applies.
 */
function resolvePreview(
  preview: PreviewBeacon,
  pose: PhonePose,
): PreviewInstruction {
  const provenance: BeaconProvenance = {
    // A preview is an approximate camera anchor until it is saved.
    source: "camera",
    confidence: preview.confidence,
  };

  const frame = resolveBeaconFrame({
    horizontalVisible: true,
    pitchDegrees: pose.pitch,
    baseVisibility: RENDER_BASE_VISIBILITY,
  });

  if (!frame.inView) {
    const guidance = resolveOffscreenGuidance("center", true, frame.verticalHint);
    return {
      beaconId: PREVIEW_BEACON_ID,
      kind: "offscreen",
      edge: guidance.edge,
      verticalCue: guidance.verticalCue,
      // Preview is never part of an edge stack.
      staggerOffsetVh: 0,
      provenance,
      approximate: true,
    };
  }

  return {
    beaconId: PREVIEW_BEACON_ID,
    kind: "visible",
    xPercent: 50,
    bottomPercent: frame.bottomPercent,
    baseStrength: frame.baseStrength,
    verticalHint: frame.verticalHint,
    provenance,
    approximate: true,
  };
}

// --- Public operation ------------------------------------------------------

/**
 * Project the complete Beacon scene into display instructions.
 *
 * - Every saved Beacon produces exactly one instruction (visible, off-screen,
 *   or unavailable).
 * - When supplied, the preview Beacon produces one instruction that shares the
 *   saved-Beacon vertical framing and off-screen guidance policy while staying
 *   horizontally centered.
 * - A Beacon that cannot be positioned safely produces an unavailable
 *   instruction rather than throwing or breaking the whole scene.
 * - Collection-wide off-screen spacing is produced here, not by a drawing
 *   adapter.
 *
 * Pure and deterministic: the same scene and phone pose always produce the
 * same instructions.
 */
export function projectBeaconScene(scene: BeaconScene): BeaconSceneProjection {
  const { beacons, preview, pose } = scene;

  // resolveSavedBeacon never throws — one malformed Beacon cannot break the
  // presentation of every other Beacon (SPEC-005 story 19).
  const saved: SavedBeaconInstruction[] = beacons.map((beacon) =>
    resolveSavedBeacon(beacon, pose),
  );

  assignStaggerOffsets(saved);

  return {
    saved,
    preview: preview === null ? null : resolvePreview(preview, pose),
  };
}
