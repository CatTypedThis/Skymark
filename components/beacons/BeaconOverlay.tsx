"use client";

import type { BeaconColorId, BeaconConfidence, BeaconRecord } from "@/lib/beacons/beacon-types";
import type { LocationFix } from "@/lib/sensors/use-geolocation";
import {
  projectBeaconScene,
  type SavedBeaconInstruction,
} from "@/lib/beacons/beacon-scene-projection";
import { anchorStatusLabel } from "@/lib/beacons/anchor-presentation";
import { BeaconPillar } from "./BeaconPillar";
import { OffscreenIndicator } from "./OffscreenIndicator";

export interface PreviewBeacon {
  color: BeaconColorId;
  confidence: BeaconConfidence;
}

interface BeaconOverlayProps {
  beacons: BeaconRecord[];
  preview: PreviewBeacon | null;
  location: LocationFix | null;
  heading: number | null;
  pitch: number | null;
  selectedBeaconId: string | null;
  onSelectBeacon: (beaconId: string) => void;
}

/**
 * Render the preview and saved Beacons by projecting the whole scene through
 * one pure module (SPEC-005) and drawing its display instructions. The overlay
 * is a thin adapter: it maps visible instructions to a sky-reaching column,
 * off-screen instructions to an edge indicator, and renders nothing for
 * unavailable instructions. Selection styling, click handlers, and the preview
 * color/confidence stay outside projection.
 *
 * Visual output, interaction behavior, and user-facing copy are unchanged from
 * the prior inline orchestration; only the seam moved.
 */
export function BeaconOverlay({
  beacons,
  preview,
  location,
  heading,
  pitch,
  selectedBeaconId,
  onSelectBeacon,
}: BeaconOverlayProps) {
  const projection = projectBeaconScene({
    beacons,
    preview,
    pose: { location, heading, pitch },
  });

  // Look up each saved Beacon's display facts (name, color, confidence) by id
  // so the adapter can render the projection result without the module
  // carrying presentation concerns.
  const beaconById = new Map(beacons.map((beacon) => [beacon.id, beacon]));

  return (
    <div className="beacon-overlay" aria-label="Beacon overlay">
      {projection.preview ? (
        <PreviewPillar
          preview={preview}
          instruction={projection.preview}
        />
      ) : null}

      {projection.saved.map((instruction) => {
        const beacon = beaconById.get(instruction.beaconId);
        if (beacon === undefined) return null;

        if (instruction.kind === "offscreen") {
          return (
            <OffscreenIndicator
              key={beacon.id}
              name={beacon.name}
              color={beacon.color}
              edge={instruction.edge}
              verticalCue={instruction.verticalCue}
              staggerOffsetVh={instruction.staggerOffsetVh}
            />
          );
        }

        if (instruction.kind === "visible") {
          return (
            <BeaconPillar
              key={beacon.id}
              name={beacon.name}
              color={beacon.color}
              confidence={beacon.confidence}
              xPercent={instruction.xPercent}
              bottomPercent={instruction.bottomPercent}
              baseStrength={instruction.baseStrength}
              verticalHint={instruction.verticalHint}
              sourceLabel={sourceLabel(instruction)}
              selected={selectedBeaconId === beacon.id}
              onSelect={() => onSelectBeacon(beacon.id)}
            />
          );
        }

        // Unavailable instructions draw nothing — they are developer-facing
        // diagnostics and must not add new camera-interface clutter.
        return null;
      })}
    </div>
  );
}

/**
 * Resolve the provenance source label a visible column shows in its status
 * line. Mirrors the prior renderable-anchor composition so the overlay copy is
 * unchanged.
 */
function sourceLabel(instruction: SavedBeaconInstruction): string {
  if (instruction.kind === "unavailable") return "";
  return anchorStatusLabel(
    instruction.provenance.source,
    instruction.provenance.confidence,
  ).split(" / ")[0];
}

/**
 * The preview Beacon is horizontally centered because it has no saved
 * geographic anchor. Its vertical framing and off-screen guidance policy are
 * shared with saved Beacons through the scene projection.
 */
function PreviewPillar({
  preview,
  instruction,
}: {
  preview: PreviewBeacon | null;
  instruction: NonNullable<ReturnType<typeof projectBeaconScene>["preview"]>;
}) {
  if (preview === null) return null;

  if (instruction.kind === "offscreen") {
    return (
      <OffscreenIndicator
        name="Preview beacon"
        color={preview.color}
        edge={instruction.edge}
        verticalCue={instruction.verticalCue}
      />
    );
  }

  return (
    <BeaconPillar
      name="Preview beacon"
      color={preview.color}
      confidence={preview.confidence}
      xPercent={instruction.xPercent}
      bottomPercent={instruction.bottomPercent}
      baseStrength={instruction.baseStrength}
      verticalHint={instruction.verticalHint}
      sourceLabel={sourceLabel(instruction)}
      statusOverride="Preview"
      preview
    />
  );
}
