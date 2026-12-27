using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Waiter delivers accepted player orders to the correct dhaba table.</summary>
    public sealed class RegionalDhabaWorkerAnimation : MonoBehaviour
    {
        private struct DeliveryOrder
        {
            public RegionalDhabaTableService table;
            public int tableIndex;
            public bool meal;
        }

        private Vector3 counterPosition;
        private Vector3[] tables;
        private Transform servingArm;
        private Transform tray;
        private Transform chaiVisual;
        private Transform mealVisual;
        private bool configured;
        private bool processing;
        private float phase;
        private readonly Queue<DeliveryOrder> orders = new Queue<DeliveryOrder>();
        private RegionalDhabaTableService activeTable;
        private RegionalDhabaCookingVisuals kitchen;

        public void Configure(Vector3 counter, Vector3[] servicePoints)
        {
            counterPosition = counter;
            tables = servicePoints;
            configured = tables != null && tables.Length > 0;
        }

        public void BindKitchen(RegionalDhabaCookingVisuals cookingStation) { kitchen = cookingStation; }

        public bool EnqueueOrder(RegionalDhabaTableService table, int tableIndex, bool meal)
        {
            if (!isActiveAndEnabled || !configured || table == null || tableIndex < 0 || tableIndex >= tables.Length) return false;
            orders.Enqueue(new DeliveryOrder { table = table, tableIndex = tableIndex, meal = meal });
            if (!processing) StartCoroutine(ProcessOrders());
            return true;
        }

        private void Awake()
        {
            phase = Random.Range(0f, 6.28f);
            servingArm = transform.Find("Serving Arm");
            tray = transform.Find("Serving Tray");
            if (tray != null)
            {
                chaiVisual = tray.Find("Tray Chai Glass");
                mealVisual = tray.Find("Tray Meal Plate");
                tray.gameObject.SetActive(false);
            }
        }

        private IEnumerator ProcessOrders()
        {
            processing = true;
            while (orders.Count > 0)
            {
                DeliveryOrder order = orders.Dequeue();
                if (order.table == null) continue;
                activeTable = order.table;
                if (kitchen != null) yield return kitchen.PrepareOrder(order.meal);
                if (order.table == null || !order.table.isActiveAndEnabled)
                {
                    activeTable = null;
                    continue;
                }
                if (tray != null) tray.gameObject.SetActive(true);
                yield return WalkTo(tables[order.tableIndex]);
                if (order.table == null || !order.table.isActiveAndEnabled)
                {
                    activeTable = null;
                    yield return WalkTo(counterPosition);
                    if (tray != null) tray.gameObject.SetActive(false);
                    continue;
                }
                yield return ServeAtTable(order.meal);
                if (order.table != null && order.table.isActiveAndEnabled)
                    order.table.CompleteDelivery(order.meal);
                activeTable = null;
                yield return WalkTo(counterPosition);
                if (tray != null) tray.gameObject.SetActive(false);
            }
            processing = false;
        }

        private IEnumerator WalkTo(Vector3 destination)
        {
            while ((transform.position - destination).sqrMagnitude > 0.12f)
            {
                Vector3 delta = destination - transform.position;
                Vector3 flat = new Vector3(delta.x, 0f, delta.z);
                if (flat.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 5f);
                transform.position = Vector3.MoveTowards(transform.position, destination, 1.25f * Time.deltaTime);
                if (servingArm != null) servingArm.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 8f + phase) * 12f, 0f, 0f);
                yield return null;
            }
            transform.position = destination;
        }

        private IEnumerator ServeAtTable(bool meal)
        {
            Vector3 look = counterPosition - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(-look);
            if (chaiVisual != null) chaiVisual.gameObject.SetActive(!meal);
            if (mealVisual != null) mealVisual.gameObject.SetActive(meal);
            float elapsed = 0f;
            while (elapsed < 2.8f)
            {
                elapsed += Time.deltaTime;
                if (servingArm != null)
                    servingArm.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -65f, Mathf.PingPong(elapsed * 1.5f, 1f)), 0f, 0f);
                yield return null;
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            processing = false;
            if (activeTable != null) activeTable.CancelWaiterDelivery();
            activeTable = null;
            while (orders.Count > 0)
            {
                DeliveryOrder order = orders.Dequeue();
                if (order.table != null) order.table.CancelWaiterDelivery();
            }
        }
    }
}