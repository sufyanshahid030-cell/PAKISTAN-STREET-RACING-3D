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
            IsCockpitView = cockpit;
            if (chaseCamera != null) chaseCamera.enabled = !cockpit;
            if (cockpitCamera != null) cockpitCamera.enabled = cockpit;
            if (chaseCamera != null)
            {
                AudioListener listener = chaseCamera.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = !cockpit;
            }
            if (cockpitCamera != null)
            {
                AudioListener listener = cockpitCamera.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = cockpit;
            }
        }
    }
}
