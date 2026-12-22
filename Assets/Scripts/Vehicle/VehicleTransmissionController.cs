using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleTransmissionController : MonoBehaviour
    {
        [SerializeField] private bool automatic = true;
        [SerializeField, Range(4, 8)] private int forwardGearCount = 6;
        [SerializeField, Min(500f)] private float idleRpm = 850f;
        [SerializeField, Min(1500f)] private float redlineRpm = 6500f;
        [SerializeField, Min(0.1f)] private float shiftCooldown = 0.32f;
        [SerializeField] private float[] shiftUpSpeedKph = { 32f, 58f, 88f, 122f, 158f, 190f, 220f };
        [SerializeField] private float[] shiftDownSpeedKph = { 0f, 18f, 42f, 68f, 98f, 132f, 166f };
        private ArcadeVehicleController vehicle;
        private int gear = 1;
        private float nextShiftTime;
        private float engineRpm;

        public bool IsAutomatic => automatic;
        public int CurrentGear => gear;
        public string GearLabel => gear == -1 ? "R" : gear == 0 ? "N" : gear.ToString();
        public float EngineRpm => engineRpm;
        public float RedlineRpm => redlineRpm;
        public float TorqueMultiplier
        {
            get
            {
                if (gear <= 0) return gear == -1 ? 0.62f : 0f;
                return Mathf.Lerp(1.48f, 0.72f, (gear - 1f) / Mathf.Max(1f, forwardGearCount - 1f));
            }
        }

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            forwardGearCount = Mathf.Clamp(forwardGearCount, 4, 8);
            engineRpm = idleRpm;
        }

        private void Update()
        {
            if (vehicle == null) return;
            float speed = vehicle.SpeedKph;
            float throttle = vehicle.ThrottleInput;
            if (speed < 2f && throttle < -0.1f) gear = -1;
            else if (gear == -1 && (throttle > 0.1f || speed >= 2f)) gear = 1;
            if (automatic && Time.time >= nextShiftTime && gear > 0)
            {
                int maxIndex = Mathf.Min(forwardGearCount - 1, shiftUpSpeedKph.Length - 1);
                if (gear <= maxIndex && speed >= shiftUpSpeedKph[gear - 1] && gear < forwardGearCount)
                    ShiftTo(gear + 1);
                else if (gear > 1 && gear - 1 < shiftDownSpeedKph.Length && speed <= shiftDownSpeedKph[gear - 2])
                    ShiftTo(gear - 1);
            }
            float ratio = gear <= 0 ? 0f : Mathf.InverseLerp(0f, Mathf.Max(18f, GearSpeedLimitKph(vehicle.MaxSpeedKph)), speed);
            float load = vehicle.EngineLoad01;
            float targetRpm = gear <= 0 ? idleRpm + load * 900f :
                Mathf.Lerp(idleRpm, redlineRpm, Mathf.Clamp01(ratio * 0.78f + load * 0.22f));
            engineRpm = Mathf.MoveTowards(engineRpm, targetRpm, (targetRpm > engineRpm ? 5200f : 7200f) * Time.deltaTime);
            if (engineRpm > redlineRpm) engineRpm = redlineRpm;
        }

        public float GearSpeedLimitKph(float vehicleMaxSpeed)
        {
            if (gear == -1) return 38f;
            if (gear == 0) return 0f;
            float fraction = (float)gear / Mathf.Max(1, forwardGearCount);
            return Mathf.Max(18f, vehicleMaxSpeed * Mathf.Lerp(0.22f, 1f, fraction));
        }

        public bool SetAutomatic(bool enabled)
        {
            automatic = enabled;
            if (automatic && gear == 0) ShiftTo(1);
            return automatic;
        }

        public bool ShiftUp()
        {
            if (automatic || Time.time < nextShiftTime || gear < 0 || gear >= forwardGearCount) return false;
            ShiftTo(gear + 1);
            return true;
        }

        public bool ShiftDown()
        {
            if (automatic || Time.time < nextShiftTime || gear <= 1) return false;
            ShiftTo(gear - 1);
            return true;
        }

        public bool SelectNeutral()
        {
            if (vehicle != null && vehicle.SpeedKph > 4f) return false;
            gear = 0;
            nextShiftTime = Time.time + shiftCooldown;
            engineRpm = idleRpm;
            return true;
        }

        private void ShiftTo(int nextGear)
        {
            int clamped = Mathf.Clamp(nextGear, 1, forwardGearCount);
            if (clamped == gear) return;
            gear = clamped;
            nextShiftTime = Time.time + shiftCooldown;
        }
    }
}