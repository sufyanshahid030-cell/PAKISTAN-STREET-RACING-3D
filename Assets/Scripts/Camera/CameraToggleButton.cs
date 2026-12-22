using UnityEngine;
using UnityEngine.EventSystems;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class CameraToggleButton : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private VehicleCameraSwitcher cameraSwitcher;

        public void Configure(VehicleCameraSwitcher target)
        {
            cameraSwitcher = target;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null || eventData.button != PointerEventData.InputButton.Left)
                return;
            if (cameraSwitcher != null && cameraSwitcher.isActiveAndEnabled)
                cameraSwitcher.ToggleCamera();
        }

        private void OnDisable()
        {
            // A disabled UI button must never retain a stale switcher reference.
            // The reference itself is retained for normal re-enable behavior.
        }
    }
}