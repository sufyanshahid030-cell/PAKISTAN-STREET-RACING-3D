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
        [SerializeField, Min(1f)] private float obstacleDetectionDistance = 9f;
        [SerializeField, Min(0.1f)] private float obstacleDetectionRadius = 0.65f;
        [SerializeField] private bool loopPath = true;
        private ArcadeVehicleController vehicle;
        private int targetIndex;
        private readonly RaycastHit[] obstacleHits = new RaycastHit[12];

        private void Awake() { vehicle = GetComponent<ArcadeVehicleController>(); }

        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0 || targetIndex >= waypoints.Length || waypoints[targetIndex] == null)
            {
                vehicle.ClearInputs();
                return;
            }

            if (HasObstacleAhead())
            {
                vehicle.SetSteering(0f);
                vehicle.SetThrottle(0f);
                vehicle.SetBrake(1f);
                return;
            }

            Vector3 localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            float distance = localTarget.magnitude;
            if (distance <= reachDistance)
            {
                targetIndex++;
                if (targetIndex >= waypoints.Length)
                {
                    if (loopPath) targetIndex = 0;
                    else { vehicle.ClearInputs(); enabled = false; return; }
                }
                if (waypoints[targetIndex] == null) { vehicle.ClearInputs(); return; }
                localTarget = transform.InverseTransformPoint(waypoints[targetIndex].position);
            }

            float angle = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angle / 55f * steeringSensitivity, -1f, 1f);
            float brake = Mathf.Abs(angle) > 48f ? cornerBrake : 0f;
            vehicle.SetSteering(steer);
            vehicle.SetThrottle(brake > 0f ? 0.35f : cruiseThrottle);
            vehicle.SetBrake(brake);
        }

        private bool HasObstacleAhead()
        {
            Vector3 origin = transform.position + Vector3.up * 0.55f + transform.forward * 1.1f;
            int hitCount = Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, transform.forward, obstacleHits, obstacleDetectionDistance);
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = obstacleHits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform) || transform.IsChildOf(hitCollider.transform))
                    continue;
                if (hitCollider.isTrigger) continue;
                return true;
            }
            return false;
        }

        public void Configure(Transform[] route, bool shouldLoop = true)
        {
            waypoints = route;
            loopPath = shouldLoop;
            targetIndex = 0;
        }
    }
}