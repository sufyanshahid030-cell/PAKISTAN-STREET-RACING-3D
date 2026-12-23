using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Simple seated dhaba customer animation: breathing, head turns and food-to-mouth gestures.</summary>
    public sealed class RegionalDhabaCustomerAnimation : MonoBehaviour
    {
        [SerializeField] private float gestureSpeed = 1.1f;
        private Transform head;
        private Transform arm;
        private Vector3 basePosition;
        private Quaternion headBase;
        private Quaternion armBase;
        private float phase;
        private void Awake()
        {
            basePosition = transform.localPosition;
            phase = Random.Range(0f, 6.28f);
            head = transform.Find("Head");
            arm = transform.Find("Eating Arm");
            if (head != null) headBase = head.localRotation;
            if (arm != null) armBase = arm.localRotation;
        }
        private void Update()
        {
            float t = Time.time * gestureSpeed + phase;
            transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(t * 0.7f) * 0.012f);
            if (head != null) head.localRotation = headBase * Quaternion.Euler(Mathf.Sin(t * 0.35f) * 4f, Mathf.Sin(t * 0.22f) * 9f, 0f);
            if (arm != null) arm.localRotation = armBase * Quaternion.Euler(Mathf.Max(0f, Mathf.Sin(t)) * -48f, 0f, 0f);
        }
    }
}
