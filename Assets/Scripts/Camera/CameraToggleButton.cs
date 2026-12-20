using UnityEngine;
using UnityEngine.EventSystems;
namespace PakistanStreetRacing
{
    public sealed class CameraToggleButton : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private VehicleCameraSwitcher cameraSwitcher;
        public void Configure(VehicleCameraSwitcher target) { cameraSwitcher = target; }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (cameraSwitcher != null) cameraSwitcher.ToggleCamera();
        }
    }
}
