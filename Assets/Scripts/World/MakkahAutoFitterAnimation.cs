using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight procedural arm motion for the two Makkah Auto fitters.</summary>
    public sealed class MakkahAutoFitterAnimation : MonoBehaviour
    {
        private Transform leftArm;
        private Transform rightArm;
        private Quaternion leftRest;
        private Quaternion rightRest;
        private bool working;
        private float phase;

        private void Awake()
        {
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            foreach (Transform part in parts)
            {
                if (part.name != "Arm") continue;
                if (leftArm == null) leftArm = part;
                else if (rightArm == null) rightArm = part;
            }
            if (leftArm != null) leftRest = leftArm.localRotation;
            if (rightArm != null) rightRest = rightArm.localRotation;
        }

        public void SetWorking(bool value)
        {
            working = value;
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