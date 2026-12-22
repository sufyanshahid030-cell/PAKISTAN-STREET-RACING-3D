using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class PoliceFineReceipt
    {
        public int receiptNumber;
        public string checkpointName;
        public string offence;
        public string missingDocuments;
        public int amount;
        public string paidAt;
    }

    [Serializable]
    internal sealed class PoliceFineReceiptStore
    {
        public PoliceFineReceipt[] receipts = new PoliceFineReceipt[0];
    }

    /// <summary>Small persistent local ledger for traffic-police fine receipts.</summary>
    public static class PoliceFineLedger
    {
        private const string StorageKey = "PSR_POLICE_FINE_LEDGER_V1";
        private const int MaximumReceipts = 40;
        private static PoliceFineReceiptStore cached;

        private static PoliceFineReceiptStore Store
        {
            get
            {
                if (cached != null) return cached;
                string json = PlayerPrefs.GetString(StorageKey, "");
                cached = string.IsNullOrEmpty(json)
                    ? new PoliceFineReceiptStore()
                    : JsonUtility.FromJson<PoliceFineReceiptStore>(json);
                if (cached == null || cached.receipts == null)
                    cached = new PoliceFineReceiptStore();
                return cached;
            }
        }

        public static int Count => Store.receipts.Length;
        public static int TotalPaid
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Store.receipts.Length; i++)
                    if (Store.receipts[i] != null) total += Store.receipts[i].amount;
                return total;
            }
        }

        public static PoliceFineReceipt Latest =>
            Store.receipts.Length == 0 ? null : Store.receipts[Store.receipts.Length - 1];

        public static PoliceFineReceipt Record(string checkpoint, string offence,
            string missingDocuments, int amount)
        {
            if (amount <= 0) return null;
            PoliceFineReceipt[] old = Store.receipts;
            int start = Math.Max(0, old.Length - MaximumReceipts + 1);
            int count = old.Length - start;
            PoliceFineReceipt[] next = new PoliceFineReceipt[count + 1];
            for (int i = 0; i < count; i++) next[i] = old[start + i];
            int number = old.Length == 0 || old[old.Length - 1] == null
                ? 1 : old[old.Length - 1].receiptNumber + 1;
            PoliceFineReceipt receipt = new PoliceFineReceipt
            {
                receiptNumber = number,
                checkpointName = string.IsNullOrWhiteSpace(checkpoint) ? "Traffic Police Checkpoint" : checkpoint,
                offence = string.IsNullOrWhiteSpace(offence) ? "Missing vehicle documents" : offence,
                missingDocuments = missingDocuments ?? "",
                amount = amount,
                paidAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
            next[next.Length - 1] = receipt;
            Store.receipts = next;
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store));
            PlayerPrefs.Save();
            return receipt;
        }

        public static void ClearForTests()
        {
            cached = null;
            PlayerPrefs.DeleteKey(StorageKey);
        }
    }
}
