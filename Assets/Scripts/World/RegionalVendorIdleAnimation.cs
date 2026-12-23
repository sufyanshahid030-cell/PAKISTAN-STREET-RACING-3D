using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost idle shopkeeper animation for regional roadside kiosks.</summary>
    public sealed class RegionalVendorIdleAnimation : MonoBehaviour
    {
        [SerializeField] private float idleSpeed = 1.8f;
        private Transform body;
        private Transform head;
        private Vector3 baseBody;
        private Vector3 baseHead;
        private float phase;

        private void Awake()
        {
            body = transform;
            baseBody = body.localPosition;
            phase = Random.Range(0f, 6.28f);
            head = transform;
        }

        private void Update()
        {
            float t = Time.time * idleSpeed + phase;
            body.localPosition = baseBody + Vector3.up * (Mathf.Sin(t) * 0.025f);
            if (head != null) head.localRotation = Quaternion.Euler(Mathf.Sin(t * 0.55f) * 3f, Mathf.Sin(t * 0.31f) * 7f, 0f);
        }
    }
}
