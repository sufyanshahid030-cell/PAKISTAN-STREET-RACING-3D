# Traffic, laps and world lighting

## Multi-lap race logic
`RaceSessionManager.Configure(gateCount, playerTransform, laps)` supports one or more laps. The gate sequence restarts at gate zero after the last gate until the configured lap count is complete. The current straight-road prototype remains configured for one lap; a true multi-lap circuit route is still needed before enabling multiple laps in that scene.

## Traffic prototype
`TrafficSpawner` accepts a vehicle prefab, ordered waypoint transforms and a vehicle count. It spawns waypoint-driven vehicles and clears its spawned instances when the component is destroyed. The city blockout builder creates a placeholder traffic vehicle template and a simple four-point route. This is a greybox traffic test only; it does not include lane selection, collision avoidance, traffic signals, pooling, or optimized large-scale spawning.

## Day/night
`DayNightCycle` rotates a directional light and animates sun intensity, sun colour and ambient colour over a configurable full-day duration. The city blockout generator adds a cycle with a 12-minute day/night loop. This is an early lighting system; skybox, weather, headlights, reflections and night exposure still need implementation.

## Validation
All listed changes are source commits only. Unity Editor compilation, scene generation, runtime tests and Android performance checks have not been run.
