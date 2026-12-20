# Garage and AI source systems

## Garage catalog
- 60 fictional vehicle entries with class labels, unlock-cost placeholders, and normalized acceleration/handling/top-speed ratings.
- 20 paint swatches.
- `GarageSelection` persists selected vehicle and paint indices with `PlayerPrefs`.
- Vehicle selection applies the catalog's acceleration and top-speed values to `ArcadeVehicleController`.
- `Configure(controller, renderers)` connects the garage to a spawned/preview vehicle. Assign only the renderers that should receive the body paint; wheels, glass and lights should be excluded.

## AI driving
`WaypointAIDriver` is a basic offline waypoint-following driver. Add it to an NPC vehicle that also has `ArcadeVehicleController`, then call `Configure(route, loopPath)` with an ordered array of scene waypoint transforms. This is an early steering prototype, not competitive racing AI or traffic avoidance.

## Important limitations
- The 60 catalog entries are data definitions, not 60 finished 3D car models. Licensed/real-world vehicle meshes, interiors, damage, sound and tuning still need assets and validation.
- Garage UI, unlock economy, save migration and preview scene integration remain to be built.
- AI currently follows a fixed waypoint route and does not yet avoid other vehicles or dynamic obstacles.
- Unity compilation and Android device testing have not been performed.
