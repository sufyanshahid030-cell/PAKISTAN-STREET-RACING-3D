using System;

namespace PakistanStreetRacing
{
    public enum PakistanSettlementKind
    {
        City,
        Town,
        VillageBelt,
        Junction,
        ScenicStop
    }

    [Serializable]
    public struct PakistanRouteStop
    {
        public string name;
        public PakistanSettlementKind kind;
        public string roadNote;

        public PakistanRouteStop(string value, PakistanSettlementKind type, string note)
        {
            name = value;
            kind = type;
            roadNote = note;
        }
    }

    [Serializable]
    public sealed class PakistanTravelRoute
    {
        public string id;
        public string fromCityId;
        public string toCityId;
        public string roadName;
        public float approximateLengthKm;
        public PakistanRouteStop[] stops;

        public PakistanTravelRoute(string key, string from, string to, string road, float km,
            PakistanRouteStop[] routeStops)
        {
            id = key;
            fromCityId = from;
            toCityId = to;
            roadName = road;
            approximateLengthKm = km;
            stops = routeStops ?? Array.Empty<PakistanRouteStop>();
        }
    }

    /// <summary>
    /// Connected overland travel graph. Stops are ordered from origin to destination.
    /// Distances are planning estimates, not turn-by-turn navigation data. Add surveyed
    /// village coordinates before using this catalog for GPS-accurate road geometry.
    /// </summary>
    public static class PakistanRouteCatalog
    {
        public const string StartingCityId = "sahiwal";

