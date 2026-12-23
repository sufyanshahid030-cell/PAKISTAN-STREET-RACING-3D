using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight greybox pedestrian that crosses only after the road corridor is clear.</summary>
    public sealed class RegionalPedestrianCrossingAgent : MonoBehaviour
    {
        [SerializeField] private Vector3 destination;
        [SerializeField, Min(0.2f)] private float walkSpeed = 1.15f;
        [SerializeField, Min(1f)] private float vehicleScanRadius = 7f;
        [SerializeField, Min(0.1f)] private float clearSecondsRequired = 2f;
        private float clearTimer;
        private bool crossing;
        private bool completed;
        private Vector3 start;
        private Vector3 baseScale;

        public void Configure(Vector3 target, float speed = 1.15f)
        {
            destination = target;
            walkSpeed = Mathf.Clamp(speed, 0.2f, 2.2f);
        }

        private void Start()
        {
            start = transform.position;
            baseScale = transform.localScale;
        }

        private void Update()
        {
            if (completed) return;
            if (!crossing)
            {
                if (RoadIsOccupied()) { clearTimer = 0f; return; }
                clearTimer += Time.deltaTime;
                if (clearTimer < clearSecondsRequired) return;
                crossing = true;
            }

            Vector3 delta = destination - transform.position;
            if (delta.sqrMagnitude <= 0.09f)
            {
                transform.position = destination;
                completed = true;
                return;
            }
            Vector3 direction = delta.normalized;
            transform.position += direction * (walkSpeed * Time.deltaTime);
            Vector3 face = new Vector3(direction.x, 0f, direction.z);
            if (face.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(face), Time.deltaTime * 8f);
            float stride = Mathf.Sin(Time.time * 9f) * 0.045f;
            transform.localScale = baseScale + Vector3.up * stride;
        }

        private bool RoadIsOccupied()
        {
            Vector3 midpoint = Vector3.Lerp(start, destination, 0.5f) + Vector3.up * 0.7f;
            Collider[] nearby = Physics.OverlapSphere(midpoint, vehicleScanRadius, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < nearby.Length; i++)
            {
                if (nearby[i] == null || nearby[i].transform.IsChildOf(transform)) continue;
                if (nearby[i].GetComponentInParent<ArcadeVehicleController>() != null) return true;
                Rigidbody body = nearby[i].attachedRigidbody;
                if (body != null && body.mass >= 500f) return true;
            }
            return false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = completed ? Color.green : Color.yellow;
            Gizmos.DrawLine(transform.position, destination);
            Gizmos.DrawWireSphere(Vector3.Lerp(transform.position, destination, 0.5f), vehicleScanRadius);
        }
    }
}
