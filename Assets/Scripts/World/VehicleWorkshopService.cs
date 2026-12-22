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

        public bool CanService => nearbyVehicle != null &&
            nearbyVehicle.GetComponent<ArcadeVehicleController>() != null &&
            nearbyVehicle.GetComponent<ArcadeVehicleController>().SpeedKph <= 1.5f;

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

        public bool TryRepair(PlayerProgression wallet)
        {
            return CanService && nearbyVehicle.NeedsRepair && nearbyVehicle.TryRepair(wallet);
        }

        public bool TryReplaceTyres(PlayerProgression wallet)
        {
            return CanService && offersTyres && nearbyVehicle.NeedsTyres && nearbyVehicle.TryReplaceTyres(wallet);
        }

        public bool TryFullService(PlayerProgression wallet)
        {
            return CanService && nearbyVehicle.NeedsRepair &&
                (nearbyVehicle.NeedsTyres ? nearbyVehicle.TryFullService(wallet) : nearbyVehicle.TryRepair(wallet));
        }
    }
}
