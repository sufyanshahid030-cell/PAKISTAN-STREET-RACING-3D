using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Small roadside kiosk with finite stock, daily restock and persistent sales ledger.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RegionalRoadsideVendor : MonoBehaviour
    {
        private const int DailyStock = 12;
        [SerializeField] private string vendorName = "Regional Roadside Kiosk";
        [SerializeField] private string[] itemNames = { "Cold Water", "Snack Pack", "Fruit Cup" };
        [SerializeField] private int[] prices = { 80, 100, 150 };
        private readonly int[] stock = new int[3];
        private readonly int[] sold = new int[3];
        private PlayerProgression nearbyPlayer;
        private bool visible;
        private int nearbyColliderCount;
        private RegionalPlayerNeeds playerNeeds;
        private string status = "Welcome. Fresh stock available.";
        private bool initialized;
        private string DateKey => DateTime.UtcNow.ToString("yyyyMMdd");
        private int StableVendorId
        {
            get
            {
                unchecked
                {
                    int hash = 17;
                    string value = string.IsNullOrWhiteSpace(vendorName) ? "vendor" : vendorName.Trim().ToLowerInvariant();
                    for (int i = 0; i < value.Length; i++) hash = hash * 31 + value[i];
                    return hash & 0x7fffffff;
                }
            }
        }
        private string Key(string suffix) => "PSR_VENDOR_" + StableVendorId + "_" + suffix;

        public int GetStock(int index) => index >= 0 && index < stock.Length ? stock[index] : 0;
        public int GetSold(int index) => index >= 0 && index < sold.Length ? sold[index] : 0;

        public void Configure(string name)
        {
            vendorName = string.IsNullOrWhiteSpace(name) ? "Regional Roadside Kiosk" : name;
            if (initialized) LoadStock();
        }

        private void Awake() => LoadStock();

        private void LoadStock()
        {
            string savedDay = PlayerPrefs.GetString(Key("day"), string.Empty);
            for (int i = 0; i < 3; i++)
            {
                sold[i] = Mathf.Max(0, PlayerPrefs.GetInt(Key("sold" + i), 0));
                stock[i] = savedDay == DateKey
                    ? Mathf.Clamp(PlayerPrefs.GetInt(Key("stock" + i), DailyStock), 0, DailyStock)
                    : DailyStock;
            }
            initialized = true;
            if (savedDay != DateKey) SaveStock();
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null) return;
            if (nearbyPlayer != player)
            {
                nearbyPlayer = player;
                nearbyColliderCount = 0;
                playerNeeds = player.GetComponent<RegionalPlayerNeeds>();
                if (playerNeeds == null) playerNeeds = player.gameObject.AddComponent<RegionalPlayerNeeds>();
            }
            nearbyColliderCount++;
            visible = true;
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null || player != nearbyPlayer) return;
            nearbyColliderCount = Mathf.Max(0, nearbyColliderCount - 1);
            if (nearbyColliderCount > 0) return;
            nearbyPlayer = null;
            playerNeeds = null;
            visible = false;
        }

        private void Buy(int index)
        {
            if (!visible || nearbyPlayer == null || index < 0 || index >= 3) return;
            if (stock[index] <= 0) { status = itemNames[index] + " is sold out. Come back tomorrow."; return; }
            if (!nearbyPlayer.TrySpendCash(prices[index])) { status = "Not enough cash."; return; }
            stock[index]--;
            sold[index]++;
            string inventoryKey = InventoryKey(index);
            PlayerPrefs.SetInt(inventoryKey, Mathf.Min(99, PlayerPrefs.GetInt(inventoryKey, 0) + 1));
            SaveStock();
            PlayerPrefs.SetInt(Key("sold" + index), sold[index]);
            PlayerPrefs.Save();
            status = itemNames[index] + " purchased. Thank you!";
        }

        private static string InventoryKey(int index) => "PSR_VENDOR_INVENTORY_" + index;

        private void Consume(int index)
        {
            if (playerNeeds == null || index < 0 || index >= 3) return;
            string key = InventoryKey(index);
            int count = PlayerPrefs.GetInt(key, 0);
            if (count <= 0) { status = "You do not have this item in your bag."; return; }
            if (index == 0) playerNeeds.ConsumeWater();
            else if (index == 1) playerNeeds.ConsumeSnack();
            else playerNeeds.ConsumeFruit();
            PlayerPrefs.SetInt(key, count - 1);
            PlayerPrefs.Save();
            status = itemNames[index] + " used.";
        }

        private void SaveStock()
        {
            PlayerPrefs.SetString(Key("day"), DateKey);
            for (int i = 0; i < 3; i++) PlayerPrefs.SetInt(Key("stock" + i), stock[i]);
            PlayerPrefs.Save();
        }

        private void OnGUI()
        {
            if (!visible || nearbyPlayer == null) return;
            float width = Mathf.Min(360f, Screen.width - 24f);
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - 235f, width, 215f);
            GUI.Box(panel, vendorName);
            GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 28f, panel.width - 20f, panel.height - 36f));
            GUILayout.Label("CASH: Rs " + nearbyPlayer.Cash + " | STOCK RESTOCKS DAILY");
            if (playerNeeds != null)
                GUILayout.Label("HUNGER " + Mathf.RoundToInt(playerNeeds.Hunger) + "%  |  THIRST " + Mathf.RoundToInt(playerNeeds.Thirst) + "%");
            for (int i = 0; i < 3; i++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(itemNames[i] + " | Rs " + prices[i] + " | Stock " + stock[i] + " | Bag " + PlayerPrefs.GetInt(InventoryKey(i), 0));
                GUI.enabled = stock[i] > 0;
                if (GUILayout.Button("BUY", GUILayout.Width(54f))) Buy(i);
                GUI.enabled = playerNeeds != null && PlayerPrefs.GetInt(InventoryKey(i), 0) > 0;
                if (GUILayout.Button("USE", GUILayout.Width(54f))) Consume(i);
                GUI.enabled = true;
                GUILayout.EndHorizontal();
            }
            GUILayout.Label(status);
            GUILayout.EndArea();
        }
    }
}
