using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Roadside police checkpoint: holds a vehicle until it stops, checks all documents,
    /// then releases clear vehicles. Missing documents incur a one-time fine.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class TrafficPoliceCheckpoint : MonoBehaviour
    {
        [SerializeField, Min(1)] private int missingDocumentFine = 2500;
        [SerializeField, Min(0.1f)] private float stopSpeedKph = 1.5f;
        [SerializeField, Min(0.1f)] private float inspectionSeconds = 1.25f;
        [SerializeField, Min(1f)] private float evasionSpeedKph = 12f;
        private PolicePursuitController pursuit;
        private bool evaded;
        private ArcadeVehicleController vehicle;
        private VehicleDocumentProfile documents;
        private PlayerProgression progression;
        private float stoppedTimer;
        private bool fineProcessed;
        private bool inspectionComplete;
        private bool released;
        private Transform boomBarrier;
        private Vector3 barrierClosedLocalPosition;
        private Vector3 barrierOpenLocalPosition;
        private bool barrierOpen;

        public string Status { get; private set; } = "Police checkpoint ahead";
        public int OutstandingFine => vehicle != null && inspectionComplete && !released && documents != null && !documents.AllClear && !fineProcessed ? missingDocumentFine : 0;
        public PoliceFineReceipt LastReceipt { get; private set; }
        private void Awake() { pursuit = GetComponent<PolicePursuitController>(); }
        public bool IsHoldingVehicle => vehicle != null && !released;

        public void ConfigureBarrier(Transform barrier)
        {
            boomBarrier = barrier;
            if (boomBarrier == null) return;
            barrierClosedLocalPosition = boomBarrier.localPosition;
            barrierOpenLocalPosition = barrierClosedLocalPosition + Vector3.up * 3.5f;
            boomBarrier.localPosition = barrierClosedLocalPosition;
        }

        private void SetBarrierOpen(bool open) { barrierOpen = open; }

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            ArcadeVehicleController found = other.GetComponentInParent<ArcadeVehicleController>();
            if (found == null || vehicle != null) return;
            vehicle = found;
            if (found.SpeedKph >= evasionSpeedKph && pursuit != null)
            {
                evaded = true;
                pursuit.StartPursuit(found);
                SetBarrierOpen(true);
                Status = "Checkpoint ignored - police pursuit started";
                return;
            }
            evaded = false;
            SetBarrierOpen(false);
            documents = found.GetComponent<VehicleDocumentProfile>();
            progression = FindObjectOfType<PlayerProgression>();
            stoppedTimer = 0f;
            fineProcessed = false;
            inspectionComplete = false;
            LastReceipt = null;
            released = false;
            Status = "Traffic police: please stop for document checking";
        }

        private void Update()
        {
            if (boomBarrier != null)
                boomBarrier.localPosition = Vector3.MoveTowards(boomBarrier.localPosition,
                    barrierOpen ? barrierOpenLocalPosition : barrierClosedLocalPosition, Time.deltaTime * 2.8f);
            if (evaded && pursuit != null) Status = pursuit.Status;
            if (vehicle == null || released || evaded) return;
            vehicle.SetTrafficStop(true);
            if (vehicle.SpeedKph > stopSpeedKph)
            {
                Status = "Please stop at the police checkpoint";
                stoppedTimer = 0f;
                inspectionComplete = false;
                return;
            }

            stoppedTimer += Time.deltaTime;
            if (stoppedTimer < inspectionSeconds) { Status = "Checking driving licence and vehicle papers..."; return; }
            inspectionComplete = true;

            if (documents != null && documents.AllClear)
            {
                Status = "Documents clear - you may go";
                vehicle.SetTrafficStop(false);
                released = true;
                SetBarrierOpen(true);
                return;
            }

            if (!fineProcessed)
            {
                string missing = documents != null ? documents.MissingDocuments() : "Vehicle document profile missing";
                Status = "Missing: " + missing + ". Pay checkpoint fine Rs " + missingDocumentFine + " to continue.";
            }
        }

        public bool TryPayInspectionFine()
        {
            if (vehicle == null || !inspectionComplete || released || evaded || fineProcessed ||
                documents == null || documents.AllClear || progression == null)
                return false;
            if (!progression.TrySpendCash(missingDocumentFine))
            {
                Status = "Fine payment failed - Rs " + missingDocumentFine + " cash required.";
                return false;
            }
            string missing = documents.MissingDocuments();
            fineProcessed = true;
            LastReceipt = PoliceFineLedger.Record(gameObject.name, "Checkpoint document violation",
                missing, missingDocumentFine);
            Status = "Fine paid - receipt #" + (LastReceipt != null ? LastReceipt.receiptNumber : 0) +
                ". " + missing + ". You may go.";
            vehicle.SetTrafficStop(false);
            released = true;
            SetBarrierOpen(true);
            return true;
        }

        public void ResetAfterRelease()
        {
            if (vehicle != null) vehicle.SetTrafficStop(false);
            vehicle = null;
            documents = null;
            progression = null;
            stoppedTimer = 0f;
            fineProcessed = false;
            inspectionComplete = false;
            LastReceipt = null;
            released = false;
            evaded = false;
            SetBarrierOpen(false);
            Status = "Police checkpoint ahead";
        }

        private void OnTriggerExit(Collider other)
        {
            ArcadeVehicleController found = other.GetComponentInParent<ArcadeVehicleController>();
            if (found == null || found != vehicle || !released) return;
            vehicle.SetTrafficStop(false);
            vehicle = null;
            documents = null;
            progression = null;
            released = false;
            evaded = false;
            inspectionComplete = false;
            stoppedTimer = 0f;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            missingDocumentFine = Mathf.Max(1, missingDocumentFine);
            stopSpeedKph = Mathf.Clamp(stopSpeedKph, 0.1f, 5f);
            inspectionSeconds = Mathf.Clamp(inspectionSeconds, 0.1f, 10f);
            evasionSpeedKph = Mathf.Clamp(evasionSpeedKph, 1f, 120f);
        }
#endif
    }
}
