using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Simple roadside dhaba counter with paid food orders and persistent visit totals.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RoadsideDhaba : MonoBehaviour
    {
        [SerializeField] private string dhabaName = "Highway Dhaba";
        [SerializeField, Min(1)] private int teaPrice = 120;
        [SerializeField, Min(1)] private int mealPrice = 350;
        private PlayerProgression nearbyPlayer;
        private RegionalPlayerNeeds playerNeeds;
        private int colliderCount;
        private bool panelVisible;
        private string status = "Welcome. Select an item.";
        private int mealsSold;
        private int teasSold;
        private RegionalDhabaBusinessManager business;

        public int MealsSold => mealsSold;
        public int TeasSold => teasSold;
        public void Configure(string name, int tea, int meal)
        {
            dhabaName = string.IsNullOrWhiteSpace(name) ? "Highway Dhaba" : name;
            teaPrice = Mathf.Max(1, tea);
            mealPrice = Mathf.Max(1, meal);
            mealsSold = PlayerPrefs.GetInt(Key("meals"), 0);
            teasSold = PlayerPrefs.GetInt(Key("tea"), 0);
        }

        private void Awake()
        {
            business = GetComponentInParent<RegionalDhabaBusinessManager>();
            mealsSold = PlayerPrefs.GetInt(Key("meals"), 0);
            teasSold = PlayerPrefs.GetInt(Key("tea"), 0);
        }

        private static string Key(string suffix) => "PSR_DHABA_" + suffix;

        private void OnTriggerEnter(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null) return;
            if (nearbyPlayer != player) { nearbyPlayer = player; colliderCount = 0; playerNeeds = player.GetComponent<RegionalPlayerNeeds>(); if (playerNeeds == null) playerNeeds = player.gameObject.AddComponent<RegionalPlayerNeeds>(); }
            colliderCount++;
            panelVisible = true;
            status = "Welcome. Select an item.";
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null || player != nearbyPlayer) return;
            colliderCount = Mathf.Max(0, colliderCount - 1);
            if (colliderCount > 0) return;
            nearbyPlayer = null;
            playerNeeds = null;
            panelVisible = false;
        }

        private bool Buy(int price, bool meal)
        {
            if (!panelVisible || nearbyPlayer == null) return false;
            string bagKey = meal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            if (PlayerPrefs.GetInt(bagKey, 0) >= 99) { status = "Your bag is full for this item."; return false; }
            if (business != null && !business.HasStock(meal)) { status = meal ? "Meals sold out today." : "Chai sold out today."; return false; }
            if (business != null)
            {
                if (!business.TrySell(nearbyPlayer, meal, price)) { status = "Not enough cash."; return false; }
            }
            else if (!nearbyPlayer.TrySpendCash(price)) { status = "Not enough cash."; return false; }
            if (meal)
            {
                mealsSold++;
                PlayerPrefs.SetInt(Key("meals"), mealsSold);
                PlayerPrefs.SetInt("PSR_VENDOR_INVENTORY_1", Mathf.Min(99, PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_1", 0) + 1));
                status = "Meal added to your bag.";
            }
            else
            {
                teasSold++;
                PlayerPrefs.SetInt(Key("tea"), teasSold);
                PlayerPrefs.SetInt("PSR_VENDOR_INVENTORY_0", Mathf.Min(99, PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_0", 0) + 1));
                status = "Drink added to your bag.";
            }
            PlayerPrefs.Save();
            return true;
        }

        private void UseItem(bool drink) { if (playerNeeds == null) return; string key = drink ? "PSR_VENDOR_INVENTORY_0" : "PSR_VENDOR_INVENTORY_1"; int count = PlayerPrefs.GetInt(key, 0); if (count <= 0) { status = "No item available."; return; } if (drink) playerNeeds.ConsumeWater(); else playerNeeds.ConsumeSnack(); PlayerPrefs.SetInt(key, count - 1); PlayerPrefs.Save(); status = drink ? "Drink used. Thirst restored." : "Meal eaten. Hunger restored."; }

        private void OnGUI()
        {
            if (!panelVisible || nearbyPlayer == null) return;
            float width = Mathf.Min(320f, Screen.width - 24f);
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - 190f, width, 170f);
            GUI.Box(panel, dhabaName);
            GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 28f, panel.width - 20f, panel.height - 36f));
            GUILayout.Label("CASH: Rs " + nearbyPlayer.Cash + " | DRINK " + PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_0", 0) + " | MEAL " + PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_1", 0));
            if (playerNeeds != null) GUILayout.Label("HUNGER " + Mathf.RoundToInt(playerNeeds.Hunger) + "% | THIRST " + Mathf.RoundToInt(playerNeeds.Thirst) + "%");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("CHAI  Rs " + teaPrice, GUILayout.Height(36f))) Buy(teaPrice, false);
            if (GUILayout.Button("MEAL  Rs " + mealPrice, GUILayout.Height(36f))) Buy(mealPrice, true);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUI.enabled = PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_0", 0) > 0; if (GUILayout.Button("DRINK")) UseItem(true);
            GUI.enabled = PlayerPrefs.GetInt("PSR_VENDOR_INVENTORY_1", 0) > 0; if (GUILayout.Button("EAT MEAL")) UseItem(false);
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.Label(status);
            GUILayout.EndArea();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            teaPrice = Mathf.Max(1, teaPrice);
            mealPrice = Mathf.Max(1, mealPrice);
        }
#endif
    }
}