# Beacon Scene Projection

Authority: historical
Status: superseded
Scope: Duplicate copy of the Beacon scene projection spec with stale tracker
status.
Superseded by: [`../../../.scratch/beacon-scene-projection/spec.md`](../../../.scratch/beacon-scene-projection/spec.md)

> Historical note: the canonical completed record is
> [`../../../.scratch/beacon-scene-projection/spec.md`](../../../.scratch/beacon-scene-projection/spec.md).
> This archived duplicate must not be treated as ready implementation work.

**Status:** superseded

## Problem Statement

Skymark users need saved and preview Beacons to remain stable, honest about
certainty, and consistently presented as the phone pose changes. Today, the
rules that turn a Beacon and live sensor readings into a visible column or
off-screen indicator are assembled across several shallow modules and React
adapters. Callers must know the required calculation order, sensor
preconditions, fallback rules, vertical framing policy, and collection-wide
indicator spacing.

This makes the complete behavior difficult to verify through one interface.
Recent regressions occurred where individually tested calculations were
combined. Preview and saved Beacons can also take different paths through
similar framing and guidance rules. The result is low locality for maintainers
and little leverage from the existing interfaces.

## Solution

Create one deep, pure, in-process **Beacon scene projection** module. It
receives the complete Beacon scene—all saved Beacons, the optional preview
Beacon, and the currently available phone pose—and returns plain display
instructions. React adapters draw those instructions but do not reconstruct
projection policy.

The module owns saved-Beacon bearing resolution, screen position, vertical
framing, visible-versus-off-screen decisions, collection-wide indicator
spacing, incomplete-sensor behavior, semantic truthfulness information, and
safe legacy fallbacks. It does not own React elements, styling, wording,
selection, interactions, permission requests, persistence, or sensor
acquisition.

The work is complete when:

- every saved Beacon produces exactly one visible, off-screen, or unavailable
  instruction;
- the optional preview Beacon follows the same shared framing and guidance
  policy while retaining its intentionally centered horizontal behavior;
- unavailable reasons remain machine-readable internal data and create no new
  user-facing information;
- existing saved-Beacon origin-lock, transition, frame, guidance, provenance,
  confidence, and fallback behavior remains unchanged;
- collection-wide off-screen spacing is produced by the module rather than a
  React adapter;
- application and debug callers use the new public interface instead of
  assembling internal projection steps;
- the old shallow orchestration path and redundant tests are removed;
- focused and full validation passes.

## User Stories

1. As a Skymark user, I want a saved Beacon to remain visually stable while I
   stand near its placement location, so that normal GPS changes do not make it
   appear to jump.
2. As a Skymark user, I want a saved Beacon to respond predictably when I
   genuinely travel away from its placement location, so that it continues to
   guide me toward the saved place.
3. As a Skymark user, I want heading changes to move every Beacon consistently,
   so that turning the phone feels spatially coherent.
4. As a Skymark user, I want visible Beacons to appear at the correct
   horizontal position, so that the camera view points me toward their real
   bearing.
5. As a Skymark user, I want visible Beacons to use consistent vertical
   framing, so that saved and preview Beacons do not behave differently while
   I tilt the phone.
6. As a Skymark user, I want a Beacon outside the horizontal field of view to
   produce directional guidance, so that I know which way to turn.
7. As a Skymark user, I want a Beacon outside the vertical frame to produce
   raise-or-lower guidance, so that I know how to aim the phone.
8. As a Skymark user, I want horizontal and vertical guidance to remain
   distinct, so that the interface does not tell me to turn when I only need to
   raise or lower the phone.
9. As a Skymark user, I want multiple off-screen Beacons on the same edge to
   remain distinguishable, so that their indicators do not overlap.
10. As a Skymark user, I want the preview Beacon to remain centered
    horizontally before it is saved, so that it stays aligned with my current
    aim.
11. As a Skymark user, I want the preview Beacon and saved Beacons to share
    framing rules, so that saving does not cause an unexplained presentation
    change.
12. As a Skymark user, I want Beacons to degrade safely when pitch is
    unavailable, so that compass-only guidance remains useful.
