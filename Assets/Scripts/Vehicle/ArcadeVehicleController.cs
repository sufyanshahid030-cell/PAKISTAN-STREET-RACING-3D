using UnityEngine;
namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicleController : MonoBehaviour
    {
        [Header("Handling")]
        [SerializeField] private float acceleration = 9500f;
        [SerializeField] private float reverseAcceleration = 5000f;
        [SerializeField] private float brakeStrength = 11000f;
        [SerializeField] private float maxSpeedKph = 220f;
        [SerializeField] private float steeringDegreesPerSecond = 95f;
        [SerializeField] private float lateralGrip = 7f;
        [SerializeField] private float handbrakeGrip = 2.2f;
        [Header("Stability and Aero")]
        [SerializeField, Min(0f)] private float aerodynamicDrag = 0.018f;
        [SerializeField, Min(0f)] private float downforce = 0.8f;
        [SerializeField, Range(0.1f, 1f)] private float highSpeedSteeringScale = 0.62f;
        [SerializeField, Min(0f)] private float rollingResistance = 0.8f;
        [Header("Handling assists")]
        [SerializeField, Min(0f)] private float yawStabilityAssist = 1.6f;
        [SerializeField, Range(0f, 1f)] private float handbrakeStabilityScale = 0.25f;
        [SerializeField, Range(0.1f, 1f)] private float highSpeedGripScale = 0.78f;
        [SerializeField] private Transform centerOfMass;
        private Rigidbody body;
        private VehicleEngineAudio vehicleAudio;
        private VehicleTransmissionController transmission;
        private VehicleEngineController engine;
        private float steerInput, throttleInput, brakeInput;
        private bool handbrake;
        private bool fuelCutoff;
        private bool trafficStop;
        private Vector3 lastOdometerPosition;
        private bool odometerInitialized;
        private float odometerKm;
        private float tripDistanceKm;
        private string odometerVehicleId = "";
        private const string OdometerKeyPrefix = "PSR_Vehicle_OdometerKm_";
        private const string TripMeterKeyPrefix = "PSR_Vehicle_TripKm_";
        private float lastSavedOdometerKm;
        private float bodyConditionMultiplier = 1f;
        private float tyreConditionMultiplier = 1f;
        private float engineConditionMultiplier = 1f;
        // Speed shown to the player and used for steering is ground-plane speed; jumps must not inflate it.
        public float SpeedKph => body == null ? 0f : Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f;
        public float EngineLoad01 => Mathf.Clamp01(Mathf.Abs(throttleInput));
        public float ThrottleInput => throttleInput;
        public float SteeringInput => steerInput;
        public float BrakeInput => brakeInput;
        public float NormalizedSpeed => Mathf.Clamp01(SpeedKph / Mathf.Max(1f, maxSpeedKph));
        public float MaxSpeedKph => SafeRange(maxSpeedKph, 220f, 80f, 500f);
        public float OdometerKm => odometerKm;
        public float TripDistanceKm => tripDistanceKm;
        public void ResetTripMeter()
        {
            tripDistanceKm = 0f;
            SaveDistanceProfile();
        }
        private static float SafeRange(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            acceleration = SafeRange(acceleration, 9500f, 1000f, 50000f);
            reverseAcceleration = SafeRange(reverseAcceleration, 5000f, 500f, 30000f);
            brakeStrength = SafeRange(brakeStrength, 11000f, 1000f, 60000f);
            maxSpeedKph = SafeRange(maxSpeedKph, 220f, 80f, 500f);
            steeringDegreesPerSecond = SafeRange(steeringDegreesPerSecond, 95f, 10f, 240f);
            lateralGrip = SafeRange(lateralGrip, 7f, 1f, 20f);
            handbrakeGrip = SafeRange(handbrakeGrip, 2.2f, 0.5f, 10f);
            aerodynamicDrag = SafeRange(aerodynamicDrag, 0.018f, 0f, 1f);
            downforce = SafeRange(downforce, 0.8f, 0f, 10f);
            highSpeedSteeringScale = SafeRange(highSpeedSteeringScale, 0.62f, 0.1f, 1f);
            rollingResistance = SafeRange(rollingResistance, 0.8f, 0f, 20f);
            yawStabilityAssist = SafeRange(yawStabilityAssist, 1.6f, 0f, 8f);
            highSpeedGripScale = SafeRange(highSpeedGripScale, 0.78f, 0.1f, 1f);
        }
#endif

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            transmission = GetComponent<VehicleTransmissionController>();
            if (transmission == null) transmission = gameObject.AddComponent<VehicleTransmissionController>();
            engine = GetComponent<VehicleEngineController>();
            if (engine == null) engine = gameObject.AddComponent<VehicleEngineController>();
            bool ambientTraffic = GetComponent<TrafficVehicleProfile>() != null;
            if (!ambientTraffic)
            {
                if (GetComponent<VehicleLightingController>() == null)
                    gameObject.AddComponent<VehicleLightingController>();
                if (GetComponent<VehicleWiperController>() == null)
                    gameObject.AddComponent<VehicleWiperController>();
                if (GetComponent<VehicleMirrorController>() == null)
                    gameObject.AddComponent<VehicleMirrorController>();
                vehicleAudio = GetComponent<VehicleEngineAudio>();
                if (vehicleAudio == null) vehicleAudio = gameObject.AddComponent<VehicleEngineAudio>();
                if (GetComponent<VehicleConditionController>() == null)
                    gameObject.AddComponent<VehicleConditionController>();
                if (GetComponent<VehicleRoadsideRecovery>() == null)
                    gameObject.AddComponent<VehicleRoadsideRecovery>();
                if (GetComponent<VehicleSuspensionController>() == null)
                    gameObject.AddComponent<VehicleSuspensionController>();
            }
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            if (centerOfMass != null) body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        }
        private void Start()
        {
            // Ambient traffic is not a player-owned vehicle and must not share the
            // player's persistent odometer/maintenance profile.
            if (GetComponent<TrafficVehicleProfile>() != null) return;
            GarageSelection garage = GetComponent<GarageSelection>();
            if (garage != null)
            {
                garage.SelectionChanged += OnGarageVehicleChanged;
                LoadDistanceProfile(garage.SelectedVehicle.id);
            }
            else LoadDistanceProfile("default-player-vehicle");
        }

        private void OnDestroy()
        {
            GarageSelection garage = GetComponent<GarageSelection>();
            if (garage != null) garage.SelectionChanged -= OnGarageVehicleChanged;
            SaveDistanceProfile();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveDistanceProfile();
        }

        private void OnApplicationQuit() => SaveDistanceProfile();

        private void OnGarageVehicleChanged(VehicleDefinition vehicle, int paintIndex)
        {
            if (vehicle != null) LoadDistanceProfile(vehicle.id);
        }

        private void LoadDistanceProfile(string vehicleId)
        {
            if (string.IsNullOrEmpty(vehicleId)) vehicleId = "default-player-vehicle";
            if (odometerVehicleId == vehicleId) return;
            SaveDistanceProfile();
            odometerVehicleId = vehicleId;
            float legacyOdometer = PlayerPrefs.GetFloat("PSR_VehicleOdometer_" + vehicleId, 0f);
            float storedOdometer = PlayerPrefs.HasKey(OdometerKeyPrefix + vehicleId)
                ? PlayerPrefs.GetFloat(OdometerKeyPrefix + vehicleId, 0f) : legacyOdometer;
            odometerKm = Mathf.Max(0f, storedOdometer);
            tripDistanceKm = Mathf.Max(0f, PlayerPrefs.GetFloat(TripMeterKeyPrefix + vehicleId, 0f));
            lastSavedOdometerKm = odometerKm;
        }

        private void SaveDistanceProfile()
        {
            if (string.IsNullOrEmpty(odometerVehicleId)) return;
            PlayerPrefs.SetFloat(OdometerKeyPrefix + odometerVehicleId, Mathf.Max(0f, odometerKm));
            PlayerPrefs.SetFloat(TripMeterKeyPrefix + odometerVehicleId, Mathf.Max(0f, tripDistanceKm));
            PlayerPrefs.Save();
            lastSavedOdometerKm = odometerKm;
        }

        private void OnDisable()
        {
            // Never carry held throttle/steering into a later re-enable.
            ClearInputs();
        }

        private void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            SetSteering(Input.GetAxisRaw("Horizontal"));
            SetThrottle(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f :
                (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? -1f : 0f));
            SetBrake(Input.GetKey(KeyCode.LeftShift) ? 1f : 0f);
            SetHandbrake(Input.GetKey(KeyCode.Space));
