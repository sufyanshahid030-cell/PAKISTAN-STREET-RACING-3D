using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleLightingFaultProfile : MonoBehaviour
    {
        private const string SavePrefix = "PSR_LightingFaults_";
        public const int RepairPrice = 2200;
        [SerializeField] private bool headlightFuse = true;
        [SerializeField] private bool signalFuse = true;
        [SerializeField] private bool rearFuse = true;
        [SerializeField, Range(0f, 100f)] private float indicatorRelayHealth = 100f;
        [SerializeField] private int failedBulbMask;
        private GarageSelection garage;
        private string vehicleId = "starter";

        public bool HeadlightFuseGood => headlightFuse;
        public bool SignalFuseGood => signalFuse;
        public bool RearFuseGood => rearFuse;
        public float IndicatorRelayHealth => indicatorRelayHealth;
        public bool HasFault => !headlightFuse || !signalFuse || !rearFuse ||
            indicatorRelayHealth < 99.5f || failedBulbMask != 0;
        public bool IsBulbWorking(int index) => index >= 0 && index < 4 && (failedBulbMask & (1 << index)) == 0;

        private void Awake()
        {
            garage = GetComponent<GarageSelection>();
        }

        private void Start()
        {
            ResolveVehicleId();
            Load();
        }

        private void Update()
        {
            if (garage == null || garage.SelectedVehicle == null ||
                string.IsNullOrWhiteSpace(garage.SelectedVehicle.id) ||
                garage.SelectedVehicle.id == vehicleId) return;
            Save();
            vehicleId = garage.SelectedVehicle.id;
            Load();
        }

        public void ApplyImpact(float impactSpeedKph)
        {
            if (float.IsNaN(impactSpeedKph) || float.IsInfinity(impactSpeedKph) || impactSpeedKph < 30f) return;
            if (impactSpeedKph >= 52f) headlightFuse = false;
            if (impactSpeedKph >= 60f)
            {
                signalFuse = false;
                indicatorRelayHealth = Mathf.Max(0f, indicatorRelayHealth - 35f);
            }
            if (impactSpeedKph >= 68f) rearFuse = false;
            if (impactSpeedKph >= 42f)
            {
                int bulbIndex = Mathf.Clamp(Mathf.FloorToInt(impactSpeedKph / 7f) % 4, 0, 3);
                failedBulbMask |= 1 << bulbIndex;
            }
            Save();
        }

        public bool TryRepair(PlayerProgression wallet)
        {
            if (!HasFault || wallet == null || !wallet.TrySpendCash(RepairPrice)) return false;
            headlightFuse = true;
            signalFuse = true;
            rearFuse = true;
            indicatorRelayHealth = 100f;
            failedBulbMask = 0;
            Save();
            return true;
        }

        private void ResolveVehicleId()
        {
            if (garage != null && garage.SelectedVehicle != null &&
                !string.IsNullOrWhiteSpace(garage.SelectedVehicle.id))
                vehicleId = garage.SelectedVehicle.id;
        }

        private void Load()
        {
            string raw = PlayerPrefs.GetString(SavePrefix + vehicleId, "");
            if (string.IsNullOrEmpty(raw))
            {
                headlightFuse = signalFuse = rearFuse = true;
                indicatorRelayHealth = 100f;
                failedBulbMask = 0;
                return;
            }
            string[] values = raw.Split('|');
            if (values.Length != 5) return;
            headlightFuse = values[0] == "1";
            signalFuse = values[1] == "1";
            rearFuse = values[2] == "1";
            float.TryParse(values[3], System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out indicatorRelayHealth);
            int.TryParse(values[4], out failedBulbMask);
            indicatorRelayHealth = Mathf.Clamp(indicatorRelayHealth, 0f, 100f);
            failedBulbMask &= 15;
        }

        private void Save()
        {
            string value = (headlightFuse ? "1" : "0") + "|" +
                (signalFuse ? "1" : "0") + "|" + (rearFuse ? "1" : "0") + "|" +
                indicatorRelayHealth.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "|" +
                failedBulbMask;
            PlayerPrefs.SetString(SavePrefix + vehicleId, value);
            PlayerPrefs.Save();
        }

        private void OnDisable() => Save();
        private void OnApplicationPause(bool paused) { if (paused) Save(); }
    }
}