# Reconcile Skymark's planning canon around the selected direction

Type: grilling
Status: resolved
Blocked by: 01, 06, 08

## Question

Which existing planning artifacts should be retained, amended, superseded, archived, or reduced to historical context, and what canonical document hierarchy will prevent the fixed-distance PWA MVP from continuing to masquerade as the product destination?

## Answer

### Canonical hierarchy

Skymark will replace the parallel PRD/SRS/user-story authorities with one
self-contained document at repository root:

1. **`CONTEXT.md` is the vocabulary authority.** It defines the domain language
   and remains free of product requirements and implementation decisions.
2. **The active Wayfinder map is the temporary decision authority.** While any
   child ticket remains open, the map indexes the accepted decisions and its
   tickets contain their detail. Research reports remain evidence inputs.
3. **`STRATEGY.md`, titled _Skymark Product and Technical Strategy_, becomes the
   sole product and technical authority at handover.** It is published only
   after all Wayfinder tickets are resolved. Future readers must be able to
   understand the destination and prepare implementation work from this file
   without traversing the Wayfinder history.
4. **`README.md` is orientation, not authority.** It introduces Skymark, clearly
   distinguishes the approximate PWA from the product destination, and points
   first to `STRATEGY.md` and `CONTEXT.md`.
5. **Implementation specifications are derived authorities with narrow scope.**
   They may choose code-level mechanisms for an approved stage, but they must
   cite the strategy sections they implement and may not silently weaken or
   replace product requirements, proof gates, or domain language.
6. **Evidence, as-built descriptions, completed tickets, and superseded plans
   are historical inputs.** They explain how a decision was reached or how the
   prototype works; they do not direct future product work.

The Wayfinder map becomes completed only after every child ticket is resolved,
`STRATEGY.md` has been published, the legacy canon has been archived, and the
README has been reconciled. At that point the map links to the strategy as its
result and remains available as decision history rather than continuing as an
active authority.

### Required boundary and contents of `STRATEGY.md`

`STRATEGY.md` is the complete product contract, not a short executive summary.
It must contain enough decision-making and detail to prevent a later agent from
reconstructing the direction from conflicting legacy files. It includes:

- the destination, scope boundaries, product principles, and defining camera-only
  journey;
- the selected direction for Targeted placement, recovery, an Occluded Beacon,
  Beacon approach, and Beacon arrival;
- every major decision with its alternatives, evidence, trade-offs, and chosen
  answer;
- measurable accuracy, experience, stability, degradation, continuation, and
  stop gates;
- the conditional platform and spatial-capability route, including the evidence
  that would reopen it;
- the provider-neutral Beacon anchor lifecycle, recovery states, persistence,
  diagnostic evidence, and privacy boundary;
- the minimum field and device validation matrix selected by this map;
- revised user stories and acceptance outcomes;
- the staged roadmap and the contract for deriving implementation specifications;
- links to the underlying research and decision tickets where deeper provenance
  is useful.

The strategy stops before code-level implementation instructions. Those belong
in stage-specific implementation specifications after the relevant continuation
gate is satisfied. Separate ADRs are also deferred until a later implementation
choice is hard to reverse, surprising without context, and the result of a real
trade-off. The conditional Unity and ARCore proof selection remains in the
strategy rather than being prematurely elevated to a permanent architecture ADR.

### User-story model

The useful needs expressed by `USER_STORIES.md` are retained through rewriting,
not by keeping that file active or automatically preserving its identifiers.
The strategy contains two explicit story layers:

- **Destination stories** describe the enduring Skymark experience. They cover
  selecting a visible intended spot, leaving and returning, navigating through
  the camera, honest obstacle-aware rendering, identifying the particular spot,
  and confirming Beacon arrival.
- **Proof-stage stories** describe what is necessary to evaluate that experience.
  They cover instrumentation, observation capture, confidence and degraded
  states, explicit Anchor-revision confirmation, removal, diagnostic retention,
  and portable export.

The old PWA stories remain available as historical prototype requirements but
do not survive as active stories. A current concept may receive a new identifier
only after it has been rewritten against the selected destination and proof
stage; old numbering carries no authority by itself.

### Artifact disposition

The final handover performs the planning-record changes atomically with
publication of `STRATEGY.md` so that the repository never lacks a clear durable
authority.

| Artifact or group | Disposition | Resulting role |
| --- | --- | --- |
| `CONTEXT.md` | Retain | Canonical vocabulary. No product-strategy content is added. |
| `README.md` | Amend | Short orientation that links the strategy, labels the PWA approximate, and no longer presents legacy planning files as current direction. |
| Wayfinder `map.md`, resolved tickets, and research reports | Retain | Temporary authority while active; decision and evidence history after handover. |
| `PRD.md`, `SRS.md`, and `USER_STORIES.md` | Supersede and move under `docs/history/fixed-distance-pwa/` | Historical fixed-distance PWA product contract and source material. Their valid intent is rewritten into `STRATEGY.md`. |
| `technical-specification.md` | Supersede and move under the same historical area | Explicitly labelled as the as-built specification of the approximate PWA, not future architecture. |
| `specs/RFC-map-anchored-beacon-system.md`, `SPEC-001-sky-beacon-mvp.md`, `SPEC-003-map-backed-beacon-anchoring-technical-plan.md`, `SPEC-004-phased-core-pwa-upgrade-implementation-spec.md`, and its addendum | Supersede and archive with the fixed-distance PWA planning set | Historical proposals and implementation provenance. Reusable reasoning is incorporated or cited by the strategy; their selected routes do not remain active. |
| `.scratch/phased-core-pwa-upgrade/` | Retain and reconcile its contradictory issue status during handover | Completed prototype execution history, never current product direction. Status repair must reflect verified repository state. |
| `.scratch/beacon-scene-projection/spec.md` | Retain | Canonical completed refactor record and current architecture history, without claiming that its preserved behavior meets the destination. |
| `specs/SPEC-005-beacon-scene-projection.md` | Supersede the duplicate and archive it | Removes the false `ready-for-agent` signal; the issue-tracker copy remains the completed record. |
| Bug, chore, and superseded bug-RFC files | Retain as tactical records with explicit status metadata; archive individually when no longer operationally useful | Prototype maintenance history. They neither define product placement nor override the strategy. |

Archiving is physical separation rather than a warning banner alone. Links into
the moved files are repaired during handover, and the archive path itself makes
their non-authoritative role evident.

### Mandatory document metadata

Every planning artifact created or touched during the handover records:

- **Authority:** `canonical`, `derived`, `evidence`, `as-built`, or `historical`;
- **Status:** `active`, `draft`, `completed`, or `superseded`;
- **Scope:** the exact decisions or stage the document governs;
- **Superseded by:** mandatory when another artifact replaced it.

Historical artifacts receive enough metadata to prevent accidental execution,
without rewriting their original bodies and erasing provenance. Derived specs
name both their governing `STRATEGY.md` sections and the continuation gate that
authorized them.

### Handover and completion rule

This ticket decides the hierarchy; it does not move the files early. [Choose the
staged strategy and specification handoff](10-choose-the-staged-roadmap.md) must
place strategy publication, link repair, status reconciliation, and archive
moves into the final staged handover. No Wayfinder map completion is valid while
a child ticket remains open or before that atomic handover has produced the
canonical `STRATEGY.md`.