#endif
        }
        private void RecordOdometerDistance()
        {
            if (body == null) return;
            Vector3 current = body.position;
            if (!odometerInitialized)
            {
                lastOdometerPosition = current;
                odometerInitialized = true;
                return;
            }

            float distance = Vector3.ProjectOnPlane(current - lastOdometerPosition, Vector3.up).magnitude;
            lastOdometerPosition = current;
            float maximumPlausibleStep = Mathf.Max(0.5f, MaxSpeedKph / 3.6f * Time.fixedDeltaTime * 1.8f + 0.5f);
            // Ignore scene teleports and respawns rather than adding them to the vehicle's mileage.
            if (float.IsNaN(distance) || float.IsInfinity(distance) || distance > maximumPlausibleStep) return;
            float kilometres = distance / 1000f;
            odometerKm += kilometres;
            tripDistanceKm += kilometres;
            // Persist in coarse distance batches; pause/quit also flush the latest values.
            if (odometerKm - lastSavedOdometerKm >= 0.25f) SaveDistanceProfile();
        }

        private void FixedUpdate()
        {
            RecordOdometerDistance();
            if (trafficStop) { throttleInput = 0f; brakeInput = 1f; handbrake = false; }
            if (fuelCutoff || (engine != null && !engine.CanDrive)) throttleInput = 0f;
            float gearLimit = transmission != null ? Mathf.Min(maxSpeedKph, transmission.GearSpeedLimitKph(maxSpeedKph)) : maxSpeedKph;
            float speedLimit = gearLimit * Mathf.Lerp(0.55f, 1f, bodyConditionMultiplier) *
                Mathf.Lerp(0.45f, 1f, tyreConditionMultiplier) / 3.6f;
            Vector3 planarVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            Vector3 planarForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (planarForward.sqrMagnitude < 0.0001f) planarForward = transform.forward;
            float forwardSpeed = Vector3.Dot(planarVelocity, planarForward);
            // Opposite-direction throttle first brakes the car, then engages reverse/forward.
            // Braking uses planar velocity so airborne vertical motion is not converted into road braking.
            float planarSpeed = planarVelocity.magnitude;
            bool requestingReverseWhileMovingForward = throttleInput < 0f && forwardSpeed > 1f;
            bool requestingForwardWhileMovingBackward = throttleInput > 0f && forwardSpeed < -1f;
            if (brakeInput > 0f || requestingReverseWhileMovingForward || requestingForwardWhileMovingBackward)
            {
                if (planarSpeed > 0.05f)
                {
                    float brakeInputStrength = brakeInput > 0f ? brakeInput : Mathf.Abs(throttleInput);
                    // Do not let one braking tick reverse the car's planar velocity.
                    float stopForce = planarSpeed * body.mass / Mathf.Max(Time.fixedDeltaTime, 0.0001f);
                    float appliedBrakeForce = Mathf.Min(brakeInputStrength * brakeStrength, stopForce);
                    body.AddForce(-planarVelocity.normalized * appliedBrakeForce * bodyConditionMultiplier * tyreConditionMultiplier * WeatherController.GlobalGripMultiplier, ForceMode.Force);
                }
            }
            else if (throttleInput > 0f && planarSpeed < speedLimit && (engine == null || engine.CanDrive))
            {
                body.AddForce(transform.forward * (throttleInput * acceleration * bodyConditionMultiplier * engineConditionMultiplier *
                    (transmission != null ? transmission.TorqueMultiplier : 1f)), ForceMode.Force);
            }
            else if (throttleInput < 0f && forwardSpeed >= -8f && (engine == null || engine.CanDrive))
            {
                body.AddForce(-transform.forward * (-throttleInput * reverseAcceleration * bodyConditionMultiplier *
                    (transmission != null ? transmission.ClutchEngagement * transmission.RpmTorqueMultiplier : 1f)), ForceMode.Force);
            }
            // Enforce the configured speed limit without clamping vertical motion.
            if (planarVelocity.sqrMagnitude > speedLimit * speedLimit)
            {
                Vector3 verticalVelocity = Vector3.Project(body.velocity, Vector3.up);
                body.velocity = planarVelocity.normalized * speedLimit + verticalVelocity;
            }
            float speedGrip = Mathf.Lerp(1f, highSpeedGripScale, NormalizedSpeed);
            float grip = (handbrake ? handbrakeGrip : lateralGrip) * tyreConditionMultiplier * speedGrip * WeatherController.GlobalGripMultiplier;
            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            body.AddForce(-transform.right * (localVelocity.x * grip), ForceMode.Acceleration);

            // Counter unwanted yaw when the car starts rotating faster than the steering input asks.
            // Handbrake reduces this assist so intentional drift rotation remains controllable.
            float yawAssist = yawStabilityAssist * (handbrake ? handbrakeStabilityScale : 1f);
            if (planarVelocity.sqrMagnitude > 4f && yawAssist > 0f)
                body.AddTorque(Vector3.up * (-body.angularVelocity.y * yawAssist), ForceMode.Acceleration);

            // Aerodynamic resistance and downforce scale with planar speed.
            Vector3 planar = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            float aeroSpeed = planar.magnitude;
            if (aeroSpeed > 0.1f)
            {
                body.AddForce(-planar.normalized * (aeroSpeed * aeroSpeed * aerodynamicDrag), ForceMode.Force);
                body.AddForce(Vector3.down * (aeroSpeed * aeroSpeed * downforce), ForceMode.Force);
                body.AddForce(-planar.normalized * rollingResistance, ForceMode.Acceleration);
            }

            float speedFactor = Mathf.Clamp01(planarVelocity.magnitude / 4f);
            float speedSteering = Mathf.Lerp(1f, highSpeedSteeringScale, NormalizedSpeed);
            float direction = forwardSpeed >= -0.5f ? 1f : -1f;
            float yaw = steerInput * steeringDegreesPerSecond * speedFactor * speedSteering * direction * Time.fixedDeltaTime;
            // Airborne vertical velocity alone must not enable steering rotation.
            if (planarVelocity.sqrMagnitude > 1f) body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
        }
        public void ApplyGarageStats(float newAcceleration, float newMaxSpeedKph, float normalizedHandling, float newBrakeStrength = 11000f)
        {
            acceleration = SafeRange(newAcceleration, 9500f, 1000f, 50000f);
            maxSpeedKph = SafeRange(newMaxSpeedKph, 220f, 80f, 500f);
            float handling = SafeRange(normalizedHandling, 0.5f, 0f, 1f);
            lateralGrip = Mathf.Lerp(4.5f, 11f, handling);
            handbrakeGrip = Mathf.Lerp(1.4f, 3.2f, handling);
            brakeStrength = SafeRange(newBrakeStrength, 11000f, 1000f, 60000f);
        }
        public void ApplyEngineConditionMultiplier(float engineHealthFactor)
        {
            engineConditionMultiplier = float.IsNaN(engineHealthFactor) || float.IsInfinity(engineHealthFactor)
                ? 1f : Mathf.Clamp(engineHealthFactor, 0.4f, 1f);
        }
        public void ApplyConditionMultipliers(float bodyHealthFactor, float tyreHealthFactor)
        {
            bodyConditionMultiplier = float.IsNaN(bodyHealthFactor) || float.IsInfinity(bodyHealthFactor)
                ? 1f : Mathf.Clamp(bodyHealthFactor, 0.35f, 1f);
            tyreConditionMultiplier = float.IsNaN(tyreHealthFactor) || float.IsInfinity(tyreHealthFactor)
                ? 1f : Mathf.Clamp(tyreHealthFactor, 0.25f, 1f);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || collision.collider == null) return;
            VehicleConditionController condition = GetComponent<VehicleConditionController>();
            if (condition != null) condition.ApplyImpact(collision.relativeVelocity.magnitude * 3.6f);
        }

        public void SetSteering(float value) => steerInput = SafeRange(value, 0f, -1f, 1f);
        public void SetThrottle(float value) => throttleInput = SafeRange(value, 0f, -1f, 1f);
        public void SetBrake(float value) => brakeInput = SafeRange(value, 0f, 0f, 1f);
        public void SetHandbrake(bool pressed) => handbrake = pressed;
        public void SetFuelCutoff(bool enabled) => fuelCutoff = enabled;
        public void SetTrafficStop(bool enabled) { trafficStop = enabled; if (enabled) { throttleInput = 0f; brakeInput = 1f; } else { brakeInput = 0f; } }
        public void ClearInputs() { steerInput = 0f; throttleInput = 0f; brakeInput = 0f; handbrake = false; }
    }
}
