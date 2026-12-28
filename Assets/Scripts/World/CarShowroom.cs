using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Walk-up city showroom with three persistent catalog display slots and atomic purchases.</summary>
    public sealed class CarShowroom : MonoBehaviour
    {
        public const int DisplaySlotCount = 3;
        [SerializeField] private string showroomName = "City Car Showroom";
        [SerializeField] private int[] vehicleIndices = new int[DisplaySlotCount];
        private PlayerOnFootController visitor;
        public event Action<int, VehicleDefinition, bool> SlotStateChanged;
        public string ShowroomName => showroomName;
        public int[] VehicleIndices => vehicleIndices;

        public void Configure(string name, int firstVehicleIndex)
        {
            showroomName = string.IsNullOrWhiteSpace(name) ? "City Car Showroom" : name.Trim();
            vehicleIndices = new int[DisplaySlotCount];
            for (int i = 0; i < DisplaySlotCount; i++) vehicleIndices[i] = VehicleIndexForSlot(firstVehicleIndex + i);
        }

        public bool ConfigureByMake(string name, string make, int firstModelOffset)
        {
            VehicleDefinition[] models = GarageCatalog.GetVehiclesByMake(make);
            if (models == null || models.Length < DisplaySlotCount) return false;
            showroomName = string.IsNullOrWhiteSpace(name) ? make + " Showroom" : name.Trim();
            vehicleIndices = new int[DisplaySlotCount];
            int start = (firstModelOffset % models.Length + models.Length) % models.Length;
            for (int i = 0; i < DisplaySlotCount; i++)
                vehicleIndices[i] = GarageCatalog.GetVehicleIndex(models[(start + i) % models.Length].id);
            return vehicleIndices[0] != vehicleIndices[1] && vehicleIndices[1] != vehicleIndices[2] && vehicleIndices[0] != vehicleIndices[2];
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerOnFootController player = other.GetComponentInParent<PlayerOnFootController>();
            if (player != null) { visitor = player; player.SetNearbyShowroom(this); }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerOnFootController player = other.GetComponentInParent<PlayerOnFootController>();
            if (player != null && visitor == player) { visitor = null; player.SetNearbyShowroom(null); }
        }

        public static int VehicleIndexForSlot(int slot)
        {
            const int purchasableEntries = GarageCatalog.VehicleCount - 2;
            if (purchasableEntries <= 0) return 0;
            int normalizedSlot = (slot % purchasableEntries + purchasableEntries) % purchasableEntries;
            return normalizedSlot < 59 ? normalizedSlot + 1 : normalizedSlot + 2;
        }

        public bool TryGetVehicle(int slot, out VehicleDefinition vehicle)
        {
            vehicle = null;
            if (vehicleIndices == null || slot < 0 || slot >= vehicleIndices.Length) return false;
            int index = vehicleIndices[slot];
            if (index < 0 || index >= GarageCatalog.VehicleCount) return false;
            vehicle = GarageCatalog.GetVehicle(index);
            return vehicle != null;
        }

        public bool IsOwned(int slot, GarageSelection garage)
        {
            return garage != null && TryGetVehicle(slot, out VehicleDefinition vehicle) && garage.IsOwned(vehicleIndices[slot]);
        }

        public bool CanAfford(int slot, GarageSelection garage)
        {
            return garage != null && TryGetVehicle(slot, out VehicleDefinition vehicle) && !garage.IsOwned(vehicleIndices[slot]) && garage.Cash >= vehicle.unlockCost;
        }

        public string GetSlotStatus(int slot, GarageSelection garage)
        {
            if (!TryGetVehicle(slot, out VehicleDefinition vehicle)) return "UNAVAILABLE";
            if (garage == null) return "SHOWROOM";
            if (garage.IsOwned(vehicleIndices[slot])) return "OWNED - SELECT";
            return garage.Cash >= vehicle.unlockCost ? "BUY NOW" : "NEED Rs " + (vehicle.unlockCost - garage.Cash);
        }

        public bool BuyVehicle(int slot, GarageSelection garage)
        {
            if (garage == null || !TryGetVehicle(slot, out VehicleDefinition vehicle)) return false;
            int index = vehicleIndices[slot];
            if (garage.IsOwned(index))
            {
                garage.SelectVehicle(index);
                SlotStateChanged?.Invoke(slot, vehicle, true);
                return true;
            }
            // GarageSelection is the single source of truth for wallet debit and persistent ownership.
            garage.SelectVehicle(index);
            bool bought = garage.BuySelectedVehicle();
            if (bought)
            {
                garage.SelectVehicle(index);
                SlotStateChanged?.Invoke(slot, vehicle, true);
            }
            return bought;
        }
    }
}