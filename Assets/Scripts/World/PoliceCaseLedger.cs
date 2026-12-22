using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class PoliceCaseRecord
    {
        public int caseNumber;
        public string stationName;
        public string stationType;
        public string status;
        public string openedAt;
        public string closedAt;
    }

    [Serializable]
    internal sealed class PoliceCaseStore
    {
        public PoliceCaseRecord[] cases = new PoliceCaseRecord[0];
    }

    /// <summary>Device-local, bounded case register for the prototype police stations.</summary>
    public static class PoliceCaseLedger
    {
        private const string StorageKey = "PSR_POLICE_CASE_LEDGER_V1";
        private const int MaximumCases = 50;
        private static PoliceCaseStore cached;

        private static PoliceCaseStore Store
        {
            get
            {
                if (cached != null) return cached;
                string json = PlayerPrefs.GetString(StorageKey, "");
                cached = string.IsNullOrEmpty(json) ? new PoliceCaseStore() :
                    JsonUtility.FromJson<PoliceCaseStore>(json);
                if (cached == null || cached.cases == null) cached = new PoliceCaseStore();
                return cached;
            }
        }

        public static int Count => Store.cases.Length;
        public static PoliceCaseRecord Latest =>
            Store.cases.Length == 0 ? null : Store.cases[Store.cases.Length - 1];

        public static int Register(string stationName, string stationType)
        {
            PoliceCaseRecord latest = Latest;
            int number = latest == null ? 1001 : latest.caseNumber + 1;
            PoliceCaseRecord[] old = Store.cases;
            int start = Math.Max(0, old.Length - MaximumCases + 1);
            int count = old.Length - start;
            PoliceCaseRecord[] next = new PoliceCaseRecord[count + 1];
            for (int i = 0; i < count; i++) next[i] = old[start + i];
            next[next.Length - 1] = new PoliceCaseRecord
            {
                caseNumber = number,
                stationName = stationName ?? "Police Station",
                stationType = stationType ?? "Unknown",
                status = "Driver in custody - case registered",
                openedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                closedAt = ""
            };
            Store.cases = next;
            Save();
            return number;
        }

        public static bool Close(int caseNumber, string status)
        {
            for (int i = Store.cases.Length - 1; i >= 0; i--)
            {
                PoliceCaseRecord record = Store.cases[i];
                if (record == null || record.caseNumber != caseNumber) continue;
                record.status = string.IsNullOrWhiteSpace(status) ? "Case closed" : status;
                record.closedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                Save();
                return true;
            }
            return false;
        }

        private static void Save()
        {
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store));
            PlayerPrefs.Save();
        }
    }
}
