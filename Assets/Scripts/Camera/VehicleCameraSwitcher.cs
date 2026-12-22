using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class VehicleCameraSwitcher : MonoBehaviour
    {
        [SerializeField] private Camera chaseCamera;
        [SerializeField] private Camera cockpitCamera;

        public bool IsCockpitView { get; private set; }
        public Camera ChaseCamera => chaseCamera;
        public Camera CockpitCamera => cockpitCamera;
        public Camera ActiveCamera => IsCockpitView && cockpitCamera != null ? cockpitCamera : chaseCamera != null ? chaseCamera : cockpitCamera;

        public void Configure(Camera chase, Camera cockpit)
        {
            chaseCamera = chase;
            cockpitCamera = cockpit;
            SetCockpit(false);
        }

        private void Awake()
        {
            SetCockpit(false);
        }

        public void ToggleCamera()
        {
            SetCockpit(!IsCockpitView);
        }

        public void SetCockpit(bool cockpit)
        {
            // Two references to the same camera cannot provide two distinct views.
            if (chaseCamera != null && chaseCamera == cockpitCamera)
                cockpitCamera = null;

            bool useCockpit = cockpit && cockpitCamera != null;
            if (chaseCamera == null && cockpitCamera != null)
                useCockpit = true;

            // If only one camera exists, keep that view active regardless of requested mode.
            if (chaseCamera == null && cockpitCamera == null)
                useCockpit = false;

            IsCockpitView = useCockpit;
            ApplyCameraState();
        }

        private void ApplyCameraState()
        {
            bool cockpitActive = IsCockpitView && cockpitCamera != null;
            bool chaseActive = !cockpitActive && chaseCamera != null;

            if (chaseCamera != null)
                chaseCamera.enabled = chaseActive;
            if (cockpitCamera != null)
                cockpitCamera.enabled = cockpitActive;

            AudioListener chaseListener = chaseCamera != null ? chaseCamera.GetComponent<AudioListener>() : null;
            AudioListener cockpitListener = cockpitCamera != null ? cockpitCamera.GetComponent<AudioListener>() : null;
            if (chaseListener != null)
                chaseListener.enabled = chaseActive;
            if (cockpitListener != null)
                cockpitListener.enabled = cockpitActive;

            // Keep the logical view aligned with the camera that can actually render.
            if (!chaseActive && !cockpitActive)
                IsCockpitView = false;
        }

        private void OnEnable()
        {
            ApplyCameraState();
        }

        private void OnDisable()
        {
            // Leave exactly one usable view and one listener active if this controller is disabled.
            bool restoreCockpit = chaseCamera == null && cockpitCamera != null;
            IsCockpitView = restoreCockpit;
            ApplyCameraState();
        }
    }
}