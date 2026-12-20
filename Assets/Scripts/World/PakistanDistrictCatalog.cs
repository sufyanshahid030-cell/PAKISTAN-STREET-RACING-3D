using System;

namespace PakistanStreetRacing
{
    [Serializable]
    public struct PakistanDistrictDefinition
    {
        public string id;
        public string displayName;
        public string regionStyle;
        public string landmark;
        public PakistanDistrictDefinition(string key, string name, string style, string feature)
        { id = key; displayName = name; regionStyle = style; landmark = feature; }
    }

    public static class PakistanDistrictCatalog
    {
        public static readonly PakistanDistrictDefinition[] Districts =
        {
            new PakistanDistrictDefinition("old-city", "Old City", "Dense bazaars and narrow streets", "Historic gate"),
            new PakistanDistrictDefinition("modern-centre", "Modern Centre", "Commercial towers and wide boulevards", "Civic plaza"),
            new PakistanDistrictDefinition("residential", "Residential Blocks", "Houses, parks and local streets", "Community park"),
            new PakistanDistrictDefinition("industrial", "Industrial Estate", "Warehouses and freight roads", "Factory yard"),
            new PakistanDistrictDefinition("canal-road", "Canal Road", "Fast divided arterial and service lanes", "Canal crossing"),
            new PakistanDistrictDefinition("university", "University Quarter", "Campus roads and green spaces", "Campus entrance"),
            new PakistanDistrictDefinition("outskirts", "City Outskirts", "Open plots and low-rise settlements", "Outer checkpoint"),
            new PakistanDistrictDefinition("ring-road", "Ring Road", "High-speed bypass and interchanges", "Flyover junction"),
            new PakistanDistrictDefinition("hill-view", "Hill View", "Elevated scenic roads and overlooks", "Scenic lookout")
        };

        public static PakistanDistrictDefinition Get(int index)
        {
            if (Districts.Length == 0) return default;
            return Districts[Math.Max(0, Math.Min(index, Districts.Length - 1))];
        }
    }
}