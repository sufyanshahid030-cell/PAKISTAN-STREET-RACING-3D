using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class MobileVehicleInput : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private NitroBoostController nitro;
        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (nitro == null) nitro = GetComponent<NitroBoostController>();
        }
        public void SetSteer(float value) { if (vehicle != null) vehicle.SetSteering(value); }
        public void SetThrottle(float value) { if (vehicle != null) vehicle.SetThrottle(value); }
        public void SetBrake(float value) { if (vehicle != null) vehicle.SetBrake(value); }
        public void SetHandbrake(float value) { if (vehicle != null) vehicle.SetHandbrake(value > 0.5f); }
        public void SetNitro(float value) { if (nitro != null) nitro.SetBoost(value > 0.5f); }
        public void ReleaseAll()
        {
            if (vehicle != null) vehicle.ClearInputs();
            if (nitro != null) nitro.SetBoost(false);
        }
    }
}