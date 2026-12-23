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
        private bool panelVisible;
        private string status = "Welcome. Select an item.";
        private int mealsSold;
        private int teasSold;

        public int MealsSold => mealsSold;
        public int TeasSold => teasSold;
        public void Configure(string name, int tea, int meal)
        {
            dhabaName = string.IsNullOrWhiteSpace(name) ? "Highway Dhaba" : name;
            teaPrice = Mathf.Max(1, tea);
            mealPrice = Mathf.Max(1, meal);
        }

        private void Awake()
        {
            mealsSold = PlayerPrefs.GetInt(Key("meals"), 0);
            teasSold = PlayerPrefs.GetInt(Key("tea"), 0);
        }

        private static string Key(string suffix) => "PSR_DHABA_" + suffix;

        private void OnTriggerEnter(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null) return;
            nearbyPlayer = player;
            panelVisible = true;
            status = "Welcome. Select an item.";
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerProgression player = other.GetComponentInParent<PlayerProgression>();
            if (player == null || player != nearbyPlayer) return;
            nearbyPlayer = null;
            panelVisible = false;
        }

        private bool Buy(int price, bool meal)
        {
            if (!panelVisible || nearbyPlayer == null || !nearbyPlayer.TrySpendCash(price))
            {
                status = "Not enough cash.";
                return false;
            }
            if (meal)
            {
                mealsSold++;
                PlayerPrefs.SetInt(Key("meals"), mealsSold);
                status = "Meal purchased. Enjoy your food!";
            }
            else
            {
                teasSold++;
                PlayerPrefs.SetInt(Key("tea"), teasSold);
                status = "Tea purchased. Enjoy!";
            }
            PlayerPrefs.Save();
            return true;
        }

        private void OnGUI()
        {
            if (!panelVisible || nearbyPlayer == null) return;
            float width = Mathf.Min(320f, Screen.width - 24f);
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - 190f, width, 170f);
            GUI.Box(panel, dhabaName);
            GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 28f, panel.width - 20f, panel.height - 36f));
            GUILayout.Label("CASH: Rs " + nearbyPlayer.Cash);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("CHAI  Rs " + teaPrice, GUILayout.Height(36f))) Buy(teaPrice, false);
            if (GUILayout.Button("MEAL  Rs " + mealPrice, GUILayout.Height(36f))) Buy(mealPrice, true);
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