        private static readonly PakistanTravelRoute[] Routes =
        {
            new PakistanTravelRoute("sahiwal-lahore", "sahiwal", "lahore", "N-5 / Grand Trunk Road corridor", 190f,
                new[] {
                    new PakistanRouteStop("Sahiwal", PakistanSettlementKind.City, "Main world / starting hub"),
                    new PakistanRouteStop("Yousafwala", PakistanSettlementKind.Town, "N-5 roadside town"),
                    new PakistanRouteStop("Adda Gambir", PakistanSettlementKind.Junction, "Highway junction and village shops"),
                    new PakistanRouteStop("Okara", PakistanSettlementKind.City, "City approach and bypass"),
                    new PakistanRouteStop("Renala Khurd", PakistanSettlementKind.Town, "Town centre and roadside markets"),
                    new PakistanRouteStop("Habibabad", PakistanSettlementKind.Town, "GT Road town strip"),
                    new PakistanRouteStop("Pattoki", PakistanSettlementKind.Town, "GT Road town and plant nurseries"),
                    new PakistanRouteStop("Bhai Pheru (Phool Nagar)", PakistanSettlementKind.Town, "Industrial and market frontage"),
                    new PakistanRouteStop("Manga", PakistanSettlementKind.Town, "Lahore outer approach"),
                    new PakistanRouteStop("Sundar Adda", PakistanSettlementKind.Junction, "Industrial estate junction"),
                    new PakistanRouteStop("Chung", PakistanSettlementKind.Town, "Southern Lahore urban approach"),
                    new PakistanRouteStop("Thokar Niaz Baig", PakistanSettlementKind.Junction, "Lahore ring-road / Multan Road junction"),
                    new PakistanRouteStop("Lahore", PakistanSettlementKind.City, "Walled City / central districts")
                }),
            new PakistanTravelRoute("sahiwal-faisalabad", "sahiwal", "faisalabad", "Samundri Road corridor", 120f,
                new[] {
                    new PakistanRouteStop("Sahiwal", PakistanSettlementKind.City, "Main world / starting hub"),
                    new PakistanRouteStop("Madhaali", PakistanSettlementKind.VillageBelt, "Village streets and agricultural plots"),
                    new PakistanRouteStop("Bahadur Shah", PakistanSettlementKind.Town, "Roadside settlement and local market"),
                    new PakistanRouteStop("Qutab Shahana Bridge", PakistanSettlementKind.Junction, "Ravi crossing and bridge approach"),
                    new PakistanRouteStop("Garh Fateh Shah", PakistanSettlementKind.Town, "Town streets and farm approaches"),
                    new PakistanRouteStop("Chak 452 GB", PakistanSettlementKind.VillageBelt, "Numbered village grid and fields"),
                    new PakistanRouteStop("Chak 451 GB", PakistanSettlementKind.VillageBelt, "Numbered village grid and fields"),
                    new PakistanRouteStop("Chak 448 GB", PakistanSettlementKind.VillageBelt, "Numbered village grid and fields"),
                    new PakistanRouteStop("Chak 447 GB", PakistanSettlementKind.VillageBelt, "Numbered village grid and fields"),
                    new PakistanRouteStop("Chak 445 GB", PakistanSettlementKind.VillageBelt, "Numbered village grid and fields"),
                    new PakistanRouteStop("Samundri", PakistanSettlementKind.Town, "Main Bazaar and Tehsil Chowk"),
                    new PakistanRouteStop("Dijkot", PakistanSettlementKind.Town, "Town approach and local roads"),
                    new PakistanRouteStop("Dalowal", PakistanSettlementKind.VillageBelt, "Village approach and farmland"),
                    new PakistanRouteStop("Faisalabad", PakistanSettlementKind.City, "Ghanta Ghar and eight bazaars")
                }),
            new PakistanTravelRoute("sahiwal-multan", "sahiwal", "multan", "N-5 southbound corridor", 180f,
                new[] {
                    new PakistanRouteStop("Sahiwal", PakistanSettlementKind.City, "Main world / starting hub"),
                    new PakistanRouteStop("Harappa", PakistanSettlementKind.Town, "Archaeological heritage approach and farmland"),
                    new PakistanRouteStop("Chichawatni", PakistanSettlementKind.Town, "GT Road town and railway crossing"),
                    new PakistanRouteStop("Kacha Khuh", PakistanSettlementKind.Town, "N-5 roadside settlement"),
                    new PakistanRouteStop("Mian Channu", PakistanSettlementKind.Town, "Market strip and bypass"),
                    new PakistanRouteStop("Khanewal", PakistanSettlementKind.City, "Railway junction and city roads"),
                    new PakistanRouteStop("Qadirpur Ran", PakistanSettlementKind.Town, "Multan approach settlement"),
                    new PakistanRouteStop("Multan", PakistanSettlementKind.City, "Walled City and shrine district")
                }),
            new PakistanTravelRoute("lahore-islamabad", "lahore", "islamabad", "M-2 Motorway / GT Road regional links", 375f,
                new[] {
                    new PakistanRouteStop("Lahore", PakistanSettlementKind.City, "Outer ring-road interchange"),
                    new PakistanRouteStop("Sheikhupura", PakistanSettlementKind.City, "Industrial and historic town approaches"),
                    new PakistanRouteStop("Gujranwala", PakistanSettlementKind.City, "GT Road commercial strip"),
                    new PakistanRouteStop("Gujrat", PakistanSettlementKind.City, "City bypass and Chenab-side region"),
                    new PakistanRouteStop("Jhelum", PakistanSettlementKind.City, "River bridge approach"),
                    new PakistanRouteStop("Dina", PakistanSettlementKind.Town, "GT Road town"),
                    new PakistanRouteStop("Gujar Khan", PakistanSettlementKind.Town, "Potohar plateau town"),
                    new PakistanRouteStop("Rawalpindi", PakistanSettlementKind.City, "Saddar and twin-city approach"),
                    new PakistanRouteStop("Islamabad", PakistanSettlementKind.City, "Sector avenues and Margalla foothills")
                }),
            new PakistanTravelRoute("multan-karachi", "multan", "karachi", "N-5 national highway corridor", 880f,
                new[] {
                    new PakistanRouteStop("Multan", PakistanSettlementKind.City, "South Punjab hub"),
                    new PakistanRouteStop("Bahawalpur", PakistanSettlementKind.City, "Palace district and desert-edge roads"),
                    new PakistanRouteStop("Rahim Yar Khan", PakistanSettlementKind.City, "Highway city and canal-side outskirts"),
                    new PakistanRouteStop("Sukkur", PakistanSettlementKind.City, "Indus bridge and riverfront"),
                    new PakistanRouteStop("Khairpur", PakistanSettlementKind.City, "Town and date-palm belt"),
                    new PakistanRouteStop("Nawabshah (Shaheed Benazirabad)", PakistanSettlementKind.City, "Sindh highway city"),
                    new PakistanRouteStop("Hyderabad", PakistanSettlementKind.City, "Urban highway approaches"),
                    new PakistanRouteStop("Thatta-side junctions", PakistanSettlementKind.Town, "Delta-side regional connection"),
                    new PakistanRouteStop("Karachi", PakistanSettlementKind.City, "Port and coastal megacity")
                }),
            new PakistanTravelRoute("islamabad-murree", "islamabad", "murree", "Murree Expressway / N-75", 65f,
                new[] {
                    new PakistanRouteStop("Islamabad", PakistanSettlementKind.City, "Expressway departure"),
                    new PakistanRouteStop("Bahria / Expressway settlements", PakistanSettlementKind.VillageBelt, "Suburban and roadside development"),
                    new PakistanRouteStop("Lower Topa", PakistanSettlementKind.Town, "Mountain climb and forest roads"),
                    new PakistanRouteStop("Murree", PakistanSettlementKind.City, "Mall Road and hill-station districts")
                }),
            new PakistanTravelRoute("islamabad-peshawar", "islamabad", "peshawar", "M-1 Motorway / N-5 corridor", 185f,
                new[] {
                    new PakistanRouteStop("Islamabad / Rawalpindi", PakistanSettlementKind.City, "Twin-city motorway approach"),
                    new PakistanRouteStop("Burhan interchange", PakistanSettlementKind.Junction, "Motorway interchange"),
                    new PakistanRouteStop("Attock", PakistanSettlementKind.City, "Indus-side historic approach"),
                    new PakistanRouteStop("Nowshera", PakistanSettlementKind.City, "Kabul River valley approach"),
                    new PakistanRouteStop("Peshawar", PakistanSettlementKind.City, "Qissa Khwani and old-city districts")
                }),
            new PakistanTravelRoute("sahiwal-samundri", "sahiwal", "samundri", "Sahiwal–Samundri regional road", 80f,
                new[] {
                    new PakistanRouteStop("Sahiwal", PakistanSettlementKind.City, "Main hub departure"),
                    new PakistanRouteStop("Madhaali", PakistanSettlementKind.VillageBelt, "Village road and farm belt"),
                    new PakistanRouteStop("Bahadur Shah", PakistanSettlementKind.Town, "Roadside town approach"),
                    new PakistanRouteStop("Qutab Shahana Bridge", PakistanSettlementKind.Junction, "Bridge and junction approach"),
                    new PakistanRouteStop("Garh Fateh Shah", PakistanSettlementKind.Town, "Town market and local roads"),
                    new PakistanRouteStop("Samundri", PakistanSettlementKind.City, "Samundri main hub")
                }),
            new PakistanTravelRoute("samundri-faisalabad", "samundri", "faisalabad", "Samundri–Dijkot–Faisalabad road", 45f,
                new[] {
                    new PakistanRouteStop("Samundri", PakistanSettlementKind.City, "Samundri main hub departure"),
                    new PakistanRouteStop("Dijkot", PakistanSettlementKind.Town, "Town approach and local roads"),
                    new PakistanRouteStop("Dalowal", PakistanSettlementKind.VillageBelt, "Village approach and farmland"),
                    new PakistanRouteStop("Faisalabad", PakistanSettlementKind.City, "Ghanta Ghar and eight bazaars")
                }),
            new PakistanTravelRoute("lahore-rawalpindi", "lahore", "rawalpindi", "M-2 Motorway corridor", 275f, new[] { new PakistanRouteStop("Lahore", PakistanSettlementKind.City, "Motorway departure"), new PakistanRouteStop("Sheikhupura", PakistanSettlementKind.City, "Industrial approach"), new PakistanRouteStop("Pindi Bhattian", PakistanSettlementKind.Junction, "M-2 interchange"), new PakistanRouteStop("Kallar Kahar", PakistanSettlementKind.Town, "Salt Range service area"), new PakistanRouteStop("Chakri", PakistanSettlementKind.Junction, "Rawalpindi approach"), new PakistanRouteStop("Rawalpindi", PakistanSettlementKind.City, "Saddar and Raja Bazaar") }),
            new PakistanTravelRoute("gujranwala-lahore", "gujranwala", "lahore", "N-5 / GT Road", 75f, new[] { new PakistanRouteStop("Gujranwala", PakistanSettlementKind.City, "GT Road departure"), new PakistanRouteStop("Kamoke", PakistanSettlementKind.Town, "GT Road market strip"), new PakistanRouteStop("Muridke", PakistanSettlementKind.Town, "Industrial and town approach"), new PakistanRouteStop("Shahdara", PakistanSettlementKind.Junction, "Ravi crossing approach"), new PakistanRouteStop("Lahore", PakistanSettlementKind.City, "Northern city entrance") }),
            new PakistanTravelRoute("hyderabad-karachi", "hyderabad", "karachi", "M-9 Super Highway", 165f, new[] { new PakistanRouteStop("Hyderabad", PakistanSettlementKind.City, "Autobahn Road departure"), new PakistanRouteStop("Nooriabad", PakistanSettlementKind.Town, "Industrial rest and service area"), new PakistanRouteStop("Dumba Goth", PakistanSettlementKind.Junction, "Karachi outer approach"), new PakistanRouteStop("Karachi", PakistanSettlementKind.City, "Northern urban entry") }),
            new PakistanTravelRoute("bahawalpur-multan", "bahawalpur", "multan", "N-5 / southern Punjab corridor", 100f, new[] { new PakistanRouteStop("Bahawalpur", PakistanSettlementKind.City, "Farid Gate departure"), new PakistanRouteStop("Ahmedpur East", PakistanSettlementKind.Town, "Town and palace-road junction"), new PakistanRouteStop("Lodhran", PakistanSettlementKind.City, "Railway and highway crossing"), new PakistanRouteStop("Multan", PakistanSettlementKind.City, "Southern Punjab hub") }),
            new PakistanTravelRoute("sialkot-gujranwala", "sialkot", "gujranwala", "Sialkot–Gujranwala regional road", 55f, new[] { new PakistanRouteStop("Sialkot", PakistanSettlementKind.City, "Paris Road departure"), new PakistanRouteStop("Daska", PakistanSettlementKind.Town, "Town bazaar and workshop streets"), new PakistanRouteStop("Gujranwala", PakistanSettlementKind.City, "GT Road commercial approach") }),
            new PakistanTravelRoute("rawalpindi-abbottabad", "rawalpindi", "abbottabad", "N-35 / Hazara route", 120f, new[] { new PakistanRouteStop("Rawalpindi", PakistanSettlementKind.City, "Twin-city departure"), new PakistanRouteStop("Taxila", PakistanSettlementKind.City, "Historic city approach"), new PakistanRouteStop("Hassan Abdal", PakistanSettlementKind.Town, "Hazara route junction"), new PakistanRouteStop("Haripur", PakistanSettlementKind.City, "Hazara valley town"), new PakistanRouteStop("Abbottabad", PakistanSettlementKind.City, "Hill-city entry") }),
            new PakistanTravelRoute("karachi-quetta", "karachi", "quetta", "N-25 / RCD Highway", 690f, new[] { new PakistanRouteStop("Karachi", PakistanSettlementKind.City, "Northern highway departure"), new PakistanRouteStop("Hub", PakistanSettlementKind.Town, "Balochistan gateway"), new PakistanRouteStop("Uthal", PakistanSettlementKind.Town, "Lasbela district approach"), new PakistanRouteStop("Khuzdar", PakistanSettlementKind.City, "Mountain highway town"), new PakistanRouteStop("Kalat", PakistanSettlementKind.Town, "Highland approach"), new PakistanRouteStop("Quetta", PakistanSettlementKind.City, "Quetta valley entry") })
            new PakistanTravelRoute("faisalabad-multan", "faisalabad", "multan", "M-4 motorway corridor", 240f,
                new[] {
                    new PakistanRouteStop("Faisalabad", PakistanSettlementKind.City, "Industrial city departure"),
                    new PakistanRouteStop("Gojra", PakistanSettlementKind.City, "Motorway-side city"),
                    new PakistanRouteStop("Toba Tek Singh", PakistanSettlementKind.City, "District town"),
                    new PakistanRouteStop("Shorkot", PakistanSettlementKind.Town, "Rural and cantonment-side links"),
                    new PakistanRouteStop("Abdul Hakeem", PakistanSettlementKind.Town, "Motorway interchange town"),
                    new PakistanRouteStop("Khanewal", PakistanSettlementKind.City, "Regional road junction"),
                    new PakistanRouteStop("Multan", PakistanSettlementKind.City, "Southern Punjab hub")
                })
        };

