using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lets an on-foot player order chai or a meal at a roadside dhaba table.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RegionalDhabaTableService : MonoBehaviour
    {
        [SerializeField] private string tableName = "Dhaba Table";
        [SerializeField, Min(1)] private int chaiPrice = 120;
        [SerializeField, Min(1)] private int mealPrice = 350;
        [SerializeField, Min(0.5f)] private float deliverySeconds = 4f;
        private PlayerProgression player;
        private int overlapCount;
        private bool panelVisible;
        private bool orderPending;
        private string status = "Welcome. Order at your table.";
        private RegionalDhabaWorkerAnimation waiter;
        private Coroutine delivery;
        private int tableIndex;

        public void BindWaiter(RegionalDhabaWorkerAnimation worker, int index)
        {
            waiter = worker;
            tableIndex = Mathf.Max(0, index);
        }

        public bool OrderPending => orderPending;

        public void Configure(string name, int chai, int meal)
        {
            tableName = string.IsNullOrWhiteSpace(name) ? "Dhaba Table" : name;
            chaiPrice = Mathf.Max(1, chai);
            mealPrice = Mathf.Max(1, meal);
        }

        private void Awake()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerProgression found = other.GetComponentInParent<PlayerProgression>();
            if (found == null) return;
            if (player != found) { player = found; overlapCount = 0; }
            overlapCount++;
            panelVisible = true;
            if (!orderPending) status = "Welcome. Chai or meal?";
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerProgression found = other.GetComponentInParent<PlayerProgression>();
            if (found == null || found != player) return;
            overlapCount = Mathf.Max(0, overlapCount - 1);
            if (overlapCount > 0) return;
            panelVisible = false;
            player = null;
        }

        private void Order(bool meal)
        {
            if (!panelVisible || player == null || orderPending) return;
            string key = meal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            if (PlayerPrefs.GetInt(key, 0) >= 99) { status = "Your bag is full."; return; }
            int price = meal ? mealPrice : chaiPrice;
            if (!player.TrySpendCash(price)) { status = "Not enough cash."; return; }
            orderPending = true;
            status = meal ? "Meal ordered. Preparing and bringing it to your table..." : "Chai ordered. Preparing and bringing it to your table...";
            if (waiter == null || !waiter.EnqueueOrder(this, tableIndex, meal))
                delivery = StartCoroutine(DeliverAfterDelay(meal, key));
        }

        public void CancelWaiterDelivery()
        {
            orderPending = false;
            status = "Waiter unavailable. Please order again.";
        }

        public void CompleteDelivery(bool meal)
        {
            string inventoryKey = meal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            PlayerPrefs.SetInt(inventoryKey, Mathf.Min(99, PlayerPrefs.GetInt(inventoryKey, 0) + 1));
            PlayerPrefs.Save();
            orderPending = false;
            status = meal ? "Meal delivered to your table!" : "Chai delivered to your table!";
        }

        private IEnumerator DeliverAfterDelay(bool meal, string inventoryKey)
        {
            yield return new WaitForSeconds(deliverySeconds);
            CompleteDelivery(meal);
            delivery = null;
        }

        private void OnDisable()
        {
            if (delivery != null) StopCoroutine(delivery);
            delivery = null;
            // A disabled table must not leave a paid order permanently locked.
            if (orderPending)
            {
                orderPending = false;
                status = "Service interrupted. Please place the order again.";
            }
        }

        private void OnGUI()
        {
            if (!panelVisible || player == null) return;
            float width = Mathf.Min(310f, Screen.width - 24f);
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - 145f, width, 126f);
            GUI.Box(panel, tableName);
            GUILayout.BeginArea(new Rect(panel.x + 9f, panel.y + 27f, panel.width - 18f, panel.height - 34f));
            GUILayout.Label("CASH Rs " + player.Cash);
            GUILayout.BeginHorizontal();
            GUI.enabled = !orderPending;
            if (GUILayout.Button("CHAI Rs " + chaiPrice, GUILayout.Height(34f))) Order(false);
            if (GUILayout.Button("MEAL Rs " + mealPrice, GUILayout.Height(34f))) Order(true);
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.Label(status);
            GUILayout.EndArea();
        }
    }
}