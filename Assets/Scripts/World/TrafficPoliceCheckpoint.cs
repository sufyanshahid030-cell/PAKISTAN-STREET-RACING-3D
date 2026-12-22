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
        private ArcadeVehicleController vehicle;
        private VehicleDocumentProfile documents;
        private PlayerProgression progression;
        private float stoppedTimer;
        private bool fineProcessed;
        private bool released;

        public string Status { get; private set; } = "Police checkpoint ahead";
        public bool IsHoldingVehicle => vehicle != null && !released;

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
            documents = found.GetComponent<VehicleDocumentProfile>();
            progression = FindObjectOfType<PlayerProgression>();
            stoppedTimer = 0f;
            fineProcessed = false;
            released = false;
            Status = "Traffic police: please stop for document checking";
        }

        private void Update()
        {
            if (vehicle == null || released) return;
            vehicle.SetTrafficStop(true);
            if (vehicle.SpeedKph > stopSpeedKph)
            {
                Status = "Please stop at the police checkpoint";
                stoppedTimer = 0f;
                return;
            }

            stoppedTimer += Time.deltaTime;
            if (stoppedTimer < inspectionSeconds) { Status = "Checking driving licence and vehicle papers..."; return; }

            if (documents != null && documents.AllClear)
            {
                Status = "Documents clear - you may go";
                vehicle.SetTrafficStop(false);
                released = true;
                return;
            }

            if (!fineProcessed)
            {
                string missing = documents != null ? documents.MissingDocuments() : "Vehicle document profile missing";
                if (progression != null && progression.TrySpendCash(missingDocumentFine))
                {
                    fineProcessed = true;
                    Status = "Fine paid: " + missing + ". You may go after inspection.";
                    vehicle.SetTrafficStop(false);
                    released = true;
                }
                else
                {
                    Status = "Missing: " + missing + ". Fine Rs " + missingDocumentFine + " required.";
                }
            }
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
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            missingDocumentFine = Mathf.Max(1, missingDocumentFine);
            stopSpeedKph = Mathf.Clamp(stopSpeedKph, 0.1f, 5f);
            inspectionSeconds = Mathf.Clamp(inspectionSeconds, 0.1f, 10f);
        }
#endif
    }
}