        public static PakistanTravelRoute[] All
        {
            get
            {
                var copy = new PakistanTravelRoute[Routes.Length];
                for (int i = 0; i < Routes.Length; i++) copy[i] = CloneRoute(Routes[i]);
                return copy;
            }
        }

        /// <summary>Finds a route in either direction and returns an independent journey plan.</summary>
        public static PakistanTravelRoute GetTravelPlan(string fromCityId, string toCityId)
        {
            if (string.IsNullOrWhiteSpace(fromCityId) || string.IsNullOrWhiteSpace(toCityId))
                return null;
            for (int i = 0; i < Routes.Length; i++)
            {
                PakistanTravelRoute route = Routes[i];
                if (string.Equals(route.fromCityId, fromCityId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(route.toCityId, toCityId, StringComparison.OrdinalIgnoreCase))
                    return CloneRoute(route);
                if (string.Equals(route.fromCityId, toCityId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(route.toCityId, fromCityId, StringComparison.OrdinalIgnoreCase))
                    return ReverseRoute(route);
            }
            return null;
        }

        public static PakistanRouteStop[] GetTravelStops(string fromCityId, string toCityId)
        {
            PakistanTravelRoute route = GetTravelPlan(fromCityId, toCityId);
            return route == null ? Array.Empty<PakistanRouteStop>() : (PakistanRouteStop[])route.stops.Clone();
        }

        /// <summary>Returns catalog integrity issues for editor validation and automated checks.</summary>
        public static string[] ValidateCatalog()
        {
            var errors = new System.Collections.Generic.List<string>();
            var ids = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Routes.Length; i++)
            {
                PakistanTravelRoute route = Routes[i];
                if (route == null) { errors.Add("Route " + i + " is null."); continue; }
                if (string.IsNullOrWhiteSpace(route.id) || !ids.Add(route.id))
                    errors.Add("Route " + i + " has a blank or duplicate id.");
                if (string.IsNullOrWhiteSpace(route.fromCityId) || string.IsNullOrWhiteSpace(route.toCityId) ||
                    string.Equals(route.fromCityId, route.toCityId, StringComparison.OrdinalIgnoreCase))
                    errors.Add("Route " + route.id + " has invalid city endpoints.");
                if (float.IsNaN(route.approximateLengthKm) || float.IsInfinity(route.approximateLengthKm) ||
                    route.approximateLengthKm <= 0f)
                    errors.Add("Route " + route.id + " has an invalid approximate length.");
                if (route.stops == null || route.stops.Length < 2)
                {
                    errors.Add("Route " + route.id + " must contain origin and destination stops.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(route.stops[0].name) ||
                    string.IsNullOrWhiteSpace(route.stops[route.stops.Length - 1].name))
                    errors.Add("Route " + route.id + " has a blank endpoint stop.");
                for (int s = 0; s < route.stops.Length; s++)
                    if (string.IsNullOrWhiteSpace(route.stops[s].name))
                        errors.Add("Route " + route.id + " has a blank stop at index " + s + ".");
            }
            if (!HasOnlyKnownCityEndpoints())
                errors.Add("One or more routes reference a city missing from PakistanCityCatalog.");
            return errors.ToArray();
        }

        private static PakistanTravelRoute CloneRoute(PakistanTravelRoute source)
        {
            return new PakistanTravelRoute(source.id, source.fromCityId, source.toCityId,
                source.roadName, source.approximateLengthKm,
                source.stops == null ? Array.Empty<PakistanRouteStop>() :
                (PakistanRouteStop[])source.stops.Clone());
        }

        private static PakistanTravelRoute ReverseRoute(PakistanTravelRoute source)
        {
            PakistanRouteStop[] stops = new PakistanRouteStop[source.stops == null ? 0 : source.stops.Length];
            for (int i = 0; i < stops.Length; i++) stops[i] = source.stops[stops.Length - 1 - i];
            return new PakistanTravelRoute(source.id + "-reverse", source.toCityId, source.fromCityId,
                source.roadName, source.approximateLengthKm, stops);
        }

        public static PakistanTravelRoute Get(string routeId)
        {
            if (string.IsNullOrWhiteSpace(routeId)) return null;
            for (int i = 0; i < Routes.Length; i++)
                if (string.Equals(Routes[i].id, routeId, StringComparison.OrdinalIgnoreCase))
                    return CloneRoute(Routes[i]);
            return null;
        }

        public static PakistanTravelRoute[] FromCity(string cityId)
        {
            if (string.IsNullOrWhiteSpace(cityId)) return Array.Empty<PakistanTravelRoute>();
            var matches = new System.Collections.Generic.List<PakistanTravelRoute>();
            for (int i = 0; i < Routes.Length; i++)
                if (string.Equals(Routes[i].fromCityId, cityId, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Routes[i].toCityId, cityId, StringComparison.OrdinalIgnoreCase))
                    matches.Add(CloneRoute(Routes[i]));
            return matches.ToArray();
        }

        /// <summary>Returns unique directly connected destination city IDs.</summary>
        public static string[] ConnectedCityIds(string cityId)
        {
            if (string.IsNullOrWhiteSpace(cityId)) return Array.Empty<string>();
            var connected = new System.Collections.Generic.List<string>();
            var seen = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Routes.Length; i++)
            {
                string candidate = null;
                if (string.Equals(Routes[i].fromCityId, cityId, StringComparison.OrdinalIgnoreCase))
                    candidate = Routes[i].toCityId;
                else if (string.Equals(Routes[i].toCityId, cityId, StringComparison.OrdinalIgnoreCase))
                    candidate = Routes[i].fromCityId;
                if (!string.IsNullOrWhiteSpace(candidate) && seen.Add(candidate))
                    connected.Add(candidate);
            }
            return connected.ToArray();
        }

        /// <summary>Checks route endpoints against the Pakistan city hub catalog.</summary>
        public static bool HasOnlyKnownCityEndpoints()
        {
            for (int i = 0; i < Routes.Length; i++)
                if (PakistanCityCatalog.IndexOf(Routes[i].fromCityId) < 0 ||
                    PakistanCityCatalog.IndexOf(Routes[i].toCityId) < 0)
                    return false;
            return true;
        }
    }
}
