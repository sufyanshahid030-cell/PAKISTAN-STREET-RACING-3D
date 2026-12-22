using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class VehicleHUD : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private MobileVehicleInput mobileInput;
        [SerializeField] private Text speedText;

        public void Configure(ArcadeVehicleController targetVehicle, MobileVehicleInput targetInput, Text targetSpeedText)
        {
            vehicle = targetVehicle;
            mobileInput = targetInput;
            speedText = targetSpeedText;
        }

        private void Update()
        {
            if (vehicle == null || speedText == null)
                return;

            float speed = vehicle.SpeedKph;
            if (float.IsNaN(speed) || float.IsInfinity(speed))
                speed = 0f;
            speedText.text = Mathf.RoundToInt(Mathf.Max(0f, speed)) + " km/h";
        }

        public void Steer(float value)
        {
            if (mobileInput != null) mobileInput.SetSteer(value);
            else if (vehicle != null) vehicle.SetSteering(value);
        }

        public void Throttle(float value)
        {
            if (mobileInput != null) mobileInput.SetThrottle(value);
            else if (vehicle != null) vehicle.SetThrottle(value);
        }

        public void Brake(float value)
        {
            if (mobileInput != null) mobileInput.SetBrake(value);
            else if (vehicle != null) vehicle.SetBrake(value);
        }

        public void HandbrakeDown()
        {
            if (mobileInput != null) mobileInput.SetHandbrake(1f);
            else if (vehicle != null) vehicle.SetHandbrake(true);
        }

        public void HandbrakeUp()
        {
            if (mobileInput != null) mobileInput.SetHandbrake(0f);
            else if (vehicle != null) vehicle.SetHandbrake(false);
        }

        public void SwitchCamera(VehicleCameraSwitcher cameras)
        {
            if (cameras != null && cameras.isActiveAndEnabled)
                cameras.ToggleCamera();
        }
    }
}