using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class RegionalDhabaBusinessManager : MonoBehaviour
    {
        private string businessId = "regional";
        private int chaiStock, mealStock, chaiSoldToday, mealsSoldToday;
        private int chaiStockLimit = 24, mealStockLimit = 16;
        private int grossRevenue, operatingCosts, cashBalance;
        private string stockDate;
        private bool initialized;
        public int ChaiStock => chaiStock;
        public int MealStock => mealStock;
        public int ChaiSoldToday => chaiSoldToday;
        public int MealsSoldToday => mealsSoldToday;
        public int GrossRevenue => grossRevenue;
        public int OperatingCosts => operatingCosts;
        public int NetProfit => grossRevenue - operatingCosts;
        public int CashBalance => cashBalance;
        private string Key(string suffix) => "PSR_DHABA_BIZ_" + businessId + "_" + suffix;

        public void Configure(string id, int initialChaiStock = 24, int initialMealStock = 16)
        {
            businessId = Sanitize(string.IsNullOrWhiteSpace(id) ? "regional" : id);
            chaiStockLimit = Mathf.Max(1, initialChaiStock);
            mealStockLimit = Mathf.Max(1, initialMealStock);
            Load();
        }
        private void Awake() { if (!initialized) Load(); }
        private static string Sanitize(string value)
        {
            char[] chars = value.ToLowerInvariant().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                if (!char.IsLetterOrDigit(chars[i])) chars[i] = '_';
            return new string(chars);
        }
        private void Load()
        {
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            stockDate = PlayerPrefs.GetString(Key("date"), "");
            chaiStock = PlayerPrefs.GetInt(Key("chai_stock"), chaiStockLimit);
            mealStock = PlayerPrefs.GetInt(Key("meal_stock"), mealStockLimit);
            chaiSoldToday = PlayerPrefs.GetInt(Key("chai_today"), 0);
            mealsSoldToday = PlayerPrefs.GetInt(Key("meal_today"), 0);
            grossRevenue = PlayerPrefs.GetInt(Key("gross"), 0);
            operatingCosts = PlayerPrefs.GetInt(Key("costs"), 0);
            cashBalance = PlayerPrefs.GetInt(Key("cash"), 0);
            if (stockDate != today)
            {
                stockDate = today; chaiStock = chaiStockLimit; mealStock = mealStockLimit;
                chaiSoldToday = 0; mealsSoldToday = 0;
            }
            initialized = true;
            Save();
        }
        private void EnsureLoaded()
        {
            if (!initialized) Load();
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            if (stockDate == today) return;
            stockDate = today; chaiStock = chaiStockLimit; mealStock = mealStockLimit;
            chaiSoldToday = 0; mealsSoldToday = 0; Save();
        }
        public bool HasStock(bool meal)
        {
            EnsureLoaded();
            return meal ? mealStock > 0 : chaiStock > 0;
        }
        public string StockDate { get { EnsureLoaded(); return stockDate; } }

        public bool TrySell(PlayerProgression player, bool meal, int price)
        {
            EnsureLoaded();
            if (player == null || price < 1 || !HasStock(meal)) return false;
            if (!player.TrySpendCash(price)) return false;
            if (meal) { mealStock--; mealsSoldToday++; operatingCosts += 165; }
            else { chaiStock--; chaiSoldToday++; operatingCosts += 48; }
            grossRevenue += price; cashBalance += price; Save(); return true;
        }

        /// <summary>Reverses the business side of an accepted sale when delivery is cancelled.</summary>
        public void RefundSale(bool meal, int price, string saleDate)
        {
            EnsureLoaded();
            if (price < 1) return;

            grossRevenue = Mathf.Max(0, grossRevenue - price);
            cashBalance = Mathf.Max(0, cashBalance - price);
            operatingCosts = Mathf.Max(0, operatingCosts - (meal ? 165 : 48));

            // Never add yesterday's returned stock to today's replenished inventory.
            if (!string.IsNullOrEmpty(saleDate) && saleDate == stockDate)
            {
                if (meal)
                {
                    mealStock = Mathf.Min(mealStockLimit, mealStock + 1);
                    mealsSoldToday = Mathf.Max(0, mealsSoldToday - 1);
                }
                else
                {
                    chaiStock = Mathf.Min(chaiStockLimit, chaiStock + 1);
                    chaiSoldToday = Mathf.Max(0, chaiSoldToday - 1);
                }
            }
            Save();
        }
        private void Save()
        {
            PlayerPrefs.SetString(Key("date"), stockDate ?? "");
            PlayerPrefs.SetInt(Key("chai_stock"), chaiStock);
            PlayerPrefs.SetInt(Key("meal_stock"), mealStock);
            PlayerPrefs.SetInt(Key("chai_today"), chaiSoldToday);
            PlayerPrefs.SetInt(Key("meal_today"), mealsSoldToday);
            PlayerPrefs.SetInt(Key("gross"), grossRevenue);
            PlayerPrefs.SetInt(Key("costs"), operatingCosts);
            PlayerPrefs.SetInt(Key("cash"), cashBalance);
            PlayerPrefs.Save();
        }
    }
}
