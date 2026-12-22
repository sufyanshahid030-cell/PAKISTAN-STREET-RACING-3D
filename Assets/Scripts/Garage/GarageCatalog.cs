using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class VehicleDefinition
    {
        public string id;
        public string displayName;
        public string className;
        [Range(0f, 1f)] public float acceleration;
        [Range(0f, 1f)] public float handling;
        [Range(0f, 1f)] public float topSpeed;
        public int unlockCost;
        public VehicleDefinition(string id, string displayName, string className, float acceleration, float handling, float topSpeed, int unlockCost)
        {
            this.id = id; this.displayName = displayName; this.className = className;
            this.acceleration = acceleration; this.handling = handling; this.topSpeed = topSpeed; this.unlockCost = unlockCost;
        }
    }

    public static class GarageCatalog
    {
        public const int VehicleCount = 90;
        public static readonly Color[] Paints =
        {
            new Color32(20, 35, 55, 255), new Color32(190, 25, 35, 255), new Color32(235, 235, 225, 255),
            new Color32(15, 15, 18, 255), new Color32(25, 85, 150, 255), new Color32(20, 120, 75, 255),
            new Color32(220, 150, 25, 255), new Color32(115, 65, 145, 255), new Color32(120, 125, 130, 255),
            new Color32(95, 45, 30, 255), new Color32(235, 90, 25, 255), new Color32(35, 155, 170, 255),
            new Color32(210, 65, 125, 255), new Color32(185, 190, 195, 255), new Color32(80, 95, 35, 255),
            new Color32(245, 205, 125, 255), new Color32(55, 55, 65, 255), new Color32(10, 100, 120, 255),
            new Color32(150, 25, 80, 255), new Color32(205, 205, 205, 255)
        };

        public static readonly string[] WheelFinishNames = { "Silver", "Gunmetal", "Black", "Gold", "Bronze", "White", "Blue", "Red" };
        public static readonly Color[] WheelFinishes =
        {
            new Color32(185, 190, 198, 255), new Color32(65, 72, 82, 255),
            new Color32(18, 20, 24, 255), new Color32(190, 145, 48, 255),
            new Color32(135, 82, 48, 255), new Color32(235, 235, 230, 255),
            new Color32(35, 95, 170, 255), new Color32(165, 35, 42, 255)
        };

public static readonly string[] WindowTintNames = { "Clear", "Smoke", "Midnight", "Blue", "Bronze", "Green" };
        public static readonly Color[] WindowTints =
        {
            new Color(0.30f, 0.42f, 0.52f, 0.38f), new Color(0.10f, 0.13f, 0.17f, 0.72f),
            new Color(0.025f, 0.035f, 0.05f, 0.88f), new Color(0.06f, 0.18f, 0.30f, 0.78f),
            new Color(0.26f, 0.16f, 0.09f, 0.74f), new Color(0.07f, 0.20f, 0.15f, 0.74f)
        };
        public static readonly string[] UnderglowNames = { "Off", "Blue", "Cyan", "Purple", "Red", "Green" };
        public static readonly Color[] UnderglowColors =
        {
            Color.clear, new Color(0.05f, 0.20f, 1f, 1f), new Color(0.02f, 0.85f, 1f, 1f),
            new Color(0.55f, 0.08f, 1f, 1f), new Color(1f, 0.035f, 0.02f, 1f),
            new Color(0.05f, 1f, 0.18f, 1f)
        };

        private static readonly VehicleDefinition[] Vehicles =
        {
            new VehicleDefinition("psr-001","Mehr Compact","Street",0.30f,0.58f,0.35f,0),
            new VehicleDefinition("psr-002","Ravi Hatch","Street",0.32f,0.62f,0.38f,2500),
            new VehicleDefinition("psr-003","Metro Sport","Street",0.38f,0.60f,0.43f,4000),
            new VehicleDefinition("psr-004","Civicline S","Sport",0.52f,0.68f,0.58f,9000),
            new VehicleDefinition("psr-005","Falcon GT","Sport",0.62f,0.64f,0.67f,14000),
            new VehicleDefinition("psr-006","Ranger X","SUV",0.55f,0.48f,0.52f,12000),
            new VehicleDefinition("psr-007","Badshah 4X4","SUV",0.48f,0.45f,0.46f,11000),
            new VehicleDefinition("psr-008","Sultan RS","Sport",0.68f,0.70f,0.72f,18000),
            new VehicleDefinition("psr-009","Monsoon Turbo","Sport",0.72f,0.66f,0.76f,22000),
            new VehicleDefinition("psr-010","Indus Classic","Classic",0.28f,0.40f,0.32f,5000),
            new VehicleDefinition("psr-011","Karak Rally","Rally",0.64f,0.78f,0.62f,19000),
            new VehicleDefinition("psr-012","Thar Nomad","Offroad",0.50f,0.52f,0.48f,15000),
            new VehicleDefinition("psr-013","Ravi RS","Street",0.40f,0.65f,0.45f,6500),
            new VehicleDefinition("psr-014","Crescent Coupe","Sport",0.58f,0.72f,0.64f,16000),
            new VehicleDefinition("psr-015","Desert Hawk","Offroad",0.60f,0.50f,0.58f,17500),
            new VehicleDefinition("psr-016","Northern GT","Sport",0.70f,0.74f,0.75f,24000),
            new VehicleDefinition("psr-017","Lahore LX","Luxury",0.56f,0.62f,0.63f,20000),
            new VehicleDefinition("psr-018","Karachi Sprint","Street",0.44f,0.70f,0.50f,8500),
            new VehicleDefinition("psr-019","Islamabad S","Luxury",0.60f,0.67f,0.68f,23000),
            new VehicleDefinition("psr-020","Gwadar Roadster","Sport",0.66f,0.76f,0.71f,25000),
            new VehicleDefinition("psr-021","Potohar Trail","Offroad",0.52f,0.56f,0.49f,14500),
            new VehicleDefinition("psr-022","Margalla Classic","Classic",0.34f,0.48f,0.40f,7000),
            new VehicleDefinition("psr-023","Sialkot RS","Sport",0.65f,0.69f,0.70f,21000),
            new VehicleDefinition("psr-024","Multan Cruiser","Luxury",0.55f,0.58f,0.61f,18500),
            new VehicleDefinition("psr-025","Peshawar Rally","Rally",0.63f,0.77f,0.60f,19500),
            new VehicleDefinition("psr-026","Cholistan X","Offroad",0.57f,0.53f,0.55f,16500),
            new VehicleDefinition("psr-027","Neelum Sport","Sport",0.69f,0.80f,0.72f,27000),
            new VehicleDefinition("psr-028","Hunza GT","Sport",0.73f,0.75f,0.78f,30000),
            new VehicleDefinition("psr-029","Baloch Runner","Street",0.42f,0.57f,0.48f,8000),
            new VehicleDefinition("psr-030","Chenab Coupe","Sport",0.61f,0.71f,0.66f,17500),
            new VehicleDefinition("psr-031","Ravi Classic","Classic",0.31f,0.44f,0.36f,5500),
            new VehicleDefinition("psr-032","K2 Overland","Offroad",0.62f,0.55f,0.57f,21000),
            new VehicleDefinition("psr-033","Saffron GT","Sport",0.75f,0.70f,0.80f,32000),
            new VehicleDefinition("psr-034","Blue City S","Street",0.47f,0.65f,0.53f,10000),
            new VehicleDefinition("psr-035","Raja Limousine","Luxury",0.51f,0.46f,0.58f,26000),
            new VehicleDefinition("psr-036","Thunder V8","Muscle",0.82f,0.48f,0.78f,35000),
            new VehicleDefinition("psr-037","Stormline R","Super",0.88f,0.82f,0.90f,50000),
            new VehicleDefinition("psr-038","Apex Hyper","Hyper",0.95f,0.88f,0.98f,75000),
            new VehicleDefinition("psr-039","Falcon Drift","Drift",0.72f,0.91f,0.73f,28000),
            new VehicleDefinition("psr-040","Night Runner","Street",0.59f,0.75f,0.65f,19000),
            new VehicleDefinition("psr-041","Canyon SUV","SUV",0.64f,0.57f,0.61f,24000),
            new VehicleDefinition("psr-042","Royal Cruiser","Luxury",0.67f,0.60f,0.70f,33000),
            new VehicleDefinition("psr-043","Thunder Rally","Rally",0.76f,0.84f,0.71f,31000),
            new VehicleDefinition("psr-044","Sand Viper","Offroad",0.70f,0.61f,0.67f,29000),
            new VehicleDefinition("psr-045","Skyline Nova","Sport",0.79f,0.80f,0.83f,42000),
            new VehicleDefinition("psr-046","Phantom GT","Super",0.86f,0.85f,0.89f,58000),
            new VehicleDefinition("psr-047","Emerald RS","Sport",0.74f,0.86f,0.79f,39000),
            new VehicleDefinition("psr-048","Crimson V12","Super",0.91f,0.83f,0.94f,68000),
            new VehicleDefinition("psr-049","Silver Arrow","Super",0.89f,0.90f,0.92f,70000),
            new VehicleDefinition("psr-050","Desert King","Offroad",0.77f,0.64f,0.72f,36000),
            new VehicleDefinition("psr-051","Capital GT-R","Sport",0.81f,0.84f,0.86f,47000),
            new VehicleDefinition("psr-052","Coastal X","SUV",0.71f,0.68f,0.69f,32000),
            new VehicleDefinition("psr-053","Thunderbolt EV","Electric",0.87f,0.78f,0.82f,54000),
            new VehicleDefinition("psr-054","Volt Sprint","Electric",0.83f,0.88f,0.80f,49000),
            new VehicleDefinition("psr-055","Aero GT","Super",0.93f,0.91f,0.96f,82000),
            new VehicleDefinition("psr-056","Mastang R","Muscle",0.85f,0.62f,0.84f,48000),
            new VehicleDefinition("psr-057","Glacier Rally","Rally",0.80f,0.89f,0.77f,44000),
            new VehicleDefinition("psr-058","Indus Hyper","Hyper",0.97f,0.92f,1.00f,100000),
            new VehicleDefinition("psr-059","Pak Legend","Classic",0.78f,0.74f,0.81f,60000),
            new VehicleDefinition("psr-060","Shaheen X","Hyper",1.00f,0.95f,1.00f,125000),
            new VehicleDefinition("pk-061","Suzuki Mehran VX","Pakistani Hatchback",0.20f,0.42f,0.28f,0),
            new VehicleDefinition("pk-062","Suzuki Alto 660","Pakistani Hatchback",0.30f,0.58f,0.38f,2500),
            new VehicleDefinition("pk-063","Suzuki Cultus VXL","Pakistani Hatchback",0.37f,0.62f,0.43f,5000),
            new VehicleDefinition("pk-064","Suzuki Swift GLX","Pakistani Hatchback",0.48f,0.76f,0.58f,11000),
            new VehicleDefinition("pk-065","Suzuki Wagon R","Pakistani Hatchback",0.32f,0.53f,0.39f,3500),
            new VehicleDefinition("pk-066","Suzuki Khyber","Pakistani Classic",0.25f,0.48f,0.32f,1500),
            new VehicleDefinition("pk-067","Suzuki Baleno","Pakistani Sedan",0.39f,0.58f,0.46f,5500),
            new VehicleDefinition("pk-068","Suzuki Liana","Pakistani Sedan",0.42f,0.57f,0.49f,6000),
            new VehicleDefinition("pk-069","Suzuki Ravi Pickup","Pakistani Pickup",0.24f,0.43f,0.30f,1800),
            new VehicleDefinition("pk-070","Suzuki Bolan","Pakistani Van",0.18f,0.34f,0.25f,1200),
            new VehicleDefinition("pk-071","Suzuki Jimny","Offroad",0.48f,0.64f,0.52f,12500),
            new VehicleDefinition("pk-072","Suzuki Vitara","SUV",0.58f,0.68f,0.64f,18000),
            new VehicleDefinition("pk-073","Toyota Corolla GLi","Pakistani Sedan",0.48f,0.64f,0.57f,9000),
            new VehicleDefinition("pk-074","Toyota Corolla Altis Grande","Pakistani Sedan",0.58f,0.70f,0.67f,17000),
            new VehicleDefinition("pk-075","Toyota Yaris ATIV","Pakistani Sedan",0.43f,0.66f,0.52f,8500),
            new VehicleDefinition("pk-076","Toyota Hilux Revo","Pakistani Pickup",0.64f,0.60f,0.66f,26000),
            new VehicleDefinition("pk-077","Toyota Fortuner","Pakistani SUV",0.68f,0.59f,0.70f,33000),
            new VehicleDefinition("pk-078","Toyota Land Cruiser V8","SUV",0.76f,0.63f,0.79f,52000),
            new VehicleDefinition("pk-079","Toyota Prado","SUV",0.67f,0.65f,0.71f,37000),
            new VehicleDefinition("pk-080","Toyota Passo","Pakistani Hatchback",0.34f,0.57f,0.40f,4000),
            new VehicleDefinition("pk-081","Toyota Aqua","Hybrid",0.42f,0.69f,0.51f,9500),
            new VehicleDefinition("pk-082","Toyota Prius","Hybrid",0.48f,0.72f,0.58f,14000),
            new VehicleDefinition("pk-083","Honda Civic Rebirth","Pakistani Sedan",0.53f,0.67f,0.62f,12500),
            new VehicleDefinition("pk-084","Honda Civic X","Pakistani Sedan",0.68f,0.78f,0.76f,26000),
            new VehicleDefinition("pk-085","Honda Civic RS Turbo","Pakistani Sport",0.78f,0.82f,0.84f,42000),
            new VehicleDefinition("pk-086","Honda City Aspire","Pakistani Sedan",0.45f,0.66f,0.54f,9500),
            new VehicleDefinition("pk-087","Honda BR-V","Pakistani SUV",0.48f,0.58f,0.52f,13500),
            new VehicleDefinition("pk-088","Honda Vezel","Hybrid SUV",0.62f,0.72f,0.67f,24000),
            new VehicleDefinition("pk-089","Honda N-Box","Pakistani Kei Car",0.29f,0.52f,0.34f,4500),
            new VehicleDefinition("pk-090","Honda Accord","Luxury Sedan",0.69f,0.72f,0.75f,31000)        };


        public static string GetMakeName(VehicleDefinition vehicle)
        {
            if (vehicle == null || string.IsNullOrEmpty(vehicle.displayName)) return "Other";
            string name = vehicle.displayName;
            if (name.StartsWith("Suzuki ", StringComparison.OrdinalIgnoreCase)) return "Suzuki";
            if (name.StartsWith("Toyota ", StringComparison.OrdinalIgnoreCase)) return "Toyota";
            if (name.StartsWith("Honda ", StringComparison.OrdinalIgnoreCase)) return "Honda";
            return "Other";
        }

        public static int GetVehicleCountByMake(string make)
        {
            if (string.IsNullOrWhiteSpace(make)) return 0;
            int count = 0;
            for (int i = 0; i < Vehicles.Length; i++)
                if (string.Equals(GetMakeName(Vehicles[i]), make.Trim(), StringComparison.OrdinalIgnoreCase)) count++;
            return count;
        }

        public static VehicleDefinition[] GetVehiclesByMake(string make)
        {
            if (string.IsNullOrWhiteSpace(make)) return Array.Empty<VehicleDefinition>();
            int count = GetVehicleCountByMake(make);
            VehicleDefinition[] matches = new VehicleDefinition[count];
            int write = 0;
            for (int i = 0; i < Vehicles.Length; i++)
                if (string.Equals(GetMakeName(Vehicles[i]), make.Trim(), StringComparison.OrdinalIgnoreCase))
                    matches[write++] = Vehicles[i];
            return matches;
        }

        public static VehicleDefinition[] GetPakistaniMarketVehicles()
        {
            VehicleDefinition[] matches = new VehicleDefinition[30];
            int write = 0;
            for (int i = 0; i < Vehicles.Length; i++)
                if (GetMakeName(Vehicles[i]) != "Other") matches[write++] = Vehicles[i];
            if (write == matches.Length) return matches;
            VehicleDefinition[] result = new VehicleDefinition[write];
            Array.Copy(matches, result, write);
            return result;
        }

        public static bool ValidateCatalog(out string error)
        {
            if (Vehicles.Length != VehicleCount) { error = "Vehicle count does not match VehicleCount."; return false; }
            if (Paints == null || Paints.Length != 20) { error = "Garage must contain exactly 20 paint colours."; return false; }
            if (WheelFinishNames == null || WheelFinishes == null || WheelFinishNames.Length != 8 || WheelFinishes.Length != 8) { error = "Garage must contain exactly 8 wheel finishes."; return false; }
            if (WindowTintNames == null || WindowTints == null || WindowTintNames.Length != 6 || WindowTints.Length != 6) { error = "Garage must contain exactly 6 window tints."; return false; }
            if (UnderglowNames == null || UnderglowColors == null || UnderglowNames.Length != 6 || UnderglowColors.Length != 6) { error = "Garage must contain exactly 6 underglow presets."; return false; }
            System.Collections.Generic.HashSet<string> ids = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < Vehicles.Length; i++)
            {
                VehicleDefinition vehicle = Vehicles[i];
                if (vehicle == null || string.IsNullOrWhiteSpace(vehicle.id) || string.IsNullOrWhiteSpace(vehicle.displayName))
                { error = "Vehicle entry " + i + " is missing its ID or display name."; return false; }
                if (!ids.Add(vehicle.id)) { error = "Duplicate vehicle ID: " + vehicle.id; return false; }
                if (vehicle.acceleration < 0f || vehicle.acceleration > 1f || vehicle.handling < 0f || vehicle.handling > 1f || vehicle.topSpeed < 0f || vehicle.topSpeed > 1f)
                { error = "Vehicle stats must remain in the 0..1 range: " + vehicle.id; return false; }
                if (vehicle.unlockCost < 0) { error = "Vehicle unlock cost cannot be negative: " + vehicle.id; return false; }
            }
            if (GetVehicleCountByMake("Suzuki") != 12 || GetVehicleCountByMake("Toyota") != 10 || GetVehicleCountByMake("Honda") != 8)
            { error = "Pakistani-market make allocation must remain Suzuki 12, Toyota 10, Honda 8."; return false; }
            error = string.Empty;
            return true;
        }

        public static VehicleDefinition GetVehicle(int index) => Vehicles[Mathf.Clamp(index, 0, Vehicles.Length - 1)];
        public static int GetVehicleIndex(string id)
        {
            for (int i = 0; i < Vehicles.Length; i++) if (Vehicles[i].id == id) return i;
            return 0;
        }
    }
}