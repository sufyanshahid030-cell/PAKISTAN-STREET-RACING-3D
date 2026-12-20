using UnityEngine;
using UnityEngine.EventSystems;
namespace PakistanStreetRacing
{
    public sealed class HoldControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum Control { Left, Right, Throttle, Brake, Reverse, Handbrake, Nitro }
        [SerializeField] private MobileVehicleInput input;
        [SerializeField] private Control control;
        public void Configure(MobileVehicleInput target, Control type) { input = target; control = type; }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (input == null) return;
            switch (control)
            {
                case Control.Left: input.SetSteer(-1f); break;
                case Control.Right: input.SetSteer(1f); break;
                case Control.Throttle: input.SetThrottle(1f); break;
                case Control.Brake: input.SetBrake(1f); break;
                case Control.Reverse: input.SetThrottle(-1f); break;
                case Control.Handbrake: input.SetHandbrake(1f); break;
                case Control.Nitro: input.SetNitro(1f); break;
            }
        }
        public void OnPointerUp(PointerEventData eventData) { Release(); }
        public void OnPointerExit(PointerEventData eventData) { Release(); }
        private void Release()
        {
            if (input == null) return;
            switch (control)
            {
                case Control.Left:
                case Control.Right: input.SetSteer(0f); break;
                case Control.Throttle:
                case Control.Reverse: input.SetThrottle(0f); break;
                case Control.Brake: input.SetBrake(0f); break;
                case Control.Handbrake: input.SetHandbrake(0f); break;
                case Control.Nitro: input.SetNitro(0f); break;
            }
        }
    }
}
