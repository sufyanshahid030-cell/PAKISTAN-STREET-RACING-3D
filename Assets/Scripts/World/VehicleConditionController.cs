using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleConditionController : MonoBehaviour
    {
        private const string HealthPrefix = "PSR_VehicleCondition_";
        private const string TyrePrefix = "PSR_VehicleTyres_";
        private const string OilPrefix = "PSR_VehicleOil_";
        private const string OdometerPrefix = "PSR_VehicleOdometer_";
        private const string CoolantPrefix = "PSR_VehicleCoolant_";
        private const string TemperaturePrefix = "PSR_VehicleTemperature_";
        [SerializeField, Range(0f, 100f)] private float bodyHealth = 100f;
        [SerializeField, Range(0f, 100f)] private float tyreHealth = 100f;
        [SerializeField, Range(0f, 100f)] private float oilHealth = 100f;
        [SerializeField, Min(0f)] private float odometerKm;
        [SerializeField, Min(0.001f)] private float oilWearPerKm = 0.02f;
        [SerializeField, Range(0f, 100f)] private float coolantHealth = 100f;
        [SerializeField, Range(20f, 130f)] private float engineTemperatureC = 25f;
        [SerializeField, Min(0f)] private float heatPerSecondAtFullLoad = 2.8f;
        [SerializeField, Min(0f)] private float coolingPerSecondAtSpeed = 1.4f;
        [SerializeField, Min(70f)] private float overheatThresholdC = 108f;
        [SerializeField, Min(0f)] private float overheatDamagePerSecond = 0.12f;
        private float overheatDamageAccumulator;
        private float unsavedDistanceKm;
        private float lastVehicleOdometerKm;
        private bool odometerBaselineReady;
        [SerializeField, Min(5f)] private float impactThresholdKph = 18f;
        [SerializeField, Min(0.1f)] private float damagePerKph = 1.15f;
        [SerializeField, Min(0f)] private float collisionCooldown = 0.65f;
        private ArcadeVehicleController vehicle;
        private GarageSelection garage;
        private VehicleThermalEffects thermalEffects;
        private string vehicleId = "starter";
        private float nextDamageTime;

        public string VehicleId => vehicleId;
        public float BodyHealth => bodyHealth;
        public float TyreHealth => tyreHealth;
        public float OilHealth => oilHealth;
        public float OdometerKm => odometerKm;
        public float CoolantHealth => coolantHealth;
        public float EngineTemperatureC => engineTemperatureC;
        public bool IsOverheating => engineTemperatureC >= overheatThresholdC;
        public bool NeedsCoolingService => coolantHealth < 99.99f;
        public bool NeedsOilService => oilHealth < 99.99f;
        public bool HasPuncture => tyreHealth <= 0.01f;
        public bool NeedsRepair => bodyHealth < 99.99f;
        public bool NeedsTyres => tyreHealth < 99.99f;
        public bool IsRoadworthy => bodyHealth >= 25f && tyreHealth > 0.01f;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            garage = GetComponent<GarageSelection>();
            thermalEffects = GetComponent<VehicleThermalEffects>();
            if (thermalEffects == null) thermalEffects = gameObject.AddComponent<VehicleThermalEffects>();
        }

        private void Start()
        {
            if (garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id))
                vehicleId = garage.SelectedVehicle.id;
            bodyHealth = Mathf.Clamp(PlayerPrefs.GetFloat(HealthPrefix + vehicleId, bodyHealth), 0f, 100f);
            tyreHealth = Mathf.Clamp(PlayerPrefs.GetFloat(TyrePrefix + vehicleId, tyreHealth), 0f, 100f);
            oilHealth = Mathf.Clamp(PlayerPrefs.GetFloat(OilPrefix + vehicleId, 100f), 0f, 100f);
            odometerKm = Mathf.Max(0f, PlayerPrefs.GetFloat(OdometerPrefix + vehicleId, 0f));
            coolantHealth = Mathf.Clamp(PlayerPrefs.GetFloat(CoolantPrefix + vehicleId, 100f), 0f, 100f);
            engineTemperatureC = Mathf.Clamp(PlayerPrefs.GetFloat(TemperaturePrefix + vehicleId, 25f), 20f, 130f);
            ApplyHandling();
        }

        private void Update()
        {
            UpdateEngineCooling();
            bool selectedVehicleChanged = garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id) &&
                garage.SelectedVehicle.id != vehicleId;
            // GarageSelection changes the controller's odometer before this Update runs.
            // Do not apply the newly selected car's mileage to the previous car's oil profile.
            if (vehicle != null && !selectedVehicleChanged)
            {
                float authoritativeOdometer = vehicle.OdometerKm;
                if (!odometerBaselineReady)
                {
                    // ArcadeVehicleController owns distance tracking; establish a baseline after both Start methods.
                    lastVehicleOdometerKm = authoritativeOdometer;
                    odometerKm = authoritativeOdometer;
                    odometerBaselineReady = true;
                }
                else
                {
                    float travelled = authoritativeOdometer - lastVehicleOdometerKm;
                    lastVehicleOdometerKm = authoritativeOdometer;
                    if (!float.IsNaN(travelled) && !float.IsInfinity(travelled) && travelled > 0f)
                    {
                        odometerKm = authoritativeOdometer;
                        oilHealth = Mathf.Max(0f, oilHealth - travelled * Mathf.Max(0.001f, oilWearPerKm));
                        unsavedDistanceKm += travelled;
                        if (unsavedDistanceKm >= 1f) { Save(); unsavedDistanceKm = 0f; }
                        ApplyHandling();
                    }
                    else odometerKm = authoritativeOdometer;
                }
            }
            if (garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id) &&
                garage.SelectedVehicle.id != vehicleId)
            {
                Save();
                vehicleId = garage.SelectedVehicle.id;
                bodyHealth = Mathf.Clamp(PlayerPrefs.GetFloat(HealthPrefix + vehicleId, 100f), 0f, 100f);
                tyreHealth = Mathf.Clamp(PlayerPrefs.GetFloat(TyrePrefix + vehicleId, 100f), 0f, 100f);
                oilHealth = Mathf.Clamp(PlayerPrefs.GetFloat(OilPrefix + vehicleId, 100f), 0f, 100f);
                odometerKm = Mathf.Max(0f, PlayerPrefs.GetFloat(OdometerPrefix + vehicleId, 0f));
                coolantHealth = Mathf.Clamp(PlayerPrefs.GetFloat(CoolantPrefix + vehicleId, 100f), 0f, 100f);
                engineTemperatureC = Mathf.Clamp(PlayerPrefs.GetFloat(TemperaturePrefix + vehicleId, 25f), 20f, 130f);
                overheatDamageAccumulator = 0f;
                unsavedDistanceKm = 0f;
                odometerBaselineReady = false;
                ApplyHandling();
            }
            ApplyHandling();
        }

        public void ApplyImpact(float impactSpeedKph)
        {
            if (Time.time < nextDamageTime || float.IsNaN(impactSpeedKph) ||
                float.IsInfinity(impactSpeedKph) || impactSpeedKph < impactThresholdKph) return;
            nextDamageTime = Time.time + collisionCooldown;
            float damage = Mathf.Clamp((impactSpeedKph - impactThresholdKph) * damagePerKph, 1f, 35f);
            bodyHealth = Mathf.Max(0f, bodyHealth - damage);
            VehicleEngineController electrical = GetComponent<VehicleEngineController>();
            if (electrical != null) electrical.ApplyElectricalImpact(impactSpeedKph);
            VehicleLightingController lighting = GetComponent<VehicleLightingController>();
            if (lighting != null) lighting.ApplyImpact(impactSpeedKph);
            if (impactSpeedKph >= impactThresholdKph * 1.65f)
            {
                tyreHealth = Mathf.Max(0f, tyreHealth - Mathf.Clamp((impactSpeedKph - impactThresholdKph) * 2.2f, 8f, 65f));
                coolantHealth = Mathf.Max(0f, coolantHealth - Mathf.Clamp((impactSpeedKph - impactThresholdKph) * 0.12f, 2f, 18f));
            }
            Save();
            ApplyHandling();
        }

        public int RepairQuote()
        {
            float missing = 100f - bodyHealth;
            return missing < 0.5f ? 0 : Mathf.Max(250, Mathf.CeilToInt(missing * 45f / 100f) * 100);
        }

        public int OilChangeQuote()
        {
            float missing = 100f - oilHealth;
            return missing < 0.5f ? 0 : 900;
        }

        public bool TryChangeOil(PlayerProgression progression)
        {
            int quote = OilChangeQuote();
            if (quote <= 0 || progression == null || !progression.TrySpendCash(quote)) return false;
            oilHealth = 100f;
            Save();
            ApplyHandling();
            return true;
        }

        public int CoolingSystemQuote() => NeedsCoolingService ? 1400 : 0;

        public bool TryServiceCoolingSystem(PlayerProgression progression)
        {
            int quote = CoolingSystemQuote();
            if (quote <= 0 || progression == null || !progression.TrySpendCash(quote)) return false;
            coolantHealth = 100f;
            engineTemperatureC = Mathf.Min(engineTemperatureC, 75f);
            Save();
            ApplyHandling();
            return true;
        }

        public int TyreQuote()
        {
            float missing = 100f - tyreHealth;
            return missing < 0.5f ? 0 : Mathf.Max(500, Mathf.CeilToInt(missing * 65f / 100f) * 100);
        }

        public bool TryRepair(PlayerProgression progression)
        {
            int quote = RepairQuote();
            if (quote <= 0 || progression == null || !progression.TrySpendCash(quote)) return false;
            bodyHealth = 100f;
            Save();
            ApplyHandling();
            return true;
        }

        public bool TryReplaceTyres(PlayerProgression progression)
        {
            int quote = TyreQuote();
            if (quote <= 0 || progression == null || !progression.TrySpendCash(quote)) return false;
            tyreHealth = 100f;
            Save();
            ApplyHandling();
            return true;
        }

        public bool TryUseBasicToolkit(PlayerRoadsideInventory inventory)
        {
            if (inventory == null || (!NeedsRepair && !NeedsTyres)) return false;
            if (!inventory.TryRemove("basic_toolkit", 1)) return false;
            bodyHealth = Mathf.Min(100f, bodyHealth + 15f);
            tyreHealth = Mathf.Min(100f, tyreHealth + 10f);
            Save();
            ApplyHandling();
            return true;
        }

        public bool TryFullService(PlayerProgression progression)
        {
            long total = (long)RepairQuote() + TyreQuote() + OilChangeQuote() + CoolingSystemQuote();
            if (total <= 0 || total > int.MaxValue || progression == null ||
                !progression.TrySpendCash((int)total)) return false;
            bodyHealth = 100f;
            tyreHealth = 100f;
            oilHealth = 100f;
            coolantHealth = 100f;
            engineTemperatureC = 25f;
            Save();
            ApplyHandling();
            return true;
        }

        private void OnDisable()
        {
            Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void UpdateEngineCooling()
        {
            if (vehicle == null) return;
            float load = vehicle.EngineLoad01;
            float speedCooling = Mathf.Clamp01(vehicle.SpeedKph / 90f) * coolingPerSecondAtSpeed;
            float coolantFactor = Mathf.Lerp(0.25f, 1f, coolantHealth / 100f);
            float oilFactor = Mathf.Lerp(0.55f, 1f, oilHealth / 100f);
            float heat = load * heatPerSecondAtFullLoad * (1.15f - coolantFactor * 0.15f) * (1.1f - oilFactor * 0.1f);
            float cooling = (0.35f + speedCooling + (load < 0.08f ? 1.2f : 0f)) * coolantFactor;
            engineTemperatureC = Mathf.Clamp(engineTemperatureC + (heat - cooling) * Time.deltaTime, 20f, 130f);
            if (thermalEffects != null) thermalEffects.SetThermalState(engineTemperatureC, coolantHealth, overheatThresholdC);
            if (IsOverheating)
            {
                overheatDamageAccumulator += (engineTemperatureC - overheatThresholdC) * overheatDamagePerSecond * Time.deltaTime;
                if (overheatDamageAccumulator >= 1f)
                {
                    float damage = Mathf.Floor(overheatDamageAccumulator);
                    bodyHealth = Mathf.Max(0f, bodyHealth - damage);
                    overheatDamageAccumulator -= damage;
                    Save();
                }
            }
            ApplyHandling();
        }

        private void ApplyHandling()
        {
            if (vehicle == null) return;
            vehicle.ApplyConditionMultipliers(
                Mathf.Lerp(0.45f, 1f, bodyHealth / 100f),
                Mathf.Lerp(0.35f, 1f, tyreHealth / 100f));
            float oilFactor = Mathf.Lerp(0.55f, 1f, oilHealth / 100f);
            float thermalFactor = IsOverheating ? Mathf.Lerp(0.55f, 0.82f, 1f - Mathf.InverseLerp(overheatThresholdC, 130f, engineTemperatureC)) : 1f;
            vehicle.ApplyEngineConditionMultiplier(oilFactor * thermalFactor);
        }

        private void Save()
        {
            PlayerPrefs.SetFloat(HealthPrefix + vehicleId, bodyHealth);
            PlayerPrefs.SetFloat(TyrePrefix + vehicleId, tyreHealth);
            PlayerPrefs.SetFloat(OilPrefix + vehicleId, oilHealth);
            PlayerPrefs.SetFloat(OdometerPrefix + vehicleId, odometerKm);
            PlayerPrefs.SetFloat(CoolantPrefix + vehicleId, coolantHealth);
            PlayerPrefs.SetFloat(TemperaturePrefix + vehicleId, engineTemperatureC);
            PlayerPrefs.Save();
        }
    }
}
