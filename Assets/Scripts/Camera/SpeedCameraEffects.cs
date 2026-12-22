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
        private bool hasCapturedBaseFov;

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            referenceSpeedKph = SafeFinite(referenceSpeedKph, 240f, 1f, 500f);
            maximumFovBoost = SafeFinite(maximumFovBoost, 9f, 0f, 18f);
            smoothing = SafeFinite(smoothing, 0.08f, 0f, 1f);
        }
#endif

        public void Configure(Camera cameraToDrive, Rigidbody vehicle)
        {
            RestoreBaseFov();
            targetCamera = cameraToDrive;
            vehicleBody = vehicle;
            CaptureBaseFov();
        }

        private void Awake()
        {
            if (targetCamera == null) targetCamera = GetComponent<Camera>();
            CaptureBaseFov();
        }

        private void CaptureBaseFov()
        {
            hasCapturedBaseFov = targetCamera != null;
            if (!hasCapturedBaseFov) return;
            baseFov = SafeFinite(targetCamera.fieldOfView, 60f, 1f, 179f);
            currentFov = baseFov;
            targetCamera.fieldOfView = baseFov;
        }

        private void RestoreBaseFov()
        {
            if (hasCapturedBaseFov && targetCamera != null)
                targetCamera.fieldOfView = baseFov;
            hasCapturedBaseFov = false;
        }

        private void LateUpdate()
        {
            if (targetCamera == null || vehicleBody == null || !hasCapturedBaseFov) return;

            // Ignore vertical jump/fall velocity so the lens effect follows actual road speed.
            Vector3 planarVelocity = Vector3.ProjectOnPlane(vehicleBody.velocity, Vector3.up);
            float speedKph = planarVelocity.magnitude * 3.6f;
            if (float.IsNaN(speedKph) || float.IsInfinity(speedKph)) speedKph = 0f;
            float safeReferenceSpeed = SafeFinite(referenceSpeedKph, 240f, 1f, 500f);
            float speed01 = Mathf.Clamp01(speedKph / safeReferenceSpeed);
            // Keep low-speed handling calm; build the cinematic lens effect progressively.
            float easedSpeed = speed01 * speed01;
            float desiredFov = Mathf.Clamp(baseFov +
                SafeFinite(maximumFovBoost, 9f, 0f, 18f) * easedSpeed, 1f, 179f);
            float safeSmoothing = SafeFinite(smoothing, 0.08f, 0f, 1f);
            float blend = 1f - Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(0.001f, safeSmoothing));
            currentFov = Mathf.Lerp(currentFov, desiredFov, blend);
            if (!float.IsNaN(currentFov) && !float.IsInfinity(currentFov))
                targetCamera.fieldOfView = Mathf.Clamp(currentFov, 1f, 179f);
        }

        private void OnDisable()
        {
            RestoreBaseFov();
        }

        private void OnEnable()
        {
            if (targetCamera == null) targetCamera = GetComponent<Camera>();
            CaptureBaseFov();
        }
    }
}