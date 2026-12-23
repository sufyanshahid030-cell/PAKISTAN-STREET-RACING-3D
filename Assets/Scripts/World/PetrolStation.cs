using System.Collections.Generic;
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
        private readonly HashSet<int> nearbyColliderIds = new HashSet<int>();
        private FuelTankController nearbyTank;
        private ArcadeVehicleController nearbyVehicle;
        private PlayerProgression nearbyWallet;
        private string statusMessage = "Park your vehicle inside the pump area.";
        private bool showPumpPanel;

        public string StationName => stationName;
        public int PricePerLitre => Mathf.Max(1, pricePerLitre);
        public bool CanRefuel => nearbyTank != null && nearbyVehicle != null &&
            nearbyVehicle.SpeedKph <= maximumRefuelSpeedKph && nearbyTank.GetRefillLitres() > 0.001f;

        public void Configure(string displayName, int price)
        {
            stationName = string.IsNullOrWhiteSpace(displayName) ? "Pakistan Petrol Pump" : displayName;
            pricePerLitre = Mathf.Max(1, price);
        }

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            FuelTankController tank = other.GetComponentInParent<FuelTankController>();
            if (tank == null) return;
            nearbyColliderIds.Add(other.GetInstanceID());
            nearbyTank = tank;
            nearbyVehicle = tank.GetComponent<ArcadeVehicleController>();
            nearbyWallet = tank.GetComponent<PlayerProgression>();
            if (nearbyWallet == null) nearbyWallet = tank.GetComponentInParent<PlayerProgression>();
            showPumpPanel = true;
            statusMessage = nearbyVehicle != null && nearbyVehicle.SpeedKph <= maximumRefuelSpeedKph
                ? "Vehicle detected. Select fuel amount." : "Stop the vehicle before refuelling.";
        }

        private void OnTriggerExit(Collider other)
        {
            int colliderId = other.GetInstanceID();
            if (!nearbyColliderIds.Remove(colliderId) || nearbyColliderIds.Count > 0) return;
            FuelTankController tank = other.GetComponentInParent<FuelTankController>();
            if (tank == null || tank == nearbyTank)
            {
                nearbyTank = null;
                nearbyVehicle = null;
                nearbyWallet = null;
                showPumpPanel = false;
                statusMessage = "Drive into the pump area to refuel.";
            }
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
            statusMessage = "Refuelled " + litres.ToString("0.0") + " L - Rs " + totalCost + ".";
            return true;
        }

        public bool TryRefuelToFull(PlayerProgression progression)
        {
            return TryRefuel(nearbyTank != null ? nearbyTank.GetRefillLitres() : 0f, progression);
        }

        private void OnGUI()
        {
            if (!showPumpPanel || nearbyTank == null) return;
            float width = Mathf.Min(340f, Screen.width - 24f);
            float height = 208f;
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - height - 18f, width, height);
            GUI.Box(panel, stationName + "  |  Rs " + PricePerLitre + "/L");
            GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 28f, panel.width - 24f, panel.height - 36f));
            GUILayout.Label("FUEL: " + nearbyTank.CurrentLitres.ToString("0.0") + " / " +
                nearbyTank.CapacityLitres.ToString("0.0") + " L");
            GUILayout.Label("CASH: Rs " + (nearbyWallet != null ? nearbyWallet.Cash : 0));
            if (!CanRefuel)
                GUILayout.Label(nearbyVehicle == null || nearbyVehicle.SpeedKph > maximumRefuelSpeedKph
                    ? "STOP VEHICLE TO REFUEL" : "TANK IS FULL");
            else if (nearbyWallet == null)
                GUILayout.Label("PLAYER WALLET NOT FOUND");
            else
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("5 L  |  Rs " + Quote(5f), GUILayout.Height(34f)))
                    statusMessage = TryRefuel(5f, nearbyWallet) ? statusMessage : "Not enough cash or refuel unavailable.";
                if (GUILayout.Button("10 L  |  Rs " + Quote(10f), GUILayout.Height(34f)))
                    statusMessage = TryRefuel(10f, nearbyWallet) ? statusMessage : "Not enough cash or refuel unavailable.";
                GUILayout.EndHorizontal();
                if (GUILayout.Button("FILL TANK  |  Rs " + QuoteToFill(), GUILayout.Height(36f)))
                    statusMessage = TryRefuelToFull(nearbyWallet) ? statusMessage : "Not enough cash or refuel unavailable.";
            }
            GUILayout.Label(statusMessage);
            GUILayout.EndArea();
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
