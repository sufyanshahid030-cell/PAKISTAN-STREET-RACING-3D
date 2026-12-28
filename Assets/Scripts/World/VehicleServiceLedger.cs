using System;
using System.Globalization;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class VehicleServiceReceipt
    {
        public int receiptNumber;
        public string workshopName;
        public string vehicleId;
        public string serviceType;
        public int amount;
        public string servicedAt;
    }

    [Serializable]
    internal sealed class VehicleServiceStore
    {
        public VehicleServiceReceipt[] receipts = new VehicleServiceReceipt[0];
    }

    /// <summary>Bounded local service history for repairs and tyre replacement.</summary>
    public static class VehicleServiceLedger
    {
        private const string StorageKey = "PSR_VEHICLE_SERVICE_LEDGER_V1";
        private const string LifetimeCountKey = "PSR_VEHICLE_SERVICE_LIFETIME_COUNT_V1";
        private const string LifetimeTotalKey = "PSR_VEHICLE_SERVICE_LIFETIME_TOTAL_V1";
        private const int MaximumReceipts = 40;
        private static VehicleServiceStore cached;

        private static VehicleServiceStore Store
        {
            get
            {
                if (cached != null) return cached;
                string json = PlayerPrefs.GetString(StorageKey, "");
                cached = string.IsNullOrEmpty(json) ? new VehicleServiceStore() :
                    JsonUtility.FromJson<VehicleServiceStore>(json);
                if (cached == null || cached.receipts == null) cached = new VehicleServiceStore();
                return cached;
            }
        }

        public static int Count => Store.receipts.Length;
        public static VehicleServiceReceipt Latest =>
            Store.receipts.Length == 0 ? null : Store.receipts[Store.receipts.Length - 1];
        public static long LifetimeCount
        {
            get
            {
                EnsureLifetimeCounters();
                return ReadLong(LifetimeCountKey);
            }
        }

        public static long TotalSpent
        {
            get
            {
                EnsureLifetimeCounters();
                return ReadLong(LifetimeTotalKey);
            }
        }

        private static long ReadLong(string key)
        {
            long value;
            return long.TryParse(PlayerPrefs.GetString(key, "0"), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out value) ? Math.Max(0L, value) : 0L;
        }

        private static void WriteLong(string key, long value)
        {
            PlayerPrefs.SetString(key, Math.Max(0L, value).ToString(CultureInfo.InvariantCulture));
        }

        private static void EnsureLifetimeCounters()
        {
            if (PlayerPrefs.HasKey(LifetimeCountKey) && PlayerPrefs.HasKey(LifetimeTotalKey)) return;
            long count = Store.receipts.Length;
            long total = 0;
            for (int i = 0; i < Store.receipts.Length; i++)
                if (Store.receipts[i] != null) total += Math.Max(0, Store.receipts[i].amount);
            if (!PlayerPrefs.HasKey(LifetimeCountKey)) WriteLong(LifetimeCountKey, count);
            if (!PlayerPrefs.HasKey(LifetimeTotalKey)) WriteLong(LifetimeTotalKey, total);
            PlayerPrefs.Save();
        }

        public static VehicleServiceReceipt Recent(int newestFirstIndex)
        {
            int index = Store.receipts.Length - 1 - newestFirstIndex;
            return index < 0 || index >= Store.receipts.Length ? null : Store.receipts[index];
        }

        public static void Record(string workshop, string vehicle, string service, int amount)
        {
            if (amount <= 0) return;
            VehicleServiceReceipt[] old = Store.receipts;
            int start = Math.Max(0, old.Length - MaximumReceipts + 1);
            int count = old.Length - start;
            VehicleServiceReceipt[] next = new VehicleServiceReceipt[count + 1];
            for (int i = 0; i < count; i++) next[i] = old[start + i];
            EnsureLifetimeCounters();
            long lifetimeCount = LifetimeCount;
            int nextNumber = lifetimeCount >= int.MaxValue ? int.MaxValue : (int)lifetimeCount + 1;
            next[next.Length - 1] = new VehicleServiceReceipt
            {
                receiptNumber = nextNumber,
                workshopName = workshop ?? "Vehicle Workshop",
                vehicleId = vehicle ?? "Unknown",
                serviceType = service ?? "Service",
                amount = amount,
                servicedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
            Store.receipts = next;
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store));
            WriteLong(LifetimeCountKey, lifetimeCount + 1);
            WriteLong(LifetimeTotalKey, TotalSpent + amount);
            PlayerPrefs.Save();
        }
    }
}
