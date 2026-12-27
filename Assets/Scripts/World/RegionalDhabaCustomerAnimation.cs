using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost dhaba guest lifecycle with seated eating and natural walking gestures.</summary>
    public sealed class RegionalDhabaCustomerAnimation : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 1.15f;
        [SerializeField] private float eatingSeconds = 18f;
        private Transform head;
        private Transform eatingArm;
        private Transform restingArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Vector3 seatPosition;
        private Vector3 entryPosition;
        private Quaternion headBase;
        private Quaternion eatingArmBase;
        private Quaternion restingArmBase;
        private Quaternion leftLegBase;
        private Quaternion rightLegBase;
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
            eatingArm = transform.Find("Eating Arm");
            restingArm = transform.Find("Resting Arm");
            leftLeg = transform.Find("Left Leg");
            rightLeg = transform.Find("Right Leg");
            if (head != null) headBase = head.localRotation;
            if (eatingArm != null) eatingArmBase = eatingArm.localRotation;
            if (restingArm != null) restingArmBase = restingArm.localRotation;
            if (leftLeg != null) leftLegBase = leftLeg.localRotation;
            if (rightLeg != null) rightLegBase = rightLeg.localRotation;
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
            ResetLimbPose();
        }

        private void Update()
        {
            if (!seated) return;
            gestureClock += Time.deltaTime;
            float t = gestureClock * 1.1f + phase;
            float bite = Mathf.Max(0f, Mathf.Sin(t * 1.7f));
            if (head != null)
                head.localRotation = headBase * Quaternion.Euler(Mathf.Sin(t * 0.35f) * 3.5f - bite * 3f, Mathf.Sin(t * 0.22f) * 7f, 0f);
            if (eatingArm != null)
                eatingArm.localRotation = eatingArmBase * Quaternion.Euler(-12f - bite * 48f, 0f, Mathf.Sin(t * 0.8f) * 3f);
            if (restingArm != null)
                restingArm.localRotation = restingArmBase * Quaternion.Euler(Mathf.Sin(t * 0.45f) * 5f, 0f, Mathf.Sin(t * 0.3f) * 4f);
            if (leftLeg != null) leftLeg.localRotation = leftLegBase * Quaternion.Euler(Mathf.Sin(t * 0.5f) * 3f, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = rightLegBase * Quaternion.Euler(Mathf.Sin(t * 0.5f + 1.4f) * 3f, 0f, 0f);
            Vector3 p = transform.position;
            p.y = seatPosition.y + Mathf.Sin(t * 0.7f) * 0.008f;
            transform.position = p;
        }

        private void AnimateWalk()
        {
            float swing = Mathf.Sin(Time.time * 8f + phase) * 22f;
            if (eatingArm != null) eatingArm.localRotation = eatingArmBase * Quaternion.Euler(swing, 0f, 0f);
            if (restingArm != null) restingArm.localRotation = restingArmBase * Quaternion.Euler(-swing, 0f, 0f);
            if (leftLeg != null) leftLeg.localRotation = leftLegBase * Quaternion.Euler(-swing * 0.7f, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = rightLegBase * Quaternion.Euler(swing * 0.7f, 0f, 0f);
            if (head != null) head.localRotation = headBase;
        }

        private void ResetLimbPose()
        {
            if (eatingArm != null) eatingArm.localRotation = eatingArmBase;
            if (restingArm != null) restingArm.localRotation = restingArmBase;
            if (leftLeg != null) leftLeg.localRotation = leftLegBase;
            if (rightLeg != null) rightLeg.localRotation = rightLegBase;
            if (head != null) head.localRotation = headBase;
        }
    }
}