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
    }

    /// <summary>Place at a real shop entrance; call TryBuy from its shop UI interaction.</summary>
    public sealed class RoadsideShop : MonoBehaviour
    {
        [SerializeField] private string shopName = "Local General Store";
        [SerializeField] private RoadsideShopCategory category;
        [SerializeField] private RoadsideShopProduct[] products = Array.Empty<RoadsideShopProduct>();
        public string ShopName => shopName;
        public RoadsideShopCategory Category => category;
        public IReadOnlyList<RoadsideShopProduct> Products => products ?? Array.Empty<RoadsideShopProduct>();

        public void Configure(string displayName, RoadsideShopCategory shopCategory, RoadsideShopProduct[] stockList)
        {
            shopName = string.IsNullOrWhiteSpace(displayName) ? "Local Shop" : displayName;
            category = shopCategory;
            products = stockList ?? Array.Empty<RoadsideShopProduct>();
        }

        public bool TryBuy(int productIndex, PlayerProgression progression, PlayerRoadsideInventory inventory)
        {
            if (progression == null || inventory == null || products == null ||
                productIndex < 0 || productIndex >= products.Length) return false;
            RoadsideShopProduct product = products[productIndex];
            if (product == null || string.IsNullOrWhiteSpace(product.itemId) ||
                string.IsNullOrWhiteSpace(product.displayName) || product.price < 1 || product.stock < 1)
                return false;
            if (!progression.TrySpendCash(product.price)) return false;
            inventory.Add(product.itemId, 1);
            product.stock--;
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
