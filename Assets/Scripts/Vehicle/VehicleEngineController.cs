using UnityEngine;

namespace PakistanStreetRacing
{
    public enum VehicleEngineState { Off, Starting, Running, Stalled }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleEngineController : MonoBehaviour
    {
        private const string BatterySavePrefix = "PSR_VehicleBattery_";
        public const int JumpStartPrice = 1200;
        public const int BatteryReplacementPrice = 4500;
        [SerializeField] private bool startRunningOnSpawn = true;
        [SerializeField, Min(0.2f)] private float starterDuration = 1.15f;
        [SerializeField] private bool enableManualStall = true;
        [SerializeField, Min(0.1f)] private float stallDelay = 0.8f;
        [SerializeField, Min(0f)] private float stallSpeedKph = 3.5f;
        [SerializeField, Range(0f, 1f)] private float stallThrottleThreshold = 0.35f;
        [Header("Battery and Starter")]
        [SerializeField, Range(0f, 100f)] private float batteryChargePercent = 100f;
        [SerializeField, Range(0f, 100f)] private float starterChargeCostPercent = 2.5f;
        [SerializeField, Range(0f, 100f)] private float alternatorChargePerMinute = 0.18f;
        [SerializeField, Range(0f, 100f)] private float minimumStartChargePercent = 8f;
        private ArcadeVehicleController vehicle;
        private VehicleTransmissionController transmission;
        private FuelTankController fuelTank;
        private GarageSelection garage;
        private string vehicleId = "starter";
        private float lastSavedBattery = -1f;
        private bool fuelAvailable = true;
        private float startTimer;
        private float stallTimer;
        public VehicleEngineState State { get; private set; }
        public bool CanDrive => State == VehicleEngineState.Running;
        public bool IsStarting => State == VehicleEngineState.Starting;
        public float BatteryChargePercent => Mathf.Clamp(batteryChargePercent, 0f, 100f);
        public float StarterChargeCostPercent => Mathf.Max(0f, starterChargeCostPercent);
        public string StatusLabel => State == VehicleEngineState.Running ? "RUNNING" :
            State == VehicleEngineState.Starting ? "CRANKING" :
            State == VehicleEngineState.Stalled ? "STALLED" : "OFF";

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            transmission = GetComponent<VehicleTransmissionController>();
            fuelTank = GetComponent<FuelTankController>();
            garage = GetComponent<GarageSelection>();
            fuelAvailable = fuelTank == null || fuelTank.HasFuel;
            State = startRunningOnSpawn && fuelAvailable ? VehicleEngineState.Running :
                (fuelAvailable ? VehicleEngineState.Off : VehicleEngineState.Stalled);
        }

        private void Start()
        {
            ResolveVehicleId();
            batteryChargePercent = Mathf.Clamp(PlayerPrefs.GetFloat(BatterySavePrefix + vehicleId, batteryChargePercent), 0f, 100f);
            lastSavedBattery = batteryChargePercent;
            if (batteryChargePercent < minimumStartChargePercent && State == VehicleEngineState.Running)
            {
                State = VehicleEngineState.Stalled;
                if (vehicle != null) vehicle.SetThrottle(0f);
            }
        }

        private void Update()
        {
            if (State == VehicleEngineState.Running && !fuelAvailable)
            {
                State = VehicleEngineState.Stalled;
                if (vehicle != null) vehicle.SetThrottle(0f);
            }
            if (State == VehicleEngineState.Running)
                batteryChargePercent = Mathf.Clamp(batteryChargePercent + alternatorChargePerMinute * Time.deltaTime / 60f, 0f, 100f);
            if (Mathf.Abs(batteryChargePercent - lastSavedBattery) >= 0.5f) SaveBattery();
            if (State == VehicleEngineState.Starting)
            {
                startTimer -= Time.deltaTime;
                if (startTimer <= 0f) State = VehicleEngineState.Running;
                return;
            }
            if (State != VehicleEngineState.Running || !enableManualStall ||
                transmission == null || transmission.IsAutomatic)
            {
                stallTimer = 0f;
                return;
            }
            bool lugging = transmission.CurrentGear > 0 &&
                vehicle.SpeedKph <= stallSpeedKph &&
                vehicle.ThrottleInput >= stallThrottleThreshold &&
                !transmission.IsClutchPressed;
            stallTimer = lugging ? stallTimer + Time.deltaTime : 0f;
            if (stallTimer >= stallDelay)
            {
                State = VehicleEngineState.Stalled;
                stallTimer = 0f;
                vehicle.SetThrottle(0f);
            }
        }

        public bool StartEngine()
        {
            if (State == VehicleEngineState.Running || State == VehicleEngineState.Starting) return false;
            if (vehicle != null && vehicle.SpeedKph > 8f) return false;
            if (!fuelAvailable || (fuelTank != null && !fuelTank.HasFuel)) return false;
            if (batteryChargePercent < minimumStartChargePercent) return false;
            batteryChargePercent = Mathf.Max(0f, batteryChargePercent - starterChargeCostPercent);
            SaveBattery();
            State = VehicleEngineState.Starting;
            startTimer = starterDuration;
            stallTimer = 0f;
            return true;
        }

        public bool StopEngine()
        {
            if (State != VehicleEngineState.Running) return false;
            if (vehicle != null && vehicle.SpeedKph > 1.5f) return false;
            State = VehicleEngineState.Off;
            stallTimer = 0f;
            if (vehicle != null) vehicle.SetThrottle(0f);
            return true;
        }

        public void SetFuelAvailable(bool available)
        {
            fuelAvailable = available;
            if (!available && (State == VehicleEngineState.Running || State == VehicleEngineState.Starting))
            {
                State = VehicleEngineState.Stalled;
                startTimer = 0f;
                if (vehicle != null) vehicle.SetThrottle(0f);
            }
        }

        public bool TryJumpStart(PlayerProgression wallet)
        {
            if (wallet == null || State == VehicleEngineState.Running || State == VehicleEngineState.Starting ||
                (vehicle != null && vehicle.SpeedKph > 1.5f) || !fuelAvailable ||
                batteryChargePercent >= minimumStartChargePercent || !wallet.TrySpendCash(JumpStartPrice)) return false;
            batteryChargePercent = 25f;
            SaveBattery();
            return true;
        }

        public bool TryReplaceBattery(PlayerProgression wallet)
        {
            if (wallet == null || State == VehicleEngineState.Running || State == VehicleEngineState.Starting ||
                (vehicle != null && vehicle.SpeedKph > 1.5f) || batteryChargePercent >= 99.5f ||
                !wallet.TrySpendCash(BatteryReplacementPrice)) return false;
            batteryChargePercent = 100f;
            SaveBattery();
            return true;
        }

        private void ResolveVehicleId()
        {
            if (garage == null) garage = GetComponent<GarageSelection>();
            if (garage != null && garage.SelectedVehicle != null && !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id))
                vehicleId = garage.SelectedVehicle.id;
        }

        private void SaveBattery()
        {
            PlayerPrefs.SetFloat(BatterySavePrefix + vehicleId, BatteryChargePercent);
            PlayerPrefs.Save();
            lastSavedBattery = batteryChargePercent;
        }

        private void OnDisable() { SaveBattery(); }
        private void OnApplicationPause(bool paused) { if (paused) SaveBattery(); }

        public bool ToggleEngine()
        {
            if (State == VehicleEngineState.Running) return StopEngine();
            return StartEngine();
        }
    }
}
