using UnityEngine;

namespace PakistanStreetRacing
{
    public enum VehicleEngineState { Off, Starting, Running, Stalled }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleEngineController : MonoBehaviour
    {
        [SerializeField] private bool startRunningOnSpawn = true;
        [SerializeField, Min(0.2f)] private float starterDuration = 1.15f;
        [SerializeField] private bool enableManualStall = true;
        [SerializeField, Min(0.1f)] private float stallDelay = 0.8f;
        [SerializeField, Min(0f)] private float stallSpeedKph = 3.5f;
        [SerializeField, Range(0f, 1f)] private float stallThrottleThreshold = 0.35f;
        private ArcadeVehicleController vehicle;
        private VehicleTransmissionController transmission;
        private float startTimer;
        private float stallTimer;
        public VehicleEngineState State { get; private set; }
        public bool CanDrive => State == VehicleEngineState.Running;
        public bool IsStarting => State == VehicleEngineState.Starting;
        public string StatusLabel => State == VehicleEngineState.Running ? "RUNNING" :
            State == VehicleEngineState.Starting ? "CRANKING" :
            State == VehicleEngineState.Stalled ? "STALLED" : "OFF";

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            transmission = GetComponent<VehicleTransmissionController>();
            State = startRunningOnSpawn ? VehicleEngineState.Running : VehicleEngineState.Off;
        }

        private void Update()
        {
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

        public bool ToggleEngine()
        {
            if (State == VehicleEngineState.Running) return StopEngine();
            return StartEngine();
        }
    }
}
