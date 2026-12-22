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
        [SerializeField, Range(0f, 100f)] private float bodyHealth = 100f;
        [SerializeField, Range(0f, 100f)] private float tyreHealth = 100f;
        [SerializeField, Range(0f, 100f)] private float oilHealth = 100f;
        [SerializeField, Min(0f)] private float odometerKm;
        [SerializeField, Min(0.001f)] private float oilWearPerKm = 0.02f;
        private float unsavedDistanceKm;
        [SerializeField, Min(5f)] private float impactThresholdKph = 18f;
        [SerializeField, Min(0.1f)] private float damagePerKph = 1.15f;
        [SerializeField, Min(0f)] private float collisionCooldown = 0.65f;
        private ArcadeVehicleController vehicle;
        private GarageSelection garage;
        private string vehicleId = "starter";
        private float nextDamageTime;

        public string VehicleId => vehicleId;
        public float BodyHealth => bodyHealth;
        public float TyreHealth => tyreHealth;
        public float OilHealth => oilHealth;
        public float OdometerKm => odometerKm;
        public bool NeedsOilService => oilHealth < 99.99f;
        public bool HasPuncture => tyreHealth <= 0.01f;
        public bool NeedsRepair => bodyHealth < 99.99f;
        public bool NeedsTyres => tyreHealth < 99.99f;
        public bool IsRoadworthy => bodyHealth >= 25f && tyreHealth > 0.01f;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            garage = GetComponent<GarageSelection>();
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
            ApplyHandling();
        }

        private void Update()
        {
            if (vehicle != null && vehicle.SpeedKph > 0.5f)
            {
                float travelled = vehicle.SpeedKph * Time.deltaTime / 3600f;
                odometerKm += travelled;
                oilHealth = Mathf.Max(0f, oilHealth - travelled * Mathf.Max(0.001f, oilWearPerKm));
                unsavedDistanceKm += travelled;
                if (unsavedDistanceKm >= 1f) { Save(); unsavedDistanceKm = 0f; }
                ApplyHandling();
            }
            if (garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id) &&
                garage.SelectedVehicle.id != vehicleId)
            {
                vehicleId = garage.SelectedVehicle.id;
                bodyHealth = Mathf.Clamp(PlayerPrefs.GetFloat(HealthPrefix + vehicleId, 100f), 0f, 100f);
                tyreHealth = Mathf.Clamp(PlayerPrefs.GetFloat(TyrePrefix + vehicleId, 100f), 0f, 100f);
                oilHealth = Mathf.Clamp(PlayerPrefs.GetFloat(OilPrefix + vehicleId, 100f), 0f, 100f);
                odometerKm = Mathf.Max(0f, PlayerPrefs.GetFloat(OdometerPrefix + vehicleId, 0f));
                unsavedDistanceKm = 0f;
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
            if (impactSpeedKph >= impactThresholdKph * 1.65f)
                tyreHealth = Mathf.Max(0f, tyreHealth - Mathf.Clamp((impactSpeedKph - impactThresholdKph) * 2.2f, 8f, 65f));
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

        public bool TryFullService(PlayerProgression progression)
        {
            long total = (long)RepairQuote() + TyreQuote() + OilChangeQuote();
            if (total <= 0 || total > int.MaxValue || progression == null ||
                !progression.TrySpendCash((int)total)) return false;
            bodyHealth = 100f;
            tyreHealth = 100f;
            oilHealth = 100f;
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

        private void ApplyHandling()
        {
            if (vehicle == null) return;
            vehicle.ApplyConditionMultipliers(
                Mathf.Lerp(0.45f, 1f, bodyHealth / 100f),
                Mathf.Lerp(0.35f, 1f, tyreHealth / 100f));
            vehicle.ApplyEngineConditionMultiplier(Mathf.Lerp(0.55f, 1f, oilHealth / 100f));
        }

        private void Save()
        {
            PlayerPrefs.SetFloat(HealthPrefix + vehicleId, bodyHealth);
            PlayerPrefs.SetFloat(TyrePrefix + vehicleId, tyreHealth);
            PlayerPrefs.SetFloat(OilPrefix + vehicleId, oilHealth);
            PlayerPrefs.SetFloat(OdometerPrefix + vehicleId, odometerKm);
            PlayerPrefs.Save();
        }
    }
}
