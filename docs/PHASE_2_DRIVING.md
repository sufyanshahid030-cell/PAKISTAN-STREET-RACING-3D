# Phase 2 — Driving and Mobile Input

## Editor-time tuning safeguards

Vehicle handling, nitro, and chase-camera serialized tuning values are now sanitized
in `OnValidate` as well as at runtime. This catches invalid Inspector values earlier
and keeps NaN/Infinity or out-of-range tuning from silently entering a scene.
The Phase 2 source validator checks these editor guards. Unity Inspector behavior,
Play Mode handling, and physical Android tuning still require Unity/device testing.

## Implemented source safeguards
- Mobile input ignores steering, throttle, braking, handbrake and nitro commands while the component is disabled or the application is unfocused/paused.
- Focus and pause are tracked independently. Regaining window focus cannot accidentally re-enable driving input while Android still reports the app as paused.
- Input is cleared when suppression begins, releasing held steering/throttle/brake/nitro state.
- Disabling the vehicle controller clears its stored controls; mobile input also refuses to write new controls while that controller is disabled, preventing a stale throttle command on re-enable.
- Right-steering and nitro input are gated by the active vehicle state. The nitro physics controller independently cancels a pending boost if the vehicle controller becomes disabled, so boost force cannot continue without active driving control.
- Both mobile steering hold flags are cleared if a press/release callback arrives while the vehicle is inactive, preventing a stale finger-hold state from reappearing after re-enable.
- Camera switching rejects duplicate chase/cockpit references, falls back to the available camera when one reference is missing, and keeps the active camera's AudioListener synchronized.
- The Phase 2 static validator checks the combined lifecycle and camera fallback contracts.

## Runtime validation still required
- Unity 6 C# compilation with zero errors.
- Play Mode tests for simultaneous focus/pause callback order and touch release.
- Physical Android testing for touch input across app switching, notification shade, screen lock and resume.
- Vehicle handling, braking, suspension/road contact and performance measurements on target hardware.

Static source checks do not establish real-device behavior or production vehicle handling.


### Late mobile input and nitro request protection
- Direct steering events received while the vehicle controller is inactive now clear both held-direction flags rather than leaving stale steering state for reactivation.
- Nitro activation requests are accepted only while the nitro component and its vehicle controller are active; rejected or release requests immediately clear the boost state.
- Phase 2 static validation checks both lifecycle guards. Unity compilation, Play Mode input simulation and Android touch testing remain required before release.

### Chase-camera collision saturation safety
- The chase camera now detects when its fixed-size non-allocating sphere-cast result buffer is full. Only on saturation it retries with a complete hit query, preventing an omitted nearer obstacle from allowing the camera to clip through geometry.
- Collision filtering now ignores all colliders attached to the followed vehicle Rigidbody, including colliders on sibling objects, not only the target transform and its direct descendants.
- Phase 2 regression validation checks both the saturation fallback and vehicle-collider filtering. The fallback allocation is intentionally limited to saturated frames; Unity profiling and in-scene wall/vehicle collision tests remain required.
