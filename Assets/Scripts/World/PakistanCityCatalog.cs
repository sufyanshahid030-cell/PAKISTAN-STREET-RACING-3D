using System;

namespace PakistanStreetRacing
{
    [Serializable]
    public struct PakistanCityDefinition
    {
        public string id;
        public string displayName;
        public string province;
        public string visualIdentity;
        public string terrainStyle;
        public string mainRoadCharacter;
        public string[] districts;
        public string[] landmarks;
        public float worldSize;
        public float roadWidth;

        public PakistanCityDefinition(string key, string name, string region, string identity,
            string terrain, string roadCharacter, string[] areas, string[] features, float size, float width)
        {
            id = key; displayName = name; province = region; visualIdentity = identity;
            terrainStyle = terrain; mainRoadCharacter = roadCharacter;
            districts = areas; landmarks = features; worldSize = size; roadWidth = width;
        }
    }

    // City identities are grounded in real Pakistani urban geography; the game art is original
    // procedural content and is not copied from map tiles, photographs, or proprietary datasets.
    public static class PakistanCityCatalog
    {
        public const int RequiredCityCount = 16;
        public static readonly PakistanCityDefinition[] Cities =
        {
            new PakistanCityDefinition("lahore", "Lahore", "Punjab",
                "Mughal heritage, dense bazaars, modern commercial avenues and canal corridors",
                "Flat river plain with Ravi-side outskirts and canal edges",
                "Ring Road links, Canal Road, broad boulevards and tight old-city lanes",
                new[] { "Walled City", "Mall Road and Civil Lines", "Gulberg and Liberty", "Johar Town", "Model Town", "DHA", "Canal Road", "Ravi Outskirts", "Ring Road" },
                new[] { "Badshahi Mosque", "Lahore Fort", "Minar-e-Pakistan", "Shalimar Gardens", "Liberty Market", "Gaddafi Stadium" }, 920f, 18f),

            new PakistanCityDefinition("islamabad", "Islamabad", "ICT",
                "Planned green sectors, diplomatic enclave, monumental avenues and Margalla views",
                "Gentle foothills rising toward the Margalla Hills",
                "Wide sector avenues, roundabouts, expressways and winding hill approaches",
                new[] { "F-6 and F-7", "Blue Area", "F-8 and F-10", "G- sectors", "Diplomatic Enclave", "Lake View", "I- sectors", "Margalla Foothills", "Expressway Edge" },
                new[] { "Faisal Mosque", "Pakistan Monument", "Daman-e-Koh", "Shakarparian", "Rawal Lake", "Centaurus" }, 920f, 22f),

            new PakistanCityDefinition("karachi", "Karachi", "Sindh",
                "Coastal megacity, port freight corridors, dense markets and seaside avenues",
                "Coastal plain, sea-facing edge and dry northern outskirts",
                "Wide port roads, flyovers, expressways, dense inner-city streets and coastal drives",
                new[] { "Saddar", "Clifton", "Defence", "Shahrah-e-Faisal", "Old City and Kharadar", "Port and Keamari", "Gulshan-e-Iqbal", "North Nazimabad", "Coastal Drive" },
                new[] { "Mazar-e-Quaid", "Mohatta Palace", "Frere Hall", "Clifton Beach", "Port Grand", "National Stadium" }, 1100f, 24f),

            new PakistanCityDefinition("faisalabad", "Faisalabad", "Punjab",
                "Historic eight-bazaar clock-tower centre, textile industry and radial city roads",
                "Flat central Punjab agricultural plain",
                "Radial bazaars from the clock tower, industrial freight roads and circular arterials",
                new[] { "Clock Tower Core", "D-Ground", "People's Colony", "Susan Road", "Jinnah Colony", "Industrial Estate", "Canal Road", "Sargodha Road Edge", "Jaranwala Road Edge" },
                new[] { "Ghanta Ghar", "Eight Bazaar Streets", "Lyallpur Museum", "Jinnah Garden", "Faisalabad Railway Station", "Iqbal Stadium" }, 920f, 19f),

            new PakistanCityDefinition("sahiwal", "Sahiwal", "Punjab",
                "Compact district city, GT Road movement, railway heritage and green agricultural edges",
                "Flat fertile plains with canal and farmland outskirts",
                "GT Road spine, railway crossings, compact bazaar streets and feeder roads",
                new[] { "Old Bazaar", "GT Road", "Farid Town", "High Street", "Railway Quarter", "College Road", "Harappa Road Edge", "Canal Colony", "Farm Outskirts" },
                new[] { "Sahiwal Railway Station", "High Street Market", "Jinnah Hall", "Sahiwal Arts Council", "Canal Bridge", "Harappa Heritage Route" }, 760f, 16f),

            new PakistanCityDefinition("samundri", "Samundri", "Punjab",
                "Small-town Punjabi street life, grain markets, workshops and village-road connections",
                "Open agricultural plain with irrigation channels and farm tracks",
                "Compact bazaar spine, tehsil roads, truck approaches and narrow residential lanes",
                new[] { "Main Bazaar", "Tehsil Chowk", "Grain Market", "Railway-side Quarter", "Residential Mohallas", "Workshop Street", "Canal-side Farms", "Jaranwala Road", "Faisalabad Road" },
                new[] { "Samundri Main Chowk", "Grain Market", "Tehsil Offices", "Historic Bazaar Street", "Canal Crossing", "Farm Road Lookout" }, 680f, 14f),

            new PakistanCityDefinition("murree", "Murree", "Punjab",
                "Hill-station bazaars, pine forests, mountain hotels and dramatic valley viewpoints",
                "Steep mountain slopes, forested ridges and deep valleys",
                "Narrow winding hill roads, hairpins, steep climbs and scenic ridge routes",
                new[] { "Mall Road", "Kashmir Point", "Pindi Point", "Bhurban Road", "Patriata Approach", "Lower Topa", "GPO Ridge", "Forest Slopes", "Valley Road" },
                new[] { "Mall Road", "Kashmir Point", "Pindi Point", "Murree GPO", "Patriata Chairlift Approach", "Bhurban Viewpoint" }, 760f, 13f),

            new PakistanCityDefinition("multan", "Multan", "Punjab",
                "Ancient walled city, blue-tiled shrines, busy bazaars and southern Punjab avenues",
                "Hot, flat Indus plain with orchards and outer settlements",
                "Old-city radial lanes, Bosan Road, major chowks and wide suburban roads",
                new[] { "Walled City", "Hussain Agahi Bazaar", "Shah Rukn-e-Alam", "Bosan Road", "Cantt", "Shah Shams", "Vehari Road", "Industrial Estate", "Outer Bypass" },
                new[] { "Shrine of Shah Rukn-e-Alam", "Multan Fort", "Ghanta Ghar", "Hussain Agahi Bazaar", "Shrine of Bahauddin Zakariya", "Bosan Road" }, 920f, 18f),

            new PakistanCityDefinition("peshawar", "Peshawar", "Khyber Pakhtunkhwa",
                "Historic frontier city, Qissa Khwani bazaars, fortified old streets and modern corridors",
                "Broad valley plain framed by distant mountain ridges",
                "Historic bazaar lanes, GT Road, ring-road links and modern BRT corridor",
                new[] { "Qissa Khwani Bazaar", "Andar Shehr", "University Road", "Hayatabad", "Saddar", "GT Road", "Ring Road", "Karkhano Market", "Warsak Road" },
                new[] { "Mahabat Khan Mosque", "Bala Hisar Fort", "Qissa Khwani Bazaar", "Peshawar Museum", "Islamia College", "Sethi House" }, 920f, 18f),
            new PakistanCityDefinition("rawalpindi", "Rawalpindi", "Punjab", "Historic garrison city, dense bazaars, old cantonment streets and twin-city links", "Potohar plateau with rolling rocky terrain and seasonal nullahs", "Murree Road spine, old-city lanes, Saddar commercial streets and Islamabad links", new[] { "Raja Bazaar", "Saddar", "Murree Road", "Satellite Town", "Bahria Town", "Chaklala", "Committee Chowk", "Adiala Road", "Peshawar Road" }, new[] { "Raja Bazaar", "Ayub National Park", "Rawalpindi Railway Station", "Liaquat Bagh", "Army Museum", "Saddar" }, 920f, 18f),
            new PakistanCityDefinition("gujranwala", "Gujranwala", "Punjab", "Industrial Punjab city, food streets, dense markets and GT Road commerce", "Flat fertile plain with peri-urban agricultural edges", "GT Road commercial spine, circular roads, industrial freight routes and bazaar streets", new[] { "Satellite Town", "Model Town", "GT Road", "Civil Lines", "Peoples Colony", "DC Colony", "Gondlanwala Road", "Sialkot Road", "Industrial Estate" }, new[] { "Gujranwala Clock Tower", "Gulshan Iqbal Park", "Jinnah Stadium", "Sheranwala Bagh", "Gondlanwala Chowk", "GT Road Food Street" }, 920f, 19f),
            new PakistanCityDefinition("hyderabad", "Hyderabad", "Sindh", "Historic Sindhi city, bazaars, cultural quarters and Indus-region road movement", "Hot alluvial plain near the Indus with dry outskirts", "Autobahn Road, Station Road, old-city market lanes and national highway approaches", new[] { "Hyderabad City", "Latifabad", "Qasimabad", "Hirabad", "Saddar", "Auto Bhan Road", "Station Road", "Jamshoro Road", "Hala Naka" }, new[] { "Pakka Qila", "Tomb of Mian Ghulam Shah Kalhoro", "Rani Bagh", "Sindh Museum", "Clock Tower", "Shahi Bazaar" }, 920f, 18f),
            new PakistanCityDefinition("quetta", "Quetta", "Balochistan", "Mountain basin city, fruit markets, cantonment avenues and rugged highland scenery", "High-altitude valley basin ringed by dry rocky mountains", "Jinnah Road commercial spine, narrow bazaar streets and mountain pass approaches", new[] { "Jinnah Road", "Kandahari Bazaar", "Liaquat Bazaar", "Satellite Town", "Samungli Road", "Airport Road", "Sariab Road", "Brewery Road", "Hazara Town" }, new[] { "Hanna Lake", "Quetta Railway Station", "Quetta Bazaar", "Askari Park", "Urak Valley Road", "Zarghoon Mountain View" }, 920f, 17f),
            new PakistanCityDefinition("bahawalpur", "Bahawalpur", "Punjab", "Former princely-state heritage, palace architecture, desert-edge markets and broad avenues", "Flat southern Punjab plain transitioning toward Cholistan desert", "Wide palace-era avenues, circular roads, old bazaar lanes and desert highways", new[] { "Farid Gate", "Circular Road", "Model Town", "Satellite Town", "Dubai Mahal Quarter", "Noor Mahal Quarter", "Yazman Road", "Ahmedpur Road", "Cholistan Edge" }, new[] { "Noor Mahal", "Derawar Fort Route", "Gulzar Mahal", "Bahawalpur Central Library", "Farid Gate", "Sadiq Garh Palace Route" }, 920f, 18f),
            new PakistanCityDefinition("sialkot", "Sialkot", "Punjab", "Export manufacturing city, historic core, sports-goods workshops and cantonment roads", "Flat north-eastern Punjab plain with seasonal watercourses", "Paris Road, Kashmir Road, Daska Road, industrial workshop streets and ring links", new[] { "Paris Road", "Cantonment", "Kashmir Road", "Model Town", "Daska Road", "Ugoki Road", "Defence Road", "Industrial Estate", "Old City" }, new[] { "Iqbal Manzil", "Sialkot Fort", "Clock Tower", "Marala Headworks Route", "Jinnah Stadium", "Sialkot Cathedral" }, 920f, 18f),
            new PakistanCityDefinition("abbottabad", "Abbottabad", "Khyber Pakhtunkhwa", "Green hill-city cantonment, mountain gateways, bazaars and pine-covered ridges", "Hilly valley terrain with forested slopes and cooler upland climate", "Karakoram Highway approach, Mansehra Road, narrow cantonment streets and climbing roads", new[] { "Main Bazaar", "Supply Bazaar", "Jinnahabad", "Mandian", "Kakul Road", "Murree Road", "Mansehra Road", "Nawanshehr", "Ayubia Approach" }, new[] { "Ilyasi Mosque", "Pakistan Military Academy Kakul", "Lady Garden Park", "St Luke's Church", "Shimla Hill", "Thandiani Road" }, 920f, 16f)
        };

        public static PakistanCityDefinition Get(int index)
        {
            if (Cities == null || Cities.Length == 0) return default;
            return Cities[Math.Max(0, Math.Min(index, Cities.Length - 1))];
        }

        public static int IndexOf(string cityId)
        {
            if (string.IsNullOrWhiteSpace(cityId) || Cities == null) return -1;
            for (int i = 0; i < Cities.Length; i++)
                if (string.Equals(Cities[i].id, cityId, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
    }
}
