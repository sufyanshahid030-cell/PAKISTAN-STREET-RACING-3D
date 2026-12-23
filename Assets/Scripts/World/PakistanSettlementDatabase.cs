using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class PakistanSettlementRecord
    {
        public string id;
        public string name;
        public string kind;
        public string province;
        public string district;
        public string tehsil;
        public float latitude;
        public float longitude;
        public bool administrativelyVerified;
        public bool coordinateVerified;
        public string source;

        public bool HasCoordinates
        {
            get { return latitude >= -90f && latitude <= 90f && longitude >= -180f && longitude <= 180f && (latitude != 0f || longitude != 0f); }
        }

        // Broad sanity bounds only; authoritative GIS boundaries must still be used
        // for final placement and route construction.
        public bool IsWithinPakistanBounds
        {
            get { return latitude >= 23.5f && latitude <= 37.5f && longitude >= 60.5f && longitude <= 77.9f; }
        }

        public bool IsWorldPlaceable
        {
            get { return HasCoordinates && IsWithinPakistanBounds && coordinateVerified && administrativelyVerified && !string.IsNullOrWhiteSpace(source); }
        }
    }

    [Serializable]
    public sealed class PakistanSettlementDatabaseData
    {
        public int schemaVersion;
        public string coordinateSystem;
        public PakistanSettlementRecord[] settlements;
    }

    /// <summary>Loads the verified/attributed settlement export produced by tools/build_settlement_database.py.</summary>
    public static class PakistanSettlementDatabase
    {
        public static PakistanSettlementRecord[] Load(TextAsset jsonAsset)
        {
            if (jsonAsset == null) return Array.Empty<PakistanSettlementRecord>();
            PakistanSettlementDatabaseData data;
            try { data = JsonUtility.FromJson<PakistanSettlementDatabaseData>(jsonAsset.text); }
            catch (Exception) { return Array.Empty<PakistanSettlementRecord>(); }
            if (data == null || data.schemaVersion != 1 || data.settlements == null)
                return Array.Empty<PakistanSettlementRecord>();
            var valid = new List<PakistanSettlementRecord>(data.settlements.Length);
            var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < data.settlements.Length; i++)
            {
                PakistanSettlementRecord item = data.settlements[i];
                if (item == null || string.IsNullOrWhiteSpace(item.id) || string.IsNullOrWhiteSpace(item.name))
                    continue;
                // A duplicated ID makes save/streaming references ambiguous. Keep the
                // first source record only; the offline audit reports the duplicate.
                if (!seenIds.Add(item.id.Trim()))
                    continue;
                valid.Add(item);
            }
            return valid.ToArray();
        }

        public static PakistanSettlementRecord[] ForDistrict(PakistanSettlementRecord[] records, string district)
        {
            if (records == null || string.IsNullOrWhiteSpace(district))
                return Array.Empty<PakistanSettlementRecord>();
            var matches = new List<PakistanSettlementRecord>();
            for (int i = 0; i < records.Length; i++)
                if (records[i] != null && string.Equals(records[i].district, district, StringComparison.OrdinalIgnoreCase))
                    matches.Add(records[i]);
            return matches.ToArray();
        }

        /// <summary>
        /// Returns only records safe to consider for world placement. This does not
        /// create roads or prove GIS boundary accuracy; it only enforces provenance
        /// and coordinate sanity before a caller builds a streamed settlement.
        /// </summary>
        public static PakistanSettlementRecord[] ForWorldPlacement(PakistanSettlementRecord[] records)
        {
            if (records == null || records.Length == 0)
                return Array.Empty<PakistanSettlementRecord>();
            var matches = new List<PakistanSettlementRecord>();
            for (int i = 0; i < records.Length; i++)
                if (records[i] != null && records[i].IsWorldPlaceable)
                    matches.Add(records[i]);
            return matches.ToArray();
        }
    }
}
