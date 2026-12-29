# Publish the strategy and reconcile the planning canon

Type: task
Status: resolved

## Question

Perform the atomic strategy handoff selected by this map: publish `STRATEGY.md`
as the complete product and technical authority, amend `README.md`, archive or
supersede the fixed-distance PWA planning canon, repair affected links and
status metadata, and leave the repository with an unambiguous path from the
strategy to the first instrumented proof-spine implementation specification.

## Answer

Published `STRATEGY.md` as the canonical Skymark product and technical
authority. The strategy now defines the destination, canonical document
hierarchy, Targeted placement journey, proof gates, Android-first Unity and
ARCore route, PWA role, peripheral camera instrument direction, Beacon anchor
lifecycle, recovery states, portable field matrix, revised stories, staged
roadmap, and implementation-specification contract.

Amended `README.md` so repository orientation points first to `STRATEGY.md` and
`CONTEXT.md`, labels the browser PWA as an approximate demo and product
reference, and stops presenting the old fixed-distance PWA plans as active
direction.

Archived the superseded planning canon under
`docs/history/fixed-distance-pwa/`, with explicit metadata and historical
notes. This includes the former `PRD.md`, `SRS.md`, `USER_STORIES.md`,
`technical-specification.md`, the map-backed anchoring RFC, the MVP spec, the
map-backed technical plan, the phased PWA upgrade spec, its addendum, and the
stale duplicate Beacon scene projection spec. The canonical completed Beacon
scene projection record remains `.scratch/beacon-scene-projection/spec.md`.

Repaired the affected audit links into the archive and reconciled the
contradictory `.scratch/phased-core-pwa-upgrade` status by marking
`02-guide-and-save-base-oriented-placements.md` done with a provenance note
back to the integration qualification record.

Validation:

- `git diff --cached --check`: passed before commit.
- Markdown link checker over repository `.md` files, excluding `node_modules`,
  `.git`, and `tmp`: passed.
- `rg` check for stale `ready-for-agent` status in the reconciled planning
  surfaces: passed except this ticket while it was still claimed.

Committed as `a07fea2`:

- `docs: publish Skymark strategy handoff (ticket 12)`

Next step: write the Stage 1 instrumented proof spine implementation
specification derived from `STRATEGY.md`, focused on a Unity Android tracer
bullet with preflight classification, Targeted placement, local Beacon anchor
lifecycle, recovery/degradation states, occlusion evidence, logging, export,
and explicit continuation and stop gates.
