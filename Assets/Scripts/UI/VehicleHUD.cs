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
        private VehicleConditionController condition;

        public void Configure(ArcadeVehicleController targetVehicle, MobileVehicleInput targetInput, Text targetSpeedText)
        {
            vehicle = targetVehicle;
            mobileInput = targetInput;
            speedText = targetSpeedText;
        }

        private void Awake()
        {
            condition = GetComponent<VehicleConditionController>();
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

        private void OnGUI()
        {
            if (vehicle == null || condition == null) return;
            float body = Mathf.Clamp(condition.BodyHealth, 0f, 100f);
            float tyres = Mathf.Clamp(condition.TyreHealth, 0f, 100f);
            GUI.color = body < 35f || tyres < 25f ? new Color(1f, 0.38f, 0.25f) :
                (body < 70f || tyres < 65f ? new Color(1f, 0.82f, 0.35f) : Color.white);
            string tyreState = condition.HasPuncture ? "PUNCTURE" : Mathf.RoundToInt(tyres) + "%";
            GUI.Label(new Rect(Screen.width - 205f, 16f, 198f, 26f),
                "BODY " + Mathf.RoundToInt(body) + "% | TYRES " + tyreState);
            float temperature = Mathf.Clamp(condition.EngineTemperatureC, 20f, 130f);
            float coolant = Mathf.Clamp(condition.CoolantHealth, 0f, 100f);
            bool overheating = condition.IsOverheating;
            GUI.color = overheating ? new Color(1f, 0.25f, 0.18f) :
                (coolant < 45f ? new Color(1f, 0.72f, 0.25f) : Color.white);
            string thermalWarning = overheating ? "  OVERHEATING - STOP" :
                (coolant < 25f ? "  COOLANT LOW" : string.Empty);
            GUI.Label(new Rect(Screen.width - 205f, 42f, 205f, 26f),
                "ENGINE " + Mathf.RoundToInt(temperature) + " C | COOLANT " +
                Mathf.RoundToInt(coolant) + "%" + thermalWarning);
            GUI.color = Color.white;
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