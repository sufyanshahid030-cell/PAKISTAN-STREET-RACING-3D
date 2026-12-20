using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class WaypointAIDriver : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float reachDistance = 7f;
        [SerializeField] private float cruiseThrottle = 0.72f;
        [SerializeField] private float cornerBrake = 0.25f;
        [SerializeField] private float steeringSensitivity = 1.8f;
        [SerializeField, Range(0.2f, 1f)] private float obstacleCrawlThrottle = 0.28f;
        [SerializeField, Min(0f)] private float obstacleBrakeStrength = 0.55f;
        [SerializeField, Range(0f, 1f)] private float obstacleAvoidanceStrength = 0.7f;
        [SerializeField, Min(0f)] private float obstacleSlowDistance = 6f;
        [SerializeField, Min(1f)] private float obstacleDetectionDistance = 9f;
        [SerializeField, Min(0.1f)] private float obstacleDetectionRadius = 0.65f;
        [SerializeField] private bool loopPath = true;
        private ArcadeVehicleController vehicle;
        private int targetIndex;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private readonly RaycastHit[] obstacleHits = new RaycastHit[12];

        private void Awake() { vehicle = GetComponent<ArcadeVehicleController>(); }

        private void FixedUpdate()
        {
            if (!TrySelectWaypoint())
            {
                vehicle.ClearInputs();
                enabled = false;
                return;
            }

            float obstacleSteering;
            float obstacleDistance = GetObstacleDistance(out obstacleSteering);
            if (obstacleDistance >= 0f)
            {
                // Slow down behind traffic instead of permanently stopping at any detected collider.
                float slowFactor = obstacleSlowDistance > 0.01f
                    ? 1f - Mathf.Clamp01(obstacleDistance / obstacleSlowDistance) : 1f;
                vehicle.SetSteering(obstacleSteering * obstacleAvoidanceStrength);
                vehicle.SetThrottle(Mathf.Lerp(cruiseThrottle, obstacleCrawlThrottle, slowFactor));
                vehicle.SetBrake(Mathf.Lerp(0f, obstacleBrakeStrength, slowFactor));
                return;
            }

            Vector3 localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            float distance = localTarget.magnitude;
            if (distance <= reachDistance)
            {
                targetIndex++;
                if (!TrySelectWaypoint())
                {
                    vehicle.ClearInputs();
                    enabled = false;
                    return;
                }
                localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            }

            float angle = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angle / 55f * steeringSensitivity, -1f, 1f);
            float brake = Mathf.Abs(angle) > 48f ? cornerBrake : 0f;
            vehicle.SetSteering(steer);
            vehicle.SetThrottle(brake > 0f ? 0.35f : cruiseThrottle);
            vehicle.SetBrake(brake);
        }

        private bool TrySelectWaypoint()
        {
            if (waypoints == null || waypoints.Length == 0) return false;
            int candidate = Mathf.Max(0, targetIndex);
            for (int checkedCount = 0; checkedCount < waypoints.Length; checkedCount++)
            {
                if (candidate >= waypoints.Length)
                {
                    if (!loopPath) return false;
                    candidate = 0;
                }
                if (waypoints[candidate] != null)
                {
                    targetIndex = candidate;
                    return true;
                }
                candidate++;
            }
            return false;
        }

        private float GetObstacleDistance(out float avoidanceSteer)
        {
            Vector3 origin = transform.position + Vector3.up * 0.55f + transform.forward * 1.1f;
            int hitCount = Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, transform.forward, obstacleHits, obstacleDetectionDistance);
            float nearest = float.PositiveInfinity;
            float nearestSteer = 0f;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = obstacleHits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform) || transform.IsChildOf(hitCollider.transform))
                    continue;
                if (hitCollider.isTrigger) continue;
                if (obstacleHits[i].distance >= nearest) continue;

                Vector3 localHit = transform.InverseTransformPoint(obstacleHits[i].point);
                float preferredSide = Mathf.Abs(localHit.x) > 0.15f
                    ? -Mathf.Sign(localHit.x)
                    : -Mathf.Sign(transform.InverseTransformDirection(obstacleHits[i].normal).x);
                if (Mathf.Approximately(preferredSide, 0f)) preferredSide = 1f;

                // Check both escape lanes so a head-on obstacle does not always force the same turn.
                float leftClearance = GetSideClearance(origin, -transform.right);
                float rightClearance = GetSideClearance(origin, transform.right);
                float side = leftClearance > rightClearance + 0.25f ? -1f
                    : rightClearance > leftClearance + 0.25f ? 1f : preferredSide;
                nearest = obstacleHits[i].distance;
                nearestSteer = side;
            }
            avoidanceSteer = nearestSteer;
            return float.IsPositiveInfinity(nearest) ? -1f : nearest;
        }

        private float GetSideClearance(Vector3 origin, Vector3 direction)
        {
            RaycastHit hit;
            if (Physics.SphereCast(origin, obstacleDetectionRadius, direction, out hit,
                obstacleDetectionDistance * 0.55f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider != null &&
                    (hit.collider.transform.IsChildOf(transform) || transform.IsChildOf(hit.collider.transform)))
                    return obstacleDetectionDistance * 0.55f;
                return hit.distance;
            }
            return obstacleDetectionDistance * 0.55f;
        }

        public void ResetForRace()
        {
            targetIndex = 0;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            Rigidbody body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            if (vehicle != null) vehicle.ClearInputs();
        }

        public void Configure(Transform[] route, bool shouldLoop = true)
        {
            waypoints = route;
            loopPath = shouldLoop;
            targetIndex = 0;
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }
    }
}