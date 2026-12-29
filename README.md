# Skymark

**Leave a landmark in the world, then find it by looking.**

Skymark is a camera-first spatial wayfinding tool. It lets someone point their
phone at a real-world place and raise a luminous Beacon above it: a landmark
that can be found later by looking through the camera instead of searching a
map.

## Canonical documents

- [`STRATEGY.md`](./STRATEGY.md) is the active product and technical authority
  for accurate camera-placed Beacons.
- [`CONTEXT.md`](./CONTEXT.md) is the vocabulary authority for Skymark domain
  language.
- [Android requirements](specs/SPEC-003-stage-1-instrumented-proof-spine.md)
  define the Unity proof and its acceptance criteria.
- [GitHub Issues](https://github.com/CatTypedThis/Skymark/issues) tracks work
  and dependencies. The [device results](docs/evidence/android-session.md)
  distinguish working session features from unverified spatial behaviour.
- Historical fixed-distance PWA plans are archived under
  [`docs/history/fixed-distance-pwa/`](./docs/history/fixed-distance-pwa/).
  They document the existing prototype and earlier planning, but they no longer
  define the product destination.

The goal is to make marking a place feel direct and physical. A trail junction, campsite, parked car, meeting point, viewpoint, or distant destination should be something you can mark where you see it and recognize again in the landscape.

## The idea

A Beacon is not a flat map pin or a graphic attached to the screen. It has two connected parts:

- a durable base anchored to an intended real-world location;
- a tall, sky-reaching column that makes that location visible from a distance.

The distinction matters. The base may disappear behind terrain, trees, or buildings, while the upper column can remain visible above the obstruction and continue to guide the user. Skymark should never draw a hidden base as though it were visible or present an approximate position as exact.

The primary experience remains in the camera. Maps may eventually help inspect, confirm, or adjust a marker, but placing and finding one should not require leaving the world in front of you for a conventional map interface.

## What using Skymark should feel like

1. Open the instrument and see the world through the camera.
2. Aim at the place you want to remember.
3. Choose a color and raise a Beacon from that location.
4. Return later and turn toward its bearing.
5. Follow the visible column, even when its base is out of frame or obscured.

The interface is designed as a focused field instrument: dark, luminous, exploratory, and slightly mysterious without sacrificing clarity or trust.

## Product principles

- **Camera first.** The physical world is the main interface.
- **Anchored to places.** A marker represents an intended location, not merely a direction or a screen coordinate.
- **Visible at a distance.** Vertical markers are easier to rediscover in a landscape than ordinary pins.
- **Honest about certainty.** Every anchor should communicate its source and confidence. Approximate data must look approximate.
- **Useful before it is perfect.** The product should degrade gracefully when sensors or advanced spatial capabilities are unavailable.
- **Focused and local first.** A small set of meaningful markers is more useful than a crowded overlay. The prototype needs no account or cloud service.

## The current prototype

The repository contains a mobile-first Next.js PWA that demonstrates an
approximate version of the interaction with browser capabilities available
today. It is a demo and product-reference surface, not the authoritative
placement client for the accurate Skymark route.

It currently:

- opens into a live camera instrument;
- requests camera, location, and orientation access progressively;
- previews and places a Beacon approximately 100 metres ahead using GPS and compass heading;
- renders sky-reaching Beacons with pitch-aware framing and off-screen guidance;
- records anchor provenance and confidence without claiming false precision;
- saves up to three named, coloured Beacons in the browser;
- supports selection, renaming, recolouring, replacement, deletion, undo, and clear-all;
- works without a backend, account, or runtime service.

Browser GPS and compass readings can establish a useful approximate direction,
but they cannot prove Targeted placement, the selected real-world surface, line
of sight, world-respecting occlusion, or Beacon arrival. The accurate route is
Android-first Unity with AR Foundation and ARCore Extensions, validated through
the proof gates in [`STRATEGY.md`](./STRATEGY.md).

> Older product documents and some code identifiers use the working name **Sky
> Beacon**. **Skymark** is the application name, and **Beacon** is the visual
> column at a saved or previewed real-world location.

## Where it is going

The objective is accurate, durable camera-based placement and recovery of
Beacons at intended real-world locations.

The current direction is:

1. Publish and follow the canonical strategy in [`STRATEGY.md`](./STRATEGY.md).
2. Specify an Android-first Unity proof spine that exercises the real camera,
   ARCore Geospatial, VPS, Streetscape Geometry, Depth, local persistence,
   recovery states, occlusion, logging, and export path together.
3. Build and validate the smallest runnable proof that can attempt Targeted
   placement at 20-200 m, persist the Beacon, recover it later, and record
   every success, failure, unresolved attempt, and exclusion.
4. Promote, redirect, or stop based on measured field evidence rather than
   polishing an approximate route into false precision.

This is not intended to become a conventional turn-by-turn navigation app. Skymark is about spatial memory and visual orientation: giving people a persistent landmark in the world when a map pin is too abstract.

## Android build

The [Unity project](native/skymark-unity/README.md) contains the native camera session, local journal and export. Its build and device checks are separate from the web commands below.

## Web technology

- Next.js App Router, React, and TypeScript
- Tailwind CSS
- browser Camera, Geolocation, and Device Orientation APIs
- local-first persistence with `localStorage`
- installable PWA manifest and service worker
- Vitest and Playwright

## Run the web prototype locally

Install dependencies and start the development server:

```powershell
npm install
npm run dev
```

For layout and non-sensor testing from a phone on the same Wi-Fi:

```powershell
npm run dev:lan
```

Open one of the printed network URLs on the phone. Camera, location, and orientation APIs require a secure context on mobile browsers, so full device testing requires a trusted HTTPS URL. A secure tunnel or an HTTPS deployment such as Vercel is the simplest option; the plain LAN URL is primarily useful for UI testing.

## Validate the web prototype

```powershell
npm run lint
npm run test
npm run test:e2e
npm run build
```

## Product and engineering documents

- [`STRATEGY.md`](./STRATEGY.md): canonical product and technical strategy
- [`CONTEXT.md`](./CONTEXT.md): canonical domain language
- [`UI.html`](./UI.html): historical high-fidelity interface mockups
- [`docs/history/fixed-distance-pwa/`](./docs/history/fixed-distance-pwa/):
  archived fixed-distance PWA planning canon
