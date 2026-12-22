using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NitroBoostController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float boostForce = 4200f;
        [SerializeField, Min(1f)] private float capacitySeconds = 5f;
        [SerializeField, Min(0.1f)] private float rechargePerSecond = 0.65f;
        [SerializeField] private float minimumSpeedKph = 12f;
        private Rigidbody body;
        private ArcadeVehicleController vehicle;
        private float charge = 1f;
        private bool requested;

        public float Charge01 => SafeFinite(charge, 0f, 0f, 1f);
        public bool IsBoosting { get; private set; }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            boostForce = SafeFinite(boostForce, 4200f, 1f, 50000f);
            capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f);
            rechargePerSecond = SafeFinite(rechargePerSecond, 0.65f, 0.1f, 10f);
            minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f);
        }
#endif

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            vehicle = GetComponent<ArcadeVehicleController>();
            boostForce = SafeFinite(boostForce, 4200f, 1f, 50000f);
            capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f);
            rechargePerSecond = SafeFinite(rechargePerSecond, 0.65f, 0.1f, 10f);
            minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f);
            charge = SafeFinite(charge, 1f, 0f, 1f);
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                requested = false;
                IsBoosting = false;
                return;
            }
            // Re-sanitize runtime values as well as editor values before physics arithmetic.
            boostForce = SafeFinite(boostForce, 4200f, 1f, 50000f);
            capacitySeconds = SafeFinite(capacitySeconds, 5f, 1f, 120f);
            rechargePerSecond = SafeFinite(rechargePerSecond, 0.65f, 0.1f, 10f);
            minimumSpeedKph = SafeFinite(minimumSpeedKph, 12f, 0f, 300f);
            charge = SafeFinite(charge, 1f, 0f, 1f);
            if (vehicle != null && !vehicle.isActiveAndEnabled)
            {
                requested = false;
                IsBoosting = false;
                return;
            }
            // Nitro activation is based on road speed, not vertical jump/fall velocity.
            Vector3 planarVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            Vector3 planarForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (planarForward.sqrMagnitude < 0.0001f) planarForward = transform.forward;
            float forwardRoadSpeedKph = Vector3.Dot(planarVelocity, planarForward) * 3.6f;
            if (float.IsNaN(forwardRoadSpeedKph) || float.IsInfinity(forwardRoadSpeedKph))
                forwardRoadSpeedKph = 0f;
            // Nitro is a forward acceleration aid: do not waste charge while reversing or sliding sideways.
            float planarSpeedKph = planarVelocity.magnitude * 3.6f;
            float vehicleSpeedLimitKph = vehicle != null ? vehicle.MaxSpeedKph : 220f;
            bool belowVehicleSpeedLimit = planarSpeedKph < vehicleSpeedLimitKph;
            bool canBoost = requested && charge > 0f &&
                forwardRoadSpeedKph >= minimumSpeedKph && belowVehicleSpeedLimit;
            IsBoosting = canBoost;
            if (canBoost)
            {
                // Limit this tick's impulse so nitro cannot jump past the vehicle's planar speed cap.
                float dt = Mathf.Max(Time.fixedDeltaTime, 0.0001f);
                float maxSpeed = vehicleSpeedLimitKph / 3.6f;
                float forwardSpeed = Vector3.Dot(planarVelocity, planarForward);
                float speedSquared = planarVelocity.sqrMagnitude;
                float remainingDeltaSpeed = 0f;
                if (speedSquared < maxSpeed * maxSpeed)
                {
                    float discriminant = forwardSpeed * forwardSpeed + maxSpeed * maxSpeed - speedSquared;
                    remainingDeltaSpeed = Mathf.Max(0f, -forwardSpeed + Mathf.Sqrt(Mathf.Max(0f, discriminant)));
                }
                float safeForce = body.mass > 0f
                    ? Mathf.Min(boostForce, remainingDeltaSpeed * body.mass / dt)
                    : 0f;
                if (safeForce > 0.01f)
                {
                    body.AddForce(transform.forward * safeForce, ForceMode.Force);
                    charge = Mathf.Max(0f, charge - dt / capacitySeconds);
                }
                else
                {
                    IsBoosting = false;
                    charge = Mathf.Min(1f, charge + rechargePerSecond * dt);
                }
            }
            else
            {
                charge = Mathf.Min(1f, charge + rechargePerSecond * Time.fixedDeltaTime);
            }
        }

        public void SetBoost(bool active)
        {
            // Ignore late UI events while this component or its vehicle is disabled.
            requested = active && isActiveAndEnabled &&
                (vehicle == null || vehicle.isActiveAndEnabled);
            if (!requested) IsBoosting = false;
        }

        private void OnDisable()
        {
            requested = false;
            IsBoosting = false;
        }
    }
}