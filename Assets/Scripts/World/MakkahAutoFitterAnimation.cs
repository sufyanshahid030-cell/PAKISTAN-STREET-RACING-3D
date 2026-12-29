using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Procedural fitting motion and hand-tool visibility for Makkah Auto fitters.</summary>
    public sealed class MakkahAutoFitterAnimation : MonoBehaviour
    {
        private Transform leftArm;
        private Transform rightArm;
        private Quaternion leftRest;
        private Quaternion rightRest;
        private GameObject[] handTools = new GameObject[2];
        private Quaternion[] toolRest = new Quaternion[2];
        private Transform upperBody;
        private Quaternion bodyRest;
        private bool working;
        private float phase;
        private MakkahAutoNpcIdentity identity;
        private Transform workTarget;
        private Quaternion npcRestRotation;
        public bool IsOnDuty { get { return identity == null || (identity.isOnDuty && (identity.assignedDuty == "LED / electrical fitter" || identity.assignedDuty == "Interior & exterior fitter")); } }

        private void Awake()
        {
            identity = GetComponent<MakkahAutoNpcIdentity>();
            npcRestRotation = transform.localRotation;
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            int armIndex = 0;
            foreach (Transform part in parts)
            {
                if (part.name == "Body" && upperBody == null)
                {
                    upperBody = part;
                    bodyRest = part.localRotation;
                }
            }
            foreach (Transform part in parts)
            {
                if (part.name == "Arm")
                {
                    if (armIndex++ == 0)
                    {
                        leftArm = part;
                        leftRest = part.localRotation;
                    }
                    else if (rightArm == null)
                    {
                        rightArm = part;
                        rightRest = part.localRotation;
                    }
                }
                if (part.name.StartsWith("Fitter Tool -", System.StringComparison.Ordinal))
                {
                    int toolIndex = part.parent != null && part.parent == leftArm ? 0 : 1;
                    if (toolIndex >= 0 && toolIndex < handTools.Length)
                        handTools[toolIndex] = part.gameObject;
                }
            }
            for (int i = 0; i < handTools.Length; i++)
                if (handTools[i] != null) toolRest[i] = handTools[i].transform.localRotation;
            SetWorking(false);
        }

        public void SetWorkTarget(Transform target)
        {
            workTarget = target;
            if (workTarget == null) transform.localRotation = npcRestRotation;
        }

        public void SetWorking(bool value)
        {
            working = value && IsOnDuty;
            if (!working) SetWorkTarget(null);
            for (int i = 0; i < handTools.Length; i++)
                if (handTools[i] != null) handTools[i].SetActive(working);
            if (!working)
            {
                if (leftArm != null) leftArm.localRotation = leftRest;
                if (rightArm != null) rightArm.localRotation = rightRest;
                if (upperBody != null) upperBody.localRotation = bodyRest;
                for (int i = 0; i < handTools.Length; i++)
                    if (handTools[i] != null) handTools[i].transform.localRotation = toolRest[i];
            }
        }

        private void Update()
        {
            if (!working) return;
            phase += Time.deltaTime * 7.5f;
            if (workTarget != null)
            {
                Vector3 worldDirection = workTarget.position - transform.position;
                worldDirection.y = 0f;
                if (worldDirection.sqrMagnitude > 0.01f)
                {
                    Vector3 localDirection = transform.parent != null
                        ? transform.parent.InverseTransformDirection(worldDirection.normalized)
                        : worldDirection.normalized;
                    Quaternion faceVehicle = Quaternion.LookRotation(localDirection, Vector3.up);
                    transform.localRotation = Quaternion.Slerp(transform.localRotation, faceVehicle, Time.deltaTime * 5f);
                }
            }
            float swing = Mathf.Sin(phase) * 28f;
            if (leftArm != null) leftArm.localRotation = leftRest * Quaternion.Euler(swing, 0f, -12f);
            if (rightArm != null) rightArm.localRotation = rightRest * Quaternion.Euler(-swing, 0f, 12f);
            if (upperBody != null) upperBody.localRotation = bodyRest * Quaternion.Euler(5f + Mathf.Sin(phase * 0.5f) * 3f, 0f, Mathf.Sin(phase * 0.35f) * 2f);
            for (int i = 0; i < handTools.Length; i++)
            {
                if (handTools[i] == null) continue;
                float toolTwist = Mathf.Sin(phase * (i == 0 ? 1.8f : 2.4f)) * (i == 0 ? 32f : 48f);
                handTools[i].transform.localRotation = toolRest[i] * Quaternion.Euler(toolTwist, 0f, Mathf.Cos(phase) * 8f);
            }
        }
    }
}