# Accurate Camera-Placed Beacon Strategy

Type: map
Status: completed

## Destination

Produce an evidence-backed, decision-complete product and technical strategy for placing a persistent Beacon on an intended real-world location through the camera, then accurately rediscovering and navigating to it through the camera. The strategy must reconcile misleading planning, define measurable experience and accuracy targets, select a platform and anchoring approach, and establish a staged implementation roadmap ready for specification and execution.

## Notes

- This map plans the route; it does not implement or field-validate the production application.
- Use the canonical language in `CONTEXT.md` and consult relevant planning files before asking questions they already answer.
- The defining first journey is outdoors: target a currently visible real-world spot, leave, return later, and use the camera to identify that particular spot again.
- Targeted placement selects the apparent surface or landmark under the reticle; it must not use an arbitrary fixed placement distance.
- The first credible route must include targets tens or hundreds of metres away, beyond ordinary near-range AR depth sensing. Kilometre-scale placement is a later validation tier.
- World geometry must mask the hidden portion of an Occluded Beacon while the skyward portion remains visible above the obstacle; an always-on-top screen overlay does not meet the vision.
- Beacon arrival means identifying the intended spot, not merely entering its general GPS area and not survey-grade positioning.
- Platform selection is evidence-driven. Retain the PWA only if it can meet the experience and accuracy gates; otherwise target Android first while preserving an eventual iOS path.
- Treat the Legend of Zelda: Breath of the Wild beacon interaction as a product reference to analyse, not as visual assets or branding to copy.
- Research tickets use primary and first-party sources and save cited findings under this effort's `research/` directory.
- Cheap planning prototypes may clarify behavior, but implementation and outdoor validation of an accurate prototype remain outside this map's destination.

## Decisions so far

- [Audit the planning record against the confirmed Skymark destination](issues/01-audit-the-planning-record.md): Only this map, the domain glossary, and the current research evidence fully align; the legacy canon mixes accurate vision with fixed-distance PWA instructions and stale route/status decisions, so it cannot drive the new strategy unchanged.
- [Research the Breath of the Wild beacon interaction as a product reference](issues/02-research-the-reference-interaction.md): Transfer the camera-authored landmark loop: aim at a visible place, confirm the resolved world point, preserve one marker across camera and map views, and navigate toward a tall sparse signal by a self-chosen route. Exact occlusion, cross-session persistence, off-screen recovery, and arrival behavior remain Skymark proof and design obligations rather than established reference behavior.
- [Define measurable gates for a credible Skymark proof](issues/05-define-the-proof-gates.md): Require platform-neutral, urban-first proof of actual 20-200+ m targeting, 3 m intended-spot recovery, stable obstacle-aware world alignment, honest degradation, explicit arrival, and calibrated user trust across repeat field trials.
- [Choose the platform and spatial anchoring route](issues/06-choose-the-platform-and-spatial-route.md): Use a free-first, Android-first Unity and layered ARCore route as a conditional instrumented proof; retain the PWA only as an approximate demo, preserve an eventual shared-scene iOS path, and require measured gates plus cost analysis before promotion or any paid dependency.
- [Prototype the defining targeted-placement and occluded-navigation journey](issues/07-prototype-the-defining-camera-journey.md): Use Variant C's peripheral camera instrument for the native app: combine a faint central reticle with tap-anywhere targeting, keep controls contextual at the edges, use a thin distance signal for proximity, and preserve a world-occluded but skyward-visible Beacon throughout recovery and arrival.
- [Decide the minimum durable Beacon anchor lifecycle](issues/08-decide-the-minimum-anchor-lifecycle.md): Keep one local Skymark identity and provider-neutral revision core, automatically log all outcomes, require confirmed durable refinements, preserve diagnostic evidence after active removal, and degrade recovery without mutating the saved anchor.
- [Reconcile Skymark's planning canon around the selected direction](issues/09-reconcile-the-planning-canon.md): Replace parallel legacy authorities with a self-contained root strategy, archive the fixed-distance PWA canon atomically, embed revised destination and proof stories, and make every remaining document's authority explicit.
- [Choose the Android proof field and device matrix](issues/11-choose-the-android-proof-field-matrix.md): Use a portable, coverage-classified Android field matrix starting with own-street feasibility, then broaden through outside testers' ordinary locations, while logging unsupported coverage, unresolved attempts, major-occluder failures, practical ground truth, and privacy-conscious exports.
- [Choose the staged strategy and specification handoff](issues/10-choose-the-staged-roadmap.md): Publish a complete strategy first, then implement an aggressive tracer-bullet proof spine that builds measurement, placement, persistence, recovery, occlusion, degradation, logging, export, and field review early before later production hardening.
- [Publish the strategy and reconcile the planning canon](issues/12-publish-the-strategy-and-reconcile-the-planning-canon.md): Published `STRATEGY.md` as canonical authority, amended `README.md`, archived the fixed-distance PWA canon, repaired affected links and status metadata, and left Stage 1 ready for an instrumented proof-spine implementation specification.

## Not yet specified

None for this map. Deferred post-proof decisions are named in `STRATEGY.md` and
should become new work only after the relevant evidence gate is reached.

## Out of scope

- Implementing or field-validating the accurate prototype during this planning effort.
- Production launch work, app-store release, accounts, social or shared Beacons, and cloud sync unless a planning decision proves a minimal service is technically required.
- Indoor positioning, map-created remote Beacons, conventional turn-by-turn navigation, and survey-grade positioning.
- Copying Nintendo visual assets, branding, sounds, or other protected expression.
- Kilometre-scale targeting, production privacy and retention policy, backend
  persistence, account boundaries, shared Beacons, iOS parity, wilderness
  semantic recognition, and visual landmark descriptors until the strategy's
  earlier proof gates produce decision-grade evidence.
