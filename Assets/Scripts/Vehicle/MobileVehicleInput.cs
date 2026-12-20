using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class MobileVehicleInput : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        private void Awake() { if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>(); }
        public void SetSteer(float value) { if (vehicle != null) vehicle.SetSteering(value); }
        public void SetThrottle(float value) { if (vehicle != null) vehicle.SetThrottle(value); }
        public void SetBrake(float value) { if (vehicle != null) vehicle.SetBrake(value); }
        public void SetHandbrake(float value) { if (vehicle != null) vehicle.SetHandbrake(value > 0.5f); }
        public void ReleaseAll() { if (vehicle != null) vehicle.ClearInputs(); }
    }
}
