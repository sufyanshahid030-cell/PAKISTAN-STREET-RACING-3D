using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost dhaba guest lifecycle: approach table, sit/eat, stand and leave, then repeat.</summary>
    public sealed class RegionalDhabaCustomerAnimation : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 1.15f;
        [SerializeField] private float eatingSeconds = 18f;
        private Transform head;
        private Transform arm;
        private Vector3 seatPosition;
        private Vector3 entryPosition;
        private Quaternion headBase;
        private Quaternion armBase;
        private float phase;
        private bool configured;
        private bool seated;
        private float gestureClock;

        public void Configure(Vector3 entry, Vector3 seat, float speed, float staySeconds)
        {
            entryPosition = entry;
            seatPosition = seat;
            walkSpeed = Mathf.Clamp(speed, 0.45f, 1.5f);
            eatingSeconds = Mathf.Clamp(staySeconds, 8f, 45f);
            configured = true;
        }

        private void Awake()
        {
            phase = Random.Range(0f, 6.28f);
            head = transform.Find("Head");
            arm = transform.Find("Eating Arm");
            if (head != null) headBase = head.localRotation;
            if (arm != null) armBase = arm.localRotation;
        }

        private IEnumerator Start()
        {
            if (!configured) yield break;
            while (true)
            {
                seated = false;
                yield return MoveTo(entryPosition);
                yield return new WaitForSeconds(Random.Range(0.5f, 2.0f));
                yield return MoveTo(seatPosition);
                seated = true;
                gestureClock = 0f;
                yield return new WaitForSeconds(eatingSeconds);
                seated = false;
                yield return MoveTo(entryPosition);
                yield return new WaitForSeconds(Random.Range(4f, 9f));
            }
        }

        private IEnumerator MoveTo(Vector3 destination)
        {
            while ((transform.position - destination).sqrMagnitude > 0.09f)
            {
                Vector3 delta = destination - transform.position;
                Vector3 flat = new Vector3(delta.x, 0f, delta.z);
                if (flat.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 6f);
                transform.position = Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime);
                AnimateWalk();
                yield return null;
            }
            transform.position = destination;
        }

        private void Update()
        {
            if (!seated) return;
            gestureClock += Time.deltaTime;
            float t = gestureClock * 1.1f + phase;
            if (head != null) head.localRotation = headBase * Quaternion.Euler(Mathf.Sin(t * 0.35f) * 4f, Mathf.Sin(t * 0.22f) * 9f, 0f);
            if (arm != null) arm.localRotation = armBase * Quaternion.Euler(Mathf.Max(0f, Mathf.Sin(t)) * -48f, 0f, 0f);
            Vector3 p = transform.position;
            p.y = seatPosition.y + Mathf.Sin(t * 0.7f) * 0.012f;
            transform.position = p;
        }

        private void AnimateWalk()
        {
            float swing = Mathf.Sin(Time.time * 8f + phase) * 20f;
            if (arm != null) arm.localRotation = armBase * Quaternion.Euler(swing, 0f, 0f);
            if (head != null) head.localRotation = headBase;
        }
    }
}
