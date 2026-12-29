# Research spatial techniques for distant targeting, durable recovery, and occlusion

Type: research
Status: resolved

## Question

Which current spatial techniques and first-party platform capabilities can resolve a camera reticle onto a real-world target tens or hundreds of metres away, persist that target across sessions, guide a returning user to the intended spot, and correctly mask a skyward Beacon behind terrain or structures; what accuracy, coverage, sensor, data, and failure-mode limits does each viable combination impose?

## Answer

The cited report at [research/04-spatial-techniques-and-accuracy.md](../research/04-spatial-techniques-and-accuracy.md) finds that no single sensor or anchor type is sufficient. The current front-runner to field-test is a layered ARCore route: Geospatial/VPS for Earth pose, Depth plus Streetscape Geometry for camera-ray surface resolution, stored geospatial records rebuilt as Terrain/WGS84/Rooftop anchors, and local plus mapped depth for per-pixel occlusion. Geospatial Depth's mapped contribution is documented only to 65 m, while the available radius for direct Streetscape mesh hit tests is not publicly guaranteed; reliable 100–200 m targeting is therefore a decisive unresolved field gate. VPS's typical accuracy is also not a particular-spot guarantee, so selection-to-return repeatability and occlusion must be measured across sessions, devices, and environments before choosing the final route. Independent terrain/building models and near-target visual anchors remain credible conditional layers; bare GNSS/heading or fixed-distance placement does not meet the defining journey.
