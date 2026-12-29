# Prototype the defining targeted-placement and occluded-navigation journey

Type: prototype
Status: resolved
Blocked by: 02, 04, 05

## Question

What camera interaction and visual behavior make targeted placement, persistent world anchoring, partial occlusion, loss of line of sight, reacquisition, approach, and Beacon arrival feel like one coherent spatial instrument rather than a HUD overlay?

## Comments

- 2026-08-30 — A development-only prototype is ready for HITL review on the existing home route at `http://127.0.0.1:3017/?variant=A`. It compares Optical lock, Journey rail, and Signal thread across the same nine-state defining journey. The implementation lives in `components/prototypes/camera-journey/` and remains throwaway; this ticket stays claimed pending the user's verdict.
- 2026-08-30 — First review rejected the three designs as complete directions but surfaced useful parts: Optical lock is closest, provided its reticle disappears after authoring and navigation preserves the camera view; Journey rail is too cluttered on a phone and must live behind a button; Signal thread's proximity estimate is promising, but its large central action is not. The user also clarified that the scene labelled hidden should keep the skyward Beacon visible while its base is obscured. The second iteration applies those constraints and remains open for review.
- 2026-08-30 — Third iteration narrows the review to Signal thread placement in an Android phone frame. The targeting state now offers a faint center reticle and tap-anywhere off-center placement; tapping moves to a selected-spot preview whose Beacon base follows the chosen point. Prototype controls and the question being judged sit outside the phone, while the phone UI keeps the camera unobstructed. The ticket remains open for the user's verdict.
- 2026-09-03 — Fourth iteration adopts the user's peripheral camera-instrument reference for Signal thread. Large captions and pill actions are removed from the phone; dim scan, accuracy, heading, and pitch telemetry stays at the top edge, while state and controls stay at the bottom edge. The center reticle remains faint, tap-anywhere placement moves the reticle and Beacon base off-center, and the navigation distance becomes a one-pixel edge instrument. The hidden-base state still leaves the skyward Beacon visible. The ticket remains open for review.
- 2026-09-03 — The user identifies the peripheral-instrument version as the closest prototype so far, provisionally. It is not yet a winner: the next review must incorporate the real PWA's beacon drawer, place/confirm/cancel actions, color selection, sensor-permission recovery, calibration/error warnings, and transient feedback without losing the unobstructed camera hierarchy. Onboarding and offline/install surfaces can remain outside the live camera HUD. The ticket stays claimed pending that integration review.
- 2026-09-03 — Correction after user review: “PWA buttons and features” referred to potentially reusable controls from the existing web prototype, not a PWA product direction. Skymark remains an Android-first Unity + AR Foundation + ARCore Extensions application; the PWA is superseded as the primary app and is only an approximate demo/reference. Any useful drawer, placement, color, permission, warning, or feedback interaction must be translated into the native camera instrument rather than treated as a requirement to preserve the PWA shell.

## Answer

Use Variant C's **peripheral instrument** as the defining camera-interaction
direction for the Android-first native Skymark application:

- Keep the camera and real world visually dominant. Persistent interface belongs
  at the perimeter; large central instructions, action buttons, journey rails,
  and an always-present optical lock do not.
- During targeted placement, show a faint central reticle for quick conventional
  aiming while also allowing a tap anywhere in the camera view to move the
  selection off-centre. Show the chosen base with a small anchored label and
  require an explicit edge-positioned confirmation.
- After placement, remove the reticle. Preserve the same Beacon identity across
  recovery, occlusion, reacquisition, approach, and arrival.
- Use a thin edge signal with distance as optional proximity guidance. World
  geometry masks the Beacon base and lower column, while the skyward portion
  remains visible above an obstacle.
- Translate necessary application controls—Beacon drawer, place, confirm,
  cancel, colour, sensor recovery, warnings, and transient feedback—into
  contextual perimeter controls. They must not all remain visible at once.
- Treat the existing PWA only as an approximate demo and interaction reference;
  this decision targets the selected Unity, AR Foundation, and ARCore Extensions
  route rather than a PWA product.

The HTML prototype remains the primary visual evidence at
`http://127.0.0.1:3017/?variant=C` and in
`components/prototypes/camera-journey/` until the native implementation rewrites
the selected behavior under production constraints.
