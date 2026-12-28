using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Collider))]
    public sealed class VehicleWorkshopService : MonoBehaviour
    {
        [SerializeField] private string serviceName = "Roadside Auto Workshop";
        [SerializeField] private bool offersTyres = true;
        private VehicleConditionController nearbyVehicle;
        // Track every collider independently because vehicles use compound colliders.
        private readonly Dictionary<int, VehicleConditionController> vehiclesInZone =
            new Dictionary<int, VehicleConditionController>();
        private readonly List<int> staleColliderIds = new List<int>();
        public string ServiceName => serviceName;
        public bool OffersTyres => offersTyres;
        public VehicleConditionController NearbyVehicle => nearbyVehicle;

        public void Configure(string displayName, bool tyreService)
        {
            serviceName = string.IsNullOrWhiteSpace(displayName) ? "Roadside Auto Workshop" : displayName;
            offersTyres = tyreService;
        }

        public bool CanService => CanServiceVehicle(nearbyVehicle);

        public bool CanServiceVehicle(VehicleConditionController target)
        {
            if (target == null || Vector3.Distance(transform.position, target.transform.position) > 28f) return false;
            ArcadeVehicleController controller = target.GetComponent<ArcadeVehicleController>();
            return controller != null && controller.SpeedKph <= 1.5f;
        }

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other) => TrackVehicleCollider(other);
        private void OnTriggerStay(Collider other) => TrackVehicleCollider(other);

        private void OnTriggerExit(Collider other)
        {
            if (other != null) vehiclesInZone.Remove(other.GetInstanceID());
            RefreshNearbyVehicle();
        }

        private void TrackVehicleCollider(Collider other)
        {
            if (other == null) return;
            int colliderId = other.GetInstanceID();
            VehicleConditionController found = other.GetComponentInParent<VehicleConditionController>();
            if (found == null) vehiclesInZone.Remove(colliderId);
            else vehiclesInZone[colliderId] = found;
            RefreshNearbyVehicle();
        }

        private void RefreshNearbyVehicle()
        {
            nearbyVehicle = null;
            float nearestDistance = float.PositiveInfinity;
            staleColliderIds.Clear();
            foreach (KeyValuePair<int, VehicleConditionController> entry in vehiclesInZone)
            {
                VehicleConditionController candidate = entry.Value;
                if (candidate == null) { staleColliderIds.Add(entry.Key); continue; }
                if (!CanServiceVehicle(candidate)) continue;
                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearbyVehicle = candidate;
                }
            }
            for (int i = 0; i < staleColliderIds.Count; i++)
                vehiclesInZone.Remove(staleColliderIds[i]);
        }

        private void OnDisable()
        {
            vehiclesInZone.Clear();
            nearbyVehicle = null;
        }

        public bool TryRepair(PlayerProgression wallet) => TryRepairVehicle(nearbyVehicle, wallet);

        public bool TryRepairVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target) || !target.NeedsRepair) return false;
            int amount = target.RepairQuote();
            if (!target.TryRepair(wallet)) return false;
            RecordService(target, "Body repair", amount);
            return true;
        }

        public bool TryReplaceTyres(PlayerProgression wallet) => TryReplaceTyresVehicle(nearbyVehicle, wallet);

        public bool TryReplaceTyresVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target) || !offersTyres || !target.NeedsTyres) return false;
            int amount = target.TyreQuote();
            if (!target.TryReplaceTyres(wallet)) return false;
            RecordService(target, "Tyre replacement", amount);
            return true;
        }

        public bool TryChangeOil(PlayerProgression wallet) => TryChangeOilVehicle(nearbyVehicle, wallet);

        public bool TryChangeOilVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target) || !target.NeedsOilService) return false;
            int amount = target.OilChangeQuote();
            if (!target.TryChangeOil(wallet)) return false;
            RecordService(target, "Engine oil change", amount);
            return true;
        }

        public bool TryServiceCoolingSystem(PlayerProgression wallet) =>
            TryServiceCoolingSystemVehicle(nearbyVehicle, wallet);

        public bool TryServiceCoolingSystemVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target) || !target.NeedsCoolingService) return false;
            int amount = target.CoolingSystemQuote();
            if (!target.TryServiceCoolingSystem(wallet)) return false;
            RecordService(target, "Radiator / coolant service", amount);
            return true;
        }

        public bool TryJumpStartBattery(PlayerProgression wallet) =>
            TryJumpStartBatteryVehicle(nearbyVehicle, wallet);

        public bool TryJumpStartBatteryVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target)) return false;
            VehicleEngineController engine = target.GetComponent<VehicleEngineController>();
            if (engine == null || !engine.TryJumpStart(wallet)) return false;
            RecordService(target, "Battery jump start", VehicleEngineController.JumpStartPrice);
            return true;
        }

        public bool TryRepairLightingFaults(PlayerProgression wallet) =>
            TryRepairLightingFaultsVehicle(nearbyVehicle, wallet);

        public bool TryRepairLightingFaultsVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target)) return false;
            VehicleLightingFaultProfile lighting = target.GetComponent<VehicleLightingFaultProfile>();
            if (lighting == null || !lighting.TryRepair(wallet)) return false;
            RecordService(target, "Lighting and fuse repair", VehicleLightingFaultProfile.RepairPrice);
            return true;
        }

        public bool TryRepairElectricalSystem(PlayerProgression wallet) =>
            TryRepairElectricalSystemVehicle(nearbyVehicle, wallet);

        public bool TryRepairElectricalSystemVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target)) return false;
            VehicleEngineController engine = target.GetComponent<VehicleEngineController>();
            if (engine == null || !engine.TryRepairElectricalSystem(wallet)) return false;
            RecordService(target, "Alternator and wiring repair", VehicleEngineController.ElectricalRepairPrice);
            return true;
        }

        public bool TryReplaceBattery(PlayerProgression wallet) =>
            TryReplaceBatteryVehicle(nearbyVehicle, wallet);

        public bool TryReplaceBatteryVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target)) return false;
            VehicleEngineController engine = target.GetComponent<VehicleEngineController>();
            if (engine == null || !engine.TryReplaceBattery(wallet)) return false;
            RecordService(target, "Battery replacement", VehicleEngineController.BatteryReplacementPrice);
            return true;
        }

        public bool TryFullService(PlayerProgression wallet) => TryFullServiceVehicle(nearbyVehicle, wallet);

        public bool TryFullServiceVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            if (!CanServiceVehicle(target) ||
                !(target.NeedsRepair || target.NeedsTyres || target.NeedsOilService || target.NeedsCoolingService)) return false;
            int amount = target.RepairQuote() + target.TyreQuote() +
                target.OilChangeQuote() + target.CoolingSystemQuote();
            if (!target.TryFullService(wallet)) return false;
            RecordService(target, "Full vehicle service", amount);
            return true;
        }

        private void RecordService(VehicleConditionController target, string service, int amount)
        {
            if (target == null || amount <= 0) return;
            VehicleServiceLedger.Record(serviceName, target.VehicleId, service, amount);
        }
    }
}
