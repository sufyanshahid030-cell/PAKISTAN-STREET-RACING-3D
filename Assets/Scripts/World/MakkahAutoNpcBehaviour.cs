using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight procedural idle, short patrol and player-attention behaviour for Makkah Auto NPCs.</summary>
    public sealed class MakkahAutoNpcBehaviour : MonoBehaviour
    {
        private Transform[] legs = new Transform[2];
        private Quaternion[] legRest = new Quaternion[2];
        private Transform head;
        private Quaternion headRest;
        private Transform[] arms = new Transform[2];
        private Quaternion[] armRest = new Quaternion[2];
        private Quaternion rootRest;
        private Transform focus;
        private bool patrol;
        private bool fitter;
        private Vector3 patrolOrigin;
        private float phase;
        private float patrolDirection = 1f;
        private MakkahAutoNpcIdentity identity;
        private Transform dutyProp;
        private float dutyPhase;
        private Vector3 interactionReturnPosition;
        private bool returningToStation;
        private bool customerConversationLocked;
        private const float PatrolRadius = 0.42f;
        private const float PatrolSpeed = 0.32f;

        private void Awake()
        {
            rootRest = transform.localRotation;
            identity = GetComponent<MakkahAutoNpcIdentity>();
            patrolOrigin = transform.localPosition;
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            int legIndex = 0;
            int armIndex = 0;
            foreach (Transform part in parts)
            {
                if (part.name == "Leg" && legIndex < legs.Length)
                {
                    legs[legIndex] = part;
                    legRest[legIndex] = part.localRotation;
                    legIndex++;
                }
                else if (part.name == "Head")
                {
                    head = part;
                    headRest = part.localRotation;
                }
                else if (part.name == "Arm" && armIndex < arms.Length)
                {
                    arms[armIndex] = part;
                    armRest[armIndex] = part.localRotation;
                    armIndex++;
                }
            }
        }

        public void Configure(bool canPatrol, bool isFitter)
        {
            patrol = canPatrol;
            fitter = isFitter;
            patrolOrigin = transform.localPosition;
        }

        public bool IsInteracting { get { return focus != null; } }

        public void RefreshDuty()
        {
            if (dutyProp != null) Destroy(dutyProp.gameObject);
            dutyProp = null;
            if (identity == null) identity = GetComponent<MakkahAutoNpcIdentity>();
            if (identity == null || identity.assignedDuty == "Counter & sales" || identity.assignedDuty == "LED / electrical fitter" || identity.assignedDuty == "Interior & exterior fitter") return;
            GameObject prop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prop.name = "Duty Prop - " + identity.assignedDuty;
            prop.transform.SetParent(transform, false);
            prop.transform.localPosition = new Vector3(0.42f, 0.92f, -0.08f);
            prop.transform.localScale = identity.assignedDuty == "Cleaning & display" ? new Vector3(0.07f, 0.9f, 0.07f) : new Vector3(0.32f, 0.42f, 0.06f);
            Collider col = prop.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Renderer renderer = prop.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (renderer != null && shader != null) { Material mat = new Material(shader); mat.color = identity.assignedDuty == "Cleaning & display" ? new Color(0.75f, 0.72f, 0.62f) : new Color(0.16f, 0.22f, 0.28f); renderer.sharedMaterial = mat; }
            dutyProp = prop.transform;
            dutyProp.gameObject.SetActive(identity.isOnDuty);
        }

        public void SetInteractionFocus(Transform target)
        {
            if (customerConversationLocked) return;
            ApplyInteractionFocus(target);
        }

        public void SetCustomerConversationFocus(Transform target)
        {
            customerConversationLocked = target != null;
            ApplyInteractionFocus(target);
        }

        private void ApplyInteractionFocus(Transform target)
        {
            if (target != null)
            {
                if (focus == null && !returningToStation) interactionReturnPosition = transform.localPosition;
                returningToStation = false;
                focus = target;
            }
            else if (focus != null)
            {
                focus = null;
                returningToStation = true;
            }
        }

        private void Update()
        {
            phase += Time.deltaTime;
            dutyPhase += Time.deltaTime;
            if (identity != null && !identity.isOnDuty)
            {
                if (dutyProp != null) dutyProp.gameObject.SetActive(false);
                for (int i = 0; i < arms.Length; i++) if (arms[i] != null) arms[i].localRotation = armRest[i];
                for (int i = 0; i < legs.Length; i++) if (legs[i] != null) legs[i].localRotation = legRest[i];
                return;
            }
            if (dutyProp != null && !dutyProp.gameObject.activeSelf) dutyProp.gameObject.SetActive(true);
            bool walkingToCustomer = false;
            if (focus != null && !fitter)
            {
                Vector3 direction = focus.position - transform.position;
                direction.y = 0f;
                if (direction.magnitude > 1.35f)
                {
                    Vector3 targetPosition = focus.position - direction.normalized * 1.25f;
                    targetPosition.y = transform.position.y;
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, 1.8f * Time.deltaTime);
                    walkingToCustomer = true;
                }
            }
            else if (focus == null && returningToStation && !fitter)
            {
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, interactionReturnPosition, 1.8f * Time.deltaTime);
                if ((transform.localPosition - interactionReturnPosition).sqrMagnitude < 0.0025f)
                {
                    transform.localPosition = interactionReturnPosition;
                    returningToStation = false;
                }
            }

            bool moving = patrol && focus == null && !returningToStation;
            if (moving)
            {
                Vector3 position = transform.localPosition;
                position.x += patrolDirection * PatrolSpeed * Time.deltaTime;
                if (position.x > patrolOrigin.x + PatrolRadius || position.x < patrolOrigin.x - PatrolRadius)
                {
                    patrolDirection *= -1f;
                    position.x = Mathf.Clamp(position.x, patrolOrigin.x - PatrolRadius, patrolOrigin.x + PatrolRadius);
                }
                transform.localPosition = position;
            }
            float bob = moving || walkingToCustomer ? Mathf.Abs(Mathf.Sin(phase * 4f)) * 0.035f : Mathf.Sin(phase * 1.7f) * 0.012f;
            if (head != null)
            {
                float nod = focus != null ? Mathf.Sin(phase * 2.2f) * 2.5f : Mathf.Sin(phase * 0.9f) * 1.2f;
                head.localRotation = headRest * Quaternion.Euler(nod, 0f, 0f);
            }
            if (focus != null)
            {
                Vector3 direction = focus.position - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 4f);
                }
            }
            else transform.localRotation = Quaternion.Slerp(transform.localRotation, rootRest, Time.deltaTime * 2f);

            if (!fitter)
            {
                for (int i = 0; i < arms.Length; i++)
                {
                    if (arms[i] == null) continue;
                    string duty = identity != null ? identity.assignedDuty : "Counter & sales";
                    float task = duty == "Inventory & customer help" ? Mathf.Sin(dutyPhase * 2.2f + i) * 24f :
                                 duty == "Cleaning & display" ? Mathf.Sin(dutyPhase * 4f + i * Mathf.PI) * 38f :
                                 Mathf.Sin(dutyPhase * 1.5f + i) * 9f;
                    float gesture = focus != null ? Mathf.Sin(phase * 3.8f + i * Mathf.PI) * 18f : task;
                    arms[i].localRotation = armRest[i] * Quaternion.Euler(gesture, 0f, i == 0 ? -8f : 8f);
                }
                for (int i = 0; i < legs.Length; i++)
                {
                    if (legs[i] == null) continue;
                    float swing = moving || walkingToCustomer ? Mathf.Sin(phase * 4f + i * Mathf.PI) * 18f : Mathf.Sin(phase * 1.3f + i) * 1.5f;
                    legs[i].localRotation = legRest[i] * Quaternion.Euler(swing, 0f, 0f);
                }
            }
            Transform body = transform.Find("Body");
            if (body != null)
            {
                Vector3 scale = body.localScale;
                scale.y = 1f + bob;
                body.localScale = scale;
            }
        }
    }
}
