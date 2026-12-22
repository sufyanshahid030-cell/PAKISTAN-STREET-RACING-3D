using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Fuel pump interaction. Vehicle must be inside the station trigger and fully stopped.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PetrolStation : MonoBehaviour
    {
        [SerializeField] private string stationName = "Pakistan Petrol Pump";
        [SerializeField, Min(1)] private int pricePerLitre = 280;
        [SerializeField, Min(0.1f)] private float maximumRefuelSpeedKph = 1.5f;
        private FuelTankController nearbyTank;
        private ArcadeVehicleController nearbyVehicle;

        public string StationName => stationName;
        public int PricePerLitre => Mathf.Max(1, pricePerLitre);

        public void Configure(string displayName, int price)
        {
            stationName = string.IsNullOrWhiteSpace(displayName) ? "Pakistan Petrol Pump" : displayName;
            pricePerLitre = Mathf.Max(1, price);
        }

        public bool CanRefuel => nearbyTank != null && nearbyVehicle != null &&
            nearbyVehicle.SpeedKph <= maximumRefuelSpeedKph && nearbyTank.GetRefillLitres() > 0.001f;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            FuelTankController tank = other.GetComponentInParent<FuelTankController>();
            if (tank == null) return;
            nearbyTank = tank;
            nearbyVehicle = tank.GetComponent<ArcadeVehicleController>();
        }

        private void OnTriggerExit(Collider other)
        {
            FuelTankController tank = other.GetComponentInParent<FuelTankController>();
            if (tank == null || tank != nearbyTank) return;
            nearbyTank = null;
            nearbyVehicle = null;
        }

        public float GetRefuelLitres(float requestedLitres)
        {
            if (!CanRefuel || float.IsNaN(requestedLitres) || float.IsInfinity(requestedLitres)) return 0f;
            return Mathf.Min(Mathf.Max(0f, requestedLitres), nearbyTank.GetRefillLitres());
        }

        public int Quote(float requestedLitres)
        {
            float litres = GetRefuelLitres(requestedLitres);
            return litres <= 0.001f ? 0 : Mathf.CeilToInt(litres * PricePerLitre);
        }

        public int QuoteToFill() => Quote(nearbyTank != null ? nearbyTank.GetRefillLitres() : 0f);

        public bool TryRefuel(float requestedLitres, PlayerProgression progression)
        {
            if (progression == null || !CanRefuel) return false;
            float litres = GetRefuelLitres(requestedLitres);
            int totalCost = litres <= 0.001f ? 0 : Mathf.CeilToInt(litres * PricePerLitre);
            if (litres <= 0.001f || totalCost < 1 || !progression.TrySpendCash(totalCost)) return false;
            nearbyTank.AddFuel(litres);
            return true;
        }

        public bool TryRefuelToFull(PlayerProgression progression)
        {
            return TryRefuel(nearbyTank != null ? nearbyTank.GetRefillLitres() : 0f, progression);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            pricePerLitre = Mathf.Max(1, pricePerLitre);
            maximumRefuelSpeedKph = Mathf.Clamp(maximumRefuelSpeedKph, 0.1f, 5f);
        }
#endif
    }
}
