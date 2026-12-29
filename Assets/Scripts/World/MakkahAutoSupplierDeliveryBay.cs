using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Visual receiving-bay sequence synchronized to the business manager's saved supplier delivery ETA.</summary>
    public sealed class MakkahAutoSupplierDeliveryBay : MonoBehaviour
    {
        [SerializeField] private Transform deliveryVan;
        [SerializeField] private Transform cartons;
        [SerializeField] private Transform storageShelves;
        [SerializeField] private Transform deliveryWorker;
        private Transform workerLeftArm;
        private Transform workerRightArm;
        private Transform palletJack;
        private Vector3 palletJackStartPosition;
        private Vector3 palletJackEndPosition;
        private Quaternion palletJackStartRotation;
        private Quaternion leftArmRest;
        private Quaternion rightArmRest;
        private MakkahAutoBusinessManager business;
        private Vector3 vanParkedPosition;
        private Vector3 vanArrivalPosition;
        private Vector3 workerRestPosition;
        private Quaternion workerRestRotation;
        private Vector3[] cartonStart = new Vector3[6];
        private Vector3[] cartonEnd = new Vector3[6];
        private bool unloading;
        private float unloadElapsed;
        private int unloadingPackage = -1;
        private const float UnloadDuration = 12f;

        public void Configure(Transform van, Transform boxes, Transform shelves)
        {
            deliveryVan = van;
            cartons = boxes;
            storageShelves = shelves;
        }

        private void Start()
        {
            business = GetComponentInParent<MakkahAutoBusinessManager>();
            if (deliveryVan == null) deliveryVan = transform.Find("Makkah Auto supplier delivery van");
            if (cartons == null) cartons = transform.Find("Delivery Cartons");
            if (storageShelves == null) storageShelves = transform.Find("Auto accessories receiving shelves");
            if (deliveryWorker == null) deliveryWorker = transform.Find("Supplier Delivery Driver");
            palletJack = transform.Find("Manual pallet jack");
            if (palletJack != null)
            {
                palletJackStartPosition = palletJack.localPosition;
                palletJackEndPosition = new Vector3(3.7f, palletJackStartPosition.y, 1.3f);
                palletJackStartRotation = palletJack.localRotation;
            }
            if (deliveryWorker != null)
            {
                workerRestPosition = deliveryWorker.localPosition;
                workerRestRotation = deliveryWorker.localRotation;
                workerLeftArm = deliveryWorker.Find("Driver left arm");
                workerRightArm = deliveryWorker.Find("Driver right arm");
                if (workerLeftArm != null) leftArmRest = workerLeftArm.localRotation;
                if (workerRightArm != null) rightArmRest = workerRightArm.localRotation;
            }
            if (deliveryVan != null)
            {
                vanParkedPosition = deliveryVan.localPosition;
                vanArrivalPosition = vanParkedPosition + new Vector3(0f, 0f, -2.4f);
            }
            if (cartons != null)
            {
                for (int i = 0; i < Mathf.Min(cartonStart.Length, cartons.childCount); i++)
                {
                    cartonStart[i] = cartons.GetChild(i).localPosition;
                    cartonEnd[i] = new Vector3(5.3f, 0.55f + (i / 4) * 1.35f, 1.3f) +
                                   new Vector3(-1.65f + (i % 4) * 1.1f, 0f, 0f);
                }
            }
        }

        private void Update()
        {
            if (business == null || deliveryVan == null || cartons == null) return;
            if (!unloading)
            {
                int selected = FindDeliveryNearArrival();
                if (selected < 0) return;
                unloadingPackage = selected;
                unloading = true;
                unloadElapsed = 0f;
                cartons.gameObject.SetActive(true);
            }

            unloadElapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(unloadElapsed / UnloadDuration);
            float smooth = progress * progress * (3f - 2f * progress);
            deliveryVan.localPosition = Vector3.Lerp(vanParkedPosition, vanArrivalPosition, smooth);
            if (palletJack != null)
            {
                palletJack.localPosition = Vector3.Lerp(palletJackStartPosition, palletJackEndPosition, smooth);
                palletJack.localRotation = Quaternion.Slerp(palletJackStartRotation, palletJackStartRotation * Quaternion.Euler(0f, 8f * Mathf.Sin(progress * Mathf.PI), 0f), smooth);
            }
            if (deliveryWorker != null)
            {
                if (palletJack != null)
                {
                    Vector3 follow = Vector3.Lerp(workerRestPosition, palletJack.localPosition + new Vector3(-1.0f, 0f, -0.45f), smooth);
                    deliveryWorker.localPosition = follow + new Vector3(0f, Mathf.Abs(Mathf.Sin(unloadElapsed * 5f)) * 0.035f * (1f - progress), 0f);
                    Vector3 look = palletJack.position - deliveryWorker.position;
                    if (look.sqrMagnitude > 0.001f) deliveryWorker.localRotation = Quaternion.Slerp(workerRestRotation, Quaternion.LookRotation(look), smooth);
                }
                if (palletJack == null)
                {
                    float walk = Mathf.Sin(unloadElapsed * 5f) * 0.06f * (1f - progress);
                    deliveryWorker.localPosition = workerRestPosition + new Vector3(0f, Mathf.Abs(walk), 0f);
                    Vector3 vanDirection = deliveryVan.position - deliveryWorker.position;
                    if (vanDirection.sqrMagnitude > 0.001f)
                        deliveryWorker.localRotation = Quaternion.Slerp(workerRestRotation, Quaternion.LookRotation(vanDirection), smooth);
                }
                float lift = Mathf.Sin(unloadElapsed * 4.2f) * 24f;
                if (workerLeftArm != null) workerLeftArm.localRotation = Quaternion.Euler(-18f - lift, 0f, -12f);
                if (workerRightArm != null) workerRightArm.localRotation = Quaternion.Euler(-18f + lift, 0f, 12f);
            }
            int pending = business.GetSupplierPendingQuantity(unloadingPackage);
            int visibleBoxes = Mathf.Clamp(pending, 1, cartons.childCount);
            for (int i = 0; i < cartons.childCount; i++)
            {
                Transform box = cartons.GetChild(i);
                box.gameObject.SetActive(i < visibleBoxes);
                if (i >= visibleBoxes) continue;
                box.localPosition = Vector3.Lerp(cartonStart[i], cartonEnd[i], smooth);
            }

            if (progress >= 1f)
            {
                unloading = false;
                unloadingPackage = -1;
                deliveryVan.localPosition = vanParkedPosition;
                if (deliveryWorker != null) { deliveryWorker.localPosition = workerRestPosition; deliveryWorker.localRotation = workerRestRotation; if (palletJack != null) { palletJack.localPosition = palletJackStartPosition; palletJack.localRotation = palletJackStartRotation; } if (workerLeftArm != null) workerLeftArm.localRotation = leftArmRest; if (workerRightArm != null) workerRightArm.localRotation = rightArmRest; }
            }
        }

        private int FindDeliveryNearArrival()
        {
            for (int i = 0; i < 6; i++)
                if (business.GetSupplierPendingQuantity(i) > 0 &&
                    business.GetSupplierDeliverySecondsRemaining(i) <= UnloadDuration)
                    return i;
            return -1;
        }
    }
}
