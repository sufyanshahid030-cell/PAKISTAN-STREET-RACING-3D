using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight sidewalk pedestrian following an authored sidewalk segment.</summary>
    public sealed class PedestrianWalker : MonoBehaviour
    {
        private Transform[] route;
        private float walkSpeed = 1.25f;
        private int targetIndex;
        private int direction = 1;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private float animationPhase;
        [SerializeField, Min(0f)] private float vehicleClearHoldSeconds = 0.65f;
        private float vehicleClearTimer;
        private TrafficSignalController crossingSignal;
        private bool crossingSignalRequired;
        private bool crossingReservationActive;
        [SerializeField, Min(0.1f)] private float obstacleDetectionDistance = 2.4f;
        [SerializeField, Min(0.05f)] private float vehicleScanInterval = 0.16f;
        [SerializeField, Min(0.05f)] private float groundAlignInterval = 0.28f;
        private float vehicleScanTimer;
        private float groundAlignTimer;
        private bool vehicleApproachingCached;
        
        [SerializeField, Min(0f)] private float groundCheckDistance = 1.8f;
        private readonly Collider[] nearbyVehicles = new Collider[16];
        private readonly RaycastHit[] groundHits = new RaycastHit[8];

        private static float SafeRange(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void Awake() { NormalizeSettings(); }
        private void OnValidate() { NormalizeSettings(); }

        private void NormalizeSettings()
        {
            vehicleClearHoldSeconds = SafeRange(vehicleClearHoldSeconds, 0.65f, 0f, 5f);
            obstacleDetectionDistance = SafeRange(obstacleDetectionDistance, 2.4f, 0.1f, 15f);
            groundCheckDistance = SafeRange(groundCheckDistance, 1.8f, 0.2f, 5f);
            vehicleScanInterval = SafeRange(vehicleScanInterval, 0.16f, 0.05f, 0.5f);
            groundAlignInterval = SafeRange(groundAlignInterval, 0.28f, 0.05f, 1f);
        }

        public void SetCrossingSignal(TrafficSignalController signal)
        {
            ReleaseCrossingReservation();
            crossingSignal = signal;
            crossingSignalRequired = true;
        }

        private void ReleaseCrossingReservation()
        {
            if (crossingReservationActive && crossingSignal != null)
                crossingSignal.ReleasePedestrianCrossing(this);
            crossingReservationActive = false;
        }

        private void OnDisable()
        {
            ReleaseCrossingReservation();
        }

        public void Configure(Transform[] waypoints, float speed, float startAlongRoute, int travelDirection,
            Transform armLeft, Transform armRight, Transform legLeft, Transform legRight)
        {
            ReleaseCrossingReservation();
            route = waypoints;
            walkSpeed = SafeRange(speed, 1.25f, 0.4f, 2.2f);
            startAlongRoute = SafeRange(startAlongRoute, 0.5f, 0f, 1f);
            vehicleClearTimer = 0f;
            vehicleScanTimer = Random.Range(0f, vehicleScanInterval);
            groundAlignTimer = Random.Range(0f, groundAlignInterval);
            vehicleApproachingCached = false;
            direction = travelDirection >= 0 ? 1 : -1;
            leftArm = armLeft;
            rightArm = armRight;
            leftLeg = legLeft;
            rightLeg = legRight;
            if (route == null || route.Length < 2 || route[0] == null || route[1] == null) return;
            float t = Mathf.Clamp01(startAlongRoute);
            transform.position = Vector3.Lerp(route[0].position, route[1].position, t);
            targetIndex = direction > 0 ? 1 : 0;
            animationPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            if (route == null || route.Length < 2 || route[targetIndex] == null) return;
            Vector3 destination = route[targetIndex].position;
            Vector3 delta = destination - transform.position;
            if (delta.sqrMagnitude <= 0.45f * 0.45f)
            {
                ReleaseCrossingReservation();
                direction = -direction;
                targetIndex = direction > 0 ? 1 : 0;
                return;
            }

            Vector3 directionVector = delta.normalized;
            if (crossingSignalRequired && !crossingReservationActive)
            {
                if (crossingSignal == null || crossingSignal.State != TrafficSignalState.Red ||
                    TrafficSignalController.HasEmergencyPriorityInGroup(crossingSignal.JunctionGroupId) ||
                    !crossingSignal.TryAcquirePedestrianCrossing(this))
                {
                    vehicleClearTimer = 0f;
                    AnimateWalkCycle(false);
                    return;
                }
                crossingReservationActive = true;
            }
            vehicleScanTimer -= Time.deltaTime;
            if (vehicleScanTimer <= 0f)
            {
                vehicleApproachingCached = IsVehicleApproaching();
                vehicleScanTimer = vehicleScanInterval;
            }
            if (vehicleApproachingCached) vehicleClearTimer = vehicleClearHoldSeconds;
            else vehicleClearTimer = Mathf.Max(0f, vehicleClearTimer - Time.deltaTime);
            if (vehicleClearTimer > 0f)
            {
                AnimateWalkCycle(false);
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime);
            groundAlignTimer -= Time.deltaTime;
            if (groundAlignTimer <= 0f)
            {
                AlignToGround();
                groundAlignTimer = groundAlignInterval;
            }
            Quaternion facing = Quaternion.LookRotation(directionVector, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, Time.deltaTime * 7f);

            AnimateWalkCycle(true);
        }

        private bool IsVehicleApproaching()
        {
            float radius = Mathf.Max(obstacleDetectionDistance, 2.4f);
            int count = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up * 0.7f,
                radius, nearbyVehicles, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // An incomplete overlap set cannot prove the crossing is clear.
            if (count >= nearbyVehicles.Length) return true;
            for (int i = 0; i < count; i++)
            {
                Collider hit = nearbyVehicles[i];
                if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                ArcadeVehicleController vehicle = hit.GetComponentInParent<ArcadeVehicleController>();
                if (vehicle == null || vehicle.SpeedKph < 4f) continue;
                Rigidbody vehicleBody = vehicle.GetComponent<Rigidbody>();
                if (vehicleBody == null) continue;

                Vector3 toPedestrian = transform.position - vehicle.transform.position;
                toPedestrian.y = 0f;
                float distance = toPedestrian.magnitude;
                if (distance < 0.1f || distance > radius) continue;
                Vector3 velocity = vehicleBody.velocity;
                velocity.y = 0f;
                if (velocity.sqrMagnitude < 0.25f) continue;
                float closing = Vector3.Dot(velocity.normalized, toPedestrian.normalized);
                if (closing > 0.25f) return true;
            }
            return false;
        }

        private void AlignToGround()
        {
            int count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 0.35f,
                Vector3.down, groundHits, groundCheckDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            RaycastHit selected = default;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].collider == null || groundHits[i].collider.transform.IsChildOf(transform) ||
                    groundHits[i].collider.GetComponentInParent<ArcadeVehicleController>() != null) continue;
                if (groundHits[i].distance < nearest)
                {
                    nearest = groundHits[i].distance;
                    selected = groundHits[i];
                    found = true;
                }
            }
            if (found)
            {
                Vector3 groundedPosition = transform.position;
                groundedPosition.y = selected.point.y;
                transform.position = groundedPosition;
            }
        }

        private void AnimateWalkCycle(bool walking)
        {
            float swing = walking ? Mathf.Sin(Time.time * 6.5f + animationPhase) * 24f : 0f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        }
    }
}
