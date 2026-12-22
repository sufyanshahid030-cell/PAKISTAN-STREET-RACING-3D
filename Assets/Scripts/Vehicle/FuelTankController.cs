using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Distance-based fuel use for a player vehicle. Attach beside ArcadeVehicleController.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class FuelTankController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float capacityLitres = 42f;
        [SerializeField, Min(0f)] private float currentLitres = 32f;
        [SerializeField, Min(0f)] private float litresPer100Km = 8.5f;
        [SerializeField, Min(0f)] private float idleLitresPerMinute = 0.025f;
        private const string FuelSavePrefix = "PSR_VehicleFuel_";

        private Rigidbody body;
        private ArcadeVehicleController vehicle;
        private VehicleEngineController engine;
        private GarageSelection garage;
        private string vehicleId = "starter";
        private float lastSavedLitres = -1f;
        public float CapacityLitres => Mathf.Max(1f, capacityLitres);
        public float CurrentLitres => Mathf.Clamp(currentLitres, 0f, CapacityLitres);
        public float Fuel01 => CurrentLitres / CapacityLitres;
        public bool HasFuel => CurrentLitres > 0.001f;
        public event Action<float, float> FuelChanged;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            vehicle = GetComponent<ArcadeVehicleController>();
            engine = GetComponent<VehicleEngineController>();
            garage = GetComponent<GarageSelection>();
            capacityLitres = Mathf.Max(1f, capacityLitres);
            currentLitres = Mathf.Clamp(currentLitres, 0f, capacityLitres);
            ApplyEngineState();
        }

        private void OnEnable()
        {
            if (garage == null) garage = GetComponent<GarageSelection>();
            if (garage != null) garage.SelectionChanged += HandleVehicleSelectionChanged;
        }

        private void Start()
        {
            ResolveVehicleId();
            LoadFuel();
        }

        private void HandleVehicleSelectionChanged(VehicleDefinition definition, int paintIndex)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.id) ||
                definition.id == vehicleId) return;
            SaveFuel();
            vehicleId = definition.id;
            LoadFuel();
        }

        private void ResolveVehicleId()
        {
            if (garage == null) garage = GetComponent<GarageSelection>();
            if (garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id))
                vehicleId = garage.SelectedVehicle.id;
        }

        private void LoadFuel()
        {
            currentLitres = Mathf.Clamp(PlayerPrefs.GetFloat(FuelSavePrefix + vehicleId, currentLitres),
                0f, CapacityLitres);
            lastSavedLitres = currentLitres;
            ApplyEngineState();
            FuelChanged?.Invoke(CurrentLitres, CapacityLitres);
        }

        private void SaveFuel()
        {
            currentLitres = Mathf.Clamp(currentLitres, 0f, CapacityLitres);
            if (lastSavedLitres >= 0f && Mathf.Abs(currentLitres - lastSavedLitres) < 0.05f) return;
            PlayerPrefs.SetFloat(FuelSavePrefix + vehicleId, currentLitres);
            PlayerPrefs.Save();
            lastSavedLitres = currentLitres;
        }

        private void OnDisable()
        {
            SaveFuel();
            if (garage != null) garage.SelectionChanged -= HandleVehicleSelectionChanged;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveFuel();
        }

        private void FixedUpdate()
        {
            if (currentLitres <= 0f) { ApplyEngineState(); return; }
            bool engineRunning = engine == null || engine.CanDrive;
            if (!engineRunning) return;
            float roadSpeedMetersPerSecond = Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude;
            float distanceKm = roadSpeedMetersPerSecond * Time.fixedDeltaTime / 1000f;
            float movingUse = distanceKm * Mathf.Max(0f, litresPer100Km) / 100f;
            float idleUse = Mathf.Abs(vehicle != null ? vehicle.SpeedKph : 0f) < 1f
                ? Mathf.Max(0f, idleLitresPerMinute) * Time.fixedDeltaTime / 60f : 0f;
            float next = Mathf.Max(0f, currentLitres - movingUse - idleUse);
            if (!Mathf.Approximately(next, currentLitres))
            {
                currentLitres = next;
                ApplyEngineState();
                FuelChanged?.Invoke(CurrentLitres, CapacityLitres);
                if (Mathf.Abs(currentLitres - lastSavedLitres) >= 0.1f) SaveFuel();
            }
        }

        public float GetRefillLitres() => Mathf.Max(0f, CapacityLitres - CurrentLitres);

        public void AddFuel(float litres)
        {
            if (float.IsNaN(litres) || float.IsInfinity(litres) || litres <= 0f) return;
            currentLitres = Mathf.Clamp(currentLitres + litres, 0f, CapacityLitres);
            ApplyEngineState();
            FuelChanged?.Invoke(CurrentLitres, CapacityLitres);
            SaveFuel();
        }

        private void ApplyEngineState()
        {
            if (vehicle != null) vehicle.SetFuelCutoff(!HasFuel);
            if (engine == null) engine = GetComponent<VehicleEngineController>();
            if (engine != null) engine.SetFuelAvailable(HasFuel);
        }
    }
}
