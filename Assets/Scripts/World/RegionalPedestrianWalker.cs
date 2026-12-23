using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost articulated greybox pedestrian walking a short sidewalk loop.</summary>
    public sealed class RegionalPedestrianWalker : MonoBehaviour
    {
        [SerializeField] private Vector3 pointA;
        [SerializeField] private Vector3 pointB;
        [SerializeField, Min(0.2f)] private float speed = 0.8f;
        [SerializeField] private Color outfit = new Color(0.2f, 0.32f, 0.48f);
        private Transform visualRoot, leftArm, rightArm, leftLeg, rightLeg;
        private Vector3 target;
        private float pauseUntil;
        private bool built;

        public void Configure(Vector3 a, Vector3 b, float walkSpeed, Color clothing)
        {
            pointA = a; pointB = b;
            speed = Mathf.Clamp(walkSpeed, 0.2f, 1.8f);
            outfit = clothing;
        }

        private void Start()
        {
            target = pointB;
            BuildHumanoid();
        }

        private void Update()
        {
            if (!built || Time.time < pauseUntil) return;
            Vector3 delta = target - transform.position;
            if (delta.sqrMagnitude < 0.16f)
            {
                target = target == pointB ? pointA : pointB;
                pauseUntil = Time.time + Random.Range(0.8f, 2.2f);
                return;
            }
            Vector3 direction = delta.normalized;
            Vector3 probe = transform.position + direction * 0.9f + Vector3.up * 0.7f;
            Collider[] hits = Physics.OverlapSphere(probe, 0.55f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null || hits[i].transform.IsChildOf(transform)) continue;
                if (hits[i].GetComponentInParent<ArcadeVehicleController>() != null) return;
                Rigidbody body = hits[i].attachedRigidbody;
                if (body != null && body.mass >= 500f) return;
            }
            transform.position += direction * (speed * Time.deltaTime);
            Vector3 flat = new Vector3(direction.x, 0f, direction.z);
            if (flat.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 7f);
            float swing = Mathf.Sin(Time.time * 8f) * 28f;
            leftArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        }

        private void BuildHumanoid()
        {
            if (built) return;
            visualRoot = new GameObject("Pedestrian Humanoid Visual").transform;
            visualRoot.SetParent(transform, false);
            AddPart("Torso", new Vector3(0f, 1.05f, 0f), new Vector3(0.42f, 0.62f, 0.24f), outfit, visualRoot);
            AddPart("Head", new Vector3(0f, 1.58f, 0f), new Vector3(0.25f, 0.28f, 0.25f), new Color(0.62f, 0.43f, 0.31f), visualRoot);
            leftArm = AddLimb("Left Arm", new Vector3(-0.29f, 1.22f, 0f), new Vector3(0.13f, 0.48f, 0.14f), outfit);
            rightArm = AddLimb("Right Arm", new Vector3(0.29f, 1.22f, 0f), new Vector3(0.13f, 0.48f, 0.14f), outfit);
            leftLeg = AddLimb("Left Leg", new Vector3(-0.12f, 0.52f, 0f), new Vector3(0.16f, 0.55f, 0.17f), new Color(0.16f, 0.18f, 0.21f));
            rightLeg = AddLimb("Right Leg", new Vector3(0.12f, 0.52f, 0f), new Vector3(0.16f, 0.55f, 0.17f), new Color(0.16f, 0.18f, 0.21f));
            built = true;
        }

        private Transform AddLimb(string label, Vector3 localPosition, Vector3 scale, Color color)
        {
            GameObject pivot = new GameObject(label + " Pivot");
            pivot.transform.SetParent(visualRoot, false);
            pivot.transform.localPosition = localPosition;
            AddPart(label, new Vector3(0f, -scale.y * 0.42f, 0f), scale, color, pivot.transform);
            return pivot.transform;
        }

        private static void AddPart(string label, Vector3 position, Vector3 scale, Color color, Transform parent)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            part.name = label;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null) renderer.sharedMaterial = new Material(shader) { color = color };
            }
        }
    }
}
