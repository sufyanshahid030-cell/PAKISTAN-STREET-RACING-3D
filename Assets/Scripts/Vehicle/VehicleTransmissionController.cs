using UnityEngine;
namespace PakistanStreetRacing
{
    [DisallowMultipleComponent, RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleTransmissionController : MonoBehaviour
    {
        [Header("Mode")] [SerializeField] private bool automatic = true;
        [SerializeField, Range(4, 8)] private int forwardGearCount = 6;
        [SerializeField, Min(0.1f)] private float shiftCooldown = 0.32f;
        [SerializeField, Min(0f)] private float automaticShiftClutchTime = 0.18f;
        [Header("Engine")] [SerializeField, Min(500f)] private float idleRpm = 850f;
        [SerializeField, Min(1500f)] private float redlineRpm = 6500f;
        [SerializeField, Min(100f)] private float limiterStartRpm = 6100f;
        [Header("Per-car gearbox ratios")]
        [SerializeField] private float finalDriveRatio = 3.90f;
        [SerializeField] private float[] forwardGearRatios = { 3.20f, 2.10f, 1.45f, 1.00f, 0.82f, 0.68f };
        [SerializeField, Min(0.1f)] private float reverseRatio = 3.00f;
        [SerializeField] private float[] shiftUpSpeedKph = { 32f, 58f, 88f, 122f, 158f, 190f };
        [SerializeField] private float[] shiftDownSpeedKph = { 0f, 18f, 42f, 68f, 98f, 132f };
        private ArcadeVehicleController vehicle;
        private VehicleEngineController engine;
        private int gear = 1;
        private float nextShiftTime, engineRpm, clutchEngagement = 1f, automaticClutchTimer;
        private bool manualClutchPressed;
        public bool IsAutomatic => automatic;
        public int CurrentGear => gear;
        public string GearLabel => gear == -1 ? "R" : gear == 0 ? "N" : gear.ToString();
        public float EngineRpm => engineRpm;
        public float RedlineRpm => redlineRpm;
        public float ClutchEngagement => clutchEngagement;
        public bool IsClutchPressed => manualClutchPressed || automaticClutchTimer > 0f;
        public bool IsRevLimiterActive => engineRpm >= limiterStartRpm;
        public float RpmTorqueMultiplier => engineRpm <= limiterStartRpm ? 1f : Mathf.Lerp(1f, 0.12f, Mathf.InverseLerp(limiterStartRpm, redlineRpm, engineRpm));
        public float TorqueMultiplier
        {
            get
            {
                if (gear <= 0) return 0f;
                float ratio = gear == -1 ? reverseRatio : GetRatio(gear);
                float first = gear == -1 ? reverseRatio : GetRatio(1);
                float lowest = GetRatio(forwardGearCount);
                float ratioFactor = Mathf.Lerp(0.72f, 1.48f, Mathf.InverseLerp(lowest, first, ratio));
                return ratioFactor * clutchEngagement * RpmTorqueMultiplier;
            }
        }
        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            engine = GetComponent<VehicleEngineController>();
            forwardGearCount = Mathf.Clamp(forwardGearCount, 4, 8);
            ValidateRatios();
            engineRpm = idleRpm;
        }
        private void Update()
        {
            if (vehicle == null) return;
            if (engine == null) engine = GetComponent<VehicleEngineController>();
            if (engine != null && !engine.CanDrive)
            {
                engineRpm = engine.IsStarting ? 260f : 0f;
                return;
            }
            float speed = vehicle.SpeedKph, throttle = vehicle.ThrottleInput;
            if (automaticClutchTimer > 0f)
            {
                automaticClutchTimer = Mathf.Max(0f, automaticClutchTimer - Time.deltaTime);
                clutchEngagement = automaticClutchTimer > 0f ? 0.12f : 1f;
            }
            else clutchEngagement = automatic ? 1f : (manualClutchPressed ? 0.08f : 1f);
            if (speed < 2f && throttle < -0.1f && (automatic || manualClutchPressed)) SetGear(-1, false);
            else if (gear == -1 && (throttle > 0.1f || speed >= 2f) && (automatic || manualClutchPressed)) SetGear(1, automatic);
            if (automatic && Time.time >= nextShiftTime && gear > 0)
            {
                int index = gear - 1;
                if (gear < forwardGearCount && index < shiftUpSpeedKph.Length && speed >= shiftUpSpeedKph[index]) ShiftTo(gear + 1, true);
                else if (gear > 1 && index < shiftDownSpeedKph.Length && speed <= shiftDownSpeedKph[index]) ShiftTo(gear - 1, true);
            }
            float speedRatio = gear <= 0 ? 0f : Mathf.Clamp01(speed / Mathf.Max(12f, GearSpeedLimitKph(vehicle.MaxSpeedKph)));
            float load = vehicle.EngineLoad01;
            float targetRpm = gear <= 0 ? idleRpm + load * 2600f : Mathf.Lerp(idleRpm, redlineRpm + 250f, Mathf.Clamp01(speedRatio * 0.78f + load * 0.42f));
            if (IsClutchPressed) targetRpm = Mathf.Max(targetRpm, idleRpm + load * 3100f);
            engineRpm = Mathf.MoveTowards(engineRpm, targetRpm, (targetRpm > engineRpm ? 5200f : 7200f) * Time.deltaTime);
            engineRpm = Mathf.Clamp(engineRpm, idleRpm, redlineRpm + 250f);
        }
        public float GearSpeedLimitKph(float vehicleMaxSpeed)
        {
            if (gear == -1) return 38f;
            if (gear == 0) return vehicleMaxSpeed;
            return Mathf.Max(18f, vehicleMaxSpeed * Mathf.Clamp(GetRatio(forwardGearCount) / GetRatio(gear), 0.22f, 1f));
        }
        public bool SetAutomatic(bool enabled)
        {
            automatic = enabled; manualClutchPressed = false; clutchEngagement = 1f;
            if (automatic && gear == 0) SetGear(1, false);
            return automatic;
        }
        public bool SetClutchPedal(bool pressed)
        { if (automatic) return false; manualClutchPressed = pressed; return true; }
        public bool ToggleClutch()
        { if (automatic) return false; manualClutchPressed = !manualClutchPressed; return manualClutchPressed; }
        public bool ShiftUp()
        {
            if (automatic || !manualClutchPressed || Time.time < nextShiftTime || gear < 1 || gear >= forwardGearCount) return false;
            ShiftTo(gear + 1, false); return true;
        }
        public bool ShiftDown()
        {
            if (automatic || !manualClutchPressed || Time.time < nextShiftTime || gear <= 1) return false;
            ShiftTo(gear - 1, false); return true;
        }
        public bool SelectNeutral()
        {
            if ((vehicle != null && vehicle.SpeedKph > 4f) || (!automatic && !manualClutchPressed)) return false;
            SetGear(0, false); engineRpm = idleRpm; return true;
        }
        public bool SelectReverse()
        {
            if ((vehicle != null && vehicle.SpeedKph > 2f) || (!automatic && !manualClutchPressed)) return false;
            SetGear(-1, automatic); return true;
        }
        public void ConfigureGearRatios(float[] ratios, float newFinalDriveRatio, float newReverseRatio)
        {
            if (ratios == null || ratios.Length < 4) return;
            forwardGearCount = Mathf.Clamp(ratios.Length, 4, 8);
            forwardGearRatios = new float[forwardGearCount];
            System.Array.Copy(ratios, forwardGearRatios, forwardGearCount);
            finalDriveRatio = Mathf.Clamp(newFinalDriveRatio, 1f, 8f);
            reverseRatio = Mathf.Clamp(newReverseRatio, 1f, 6f);
            ValidateRatios(); gear = Mathf.Clamp(gear, 1, forwardGearCount);
        }
        private float GetRatio(int requestedGear)
        { return forwardGearRatios[Mathf.Clamp(requestedGear - 1, 0, forwardGearRatios.Length - 1)] * finalDriveRatio; }
        private void ValidateRatios()
        {
            if (forwardGearRatios == null || forwardGearRatios.Length < 4) forwardGearRatios = new float[] { 3.20f, 2.10f, 1.45f, 1.00f, 0.82f, 0.68f };
            forwardGearCount = Mathf.Clamp(forwardGearCount, 4, Mathf.Min(8, forwardGearRatios.Length));
            for (int i = 0; i < forwardGearCount; i++) forwardGearRatios[i] = Mathf.Clamp(forwardGearRatios[i], 0.1f, 6f);
            finalDriveRatio = Mathf.Clamp(finalDriveRatio, 1f, 8f); reverseRatio = Mathf.Clamp(reverseRatio, 1f, 6f);
            redlineRpm = Mathf.Max(1500f, redlineRpm); limiterStartRpm = Mathf.Clamp(limiterStartRpm, idleRpm + 100f, redlineRpm);
        }
        private void ShiftTo(int nextGear, bool autoClutch)
        {
            if (nextGear == gear) return;
            SetGear(Mathf.Clamp(nextGear, 1, forwardGearCount), autoClutch);
            nextShiftTime = Time.time + shiftCooldown;
        }
        private void SetGear(int nextGear, bool autoClutch)
        {
            if (gear == nextGear) return; gear = nextGear;
            if (autoClutch) { automaticClutchTimer = automaticShiftClutchTime; clutchEngagement = 0.12f; }
        }
    }
}