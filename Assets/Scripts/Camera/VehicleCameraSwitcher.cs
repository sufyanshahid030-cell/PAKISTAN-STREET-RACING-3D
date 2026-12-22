using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class VehicleCameraSwitcher : MonoBehaviour
    {
        [SerializeField] private Camera chaseCamera;
        [SerializeField] private Camera cockpitCamera;
        public bool IsCockpitView { get; private set; }
        public Camera ChaseCamera => chaseCamera;
        public Camera CockpitCamera => cockpitCamera;
        public void Configure(Camera chase, Camera cockpit) { chaseCamera = chase; cockpitCamera = cockpit; SetCockpit(false); }
        private void Awake() { SetCockpit(false); }
        public void ToggleCamera() { SetCockpit(!IsCockpitView); }
        public void SetCockpit(bool cockpit)
        {
            // A single camera cannot represent two views. Prefer the chase camera
            // when both references accidentally point to the same object.
            if (chaseCamera != null && chaseCamera == cockpitCamera)
                cockpitCamera = null;

            // Always leave an available view active if one camera reference is missing.
            bool useCockpit = cockpit && cockpitCamera != null;
            if (chaseCamera == null && cockpitCamera != null)
                useCockpit = true;

            IsCockpitView = useCockpit;
            if (chaseCamera != null) chaseCamera.enabled = !useCockpit;
            if (cockpitCamera != null) cockpitCamera.enabled = useCockpit;

            AudioListener chaseListener = chaseCamera != null
                ? chaseCamera.GetComponent<AudioListener>() : null;
            AudioListener cockpitListener = cockpitCamera != null
                ? cockpitCamera.GetComponent<AudioListener>() : null;
            if (chaseListener != null) chaseListener.enabled = !useCockpit;
            if (cockpitListener != null) cockpitListener.enabled = useCockpit;
        }
    }
}