13. As a Skymark user, I want saved Beacons to avoid false directional
    placement when location is unavailable, so that missing data is not
    presented as certainty.
14. As a Skymark user, I want saved Beacons to avoid false directional
    placement when heading is unavailable, so that missing data is not
    presented as certainty.
15. As a Skymark user, I do not want new diagnostic messages added to the
    already cluttered camera interface, so that this architectural work does
    not pre-empt the planned UI redesign.
16. As a Skymark user, I want approximate camera-created anchors to remain
    visibly honest about their certainty, so that the interface does not imply
    precision the sensors cannot provide.
17. As a Skymark user, I want non-camera anchor sources to preserve their own
    bearing policy, so that camera-placement assumptions do not override more
    authoritative coordinates.
18. As a returning Skymark user, I want older saved Beacons to keep working, so
    that an architectural refactor does not invalidate local data.
19. As a returning Skymark user, I want one malformed Beacon to fail safely, so
    that it does not break the presentation of every other Beacon.
20. As a developer, I want to project the entire Beacon scene through one
    interface, so that I cannot accidentally call spatial rules in the wrong
    order.
21. As a developer, I want every saved Beacon to receive an explicit result, so
    that a missing display instruction cannot be confused with silent data
    loss.
22. As a developer, I want unavailable results to include a machine-readable
    reason, so that tests and diagnostics can distinguish missing location,
    missing heading, and unusable Beacon data.
23. As a developer, I want projection results to contain semantic confidence
    and provenance facts rather than user-facing copy, so that the UI can be
    redesigned independently.
24. As a developer, I want selection and click behavior to stay outside
    projection, so that interaction design does not complicate spatial rules.
25. As a developer, I want the projection module to be pure and deterministic,
    so that the same scene and phone pose always produce the same
    instructions.
26. As a developer, I want complex geometry to remain behind internal seams,
    so that callers gain one interface without forcing hundreds of lines into
    one file.
27. As a developer, I want independently tunable geometry to retain focused
    tests, so that failures remain diagnosable.
28. As a developer, I want scene-level tests to cover complete outcomes, so
    that interaction regressions are caught even when every internal
    calculation passes independently.
29. As a developer, I want application and debug adapters to consume the same
    projection policy, so that diagnostic output does not describe a different
    scene from the camera overlay.
30. As a developer, I want the old orchestration path removed after migration,
    so that two projection implementations cannot drift.
31. As a future UI designer, I want plain semantic display instructions, so
    that visual appearance can change without rewriting spatial logic.
32. As a future UI designer, I want unavailable states to remain optional for
    presentation, so that diagnostic completeness does not force additional
    interface clutter.
33. As a tester, I want one highest practical test seam, so that tests describe
    user-observable Beacon behavior rather than implementation order.
34. As a tester, I want explicit coverage of collection-wide indicator
    spacing, so that overlap regressions are caught without inspecting React
    internals.
35. As a maintainer, I want this change to preserve behavior, so that any
    visual difference is treated as a regression unless separately approved.

## Implementation Decisions

- The canonical domain language is **Skymark** for the application and
  **Beacon** for the sky-reaching visual column. Do not rename Beacons to marks
  or markers.
- Build one deep module named **Beacon scene projection**.
- The module exposes one public scene-projection operation. Callers do not
  invoke bearing, overlay, frame, guidance, or staggering operations directly.
- The operation accepts the complete collection of saved Beacons, an optional
  preview Beacon, and the available phone pose.
- Phone pose contains the available location, heading, and pitch facts.
  Location, heading, and pitch may be absent; the caller does not gate the
  operation on sensor completeness.
- The result contains one instruction for every saved Beacon and, when
  supplied, one instruction for the preview Beacon.
- Every instruction preserves stable identity so adapters can associate it
  with the correct Beacon.
- A saved-Beacon instruction has exactly one of three outcomes: visible
  column, off-screen indicator, or unavailable.
- A preview instruction uses the same visible or off-screen framing policy but
  retains centered horizontal behavior because it has no saved geographic
  anchor.
- Visible-column instructions contain the complete semantic data needed to
  draw the column, including horizontal position, vertical position, base
  strength, vertical hint, provenance, confidence, and approximation facts.
