using System.Collections.Generic;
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
        [SerializeField] private Transform inspectionStation;
        [SerializeField] private Transform acceptedStaging;
        [SerializeField] private Transform quarantineCage;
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
        private readonly Queue<bool> dispositionQueue = new Queue<bool>();
        private int observedAcceptedActions;
        private int observedRejectedActions;
        private int dispositionBoxIndex;
        private Transform activeDispositionCarton;
        private Vector3 dispositionStart;
        private Vector3 dispositionEnd;
        private float dispositionElapsed;
        private const float DispositionDuration = 1.15f;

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
            if (inspectionStation == null) inspectionStation = transform.Find("INCOMING PARTS INSPECTION STATION");
            if (acceptedStaging == null) acceptedStaging = transform.Find("GREEN ACCEPTED STOCK STAGING RACK");
            if (quarantineCage == null) quarantineCage = transform.Find("RED QUARANTINE AND REJECTED STOCK CAGE");
            if (business != null)
            {
                observedAcceptedActions = business.AcceptedReceivingActionCount;
                observedRejectedActions = business.RejectedReceivingActionCount;
            }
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
                    if (inspectionStation != null)
                        cartonEnd[i] = cartons.InverseTransformPoint(inspectionStation.TransformPoint(
                            new Vector3(-1.2f + (i % 3) * 1.2f, 1.55f + (i / 3) * 0.12f, 0f)));
                    else
                        cartonEnd[i] = new Vector3(-1.2f + (i % 3) * 1.2f, 1.2f + (i / 3) * 0.9f, 2.7f);
                }
            }
        }

        private void Update()
        {
            if (business == null || deliveryVan == null || cartons == null) return;
            QueueDispositionChanges();
            UpdateDispositionAnimation();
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

        private void QueueDispositionChanges()
        {
            int accepted = business.AcceptedReceivingActionCount;
            int rejected = business.RejectedReceivingActionCount;
            int acceptedDelta = Mathf.Max(0, accepted - observedAcceptedActions);
            int rejectedDelta = Mathf.Max(0, rejected - observedRejectedActions);
            observedAcceptedActions = accepted;
            observedRejectedActions = rejected;
            // One representative carton per completed inspection action. Cap backlog so a long
            // offline interval cannot create an unbounded animation queue.
            for (int i = 0; i < Mathf.Min(acceptedDelta, 12); i++) dispositionQueue.Enqueue(true);
            for (int i = 0; i < Mathf.Min(rejectedDelta, 12); i++) dispositionQueue.Enqueue(false);
        }

        private void UpdateDispositionAnimation()
        {
            if (activeDispositionCarton == null && dispositionQueue.Count > 0 && cartons.childCount > 0)
            {
                bool accepted = dispositionQueue.Dequeue();
                activeDispositionCarton = cartons.GetChild(dispositionBoxIndex++ % cartons.childCount);
                dispositionStart = activeDispositionCarton.localPosition;
                Transform destination = accepted ? acceptedStaging : quarantineCage;
                Vector3 localTarget = accepted
                    ? new Vector3(-0.85f + (dispositionBoxIndex % 3) * 0.75f, 0.95f + ((dispositionBoxIndex / 3) % 2) * 1.0f, 0f)
                    : new Vector3(-0.35f + (dispositionBoxIndex % 2) * 0.7f, 0.85f, 0.1f);
                dispositionEnd = destination != null
                    ? cartons.InverseTransformPoint(destination.TransformPoint(localTarget))
                    : dispositionStart;
                dispositionElapsed = 0f;
                activeDispositionCarton.name = accepted ? "Accepted stock carton - staged" : "Rejected stock carton - quarantine";
            }

            if (activeDispositionCarton == null) return;
            dispositionElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(dispositionElapsed / DispositionDuration);
            float smooth = t * t * (3f - 2f * t);
            activeDispositionCarton.localPosition = Vector3.Lerp(dispositionStart, dispositionEnd, smooth) +
                Vector3.up * (Mathf.Sin(t * Mathf.PI) * 0.22f);
            if (t >= 1f)
            {
                activeDispositionCarton.localPosition = dispositionEnd;
                activeDispositionCarton = null;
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
