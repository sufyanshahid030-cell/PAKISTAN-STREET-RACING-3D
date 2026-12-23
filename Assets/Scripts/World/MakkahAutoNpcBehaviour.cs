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
        private const float PatrolRadius = 0.42f;
        private const float PatrolSpeed = 0.32f;

        private void Awake()
        {
            rootRest = transform.localRotation;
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

        public void SetInteractionFocus(Transform target)
        {
            focus = target;
        }

        private void Update()
        {
            phase += Time.deltaTime;
            bool moving = patrol && focus == null;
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
            float bob = moving ? Mathf.Abs(Mathf.Sin(phase * 4f)) * 0.035f : Mathf.Sin(phase * 1.7f) * 0.012f;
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
                    float gesture = focus != null
                        ? Mathf.Sin(phase * 3.8f + i * Mathf.PI) * 18f
                        : Mathf.Sin(phase * 0.8f + i * Mathf.PI) * 2f;
                    arms[i].localRotation = armRest[i] * Quaternion.Euler(gesture, 0f, i == 0 ? -8f : 8f);
                }
                for (int i = 0; i < legs.Length; i++)
                {
                    if (legs[i] == null) continue;
                    float swing = moving ? Mathf.Sin(phase * 4f + i * Mathf.PI) * 18f : Mathf.Sin(phase * 1.3f + i) * 1.5f;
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
