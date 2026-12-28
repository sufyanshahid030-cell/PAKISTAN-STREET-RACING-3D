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
        private RegionalDhabaBusinessManager business;
        private GameObject servedVisual;
        private int tableIndex;
        private bool hasServedFood;
        private bool servedMeal;
        private PlayerProgression paidOrderPlayer;
        private int paidOrderPrice;
        private RegionalDhabaBusinessManager paidOrderBusiness;
        private bool paidOrderMeal;
        private string paidOrderBusinessDate;

        public void BindWaiter(RegionalDhabaWorkerAnimation worker, int index)
        {
            waiter = worker;
            tableIndex = Mathf.Max(0, index);
        }

        public bool OrderPending => orderPending;
        public void BindBusiness(RegionalDhabaBusinessManager manager) { business = manager; }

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
            if (player.GetComponent<RegionalPlayerNeeds>() == null) player.gameObject.AddComponent<RegionalPlayerNeeds>();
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
            if (!panelVisible || player == null) return;
            if (orderPending) return;
            string key = meal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            if (PlayerPrefs.GetInt(key, 0) >= 99) { status = "Your bag is full."; return; }
            int price = meal ? mealPrice : chaiPrice;
            if (business != null && !business.HasStock(meal)) { status = meal ? "Meal sold out today." : "Chai sold out today."; return; }
            if (business != null)
            {
                if (!business.TrySell(player, meal, price)) { status = "Not enough cash."; return; }
            }
            else if (!player.TrySpendCash(price)) { status = "Not enough cash."; return; }
            paidOrderPlayer = player;
            paidOrderPrice = price;
            paidOrderBusiness = business;
            paidOrderMeal = meal;
            paidOrderBusinessDate = business != null ? business.StockDate : null;
            orderPending = true;
            status = meal ? "Meal ordered. Preparing and bringing it to your table..." : "Chai ordered. Preparing and bringing it to your table...";
            if (waiter == null || !waiter.EnqueueOrder(this, tableIndex, meal))
                delivery = StartCoroutine(DeliverAfterDelay(meal, key));
        }

        public void CancelWaiterDelivery()
        {
            if (!orderPending) return;
            RefundPendingOrder();
            orderPending = false;
            status = "Waiter unavailable. Your payment was refunded; please order again.";
        }

        private void RefundPendingOrder()
        {
            if (paidOrderPlayer != null && paidOrderPrice > 0)
                paidOrderPlayer.RefundCash(paidOrderPrice);
            if (paidOrderBusiness != null && paidOrderPrice > 0)
                paidOrderBusiness.RefundSale(paidOrderMeal, paidOrderPrice, paidOrderBusinessDate);
            ClearPaidOrder();
        }

        private void ClearPaidOrder()
        {
            paidOrderPlayer = null;
            paidOrderPrice = 0;
            paidOrderBusiness = null;
            paidOrderBusinessDate = null;
            paidOrderMeal = false;
        }

        public bool CompleteDelivery(bool meal)
        {
            // Delivery must correspond to one accepted, paid order.
            if (!orderPending || paidOrderPlayer == null) return false;
            string inventoryKey = meal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            int currentCount = PlayerPrefs.GetInt(inventoryKey, 0);
            // The bag may have filled while the waiter was preparing the order.
            if (currentCount >= 99)
            {
                RefundPendingOrder();
                orderPending = false;
                status = "Your bag became full. Payment refunded; collect your order space and try again.";
                return false;
            }
            PlayerPrefs.SetInt(inventoryKey, currentCount + 1);
            PlayerPrefs.Save();
            ShowServedFood(meal);
            servedMeal = meal;
            hasServedFood = true;
            ClearPaidOrder();
            orderPending = false;
            status = meal ? "Meal delivered to your table!" : "Chai delivered to your table!";
            return true;
        }

        private void ConsumeServedFood()
        {
            if (!panelVisible || player == null || !hasServedFood) return;
            string key = servedMeal ? "PSR_VENDOR_INVENTORY_1" : "PSR_VENDOR_INVENTORY_0";
            int count = PlayerPrefs.GetInt(key, 0);
            if (count <= 0) { status = "This serving is no longer in your bag."; hasServedFood = false; return; }
            RegionalPlayerNeeds needs = player.GetComponent<RegionalPlayerNeeds>();
            if (needs == null) { needs = player.gameObject.AddComponent<RegionalPlayerNeeds>(); }
            PlayerPrefs.SetInt(key, count - 1);
            PlayerPrefs.Save();
            if (servedMeal) needs.ConsumeSnack(); else needs.ConsumeWater();
            if (servedVisual != null) Destroy(servedVisual);
            servedVisual = null;
            hasServedFood = false;
            status = servedMeal ? "You finished the meal. Hunger restored." : "You drank the chai. Thirst restored.";
        }

        private void ShowServedFood(bool meal)
        {
            if (servedVisual != null) Destroy(servedVisual);
            servedVisual = new GameObject(meal ? "Served Dhaba Meal" : "Served Dhaba Chai");
            servedVisual.transform.SetParent(transform, false);
            servedVisual.transform.localPosition = new Vector3(0.35f, -0.16f, 0.08f);
            if (meal)
            {
                GameObject plate = CreateFoodPart("Meal Plate", PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.48f, 0.045f, 0.38f), new Color(0.88f, 0.84f, 0.72f));
                GameObject curry = CreateFoodPart("Curry Bowl", PrimitiveType.Cylinder, new Vector3(0f, 0.13f, 0f), new Vector3(0.23f, 0.07f, 0.23f), new Color(0.47f, 0.19f, 0.055f));
                GameObject rice = CreateFoodPart("Rice Serving", PrimitiveType.Sphere, new Vector3(-0.11f, 0.13f, 0.02f), new Vector3(0.19f, 0.075f, 0.16f), new Color(0.94f, 0.87f, 0.66f));
                plate.transform.SetParent(servedVisual.transform, false);
                curry.transform.SetParent(servedVisual.transform, false);
                rice.transform.SetParent(servedVisual.transform, false);
            }
            else
            {
                GameObject glass = CreateFoodPart("Chai Glass", PrimitiveType.Cylinder, new Vector3(0f, 0.17f, 0f), new Vector3(0.14f, 0.17f, 0.14f), new Color(0.55f, 0.28f, 0.09f));
                glass.transform.SetParent(servedVisual.transform, false);
                GameObject tea = CreateFoodPart("Chai Surface", PrimitiveType.Cylinder, new Vector3(0f, 0.33f, 0f), new Vector3(0.135f, 0.012f, 0.135f), new Color(0.72f, 0.43f, 0.16f));
                tea.transform.SetParent(servedVisual.transform, false);
            }
        }
        private static GameObject CreateFoodPart(string partName, PrimitiveType type, Vector3 position, Vector3 scale, Color tint)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName; part.transform.localPosition = position; part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null) renderer.material = new Material(shader) { color = tint };
            }
            return part;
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
                RefundPendingOrder();
                orderPending = false;
                status = "Service interrupted. Your payment was refunded.";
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
            RegionalPlayerNeeds needs = player.GetComponent<RegionalPlayerNeeds>();
            if (needs != null) GUILayout.Label("HUNGER " + Mathf.RoundToInt(needs.Hunger) + " | THIRST " + Mathf.RoundToInt(needs.Thirst));
            if (business != null) GUILayout.Label("TODAY CHAI " + business.ChaiSoldToday + " MEALS " + business.MealsSoldToday + " | STOCK " + business.ChaiStock + "/" + business.MealStock);
            GUILayout.BeginHorizontal();
            GUI.enabled = !orderPending;
            if (GUILayout.Button("CHAI Rs " + chaiPrice, GUILayout.Height(34f))) Order(false);
            if (GUILayout.Button("MEAL Rs " + mealPrice, GUILayout.Height(34f))) Order(true);
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            if (hasServedFood)
            {
                if (GUILayout.Button(servedMeal ? "EAT SERVED MEAL" : "DRINK SERVED CHAI", GUILayout.Height(30f))) ConsumeServedFood();
            }
            GUILayout.Label(status);
            GUILayout.EndArea();
        }
    }
}