- Off-screen instructions contain the complete semantic data needed to draw
  guidance, including edge, vertical cue, collection-derived stagger offset,
  provenance, confidence, and approximation facts.
- Unavailable instructions contain a machine-readable reason. They do not
  contain user-facing copy and do not require an adapter to display anything.
- The initial unavailable reasons distinguish at least missing location,
  missing heading, and unusable Beacon data. Reasons may be refined when the
  implementation proves that two cases require different handling, but new
  user-visible behavior requires separate approval.
- Semantic truthfulness information is part of projection because it
  determines an honest Beacon presentation. Literal labels, CSS classes,
  colors, and wording remain adapter concerns.
- Selected-Beacon state, click handlers, drawer state, and interaction
  priority remain outside the module. Selection does not influence projection
  in this work.
- Sensor permission requests, sensor acquisition, status messages, and toast
  behavior remain outside the module.
- Persistence, storage parsing, record repair, and canonical record typing
  remain outside the module.
- Safe fallback behavior remains inside projection for older or partially
  populated Beacons. When placement-heading metadata is unusable but valid
  coordinates and phone pose permit live geographic bearing, use that live
  bearing.
- A Beacon that cannot be positioned safely produces an unavailable
  instruction rather than throwing or breaking the whole scene.
- Existing camera-anchor origin locking, eased transition to live bearing,
  shortest-arc interpolation, anchor-source eligibility, and genuine-travel
  behavior remain unchanged.
- Existing pitch normalization, frame visibility, base-strength fading,
  vertical hints, horizontal field-of-view mapping, off-screen edge guidance,
  and stagger behavior remain unchanged.
- Existing complex mathematical modules may remain separate as internal seams.
  They are not part of the public interface merely because internal tests use
  them.
- The current shallow renderable-anchor orchestration is absorbed or removed.
  Do not keep a forwarding compatibility module after callers migrate.
- React remains a drawing adapter. It maps display instructions to existing
  visible columns and off-screen indicators without reconstructing projection
  policy.
- Debug presentation must use the Beacon scene projection result or an
  equivalent view derived from that result. It must not bypass the new
  interface to recompute a conflicting frame.
- The module is pure, synchronous, and free of React, browser permission,
  storage, timing, and side-effect concerns.
- Do not introduce a dependency port or adapter seam for this in-process
  computation.
- Perform a direct behavior-preserving replacement in verified steps: add
  public-interface tests, build the module from existing proven math, migrate
  callers, then remove obsolete orchestration and redundant tests.
- Do not leave old and new projection paths running in parallel after the
  change is complete.
- Visual output, interaction behavior, and user-facing copy must remain
  unchanged unless a difference is necessary to fix an established
  specification mismatch. Any such difference must be surfaced before
  implementation expands.

## Testing Decisions

- The primary test seam is the single public Beacon scene projection
  interface. Tests supply complete scenes and phone poses, then assert on
  returned display instructions.
- Good tests assert observable scene outcomes rather than call order, helper
  invocation, intermediate values, or internal state.
- Scene-level tests cover the complete interaction of bearing resolution,
  horizontal mapping, vertical framing, guidance, truthfulness, and
  collection-wide spacing.
- Focused internal tests remain only for complex, independently tunable
  mathematics where they materially improve diagnosis. Existing bearing-lock
  and frame mathematics are strong examples.
- Tests for shallow orchestration that duplicate new interface coverage are
  removed rather than layered underneath the new suite.
- Existing Beacon overlay tests provide prior art for visible columns,
  off-screen guidance, indicator staggering, nearby-origin locking,
  transition budgets, genuine travel, and source-specific behavior.
- Existing render-bearing tests provide prior art for camera-anchor
  eligibility, lock thresholds, continuity, shortest-arc interpolation,
  malformed metadata, and non-camera sources.
- Existing frame tests provide prior art for pitch normalization, horizontal
  exclusion, heading-only fallback, continuous vertical framing, vertical
  hints, and base-strength fading.
