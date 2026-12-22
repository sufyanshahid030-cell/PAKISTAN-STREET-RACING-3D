using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleSuspensionController : MonoBehaviour
    {
        [Header("Suspension geometry")]
        [SerializeField] private Vector3 frontLeftAnchor = new Vector3(-0.72f, 0.05f, 1.05f);
        [SerializeField] private Vector3 frontRightAnchor = new Vector3(0.72f, 0.05f, 1.05f);
        [SerializeField] private Vector3 rearLeftAnchor = new Vector3(-0.72f, 0.05f, -1.05f);
        [SerializeField] private Vector3 rearRightAnchor = new Vector3(0.72f, 0.05f, -1.05f);
        [SerializeField, Min(0.05f)] private float restLength = 0.42f;
        [SerializeField, Min(0.02f)] private float travel = 0.24f;
        [SerializeField, Min(0f)] private float springStrength = 26000f;
        [SerializeField, Min(0f)] private float damperStrength = 3200f;
        [SerializeField, Range(0.1f, 1f)] private float antiRollStrength = 0.32f;
        [SerializeField] private LayerMask groundMask = ~0;
        private Rigidbody body;
        private float baseSpringStrength;
        private float baseDamperStrength;
        private float baseAntiRollStrength;
        private readonly RaycastHit[] hits = new RaycastHit[12];
        private readonly float[] compression = new float[4];
        private readonly bool[] grounded = new bool[4];

        public int GroundedWheelCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < grounded.Length; i++) if (grounded[i]) count++;
                return count;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            baseSpringStrength = springStrength;
            baseDamperStrength = damperStrength;
            baseAntiRollStrength = antiRollStrength;
        }

        public void ApplyGarageUpgradeLevel(int level)
        {
            int safeLevel = Mathf.Clamp(level, 0, 5);
            float tune = 1f + safeLevel * 0.055f;
            springStrength = Mathf.Clamp(baseSpringStrength * tune, 5000f, 80000f);
            damperStrength = Mathf.Clamp(baseDamperStrength * (1f + safeLevel * 0.045f), 500f, 16000f);
            antiRollStrength = Mathf.Clamp(baseAntiRollStrength + safeLevel * 0.035f, 0.1f, 0.85f);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            restLength = Mathf.Clamp(restLength, 0.05f, 1.2f);
            travel = Mathf.Clamp(travel, 0.02f, 0.8f);
            springStrength = Mathf.Clamp(springStrength, 0f, 80000f);
            damperStrength = Mathf.Clamp(damperStrength, 0f, 16000f);
            antiRollStrength = Mathf.Clamp01(antiRollStrength);
        }
#endif

        private void FixedUpdate()
        {
            if (body == null || body.isKinematic) return;
            SampleAndApply(0, frontLeftAnchor);
            SampleAndApply(1, frontRightAnchor);
            SampleAndApply(2, rearLeftAnchor);
            SampleAndApply(3, rearRightAnchor);

            ApplyAntiRoll(0, 1);
            ApplyAntiRoll(2, 3);
        }

        private void SampleAndApply(int index, Vector3 localAnchor)
        {
            Vector3 up = transform.up;
            Vector3 point = transform.TransformPoint(localAnchor);
            Vector3 origin = point + up * 0.12f;
            float castDistance = restLength + travel + 0.12f;
            int count = Physics.RaycastNonAlloc(origin, -up, hits, castDistance, groundMask, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            RaycastHit selected = default;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider == null || hits[i].collider.attachedRigidbody == body) continue;
                if (hits[i].distance < nearest)
                {
                    nearest = hits[i].distance;
                    selected = hits[i];
                    found = true;
                }
            }

            grounded[index] = found;
            compression[index] = 0f;
            if (!found) return;

            float suspensionLength = Mathf.Clamp(selected.distance - 0.12f, 0f, restLength + travel);
            float compressionDistance = Mathf.Clamp(restLength - suspensionLength, 0f, travel);
            compression[index] = compressionDistance;
            float compression01 = compressionDistance / Mathf.Max(0.01f, travel);
            Vector3 velocityAtPoint = body.GetPointVelocity(point);
            float damping = Vector3.Dot(velocityAtPoint, up) * damperStrength;
            float spring = compression01 * springStrength;
            float force = Mathf.Max(0f, spring - damping);
            body.AddForceAtPosition(up * force, point, ForceMode.Force);
        }

        private void ApplyAntiRoll(int left, int right)
        {
            if (!grounded[left] || !grounded[right]) return;
            float force = (compression[left] - compression[right]) * springStrength * antiRollStrength;
            Vector3 axis = transform.up;
            Vector3 leftPoint = transform.TransformPoint(left < 2 ? frontLeftAnchor : rearLeftAnchor);
            Vector3 rightPoint = transform.TransformPoint(right < 2 ? frontRightAnchor : rearRightAnchor);
            body.AddForceAtPosition(axis * force, leftPoint, ForceMode.Force);
            body.AddForceAtPosition(-axis * force, rightPoint, ForceMode.Force);
        }
    }
}
