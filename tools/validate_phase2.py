#!/usr/bin/env python3
"""Phase 2 driving physics and mobile input source contract; not a Unity runtime test."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
FILES = {
    "vehicle": ROOT / "Assets/Scripts/Vehicle/ArcadeVehicleController.cs",
    "mobile": ROOT / "Assets/Scripts/Vehicle/MobileVehicleInput.cs",
    "nitro": ROOT / "Assets/Scripts/Vehicle/NitroBoostController.cs",
    "camera": ROOT / "Assets/Scripts/Camera/SpeedCameraEffects.cs",
    "follow": ROOT / "Assets/Scripts/Camera/VehicleCameraFollow.cs",
    "switcher": ROOT / "Assets/Scripts/Camera/VehicleCameraSwitcher.cs",
    "hud": ROOT / "Assets/Scripts/UI/VehicleHUD.cs",
    "toggle": ROOT / "Assets/Scripts/Camera/CameraToggleButton.cs",
    "scene_validator": ROOT / "Assets/Editor/PrototypeSceneValidator.cs",
    "builder": ROOT / "Assets/Editor/PrototypeSceneBuilder.cs",
}
errors = []
src = {}
for key, path in FILES.items():
    if not path.is_file():
        errors.append(f"missing {key} source: {path.relative_to(ROOT)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "vehicle": (
        "RigidbodyInterpolation.Interpolate", "CollisionDetectionMode.ContinuousDynamic",
        "private void OnDisable()", "ClearInputs();",
        "requestingReverseWhileMovingForward", "requestingForwardWhileMovingBackward",
        "body.AddForce(-planarVelocity.normalized", "float stopForce = planarSpeed * body.mass / Mathf.Max(Time.fixedDeltaTime, 0.0001f)", "float appliedBrakeForce = Mathf.Min(brakeInputStrength * brakeStrength, stopForce)", "aerodynamicDrag", "downforce",
        "rollingResistance", "highSpeedSteeringScale", "handbrakeGrip", "Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized", "if (planarVelocity.sqrMagnitude > 1f) body.MoveRotation",
        "planarVelocity.sqrMagnitude > speedLimit * speedLimit", "private static float SafeRange",
        "acceleration = SafeRange(acceleration, 9500f, 1000f, 50000f)",
        "maxSpeedKph = SafeRange(maxSpeedKph, 220f, 80f, 500f)",
        "steerInput = SafeRange(value, 0f, -1f, 1f)", "public float MaxSpeedKph => SafeRange(maxSpeedKph, 220f, 80f, 500f)",
        "throttleInput = SafeRange(value, 0f, -1f, 1f)",
    ),
    "mobile": (
        "SetLeftHeld", "SetRightHeld", "SetSteeringHeld(int sourceId", "leftSources.Count > 0", "rightSources.Count > 0", "throttleSources", "forward && reverse ? 0f : strongest",
        "private bool CanDrive => !inputSuppressed && vehicle != null && vehicle.isActiveAndEnabled;",
        "CanDrive && nitro.isActiveAndEnabled",
        "private void OnDisable()", "private void OnApplicationFocus(bool hasFocus)",
        "private void OnApplicationPause(bool paused)", "nitro.SetBoost(false)",
        "private bool applicationFocused = true", "private bool applicationPaused",
        "SetInputSuppressed(!applicationFocused || applicationPaused)",
        "applicationFocused = hasFocus", "applicationPaused = paused",
        "private void RefreshApplicationInputState()",
        "private bool applicationFocused = true", "private bool applicationPaused",
        "SetInputSuppressed(!applicationFocused || applicationPaused)",
        "applicationFocused = hasFocus", "applicationPaused = paused",
        "private void RefreshApplicationInputState()",
    ),
    "nitro": (
        "charge = Mathf.Max(0f", "charge = Mathf.Min(1f",
        "vehicle = GetComponent<ArcadeVehicleController>();", "if (vehicle != null && !vehicle.isActiveAndEnabled)",
        "boostForce = SafeFinite(boostForce, 4200f, 1f, 50000f)",
        "capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f)",
        "rechargePerSecond = SafeFinite(rechargePerSecond, 0.65f, 0.1f, 10f)",
        "minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f)",
        "if (body == null)", "Vector3.Dot(planarVelocity, transform.forward) * 3.6f", "float.IsNaN(forwardRoadSpeedKph)", "forwardRoadSpeedKph >= minimumSpeedKph", "planarSpeedKph < vehicleSpeedLimitKph", "vehicle.MaxSpeedKph",
        "float remainingDeltaSpeed = 0f", "Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized", "remainingDeltaSpeed * body.mass / dt", "Mathf.Min(boostForce, remainingDeltaSpeed * body.mass / dt)", "body.AddForce(transform.forward * safeForce",
        "requested = active && isActiveAndEnabled",
        "(vehicle == null || vehicle.isActiveAndEnabled)",
        "if (!requested) IsBoosting = false;",
        "Vector3.ProjectOnPlane(body.velocity, Vector3.up)", "Vector3.Dot(planarVelocity, transform.forward) * 3.6f", "forwardRoadSpeedKph >= minimumSpeedKph",
    ),
    "camera": ("Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up)", "planarVelocity.magnitude * 3.6f", "private static float SafeFinite", "RestoreBaseFov();", "CaptureBaseFov();", "Mathf.Clamp(currentFov, 1f, 179f)", "private void OnDisable()", "private void OnEnable()"),
    "follow": (
        "Physics.SphereCastNonAlloc", "hitCount >= CollisionHits.Length",
        "Physics.SphereCastAll", "FindNearestHitDistance",
        "hitCollider.attachedRigidbody == targetBody",
        "hitCollider.transform.IsChildOf(followedTarget)",
    ),
    "hud": ("MobileVehicleInput mobileInput", "mobileInput.SetSteer(value)", "mobileInput.SetThrottle(value)", "mobileInput.SetBrake(value)", "float.IsNaN(speed)", "float.IsInfinity(speed)"),
    "toggle": ("eventData.button != PointerEventData.InputButton.Left", "cameraSwitcher.isActiveAndEnabled"),
    "scene_validator": ('RequireReference(vehicleHud, "mobileInput", playerInput, "vehicle HUD mobile input coordinator");',),
    "builder": (
        "AddComponent<ArcadeVehicleController>()", "AddComponent<MobileVehicleInput>()",
        "AddComponent<NitroBoostController>()", "HoldControlButton.Control.Nitro",
        'FindProperty("mobileInput").objectReferenceValue = mobileInput',
    ),
}
for key, tokens in checks.items():
    if key not in src:
        continue
    for token in tokens:
        if token not in src[key]:
            errors.append(f"{key} missing driving contract: {token}")

def extract_method(source, signature):
    start = source.find(signature)
    if start < 0:
        return ""
    opening = source.find("{", start)
    if opening < 0:
        return ""
    depth = 0
    for index in range(opening, len(source)):
        if source[index] == "{":
            depth += 1
        elif source[index] == "}":
            depth -= 1
            if depth == 0:
                return source[opening:index + 1]
    return ""


if "mobile" in src:
    mobile = src["mobile"]
    left = extract_method(mobile, "public void SetLeftHeld(bool held)")
    right = extract_method(mobile, "public void SetRightHeld(bool held)")
    steer_input = extract_method(mobile, "public void SetSteer(float value)")
    nitro_refresh = extract_method(mobile, "private void RefreshNitro()")
    if "leftHeld = CanDrive && held;" not in left:
        errors.append("left steering input must clear stale held state while vehicle controller is disabled")
    if "rightHeld = CanDrive && held;" not in right:
        errors.append("right steering input must clear stale held state while vehicle controller is disabled")
    if "CanDrive && nitro.isActiveAndEnabled" not in nitro_refresh:
        errors.append("mobile nitro request must require an active vehicle and nitro controller")
    if "leftHeld = false;" not in steer_input or "rightHeld = false;" not in steer_input or "if (CanDrive)" not in steer_input:
        errors.append("direct steering input must clear stale held-button state while vehicle is disabled")
    focus = extract_method(mobile, "private void OnApplicationFocus(bool hasFocus)")
    pause = extract_method(mobile, "private void OnApplicationPause(bool paused)")
    refresh = extract_method(mobile, "private void RefreshApplicationInputState()")
    suppress = extract_method(mobile, "private void SetInputSuppressed(bool suppressed)")
    if "applicationFocused = hasFocus;" not in focus or "RefreshApplicationInputState();" not in focus:
        errors.append("Android focus callback must update focus state and recompute input suppression")
    if "applicationPaused = paused;" not in pause or "RefreshApplicationInputState();" not in pause:
        errors.append("Android pause callback must update pause state and recompute input suppression")
    if "SetInputSuppressed(!applicationFocused || applicationPaused);" not in refresh:
        errors.append("mobile input must remain suppressed while either unfocused or paused")
    if "if (inputSuppressed) ReleaseAll();" not in suppress:
        errors.append("entering mobile input suppression must release every held control")


if "follow" in src:
    follow = src["follow"]
    if "private void Awake()\n        private void OnValidate()" in follow:
        errors.append("camera follow contains a malformed empty Awake declaration before OnValidate")
    if follow.count("private void OnValidate()") != 1:
        errors.append("camera follow must contain exactly one editor validation method")
    late_update = extract_method(follow, "private void LateUpdate()")
    if "hitCount >= CollisionHits.Length" not in late_update or "Physics.SphereCastAll" not in late_update:
        errors.append("camera collision query must recover complete hit data when its NonAlloc buffer saturates")
    nearest = extract_method(follow, "private static float FindNearestHitDistance(")
    if "hitCollider.attachedRigidbody == targetBody" not in nearest:
        errors.append("camera collision filtering must ignore every collider attached to the followed vehicle Rigidbody")
    if "hitCollider.transform.IsChildOf(followedTarget)" not in nearest:
        errors.append("camera collision filtering must ignore target child colliders")


if "switcher" in src:
    switcher = src["switcher"]
    set_view = extract_method(switcher, "public void SetCockpit(bool cockpit)")
    if "chaseCamera == cockpitCamera" not in set_view:
        errors.append("camera switcher must reject a duplicate chase/cockpit camera reference")
    if "bool useCockpit = cockpit && cockpitCamera != null;" not in set_view:
        errors.append("camera switcher must fall back when cockpit camera is missing")
    if "if (chaseCamera == null && cockpitCamera != null)" not in set_view:
        errors.append("camera switcher must activate the only available cockpit camera")
    if "ApplyCameraState();" not in set_view or "chaseActive" not in switcher or "cockpitActive" not in switcher:
        errors.append("camera switcher must apply one active camera and matching AudioListener state")
    apply_state = extract_method(switcher, "private void ApplyCameraState()")
    if "chaseListener.enabled = chaseActive;" not in apply_state or "cockpitListener.enabled = cockpitActive;" not in apply_state:
        errors.append("camera switcher must keep the active camera AudioListener synchronized")
    if "private void OnDisable()" not in switcher or "private void OnEnable()" not in switcher:
        errors.append("camera switcher must restore a usable view across component lifecycle changes")


for key in ("vehicle", "nitro", "follow"):
    if key in src and "private void Awake()\n        private void OnValidate()" in src[key]:
        errors.append(f"{key} contains a malformed empty Awake declaration before OnValidate")

for key, signature, required in (
    ("vehicle", "private void Awake()", ("body = GetComponent<Rigidbody>()", "body.interpolation = RigidbodyInterpolation.Interpolate", "CollisionDetectionMode.ContinuousDynamic")),
    ("nitro", "private void Awake()", ("body = GetComponent<Rigidbody>()", "vehicle = GetComponent<ArcadeVehicleController>()")),
    ("vehicle", "private void OnValidate()", ("acceleration = SafeRange(", "maxSpeedKph = SafeRange(", "rollingResistance = SafeRange(")),
    ("nitro", "private void OnValidate()", ("boostForce = SafeFinite(", "capacitySeconds = SafeFinite(", "minimumSpeedKph = SafeFinite(")),
    ("follow", "private void OnValidate()", ("localOffset = new Vector3(", "positionSmooth = SafeFinite(", "collisionRadius = SafeFinite(")),
):
    if key not in src:
        continue
    method = extract_method(src[key], signature)
    if not method:
        errors.append(f"{key} must validate serialized tuning values in the Unity editor")
        continue
    for token in required:
        if token not in method:
            errors.append(f"{key} editor validation missing tuning guard: {token}")


if "vehicle" in src:
    vehicle = src["vehicle"]
    nitro = src["nitro"]
    nitro_set = extract_method(nitro, "public void SetBoost(bool active)")
    if "active && isActiveAndEnabled" not in nitro_set or "vehicle.isActiveAndEnabled" not in nitro_set:
        errors.append("nitro must reject late activation requests while its controller or vehicle is disabled")
    if "if (!requested) IsBoosting = false;" not in nitro_set:
        errors.append("nitro must immediately clear the active boost state when activation is rejected")
    nitro_fixed = extract_method(nitro, "private void FixedUpdate()")
    if "vehicle != null && !vehicle.isActiveAndEnabled" not in nitro_fixed or "requested = false;" not in nitro_fixed:
        errors.append("nitro must stop and clear its request when the vehicle controller is disabled")
    disable = extract_method(vehicle, "private void OnDisable()")
    if "ClearInputs();" not in disable:
        errors.append("vehicle controller must clear held controls when disabled")
    if vehicle.count("float planarSpeed = planarVelocity.magnitude;") != 1:
        errors.append("expected one planar speed value for braking and speed limit")
    if "body.AddForce(-body.velocity.normalized" in vehicle:
        errors.append("braking must not apply force using full 3D velocity")
    if vehicle.find("Vector3 planarVelocity =") > vehicle.find("requestingReverseWhileMovingForward"):
        errors.append("planar velocity must be declared before direction-change braking")

if errors:
    print("PHASE 2 DRIVING: FAILED")
    for error in errors:
        print("- " + error)
    sys.exit(1)

print("PHASE 2 DRIVING: STATIC CHECKS PASSED")
print("Physics, reverse interlock, mobile input safety, nitro, camera lifecycle and HUD wiring contracts are present.")
print("Unity compilation, handling feel, wheel/suspension contact and Android touch testing remain separate release gates.")
