using System;
using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Local persistent stock, operating costs, upgrades and customer review ledger for Makkah Auto.</summary>
    public sealed class MakkahAutoBusinessManager : MonoBehaviour
    {
        private static readonly string[] Items =
        {
            "LED / HID Light Set", "Seat Covers + Floor Mats", "Android HD Panel",
            "Ambient Cabin Lighting", "Spoiler + Exterior Trim", "Full Interior + Exterior"
        };
        private static readonly int[] Wholesale =
        {
            6500, 9500, 14500, 4800, 8200, 33000
        };
        private readonly int[] stock = new int[6];
        private readonly int[] sold = new int[6];
        private const string Prefix = "PSR_MakkahBusiness_";
        private const string CashKey = Prefix + "Cash";
        private const string ExpenseKey = Prefix + "Expenses";
        private const string JobsKey = Prefix + "Jobs";
        private const string ReviewsKey = Prefix + "Reviews";
        private const string RatingKey = Prefix + "RatingTotal";
        private const string UpgradeKey = Prefix + "Upgrade";
        private const string DayKey = Prefix + "Day";
        private int businessCash;
        private int expenses;
        private int jobs;
        private int reviews;
        private int ratingTotal;
        private int upgradeLevel;
        private int dailyJobs;
        private int dailyRevenue;
        private int selectedRestock;
        private bool playerNearby;
        private readonly HashSet<int> nearbyPlayerColliders = new HashSet<int>();
        private Vector2 scroll;

        public int BusinessCash { get { return businessCash; } }
        public int CompletedJobs { get { return jobs; } }

        private void Awake()
        {
            businessCash = Mathf.Max(0, PlayerPrefs.GetInt(CashKey, 0));
            expenses = Mathf.Max(0, PlayerPrefs.GetInt(ExpenseKey, 0));
            jobs = Mathf.Max(0, PlayerPrefs.GetInt(JobsKey, 0));
            reviews = Mathf.Max(0, PlayerPrefs.GetInt(ReviewsKey, 0));
            ratingTotal = Mathf.Max(0, PlayerPrefs.GetInt(RatingKey, 0));
            upgradeLevel = Mathf.Clamp(PlayerPrefs.GetInt(UpgradeKey, 0), 0, 3);
            for (int i = 0; i < stock.Length; i++)
            {
                stock[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Stock" + i, i == 0 ? 3 : 2));
                sold[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Sold" + i, 0));
            }
            ResetDailyIfNeeded();
            dailyJobs = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "DailyJobs", 0));
            dailyRevenue = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "DailyRevenue", 0));
        }

        private void ResetDailyIfNeeded()
        {
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            if (PlayerPrefs.GetString(DayKey, "") == today) return;
            dailyJobs = 0;
            dailyRevenue = 0;
            PlayerPrefs.SetString(DayKey, today);
            PlayerPrefs.SetInt(Prefix + "DailyJobs", 0);
            PlayerPrefs.SetInt(Prefix + "DailyRevenue", 0);
            PlayerPrefs.Save();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsPlayer(other)) return;
            nearbyPlayerColliders.Add(other.GetInstanceID());
            playerNearby = nearbyPlayerColliders.Count > 0;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsPlayer(other)) return;
            nearbyPlayerColliders.Remove(other.GetInstanceID());
            playerNearby = nearbyPlayerColliders.Count > 0;
        }

        private static bool IsPlayer(Collider other)
        {
            return other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                   other.GetComponentInParent<PlayerOnFootController>() != null ||
                   other.GetComponentInParent<ArcadeVehicleController>() != null;
        }

        public bool CanFulfilPackage(int packageIndex)
        {
            return packageIndex >= 0 && packageIndex < stock.Length && stock[packageIndex] > 0;
        }

        public bool RecordCustomerSale(int packageIndex, int saleAmount, int starRating)
        {
            if (!CanFulfilPackage(packageIndex) || saleAmount <= 0) return false;
            int cost = Wholesale[packageIndex];
            stock[packageIndex]--;
            sold[packageIndex]++;
            businessCash = Mathf.Min(2000000000, businessCash + Mathf.Max(0, saleAmount - cost));
            expenses = Mathf.Min(2000000000, expenses + cost + 350);
            jobs++;
            reviews++;
            ratingTotal += Mathf.Clamp(starRating, 1, 5);
            dailyJobs++;
            dailyRevenue += saleAmount;
            SaveAll();
            return true;
        }

        private void Restock(int index, int quantity)
        {
            if (index < 0 || index >= stock.Length || quantity < 1) return;
            int cost = Wholesale[index] * quantity;
            if (businessCash < cost) return;
            businessCash -= cost;
            expenses = Mathf.Min(2000000000, expenses + cost);
            stock[index] = Mathf.Min(99, stock[index] + quantity);
            SaveAll();
        }

        private void BuyUpgrade()
        {
            int[] prices = { 25000, 60000, 120000 };
            if (upgradeLevel >= prices.Length || businessCash < prices[upgradeLevel]) return;
            businessCash -= prices[upgradeLevel];
            expenses = Mathf.Min(2000000000, expenses + prices[upgradeLevel]);
            upgradeLevel++;
            SaveAll();
        }

        private void SaveAll()
        {
            PlayerPrefs.SetInt(CashKey, businessCash);
            PlayerPrefs.SetInt(ExpenseKey, expenses);
            PlayerPrefs.SetInt(JobsKey, jobs);
            PlayerPrefs.SetInt(ReviewsKey, reviews);
            PlayerPrefs.SetInt(RatingKey, ratingTotal);
            PlayerPrefs.SetInt(UpgradeKey, upgradeLevel);
            PlayerPrefs.SetInt(Prefix + "DailyJobs", dailyJobs);
            PlayerPrefs.SetInt(Prefix + "DailyRevenue", dailyRevenue);
            for (int i = 0; i < stock.Length; i++)
            {
                PlayerPrefs.SetInt(Prefix + "Stock" + i, stock[i]);
                PlayerPrefs.SetInt(Prefix + "Sold" + i, sold[i]);
            }
            PlayerPrefs.Save();
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(430f, Screen.width * 0.48f);
            float height = Mathf.Min(540f, Screen.height * 0.88f);
            float x = 14f;
            float y = Screen.height * 0.06f;
            GUI.Box(new Rect(x, y, width, height), "MAKKAH AUTO - BUSINESS OFFICE");
            GUILayout.BeginArea(new Rect(x + 10f, y + 28f, width - 20f, height - 38f));
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("BUSINESS PROFIT: Rs " + businessCash.ToString("N0"));
            GUILayout.Label("Wholesale + operating expenses: Rs " + expenses.ToString("N0"));
            GUILayout.Label("Net business position: Rs " + (businessCash - expenses).ToString("N0"));
            GUILayout.Label("Completed customer jobs: " + jobs + " | Daily: " + dailyJobs);
            GUILayout.Label("Today's sales: Rs " + dailyRevenue.ToString("N0"));
            GUILayout.Label("Customer reviews: " + reviews + " | Average: " + (reviews == 0 ? "N/A" : ((float)ratingTotal / reviews).ToString("0.0") + "/5"));
            GUILayout.Label("Shop upgrade level: " + upgradeLevel + "/3");
            GUILayout.Space(8f);
            GUILayout.Label("INVENTORY / STOCK CONTROL");
            for (int i = 0; i < Items.Length; i++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(Items[i] + " | Stock " + stock[i] + " | Sold " + sold[i], GUILayout.Width(width - 150f));
                if (GUILayout.Button("RESTOCK +1 (Rs " + Wholesale[i].ToString("N0") + ")", GUILayout.Width(130f)))
                    Restock(i, 1);
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(8f);
            if (upgradeLevel < 3)
            {
                int[] prices = { 25000, 60000, 120000 };
                if (GUILayout.Button("UPGRADE SHOP LEVEL " + (upgradeLevel + 1) + " | Rs " + prices[upgradeLevel].ToString("N0")))
                    BuyUpgrade();
            }
            else GUILayout.Label("MAXIMUM SHOP UPGRADE REACHED");
            GUILayout.Label("Business ledger is separate from player's racing wallet.");
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
