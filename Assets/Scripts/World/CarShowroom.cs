using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Walk-up showroom: three display vehicles, persistent purchases and no duplicate ownership.</summary>
    public sealed class CarShowroom : MonoBehaviour
    {
        [SerializeField] private string showroomName = "City Car Showroom";
        [SerializeField] private int[] vehicleIndices = new int[3];
        private PlayerOnFootController visitor;
        public string ShowroomName => showroomName;
        public int[] VehicleIndices => vehicleIndices;

        public void Configure(string name, int firstVehicleIndex)
        {
            showroomName = name;
            vehicleIndices = new int[3];
            for (int i = 0; i < 3; i++) vehicleIndices[i] = VehicleIndexForSlot(firstVehicleIndex + i);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerOnFootController player = other.GetComponentInParent<PlayerOnFootController>();
            if (player != null) { visitor = player; player.SetNearbyShowroom(this); }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerOnFootController player = other.GetComponentInParent<PlayerOnFootController>();
            if (player != null && visitor == player) { player.SetNearbyShowroom(null); visitor = null; }
        }

        public static int VehicleIndexForSlot(int slot)
        {
            // Skip the two starter vehicles, then wrap the remaining 88 purchasable catalog entries.
            // Wrapping keeps all three cars in every city showroom distinct as the hub count grows.
            const int purchasableEntries = GarageCatalog.VehicleCount - 2;
            int normalizedSlot = (slot % purchasableEntries + purchasableEntries) % purchasableEntries;
            return normalizedSlot < 59 ? normalizedSlot + 1 : normalizedSlot + 2;
        }

        public bool BuyVehicle(int slot, GarageSelection garage)
        {
            if (slot < 0 || slot >= vehicleIndices.Length || garage == null) return false;
            int index = vehicleIndices[slot];
            VehicleDefinition vehicle = GarageCatalog.GetVehicle(index);
            if (garage.IsOwned(index)) { garage.SelectVehicle(index); return true; }
            // GarageSelection owns the canonical PlayerPrefs key and cash transaction.
            garage.SelectVehicle(index);
            bool bought = garage.BuySelectedVehicle();
            if (bought) garage.SelectVehicle(index);
            return bought;
        }
    }
}
