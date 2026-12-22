using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class HospitalVisitEntry
    {
        public int recordNumber;
        public string hospitalName;
        public string hospitalType;
        public string eventName;
        public string details;
        public int amount;
        public string recordedAt;
    }

    [Serializable]
    internal sealed class HospitalVisitStore
    {
        public HospitalVisitEntry[] entries = new HospitalVisitEntry[0];
    }

    /// <summary>Device-local, bounded history of hospital admission and treatment events.</summary>
    public static class HospitalVisitLedger
    {
        private const string StorageKey = "PSR_HOSPITAL_VISITS_V1";
        private const int MaximumEntries = 50;
        private static HospitalVisitStore cached;

        private static HospitalVisitStore Store
        {
            get
            {
                if (cached != null) return cached;
                string json = PlayerPrefs.GetString(StorageKey, "");
                cached = string.IsNullOrEmpty(json)
                    ? new HospitalVisitStore()
                    : JsonUtility.FromJson<HospitalVisitStore>(json);
                if (cached == null || cached.entries == null) cached = new HospitalVisitStore();
                return cached;
            }
        }

        public static int Count => Store.entries.Length;
        public static HospitalVisitEntry Latest =>
            Store.entries.Length == 0 ? null : Store.entries[Store.entries.Length - 1];

        public static int TotalBilled
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Store.entries.Length; i++)
                    if (Store.entries[i] != null) total += Store.entries[i].amount;
                return total;
            }
        }

        public static HospitalVisitEntry Recent(int newestFirstIndex)
        {
            int index = Store.entries.Length - 1 - newestFirstIndex;
            return index < 0 || index >= Store.entries.Length ? null : Store.entries[index];
        }

        public static HospitalVisitEntry Record(string hospitalName, string hospitalType,
            string eventName, string details, int amount = 0)
        {
            HospitalVisitEntry[] old = Store.entries;
            int start = Math.Max(0, old.Length - MaximumEntries + 1);
            int count = old.Length - start;
            HospitalVisitEntry[] next = new HospitalVisitEntry[count + 1];
            for (int i = 0; i < count; i++) next[i] = old[start + i];
            int number = old.Length == 0 || old[old.Length - 1] == null
                ? 1 : old[old.Length - 1].recordNumber + 1;
            HospitalVisitEntry entry = new HospitalVisitEntry
            {
                recordNumber = number,
                hospitalName = hospitalName ?? "Pakistan Hospital",
                hospitalType = hospitalType ?? "Unknown",
                eventName = eventName ?? "Hospital visit",
                details = details ?? "",
                amount = Math.Max(0, amount),
                recordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
            next[next.Length - 1] = entry;
            Store.entries = next;
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store));
            PlayerPrefs.Save();
            return entry;
        }
    }
}
