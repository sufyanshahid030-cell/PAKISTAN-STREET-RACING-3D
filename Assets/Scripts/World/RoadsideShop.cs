using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public enum RoadsideShopCategory { Grocery, GeneralStore, MedicalStore, TyreAndPuncture, SpareParts, Workshop, FoodAndHotel }

    [Serializable]
    public sealed class RoadsideShopProduct
    {
        public string itemId;
        public string displayName;
        [Min(1)] public int price = 100;
        [Min(0)] public int stock = 20;
    }

    /// <summary>Small persistent player inventory used by roadside shops.</summary>
    public sealed class PlayerRoadsideInventory : MonoBehaviour
    {
        private const string KeyPrefix = "PSR_Item_";
        public int Count(string itemId) => string.IsNullOrWhiteSpace(itemId) ? 0 : Mathf.Max(0, PlayerPrefs.GetInt(KeyPrefix + itemId, 0));

        public void Add(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return;
            long total = (long)Count(itemId) + quantity;
            PlayerPrefs.SetInt(KeyPrefix + itemId, total > int.MaxValue ? int.MaxValue : (int)total);
            PlayerPrefs.Save();
        }

        public bool TryRemove(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return false;
            int current = Count(itemId);
            if (current < quantity) return false;
            PlayerPrefs.SetInt(KeyPrefix + itemId, current - quantity);
            PlayerPrefs.Save();
            return true;
        }
    }

    /// <summary>Place at a real shop entrance; call TryBuy from its shop UI interaction.</summary>
    public sealed class RoadsideShop : MonoBehaviour
    {
        [SerializeField] private string shopName = "Local General Store";
        [SerializeField] private RoadsideShopCategory category;
        [SerializeField] private RoadsideShopProduct[] products = Array.Empty<RoadsideShopProduct>();
        private bool stockLoaded;
        public string ShopName => shopName;
        public RoadsideShopCategory Category => category;
        public IReadOnlyList<RoadsideShopProduct> Products
        {
            get { EnsureStockLoaded(); return products ?? Array.Empty<RoadsideShopProduct>(); }
        }

        public void Configure(string displayName, RoadsideShopCategory shopCategory, RoadsideShopProduct[] stockList)
        {
            shopName = string.IsNullOrWhiteSpace(displayName) ? "Local Shop" : displayName;
            category = shopCategory;
            products = stockList ?? Array.Empty<RoadsideShopProduct>();
            stockLoaded = false;
            EnsureStockLoaded();
        }

        private void EnsureStockLoaded()
        {
            if (stockLoaded || products == null) return;
            for (int i = 0; i < products.Length; i++)
            {
                RoadsideShopProduct product = products[i];
                if (product == null || string.IsNullOrWhiteSpace(product.itemId)) continue;
                string key = StockKey(product.itemId);
                if (PlayerPrefs.HasKey(key))
                    product.stock = Mathf.Max(0, PlayerPrefs.GetInt(key, product.stock));
                else
                    PlayerPrefs.SetInt(key, Mathf.Max(0, product.stock));
            }
            PlayerPrefs.Save();
            stockLoaded = true;
        }

        private string StockKey(string itemId)
        {
            Vector3 p = transform.position;
            string identity = shopName + "|" + category + "|" +
                Mathf.RoundToInt(p.x * 10f) + "|" + Mathf.RoundToInt(p.y * 10f) + "|" +
                Mathf.RoundToInt(p.z * 10f) + "|" + itemId;
            unchecked
            {
                uint hash = 2166136261;
                for (int i = 0; i < identity.Length; i++)
                {
                    hash ^= identity[i];
                    hash *= 16777619;
                }
                return "PSR_ShopStock_" + hash.ToString("X8");
            }
        }

        public bool TryBuy(int productIndex, PlayerProgression progression, PlayerRoadsideInventory inventory)
        {
            EnsureStockLoaded();
            if (progression == null || inventory == null || products == null ||
                productIndex < 0 || productIndex >= products.Length) return false;
            RoadsideShopProduct product = products[productIndex];
            if (product == null || string.IsNullOrWhiteSpace(product.itemId) ||
                string.IsNullOrWhiteSpace(product.displayName) || product.price < 1 || product.stock < 1)
                return false;
            if (!progression.TrySpendCash(product.price)) return false;
            inventory.Add(product.itemId, 1);
            product.stock--;
            PlayerPrefs.SetInt(StockKey(product.itemId), product.stock);
            PlayerPrefs.Save();
            return true;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (products == null) return;
            foreach (RoadsideShopProduct product in products)
            {
                if (product == null) continue;
                product.price = Mathf.Max(1, product.price);
                product.stock = Mathf.Max(0, product.stock);
            }
        }
#endif
    }
}
