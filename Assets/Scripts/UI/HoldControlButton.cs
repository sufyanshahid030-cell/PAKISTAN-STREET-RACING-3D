using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PakistanStreetRacing
{
    public sealed class HoldControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum Control { Left, Right, Throttle, Brake, Reverse, Handbrake, Nitro }
        [SerializeField] private MobileVehicleInput input;
        [SerializeField] private Control control;
        private readonly HashSet<int> activePointerIds = new HashSet<int>();
        public MobileVehicleInput Input => input;
        public Control AssignedControl => control;

        public void Configure(MobileVehicleInput target, Control type)
        {
            ReleaseAllPointers();
            input = target;
            control = type;
        }

        private void OnDisable() { ReleaseAllPointers(); }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (input == null || eventData == null) return;
            bool wasHeld = activePointerIds.Count > 0;
            activePointerIds.Add(eventData.pointerId);
            if (!wasHeld) ApplyPressed();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData != null) ReleasePointer(eventData.pointerId);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData != null) ReleasePointer(eventData.pointerId);
        }

        private void ReleasePointer(int pointerId)
        {
            if (!activePointerIds.Remove(pointerId)) return;
            if (activePointerIds.Count == 0) ApplyReleased();
        }

        private void ReleaseAllPointers()
        {
            bool wasHeld = activePointerIds.Count > 0;
            activePointerIds.Clear();
            if (wasHeld) ApplyReleased();
        }

        private void ApplyPressed()
        {
            if (input == null) return;
            switch (control)
            {
                case Control.Left: input.SetLeftHeld(true); break;
                case Control.Right: input.SetRightHeld(true); break;
                case Control.Throttle: input.SetThrottle(1f); break;
                case Control.Brake: input.SetBrake(1f); break;
                case Control.Reverse: input.SetThrottle(-1f); break;
                case Control.Handbrake: input.SetHandbrake(1f); break;
                case Control.Nitro: input.SetNitro(1f); break;
            }
        }

        private void ApplyReleased()
        {
            if (input == null) return;
            switch (control)
            {
                case Control.Left: input.SetLeftHeld(false); break;
                case Control.Right: input.SetRightHeld(false); break;
                case Control.Throttle:
                case Control.Reverse: input.SetThrottle(0f); break;
                case Control.Brake: input.SetBrake(0f); break;
                case Control.Handbrake: input.SetHandbrake(0f); break;
                case Control.Nitro: input.SetNitro(0f); break;
            }
        }
    }
}
