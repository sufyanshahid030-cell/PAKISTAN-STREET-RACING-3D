using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Collider))]
    public sealed class VehicleWorkshopService : MonoBehaviour
    {
        [SerializeField] private string serviceName = "Roadside Auto Workshop";
        [SerializeField] private bool offersTyres = true;
        private VehicleConditionController nearbyVehicle;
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

        private void OnTriggerEnter(Collider other)
        {
            VehicleConditionController found = other.GetComponentInParent<VehicleConditionController>();
            if (found != null) nearbyVehicle = found;
        }

        private void OnTriggerExit(Collider other)
        {
            VehicleConditionController found = other.GetComponentInParent<VehicleConditionController>();
            if (found != null && found == nearbyVehicle) nearbyVehicle = null;
        }

        public bool TryRepair(PlayerProgression wallet) => TryRepairVehicle(nearbyVehicle, wallet);

        public bool TryRepairVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            return CanServiceVehicle(target) && target.NeedsRepair && target.TryRepair(wallet);
        }

        public bool TryReplaceTyres(PlayerProgression wallet) => TryReplaceTyresVehicle(nearbyVehicle, wallet);

        public bool TryReplaceTyresVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            return CanServiceVehicle(target) && offersTyres && target.NeedsTyres && target.TryReplaceTyres(wallet);
        }

        public bool TryChangeOil(PlayerProgression wallet) => CanService && nearbyVehicle != null && nearbyVehicle.NeedsOilService && nearbyVehicle.TryChangeOil(wallet);

        public bool TryServiceCoolingSystem(PlayerProgression wallet) => CanService && nearbyVehicle != null && nearbyVehicle.NeedsCoolingService && nearbyVehicle.TryServiceCoolingSystem(wallet);

        public bool TryJumpStartBattery(PlayerProgression wallet)
        {
            if (!CanServiceVehicle(nearbyVehicle)) return false;
            VehicleEngineController engine = nearbyVehicle.GetComponent<VehicleEngineController>();
            return engine != null && engine.TryJumpStart(wallet);
        }

        public bool TryRepairLightingFaults(PlayerProgression wallet)
        {
            if (!CanServiceVehicle(nearbyVehicle)) return false;
            VehicleLightingFaultProfile lighting = nearbyVehicle.GetComponent<VehicleLightingFaultProfile>();
            return lighting != null && lighting.TryRepair(wallet);
        }

        public bool TryRepairElectricalSystem(PlayerProgression wallet)
        {
            if (!CanServiceVehicle(nearbyVehicle)) return false;
            VehicleEngineController engine = nearbyVehicle.GetComponent<VehicleEngineController>();
            return engine != null && engine.TryRepairElectricalSystem(wallet);
        }

        public bool TryReplaceBattery(PlayerProgression wallet)
        {
            if (!CanServiceVehicle(nearbyVehicle)) return false;
            VehicleEngineController engine = nearbyVehicle.GetComponent<VehicleEngineController>();
            return engine != null && engine.TryReplaceBattery(wallet);
        }

        public bool TryFullService(PlayerProgression wallet) => TryFullServiceVehicle(nearbyVehicle, wallet);

        public bool TryFullServiceVehicle(VehicleConditionController target, PlayerProgression wallet)
        {
            return CanServiceVehicle(target) && (target.NeedsRepair || target.NeedsTyres || target.NeedsOilService || target.NeedsCoolingService) &&
                target.TryFullService(wallet);
        }
    }
}
