using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class VehicleHUD : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private Text speedText;

        private void Update()
        {
            if (vehicle == null || speedText == null) return;
            speedText.text = Mathf.RoundToInt(vehicle.SpeedKph) + " km/h";
        }

        public void Steer(float value)
        {
            if (vehicle != null) vehicle.SetSteering(value);
        }

        public void Throttle(float value)
        {
            if (vehicle != null) vehicle.SetThrottle(value);
        }

        public void Brake(float value)
        {
            if (vehicle != null) vehicle.SetBrake(value);
        }

        public void HandbrakeDown()
        {
            if (vehicle != null) vehicle.SetHandbrake(true);
        }

        public void HandbrakeUp()
        {
            if (vehicle != null) vehicle.SetHandbrake(false);
        }

        public void SwitchCamera(VehicleCameraSwitcher cameras)
        {
            if (cameras != null) cameras.ToggleCamera();
        }
    }
}
