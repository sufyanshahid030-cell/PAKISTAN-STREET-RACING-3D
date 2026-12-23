using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class ShopPurchaseReceipt
    {
        public int receiptNumber;
        public string shopName;
        public string itemId;
        public string itemName;
        public int amount;
        public string purchasedAt;
    }

    [Serializable]
    internal sealed class ShopPurchaseStore
    {
        public ShopPurchaseReceipt[] receipts = new ShopPurchaseReceipt[0];
    }

    /// <summary>Bounded persistent ledger for successful roadside shop purchases.</summary>
    public static class ShopPurchaseLedger
    {
        private const string StorageKey = "PSR_SHOP_PURCHASE_LEDGER_V1";
        private const int MaximumReceipts = 50;
        private static ShopPurchaseStore cached;

        private static ShopPurchaseStore Store
        {
            get
            {
                if (cached != null) return cached;
                string json = PlayerPrefs.GetString(StorageKey, "");
                cached = string.IsNullOrEmpty(json) ? new ShopPurchaseStore() :
                    JsonUtility.FromJson<ShopPurchaseStore>(json);
                if (cached == null || cached.receipts == null) cached = new ShopPurchaseStore();
                return cached;
            }
        }

        public static int Count => Store.receipts.Length;
        public static int CountForShop(string shopName)
        {
            if (string.IsNullOrWhiteSpace(shopName)) return 0;
            int count = 0;
            for (int i = 0; i < Store.receipts.Length; i++)
                if (Store.receipts[i] != null && string.Equals(Store.receipts[i].shopName, shopName, StringComparison.Ordinal))
                    count++;
            return count;
        }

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

        public static ShopPurchaseReceipt Recent(int newestFirstIndex)
        {
            int index = Store.receipts.Length - 1 - newestFirstIndex;
            return index < 0 || index >= Store.receipts.Length ? null : Store.receipts[index];
        }

        public static void Record(string shop, string itemId, string itemName, int amount)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(itemId)) return;
            ShopPurchaseReceipt[] old = Store.receipts;
            int start = Math.Max(0, old.Length - MaximumReceipts + 1);
            int count = old.Length - start;
            ShopPurchaseReceipt[] next = new ShopPurchaseReceipt[count + 1];
            for (int i = 0; i < count; i++) next[i] = old[start + i];
            int number = old.Length == 0 || old[old.Length - 1] == null ? 1 :
                old[old.Length - 1].receiptNumber + 1;
            next[next.Length - 1] = new ShopPurchaseReceipt
            {
                receiptNumber = number,
                shopName = shop ?? "Roadside Shop",
                itemId = itemId,
                itemName = itemName ?? itemId,
                amount = amount,
                purchasedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
            Store.receipts = next;
            PlayerPrefs.SetString(StorageKey, JsonUtility.ToJson(Store));
            PlayerPrefs.Save();
        }
    }
}