- Existing renderable-anchor tests should be evaluated individually. Preserve
  behavior by moving meaningful cases to the public interface; do not retain
  tests solely to protect the shallow module being removed.
- Add a scene test proving that every saved Beacon receives exactly one
  instruction.
- Add a scene test proving that a preview instruction is produced when a
  preview is supplied and omitted when no preview is supplied.
- Add scene tests proving that the preview stays horizontally centered and
  shares vertical frame and off-screen guidance behavior.
- Add scene tests for missing location, missing heading, missing pitch, and
  combinations of incomplete phone pose.
- Add scene tests proving unavailable results carry machine-readable reasons
  without user-facing copy.
- Add a scene test proving unavailable saved Beacons do not prevent other
  Beacons or the preview from receiving instructions.
- Add scene tests for one, two, and several off-screen Beacons sharing an edge,
  including distinct symmetric stagger offsets.
- Add scene tests for Beacons distributed across left, right, and center
  guidance groups.
- Add scene tests covering high, medium, low, and unknown confidence without
  converting semantic confidence into literal UI wording.
- Add scene tests covering approximate camera anchors and non-camera anchor
  sources.
- Add scene tests preserving nearby-origin lock, transition continuity, and
  live bearing after genuine travel.
- Add scene tests preserving fallback to live bearing when optional placement
  metadata is unusable but valid coordinates and phone pose remain.
- Add a scene test proving a truly unusable Beacon becomes unavailable without
  throwing.
- Keep thin React adapter tests proving visible instructions draw columns,
  off-screen instructions draw indicators, unavailable instructions draw
  nothing, and selection styling remains external.
- Keep one integration case proving the debug presentation is derived from the
  same scene policy.
- Treat any unapproved DOM, copy, class, position, guidance, or interaction
  change as a regression.
- Before implementation, preserve the current green baseline of 18 test files
  and 164 tests.
- Run focused Beacon scene projection tests after every meaningful slice.
- Required full validation is:
  - `npm.cmd test -- --run`
  - `npm.cmd run lint`
  - `npm.cmd run build`
  - `npm.cmd run test:e2e`
- If browser validation cannot run because the local environment lacks its
  runtime dependency, report that limitation with the exact failing command;
  do not silently omit it.
- Implementation is not complete until focused tests, the full unit suite,
  lint, build, and browser validation pass or a non-task environmental failure
  is evidenced.

## Out of Scope

- The planned camera-interface redesign or any attempt to reduce current
  visual clutter.
- New user-facing unavailable, diagnostic, permission, confidence, or
  provenance messages.
- Changes to Beacon colors, typography, animation, layout, selection styling,
  drawer behavior, or controls.
- Renaming the Skymark application or renaming Beacons to marks or markers.
- A product-wide rename of existing Beacon code.
- Sensor permission, acquisition, smoothing, heading filtering, GPS
  stabilization, or confidence derivation changes.
- New spatial algorithms, tuning constants, field-of-view behavior, lock
  radii, transition bands, or pitch thresholds.
- Storage schema changes, local-storage migration, stricter canonical Beacon
  record types, or the separate record-normalization architecture candidate.
- New anchor sources or changes to source eligibility.
- Changes to placement, confirmation, replacement, deletion, undo, selection,
  or drawer workflows.
- New persistence, remote, mock, or dependency adapters.
- Compatibility modules that preserve the old projection path.
- Performance caching or memoization without measured evidence that the pure
  projection operation requires it.

## Further Notes

- This spec comes from the confirmed architecture-grilling session for the top
  candidate in the Skymark architecture review.
- The architecture review ranked Beacon scene projection first because recent
  regressions occurred along the composed projection path and callers
  currently assemble several interfaces.
- The chosen design favors locality and leverage: one scene interface for
  callers and tests, with complex geometry retained behind internal seams.
- Explicit unavailable instructions are developer-facing. They intentionally
  do not require additional UI and preserve freedom for the planned redesign.
- Safe fallback behavior is intentionally retained “for now.” Stricter
  canonical record normalization remains a separate future candidate.
- No ADR is required for this refactor. The module and its tests make the
  decision visible, and reversing it does not meet the project’s threshold for
  a hard-to-reverse architectural record.
