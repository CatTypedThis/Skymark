# Determine whether the web platform can meet Skymark's defining experience

Type: research
Status: resolved

## Question

Using current primary platform documentation, can an installable web application meet Skymark's requirements for camera-targeted placement on distant real-world points, persistent accurate recovery, stable world-space rendering, and world-respecting occlusion; if not, which Android-capable stacks are credible alternatives and what eventual-iOS tradeoffs distinguish them?

## Answer

No current installable web app can make the defining journey a dependable contract: Chrome WebXR lacks ARCore Geospatial/Streetscape exposure and cross-session persistent anchors, while phone Safari has no equivalent immersive WebXR route. Native Android ARCore and Unity AR Foundation with ARCore Extensions expose the necessary capability family, but 100 m targeting, intended-spot recovery, coverage, and convincing mixed-obstacle occlusion remain field gates rather than documented guarantees. Prefer Unity for the first proof when shared Android/iOS AR rendering is valuable; prefer native Android when direct platform control and lower engine overhead matter more. See [the cited platform-ceiling report](../research/03-platform-ceiling.md).
