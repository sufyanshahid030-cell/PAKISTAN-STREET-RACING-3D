using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost idle sway and breathing motion for roadside kiosk shopkeepers.</summary>
    public sealed class RegionalVendorIdleAnimation : MonoBehaviour
    {
        [SerializeField] private float idleSpeed = 1.8f;
        private Vector3 basePosition;
        private Quaternion baseRotation;
        private float phase;

        private void Awake()
        {
            basePosition = transform.localPosition;
            baseRotation = transform.localRotation;
            phase = Random.Range(0f, 6.28f);
        }

        private void Update()
        {
            float t = Time.time * idleSpeed + phase;
            transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(t) * 0.025f);
            transform.localRotation = baseRotation * Quaternion.Euler(0f, Mathf.Sin(t * 0.31f) * 4f, Mathf.Sin(t * 0.55f) * 1.5f);
        }
    }
}
