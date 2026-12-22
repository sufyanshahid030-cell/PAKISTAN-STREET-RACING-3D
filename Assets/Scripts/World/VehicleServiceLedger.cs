using System;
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
        public static long TotalSpent
        {
            get
            {
                long total = 0;
                for (int i = 0; i < Store.receipts.Length; i++)
                    if (Store.receipts[i] != null) total += Math.Max(0, Store.receipts[i].amount);
                return total;
            }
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
            int nextNumber = old.Length == 0 || old[old.Length - 1] == null ? 1 :
                old[old.Length - 1].receiptNumber + 1;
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
            PlayerPrefs.Save();
        }
    }
}
