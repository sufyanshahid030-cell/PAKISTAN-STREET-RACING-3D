using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Slowly sweeps a CCTV housing across its secured perimeter sector.</summary>
    public sealed class PakistanHomeSecurityCamera : MonoBehaviour
    {
        [SerializeField] private float sweepDegrees = 38f;
        [SerializeField] private float sweepSpeed = 0.32f;
        private Quaternion restRotation;

        private void Awake() => restRotation = transform.localRotation;

        private void Update()
        {
            float angle = Mathf.Sin(Time.time * sweepSpeed) * sweepDegrees;
            transform.localRotation = restRotation * Quaternion.Euler(0f, angle, 0f);
        }
    }
}