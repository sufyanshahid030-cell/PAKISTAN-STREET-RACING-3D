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
        [SerializeField] private Transform centerOfMass;
        private Rigidbody body;
        private float steerInput, throttleInput, brakeInput;
        private bool handbrake;
        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public float NormalizedSpeed => Mathf.Clamp01(SpeedKph / Mathf.Max(1f, maxSpeedKph));
        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            if (centerOfMass != null) body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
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
        private void FixedUpdate()
        {
            float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
            float speedLimit = maxSpeedKph / 3.6f;
            if (throttleInput > 0f && body.velocity.magnitude < speedLimit)
                body.AddForce(transform.forward * (throttleInput * acceleration), ForceMode.Force);
            else if (brakeInput > 0f)
                body.AddForce(-body.velocity.normalized * (brakeInput * brakeStrength), ForceMode.Force);
            else if (throttleInput < 0f && forwardSpeed > -8f)
                body.AddForce(-transform.forward * (-throttleInput * reverseAcceleration), ForceMode.Force);
            // Enforce the configured speed limit without clamping vertical motion.
            Vector3 planarVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            if (planarVelocity.sqrMagnitude > speedLimit * speedLimit)
            {
                Vector3 verticalVelocity = Vector3.Project(body.velocity, Vector3.up);
                body.velocity = planarVelocity.normalized * speedLimit + verticalVelocity;
            }
            float grip = handbrake ? handbrakeGrip : lateralGrip;
            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            body.AddForce(-transform.right * (localVelocity.x * grip), ForceMode.Acceleration);
            float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 4f);
            float direction = forwardSpeed >= -0.5f ? 1f : -1f;
            float yaw = steerInput * steeringDegreesPerSecond * speedFactor * direction * Time.fixedDeltaTime;
            if (body.velocity.sqrMagnitude > 1f) body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
        }
        public void ApplyGarageStats(float newAcceleration, float newMaxSpeedKph)
        {
            acceleration = Mathf.Max(1000f, newAcceleration);
            maxSpeedKph = Mathf.Max(80f, newMaxSpeedKph);
        }
        public void SetSteering(float value) => steerInput = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => throttleInput = Mathf.Clamp(value, -1f, 1f);
        public void SetBrake(float value) => brakeInput = Mathf.Clamp01(value);
        public void SetHandbrake(bool pressed) => handbrake = pressed;
        public void ClearInputs() { steerInput = 0f; throttleInput = 0f; brakeInput = 0f; handbrake = false; }
    }
}
