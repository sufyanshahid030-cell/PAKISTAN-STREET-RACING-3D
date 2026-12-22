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
        private VehicleTransmissionController transmission;
        private VehicleEngineController engine;
        private FuelTankController fuelTank;
        private VehicleLightingController lighting;

        public void Configure(ArcadeVehicleController targetVehicle, MobileVehicleInput targetInput, Text targetSpeedText)
        {
            vehicle = targetVehicle;
            mobileInput = targetInput;
            speedText = targetSpeedText;
        }

        private void Awake()
        {
            condition = GetComponent<VehicleConditionController>();
            transmission = GetComponent<VehicleTransmissionController>();
            engine = GetComponent<VehicleEngineController>();
            fuelTank = GetComponent<FuelTankController>();
            lighting = GetComponent<VehicleLightingController>();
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
            if (fuelTank != null)
            {
                float fuel = fuelTank.Fuel01 * 100f;
                GUI.color = fuel < 12f ? new Color(1f, 0.28f, 0.18f) : (fuel < 25f ? new Color(1f, 0.72f, 0.25f) : Color.white);
                GUI.Label(new Rect(Screen.width - 205f, 266f, 205f, 20f), "FUEL " + fuel.ToString("0") + "% (" + fuelTank.CurrentLitres.ToString("0.0") + " L)");
            }
            if (engine != null)
            {
                GUI.color = engine.CanDrive ? new Color(0.35f, 1f, 0.48f) : new Color(1f, 0.55f, 0.25f);
                GUI.Label(new Rect(Screen.width - 205f, 112f, 205f, 22f), "ENGINE " + engine.StatusLabel + " | BATTERY " + engine.BatteryChargePercent.ToString("0") + "%");
                if (!string.IsNullOrEmpty(engine.ElectricalWarning))
                {
                    GUI.color = new Color(1f, 0.28f, 0.16f);
                    GUI.Label(new Rect(Screen.width - 205f, 166f, 205f, 20f), engine.ElectricalWarning);
                }
                GUI.color = Color.white;
                if (GUI.Button(new Rect(Screen.width - 205f, 136f, 205f, 30f), engine.IsStarting ? "STARTING..." : (engine.CanDrive ? "STOP ENGINE" : "START ENGINE")))
                    engine.ToggleEngine();
            }
            if (transmission != null)
            {
                GUI.color = Color.white;
                GUI.Label(new Rect(Screen.width - 205f, 68f, 205f, 24f),
                    "GEAR " + transmission.GearLabel + " | RPM " + Mathf.RoundToInt(transmission.EngineRpm));
                GUI.Label(new Rect(Screen.width - 205f, 90f, 205f, 18f),
                    "RPM " + new string('|', Mathf.Clamp(Mathf.RoundToInt(transmission.EngineRpm /
                    transmission.RedlineRpm * 18f), 0, 18)));
                if (GUI.Button(new Rect(Screen.width - 205f, 174f, 92f, 28f),
                    transmission.IsAutomatic ? "AUTO" : "MANUAL"))
                    transmission.SetAutomatic(!transmission.IsAutomatic);
                if (!transmission.IsAutomatic)
                {
                    if (GUI.Button(new Rect(Screen.width - 108f, 174f, 50f, 28f), "G -")) transmission.ShiftDown();
                    if (GUI.Button(new Rect(Screen.width - 54f, 174f, 50f, 28f), "G +")) transmission.ShiftUp();
                    GUI.color = transmission.IsClutchPressed ? new Color(1f, 0.65f, 0.2f) : Color.white;
                    if (GUI.Button(new Rect(Screen.width - 205f, 206f, 92f, 28f),
                        transmission.IsClutchPressed ? "CLUTCH IN" : "CLUTCH"))
                        transmission.ToggleClutch();
                    GUI.color = Color.white;
                    if (GUI.Button(new Rect(Screen.width - 108f, 206f, 50f, 28f), "N"))
                        transmission.SelectNeutral();
                    if (GUI.Button(new Rect(Screen.width - 54f, 206f, 50f, 28f), "R"))
                        transmission.SelectReverse();
                }
                if (transmission.IsRevLimiterActive)
                {
                    GUI.color = new Color(1f, 0.25f, 0.15f);
                    GUI.Label(new Rect(Screen.width - 205f, 236f, 205f, 22f), "RPM LIMITER ACTIVE");
                }
            }
            if (lighting != null)
            {
                GUI.color = lighting.HeadlightsOn ? new Color(1f, 0.9f, 0.35f) : Color.white;
                if (GUI.Button(new Rect(12f, Screen.height - 124f, 92f, 30f), lighting.HeadlightsOn ? "LIGHTS ON" : "HEADLIGHTS"))
                    lighting.ToggleHeadlights();
                GUI.color = lighting.HighBeamOn ? new Color(0.45f, 0.8f, 1f) : Color.white;
                if (GUI.Button(new Rect(204f, Screen.height - 160f, 92f, 30f), lighting.HighBeamOn ? "HIGH BEAM" : "LOW BEAM"))
                    lighting.ToggleHighBeam();
                if (GUI.Button(new Rect(204f, Screen.height - 124f, 92f, 30f), lighting.FogLightsOn ? "FOG LIGHTS ON" : "FOG LIGHTS")) lighting.ToggleFogLights();
                if (GUI.Button(new Rect(204f, Screen.height - 88f, 92f, 30f), lighting.AutomaticHeadlightsOn ? (lighting.AutomaticHeadlightsActive ? "AUTO LIGHTS ON" : "AUTO LIGHTS") : "AUTO LIGHTS OFF")) lighting.ToggleAutomaticHeadlights();
                if (GUI.Button(new Rect(204f, Screen.height - 52f, 92f, 30f), lighting.RearFogLightOn ? "REAR FOG ON" : "REAR FOG")) lighting.ToggleRearFogLight();
                GUI.color = lighting.HazardsOn ? new Color(1f, 0.55f, 0.15f) : Color.white;
                if (GUI.Button(new Rect(110f, Screen.height - 124f, 82f, 30f), "HAZARDS"))
                    lighting.ToggleHazards();
                GUI.color = lighting.LeftIndicatorOn ? new Color(1f, 0.65f, 0.15f) : Color.white;
                if (GUI.Button(new Rect(12f, Screen.height - 88f, 88f, 30f), "LEFT TURN"))
                    lighting.ToggleLeftIndicator();
                GUI.color = lighting.RightIndicatorOn ? new Color(1f, 0.65f, 0.15f) : Color.white;
                if (GUI.Button(new Rect(106f, Screen.height - 88f, 88f, 30f), "RIGHT TURN"))
                    lighting.ToggleRightIndicator();
                GUI.color = Color.white;
                if (GUI.Button(new Rect(12f, Screen.height - 52f, 182f, 42f), "HORN"))
                    lighting.Honk();
            }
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