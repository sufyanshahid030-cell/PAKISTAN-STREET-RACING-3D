using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Subtle speed-responsive chase-camera treatment for a more cinematic street-racing feel.</summary>
    [DisallowMultipleComponent]
    public sealed class SpeedCameraEffects : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Rigidbody vehicleBody;
        [SerializeField, Min(1f)] private float referenceSpeedKph = 240f;
        [SerializeField, Range(0f, 18f)] private float maximumFovBoost = 9f;
        [SerializeField, Range(0f, 1f)] private float smoothing = 0.08f;

        private float baseFov;
        private float currentFov;

        public void Configure(Camera cameraToDrive, Rigidbody vehicle)
        {
            targetCamera = cameraToDrive;
            vehicleBody = vehicle;
            if (targetCamera != null)
            {
                baseFov = targetCamera.fieldOfView;
                currentFov = baseFov;
            }
        }

        private void Awake()
        {
            if (targetCamera == null) targetCamera = GetComponent<Camera>();
            if (targetCamera != null)
            {
                baseFov = targetCamera.fieldOfView;
                currentFov = baseFov;
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null || vehicleBody == null) return;

            // Ignore vertical jump/fall velocity so the lens effect follows actual road speed.
            float speedKph = Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up).magnitude * 3.6f;
            float speed01 = Mathf.Clamp01(speedKph / Mathf.Max(1f, referenceSpeedKph));
            // Keep low-speed handling calm; build the cinematic lens effect progressively.
            float easedSpeed = speed01 * speed01;
            float desiredFov = baseFov + maximumFovBoost * easedSpeed;
            currentFov = Mathf.Lerp(currentFov, desiredFov, 1f - Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(0.001f, smoothing)));
            targetCamera.fieldOfView = currentFov;
        }

        private void OnDisable()
        {
            if (targetCamera != null && baseFov > 0f) targetCamera.fieldOfView = baseFov;
        }
    }
}