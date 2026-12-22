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
            for (int i = 0; i < 3; i++) vehicleIndices[i] = Mathf.Clamp(firstVehicleIndex + i, 0, GarageCatalog.VehicleCount - 1);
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
