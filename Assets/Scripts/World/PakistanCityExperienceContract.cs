using System;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Shared minimum content contract for every city. City-specific architecture,
    /// terrain, landmarks and street layouts vary, but core gameplay and world
    /// structure must not be reduced for any hub.
    /// </summary>
    public static class PakistanCityExperienceContract
    {
        public const int RequiredCityCount = 16;
        public const int DistrictsPerCity = 9;
        public const int LandmarksPerCity = 6;
        public const int BuildingsPerDistrict = 8;
        public const int MinimumDistrictBuildingsPerCity = DistrictsPerCity * BuildingsPerDistrict;
        public const int MinimumMajorRoadsPerCity = 12; // 2 primary + 10 district arterials

        public static readonly string[] SharedGameplaySystems =
        {
            "Free Roam",
            "Career and Story",
            "Race Events",
            "Drift and Drag",
            "Police Chase",
            "Parking Challenges",
            "Time Trials",
            "Garage and Vehicle Upgrades",
            "AI Traffic and Traffic Signals",
            "Day/Night",
            "Weather",
            "Mobile Driving HUD and Controls",
            "Camera Switching",
            "Graphics and Performance Settings",
            "Saveable Player Progression",
            "Local Shops and Roadside Businesses",
            "Petrol Stations and Fuel Refilling",
            "Traffic Police Document Checkpoints",
            "Police Evasion Pursuit and Arrest",
            "Punjab Police, Traffic Police and Commando Stations",
            "Government and Private Hospitals",
            "Hospital Checkup, Emergency Treatment and Surgery",
            "Ambulance Dispatch, Pickup and Hospital Transport",
            "Hospital Emergency Triage and Treatment Rooms",
            "Three Car Showrooms Per City",
            "Walkable Human Character and Vehicle Enter/Exit",
            "Relaxed Tour Mode with Scenery Photos and Selfies"
        };

        public static string[] ValidateCatalog()
        {
            var errors = new List<string>();
            PakistanCityDefinition[] cities = PakistanCityCatalog.Cities;
            if (cities == null || cities.Length != RequiredCityCount)
            {
                errors.Add("Expected exactly " + RequiredCityCount + " city hubs.");
                return errors.ToArray();
            }

            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < cities.Length; i++)
            {
                PakistanCityDefinition city = cities[i];
                if (string.IsNullOrWhiteSpace(city.id) || !ids.Add(city.id))
                    errors.Add("City " + i + " has a missing or duplicate ID.");
                if (string.IsNullOrWhiteSpace(city.displayName))
                    errors.Add("City " + i + " has no display name.");
                if (city.districts == null || city.districts.Length != DistrictsPerCity)
                    errors.Add(city.displayName + " must define exactly " + DistrictsPerCity + " city districts/areas.");
                if (city.landmarks == null || city.landmarks.Length != LandmarksPerCity)
                    errors.Add(city.displayName + " must define exactly " + LandmarksPerCity + " landmark entries.");
                if (city.worldSize <= 0f || city.roadWidth <= 0f)
                    errors.Add(city.displayName + " has invalid world dimensions.");
            }
            return errors.ToArray();
        }
    }
}
