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
        private int workStage;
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

        public void SetWorkStage(int stage)
        {
            workStage = Mathf.Clamp(stage, 0, 3);
        }

        public void SetWorkTarget(Transform target)
        {
            workTarget = target;
            if (workTarget == null) transform.localRotation = npcRestRotation;
        }

        public void SetWorking(bool value)
        {
            working = value && IsOnDuty;
            if (!working)
            {
                SetWorkTarget(null);
                workStage = 0;
                phase = 0f;
            }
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
            float motion = Mathf.Sin(phase);
            Vector3 leftPose;
            Vector3 rightPose;
            float toolSpeed;
            switch (workStage)
            {
                case 1: // Exterior lights and trim: reach forward, alternate tool turns.
                    leftPose = new Vector3(-38f + motion * 7f, 0f, -24f);
                    rightPose = new Vector3(-62f - motion * 9f, 0f, 18f);
                    toolSpeed = 1.8f;
                    break;
                case 2: // Interior accessories: lean in and work lower.
                    leftPose = new Vector3(24f + motion * 5f, 0f, -30f);
                    rightPose = new Vector3(42f - motion * 6f, 0f, 24f);
                    toolSpeed = 2.5f;
                    break;
                case 3: // Final inspection: smaller alternating checks.
                    leftPose = new Vector3(-18f + motion * 4f, 0f, -12f);
                    rightPose = new Vector3(-28f - motion * 4f, 0f, 12f);
                    toolSpeed = 1.2f;
                    break;
                default: // Initial inspection.
                    leftPose = new Vector3(-22f + motion * 5f, 0f, -16f);
                    rightPose = new Vector3(-22f - motion * 5f, 0f, 16f);
                    toolSpeed = 1.0f;
                    break;
            }
            float poseBlend = 1f - Mathf.Exp(-8f * Time.deltaTime);
            if (leftArm != null)
                leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, leftRest * Quaternion.Euler(leftPose), poseBlend);
            if (rightArm != null)
                rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, rightRest * Quaternion.Euler(rightPose), poseBlend);
            if (upperBody != null)
            {
                float lean = workStage == 2 ? 11f : workStage == 3 ? 2f : 6f;
                Quaternion bodyPose = bodyRest * Quaternion.Euler(lean + Mathf.Sin(phase * 0.5f) * 2f, 0f, Mathf.Sin(phase * 0.35f) * 2f);
                upperBody.localRotation = Quaternion.Slerp(upperBody.localRotation, bodyPose, poseBlend);
            }
            for (int i = 0; i < handTools.Length; i++)
            {
                if (handTools[i] == null) continue;
                float toolTwist = Mathf.Sin(phase * toolSpeed) * (workStage == 3 ? 12f : 34f);
                Quaternion toolPose = toolRest[i] * Quaternion.Euler(toolTwist, 0f, Mathf.Cos(phase * toolSpeed) * 7f);
                handTools[i].transform.localRotation = Quaternion.Slerp(handTools[i].transform.localRotation, toolPose, poseBlend);
            }
        }
    }
}