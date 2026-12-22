using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Offline per-vehicle upgrade progression persisted with PlayerPrefs.</summary>
    public sealed class VehicleUpgradeSystem : MonoBehaviour
    {
        private const int MaxLevel = 5;
        private const string EnginePrefix = "PSR_Upgrade_Engine_";
        private const string HandlingPrefix = "PSR_Upgrade_Handling_";
        private const string BrakesPrefix = "PSR_Upgrade_Brakes_";
        private const string SuspensionPrefix = "PSR_Upgrade_Suspension_";
        private static readonly int[] Costs = { 2500, 5000, 9000, 15000, 24000 };

        public int EngineLevel(string vehicleId) => GetLevel(EnginePrefix, vehicleId);
        public int HandlingLevel(string vehicleId) => GetLevel(HandlingPrefix, vehicleId);
        public int BrakesLevel(string vehicleId) => GetLevel(BrakesPrefix, vehicleId);
        public int SuspensionLevel(string vehicleId) => GetLevel(SuspensionPrefix, vehicleId);
        public int NextUpgradeCost(string vehicleId, UpgradeType type)
        {
            if (!System.Enum.IsDefined(typeof(UpgradeType), type) || string.IsNullOrWhiteSpace(vehicleId)) return 0;
            int level = GetLevel(Prefix(type), vehicleId);
            return level >= MaxLevel ? 0 : Costs[level];
        }

        public bool TryUpgrade(string vehicleId, UpgradeType type, PlayerProgression progression)
        {
            if (string.IsNullOrWhiteSpace(vehicleId) || progression == null ||
                !System.Enum.IsDefined(typeof(UpgradeType), type)) return false;
            string prefix = Prefix(type);
            int level = GetLevel(prefix, vehicleId);
            if (level >= MaxLevel) return false;
            return progression.TryPurchaseUpgrade(Costs[level], prefix + vehicleId, level + 1);
        }

        public void ApplyTo(ArcadeVehicleController controller, VehicleDefinition vehicle)
        {
            if (controller == null || vehicle == null) return;
            float engine = EngineLevel(vehicle.id) * 0.07f;
            float handling = Mathf.Clamp01(vehicle.handling + HandlingLevel(vehicle.id) * 0.06f);
            float brakes = BrakesLevel(vehicle.id) * 0.08f;
            int suspensionLevel = SuspensionLevel(vehicle.id);
            controller.ApplyGarageStats(
                Mathf.Lerp(6500f, 14500f, vehicle.acceleration) * (1f + engine),
                Mathf.Lerp(140f, 330f, vehicle.topSpeed) * (1f + engine * 0.45f),
                handling,
                11000f * (1f + brakes));
            VehicleSuspensionController suspension = controller.GetComponent<VehicleSuspensionController>();
            if (suspension == null) suspension = controller.gameObject.AddComponent<VehicleSuspensionController>();
            suspension.ApplyGarageUpgradeLevel(suspensionLevel);
        }

        private static int GetLevel(string prefix, string vehicleId) =>
            string.IsNullOrEmpty(vehicleId) ? 0 : Mathf.Clamp(PlayerPrefs.GetInt(prefix + vehicleId, 0), 0, MaxLevel);

        private static string Prefix(UpgradeType type)
        {
            switch (type)
            {
                case UpgradeType.Engine: return EnginePrefix;
                case UpgradeType.Handling: return HandlingPrefix;
                case UpgradeType.Brakes: return BrakesPrefix;
                case UpgradeType.Suspension: return SuspensionPrefix;
                default: return EnginePrefix;
            }
        }
    }

    public enum UpgradeType { Engine, Handling, Brakes, Suspension }
}
