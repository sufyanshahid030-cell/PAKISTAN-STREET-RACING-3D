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
        private bool working;
        private float phase;

        private void Awake()
        {
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            int armIndex = 0;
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
            SetWorking(false);
        }

        public void SetWorking(bool value)
        {
            working = value;
            for (int i = 0; i < handTools.Length; i++)
                if (handTools[i] != null) handTools[i].SetActive(working);
            if (!working)
            {
                if (leftArm != null) leftArm.localRotation = leftRest;
                if (rightArm != null) rightArm.localRotation = rightRest;
            }
        }

        private void Update()
        {
            if (!working) return;
            phase += Time.deltaTime * 7.5f;
            float swing = Mathf.Sin(phase) * 28f;
            if (leftArm != null) leftArm.localRotation = leftRest * Quaternion.Euler(swing, 0f, -12f);
            if (rightArm != null) rightArm.localRotation = rightRest * Quaternion.Euler(-swing, 0f, 12f);
        }
    }
}