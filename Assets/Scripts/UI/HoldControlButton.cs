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
        private int SourceId => GetInstanceID();

        public void Configure(MobileVehicleInput target, Control type)
        {
            ReleaseAllPointers();
            input = target;
            control = type;
        }

        private void OnDisable() { ReleaseAllPointers(); }
        private void OnDestroy() { ReleaseAllPointers(); }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (input == null || eventData == null) return;
            bool wasHeld = activePointerIds.Count > 0;
            activePointerIds.Add(eventData.pointerId);
            if (!wasHeld && activePointerIds.Count > 0) ApplyPressed();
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
                case Control.Left: input.SetSteeringHeld(SourceId, true, true); break;
                case Control.Right: input.SetSteeringHeld(SourceId, false, true); break;
                case Control.Throttle: input.SetThrottleHeld(SourceId, 1f, true); break;
                case Control.Brake: input.SetBrakeHeld(SourceId, 1f, true); break;
                case Control.Reverse: input.SetThrottleHeld(SourceId, -1f, true); break;
                case Control.Handbrake: input.SetHandbrakeHeld(SourceId, true); break;
                case Control.Nitro: input.SetNitroHeld(SourceId, true); break;
            }
        }

        private void ApplyReleased()
        {
            if (input == null) return;
            switch (control)
            {
                case Control.Left: input.SetSteeringHeld(SourceId, true, false); break;
                case Control.Right: input.SetSteeringHeld(SourceId, false, false); break;
                case Control.Throttle: input.SetThrottleHeld(SourceId, 1f, false); break;
                case Control.Brake: input.SetBrakeHeld(SourceId, 1f, false); break;
                case Control.Reverse: input.SetThrottleHeld(SourceId, -1f, false); break;
                case Control.Handbrake: input.SetHandbrakeHeld(SourceId, false); break;
                case Control.Nitro: input.SetNitroHeld(SourceId, false); break;
            }
        }
    }
}