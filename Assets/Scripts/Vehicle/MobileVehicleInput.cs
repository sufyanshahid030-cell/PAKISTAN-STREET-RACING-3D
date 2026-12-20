using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class MobileVehicleInput : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private NitroBoostController nitro;
        private bool leftHeld;
        private bool rightHeld;
        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (nitro == null) nitro = GetComponent<NitroBoostController>();
        }
        public void SetSteer(float value) { if (vehicle != null) vehicle.SetSteering(value); }
        public void SetLeftHeld(bool held) { leftHeld = held; RefreshSteering(); }
        public void SetRightHeld(bool held) { rightHeld = held; RefreshSteering(); }
        private void RefreshSteering()
        {
            if (vehicle != null) vehicle.SetSteering(leftHeld == rightHeld ? 0f : leftHeld ? -1f : 1f);
        }
        public void SetThrottle(float value) { if (vehicle != null) vehicle.SetThrottle(value); }
        public void SetBrake(float value) { if (vehicle != null) vehicle.SetBrake(value); }
        public void SetHandbrake(float value) { if (vehicle != null) vehicle.SetHandbrake(value > 0.5f); }
        public void SetNitro(float value) { if (nitro != null) nitro.SetBoost(value > 0.5f); }
        public void ReleaseAll()
        {
            leftHeld = false;
            rightHeld = false;
            if (vehicle != null) vehicle.ClearInputs();
            if (nitro != null) nitro.SetBoost(false);
        }

        private void OnDisable() { ReleaseAll(); }
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) ReleaseAll();
        }
        private void OnApplicationPause(bool paused)
        {
            if (paused) ReleaseAll();
        }
    }
}