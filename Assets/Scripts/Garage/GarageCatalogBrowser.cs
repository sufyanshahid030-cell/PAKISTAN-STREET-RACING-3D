using System;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    public enum VehicleCatalogSort
    {
        PriceLowToHigh, PriceHighToLow, Acceleration, Handling, TopSpeed
    }

    public sealed class VehicleComparison
    {
        public VehicleDefinition first;
        public VehicleDefinition second;
        public float accelerationDelta;
        public float handlingDelta;
        public float topSpeedDelta;
        public int priceDelta;
    }

    /// <summary>Reusable make/class/price/ownership filters for the 90-car garage and city showrooms.</summary>
    public static class GarageCatalogBrowser
    {
        public static VehicleDefinition[] Filter(string make, string className, int maximumPrice, bool unownedOnly, GarageSelection garage, VehicleCatalogSort sort)
        {
            List<VehicleDefinition> matches = new List<VehicleDefinition>();
            for (int i = 0; i < GarageCatalog.VehicleCount; i++)
            {
                VehicleDefinition vehicle = GarageCatalog.GetVehicle(i);
                if (!string.IsNullOrWhiteSpace(make) && !string.Equals(GarageCatalog.GetMakeName(vehicle), make.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrWhiteSpace(className) && !string.Equals(vehicle.className, className.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (maximumPrice > 0 && vehicle.unlockCost > maximumPrice) continue;
                if (unownedOnly && (garage == null || garage.IsOwned(i))) continue;
                matches.Add(vehicle);
            }
            matches.Sort((a, b) => Compare(a, b, sort));
            return matches.ToArray();
        }

        public static bool TryBuildComparison(VehicleDefinition first, VehicleDefinition second, out VehicleComparison comparison)
        {
            comparison = null;
            if (first == null || second == null || first.id == second.id) return false;
            comparison = new VehicleComparison
            {
                first = first, second = second,
                accelerationDelta = second.acceleration - first.acceleration,
                handlingDelta = second.handling - first.handling,
                topSpeedDelta = second.topSpeed - first.topSpeed,
                priceDelta = second.unlockCost - first.unlockCost
            };
            return true;
        }

        private static int Compare(VehicleDefinition a, VehicleDefinition b, VehicleCatalogSort sort)
        {
            int result;
            switch (sort)
            {
                case VehicleCatalogSort.PriceHighToLow: result = b.unlockCost.CompareTo(a.unlockCost); break;
                case VehicleCatalogSort.Acceleration: result = b.acceleration.CompareTo(a.acceleration); break;
                case VehicleCatalogSort.Handling: result = b.handling.CompareTo(a.handling); break;
                case VehicleCatalogSort.TopSpeed: result = b.topSpeed.CompareTo(a.topSpeed); break;
                default: result = a.unlockCost.CompareTo(b.unlockCost); break;
            }
            return result != 0 ? result : string.Compare(a.id, b.id, StringComparison.Ordinal);
        }
    }
}