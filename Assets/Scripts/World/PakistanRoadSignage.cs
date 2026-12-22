using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class PakistanRoadSignEntry
    {
        public string placeName;
        public PakistanSettlementKind kind;
        public float distanceFromPlayerKm;
        public string roadLabel;

        public PakistanRoadSignEntry(string name, PakistanSettlementKind placeKind, float distanceKm, string road)
        {
            placeName = name;
            kind = placeKind;
            distanceFromPlayerKm = distanceKm;
            roadLabel = road ?? string.Empty;
        }

        public string DistanceText
        {
            get { return Mathf.CeilToInt(Mathf.Max(0f, distanceFromPlayerKm)).ToString() + " KM"; }
        }
    }

    /// <summary>
    /// Builds highway sign content from measured route-chainage values. It deliberately
    /// rejects approximate catalog lengths: callers must supply verified cumulative
    /// road distances for each stop before showing kilometre boards in the live world.
    /// </summary>
    public static class PakistanRoadSignage
    {
        public static bool TryBuildUpcomingSigns(
            string roadLabel,
            string[] orderedStopNames,
            float[] cumulativeRoadKm,
            float playerRouteKm,
            int maximumSigns,
            out PakistanRoadSignEntry[] signs)
        {
            signs = Array.Empty<PakistanRoadSignEntry>();
            if (string.IsNullOrWhiteSpace(roadLabel) || orderedStopNames == null ||
                cumulativeRoadKm == null || orderedStopNames.Length != cumulativeRoadKm.Length ||
                orderedStopNames.Length < 2 || float.IsNaN(playerRouteKm) ||
                float.IsInfinity(playerRouteKm) || playerRouteKm < 0f || maximumSigns <= 0)
                return false;

            float previous = -1f;
            for (int i = 0; i < cumulativeRoadKm.Length; i++)
            {
                float km = cumulativeRoadKm[i];
                if (string.IsNullOrWhiteSpace(orderedStopNames[i]) || float.IsNaN(km) ||
                    float.IsInfinity(km) || km < 0f || (i == 0 && km != 0f) ||
                    (i > 0 && km <= previous))
                    return false;
                previous = km;
            }

            if (playerRouteKm > cumulativeRoadKm[cumulativeRoadKm.Length - 1])
                return false;

            var upcoming = new List<PakistanRoadSignEntry>();
            for (int i = 0; i < orderedStopNames.Length && upcoming.Count < maximumSigns; i++)
            {
                float remaining = cumulativeRoadKm[i] - playerRouteKm;
                if (remaining < -0.01f) continue;
                upcoming.Add(new PakistanRoadSignEntry(
                    orderedStopNames[i], InferKind(i, orderedStopNames.Length),
                    Mathf.Max(0f, remaining), roadLabel));
            }
            signs = upcoming.ToArray();
            return signs.Length > 0;
        }

        public static string FormatBoardLine(PakistanRoadSignEntry entry)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.placeName)) return string.Empty;
            return entry.placeName + "  " + entry.DistanceText;
        }

        public static string FormatRouteConfirmation(string roadLabel, string destination, float remainingKm)
        {
            if (string.IsNullOrWhiteSpace(roadLabel) || string.IsNullOrWhiteSpace(destination) ||
                float.IsNaN(remainingKm) || float.IsInfinity(remainingKm) || remainingKm < 0f)
                return string.Empty;
            return roadLabel + "  |  " + destination + " " + Mathf.CeilToInt(remainingKm) + " KM";
        }

        private static PakistanSettlementKind InferKind(int index, int count)
        {
            if (index == 0 || index == count - 1) return PakistanSettlementKind.City;
            return PakistanSettlementKind.Town;
        }
    }
}
