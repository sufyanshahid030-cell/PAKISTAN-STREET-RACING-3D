using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Lightweight greybox pedestrian that crosses only while the vehicle corridor is clear.
    /// Rechecks the corridor during movement and pauses if traffic enters it.
    /// </summary>
    public sealed class RegionalPedestrianCrossingAgent : MonoBehaviour
    {
        private const int VehicleScanBufferSize = 32;

        [SerializeField] private Vector3 destination;
        [SerializeField, Min(0.2f)] private float walkSpeed = 1.15f;
        [SerializeField, Min(1f)] private float vehicleScanRadius = 7f;
        [SerializeField, Min(0.1f)] private float clearSecondsRequired = 2f;

        private readonly Collider[] vehicleScanBuffer = new Collider[VehicleScanBufferSize];
        private float clearTimer;
        private bool crossing;
        private bool completed;
        private Vector3 start;
        private Vector3 baseScale;

        public bool IsCrossing => crossing;
        public bool IsCompleted => completed;

        public void Configure(Vector3 target, float speed = 1.15f)
        {
            destination = target;
            walkSpeed = Mathf.Clamp(speed, 0.2f, 2.2f);
        }

        private void Start()
        {
            start = transform.position;
            baseScale = transform.localScale;
            vehicleScanRadius = Mathf.Clamp(vehicleScanRadius, 1f, 25f);
            clearSecondsRequired = Mathf.Clamp(clearSecondsRequired, 0.1f, 10f);
        }

        private void Update()
        {
            if (completed) return;

            // Keep checking after the pedestrian has started crossing. If a vehicle
            // enters the corridor, stop movement and restart the full clear interval.
            if (RoadIsOccupied())
            {
                clearTimer = 0f;
                crossing = false;
                return;
            }

            if (!crossing)
            {
                clearTimer += Mathf.Max(0f, Time.deltaTime);
                if (clearTimer < clearSecondsRequired) return;
                crossing = true;
            }

            Vector3 delta = destination - transform.position;
            if (delta.sqrMagnitude <= 0.09f)
            {
                transform.position = destination;
                completed = true;
                crossing = false;
                return;
            }

            Vector3 direction = delta.normalized;
            transform.position += direction * (Mathf.Clamp(walkSpeed, 0.2f, 2.2f) * Time.deltaTime);
            Vector3 face = new Vector3(direction.x, 0f, direction.z);
            if (face.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(face), Time.deltaTime * 8f);
            float stride = Mathf.Sin(Time.time * 9f) * 0.045f;
            transform.localScale = baseScale + Vector3.up * stride;
        }

        private bool RoadIsOccupied()
        {
            Vector3 midpoint = Vector3.Lerp(start, destination, 0.5f) + Vector3.up * 0.7f;
            float radius = Mathf.Clamp(vehicleScanRadius, 1f, 25f);
            int count = Physics.OverlapSphereNonAlloc(
                midpoint, radius, vehicleScanBuffer, ~0, QueryTriggerInteraction.Ignore);

            // A full NonAlloc buffer may have omitted colliders. Fall back to the
            // complete query rather than incorrectly treating a crowded road as clear.
            if (count >= vehicleScanBuffer.Length)
            {
                Collider[] completeResults = Physics.OverlapSphere(
                    midpoint, radius, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < completeResults.Length; i++)
                    if (IsVehicleCollider(completeResults[i])) return true;
                return false;
            }

            for (int i = 0; i < count; i++)
                if (IsVehicleCollider(vehicleScanBuffer[i])) return true;
            return false;
        }

        private bool IsVehicleCollider(Collider candidate)
        {
            if (candidate == null || candidate.transform == transform ||
                candidate.transform.IsChildOf(transform)) return false;

            if (candidate.GetComponentInParent<ArcadeVehicleController>() != null ||
                candidate.GetComponentInParent<PlayerVehicleExitController>() != null)
                return true;

            Rigidbody body = candidate.attachedRigidbody;
            return body != null && body.mass >= 500f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = completed ? Color.green : crossing ? Color.cyan : Color.yellow;
            Gizmos.DrawLine(transform.position, destination);
            Gizmos.DrawWireSphere(Vector3.Lerp(transform.position, destination, 0.5f),
                Mathf.Clamp(vehicleScanRadius, 1f, 25f));
        }
    }
}
