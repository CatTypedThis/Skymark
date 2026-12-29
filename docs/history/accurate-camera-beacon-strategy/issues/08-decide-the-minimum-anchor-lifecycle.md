# Decide the minimum durable Beacon anchor lifecycle

Type: grilling
Status: resolved
Blocked by: 04, 05, 06

## Question

What minimum anchor identity, placement evidence, uncertainty, persistence, recovery state, refinement history, and fallback behavior must the selected route preserve across placement and later recovery without prematurely committing Skymark to accounts, cloud sync, or a provider-specific record model?

## Answer

### Lifecycle boundary

Use a small local-first lifecycle built around one stable, Skymark-owned Beacon
identity:

1. **Placement preview** is ephemeral. It has no durable identity and disappears
   if the user does not place the Beacon. Skymark does not persist unresolved
   attempts as drafts, although it does retain them as diagnostic Anchor
   observations during the instrumented proof.
2. **Active Beacon** begins only after Skymark resolves a concrete selected
   real-world point and a reconstructable Beacon base and the user confirms the
   placement. A missing hit or unresolved aim cannot become a fixed-distance
   substitute. A weak but concrete solution may be saved with a clear warning
   and `Low` or `Unknown` anchor confidence.
3. **Candidate refinement** records a proposed improvement without replacing the
   accepted Anchor revision. Live recovery may use better session evidence, but
   every durable refinement in the first proof requires explicit user
   confirmation and creates a new accepted revision.
4. **Removed Beacon** no longer occupies an active Beacon slot and cannot be
   recovered as an active Beacon. In the instrumented proof, its identity,
   revisions, observations, and removal event remain in the diagnostic archive.
   Purging diagnostic evidence is a separate deliberate action.

Beacon arrival is an observation, not a terminal lifecycle state. Confirming
arrival leaves the Beacon active for later returns until the user removes it.

### Durable provider-neutral core

The application record owns identity; a coordinate, provider anchor identifier,
or runtime anchor never does. The same Beacon ID survives recovery, refinement,
provider replacement, and changes to its current coordinate or uncertainty.

Each accepted Anchor revision must preserve enough provider-neutral evidence to
reconstruct and evaluate the Beacon without ARCore or any other provider's
record model:

- revision identity, sequence, creation time, and the current-revision link;
- the camera-selected surface or landmark point;
- the derived Beacon base as a separate point, even when it currently equals
  the selected point;
- coordinate reference, altitude value and interpretation, and derivation from
  selected point to base;
- camera pose and aim ray used for Targeted placement, plus surface normal and
  target distance when available;
- normalized provenance for the resolver, geometry, and anchor semantics;
- product anchor confidence (`High`, `Medium`, `Low`, or `Unknown`);
- concrete horizontal and vertical uncertainty values when the evidence exposes
  them, with unavailable values represented as unknown rather than invented;
- the evidence time and the app/device context needed to compare field results.

Provider-specific anchor types, identifiers, state codes, accuracy values, and
payloads may be preserved as optional evidence. They must not be the only
durable representation and must not leak into Beacon identity. Provider-reported
confidence informs the record but never replaces measured placement-to-return
error or intended-landmark verification.

### Automatic Anchor observation log

Keep the current accepted Anchor revision compact while automatically appending
Anchor observations for evaluation. Log successful, failed, inconclusive, and
abandoned placement, recovery, refinement, arrival, and removal attempts so the
proof can retain honest denominators rather than successful demonstrations only.

Each observation should identify its Beacon when one exists and retain the
applicable lifecycle phase, session/time, provider and capability provenance,
candidate selected point and base, pose or aim evidence, numeric uncertainty,
tracking and service states, accepted/rejected/inconclusive outcome, failure or
fallback reason, and the Anchor revision it evaluated or proposed. Device and
app-version context should make cross-device and cross-build comparison
possible. This log is append-only evidence; an observation changes the current
anchor only through a confirmed new Anchor revision.

Do not automatically retain raw camera frames, video, or continuous sensor
streams in the minimum lifecycle. Derived spatial evidence is sufficient for
the first proof. A target photograph or visual descriptor may later be an
explicit, user-consented refinement asset without becoming mandatory anchor
identity or automatic telemetry.

### Recovery and fallback

Translate provider and sensor states into a small product-level recovery model:

- **Coarse approach**: basic location and bearing support a clearly distinct
  directional cue, but not a world-space Beacon.
- **Recovering**: Skymark is actively seeking stable spatial alignment.
- **World-aligned**: alignment has met the proof's stability gate and the Beacon
  may render in world space.
- **Degraded**: previously usable alignment is lost; only evidence-supported
  fallback guidance remains.
- **Unavailable**: neither world alignment nor coarse guidance is trustworthy.
- **Arrival candidate**: the base is within the 3 m gate and stable for five
  continuous seconds, but the user has not yet identified and confirmed the
  intended spot. This is an internal state only; the interface should use
  direct language such as “Confirm this spot.”

A temporary failure never overwrites, deletes, or downgrades the saved Anchor
revision. It appends an observation and changes only the current recovery
presentation. When coarse evidence remains trustworthy, show a cue visibly
distinct from the world-space Beacon. Otherwise show recovering or unavailable.
Never fabricate fixed-distance placement, render false world alignment, or
allow Beacon arrival from degraded or coarse evidence. Resume world rendering
only after the agreed stability gate holds again.

### Persistence and test-data boundary

Persist active Beacons, accepted Anchor revisions, and the diagnostic Anchor
observation archive locally across process termination and device reboot. No
account, backend, cloud sync, or automatic upload is part of the minimum
lifecycle. Provide an explicit, user-initiated portable export of normalized
records, revisions, observations, and optional provider evidence for field-test
analysis.

For the instrumented proof, removing and replacing Beacons must not erase the
evidence needed to assess failure rates or refinements. A separate purge action
may erase the diagnostic archive. Production retention, expiration,
anonymization, deletion guarantees, and any future synchronization remain a
later privacy and persistence-boundary decision.
