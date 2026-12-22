using UnityEngine;

namespace PakistanStreetRacing
{
    public enum PoliceStationType { PunjabPolice, TrafficPolice, Commando }

    [RequireComponent(typeof(Collider))]
    public sealed class PoliceStationFacility : MonoBehaviour
    {
        [SerializeField] private PoliceStationType stationType;
        [SerializeField] private Transform releasePoint;
        private PolicePursuitController pursuit;
        private bool caseRegistered;
        private int caseNumber;
        public bool HasRegisteredCase => caseRegistered;
        public int CaseNumber => caseNumber;
        public string StationName { get; private set; } = "Police Station";
        public PoliceStationType StationType => stationType;
        public string Status { get; private set; } = "Police station";

        public void Configure(string displayName, PoliceStationType type, Transform arrival)
        {
            StationName = string.IsNullOrWhiteSpace(displayName) ? "Police Station" : displayName;
            stationType = type;
            releasePoint = arrival;
        }

        public void RegisterArrest(PolicePursuitController arrestedPursuit)
        {
            if (arrestedPursuit == null || !arrestedPursuit.IsReadyForStationRelease ||
                !arrestedPursuit.IsAssignedToStation(releasePoint)) return;
            pursuit = arrestedPursuit;
            caseRegistered = false;
            caseNumber = 0;
            Status = "Arrest received at " + StationName + " - case registration required";
        }

        private void OnTriggerEnter(Collider other)
        {
            ArcadeVehicleController vehicle = other.GetComponentInParent<ArcadeVehicleController>();
            if (vehicle == null) return;
            PolicePursuitController[] pursuits = FindObjectsOfType<PolicePursuitController>();
            for (int i = 0; i < pursuits.Length; i++)
            {
                if (pursuits[i] != null && pursuits[i].IsReadyForStationRelease &&
                    pursuits[i].IsAssignedToStation(releasePoint))
                {
                    pursuit = pursuits[i];
                    caseRegistered = false;
                    caseNumber = 0;
                    Status = "Arrest received at " + StationName + " - case registration required";
                    break;
                }
            }
        }

        public bool RegisterCase()
        {
            if (pursuit == null || !pursuit.IsReadyForStationRelease ||
                !pursuit.IsAssignedToStation(releasePoint)) return false;
            if (!caseRegistered)
            {
                caseNumber = PoliceCaseLedger.Register(StationName, StationType.ToString());
                caseRegistered = caseNumber > 0;
            }
            Status = "Case #" + caseNumber + " registered - driver in station custody";
            return true;
        }

        public bool ReleasePlayer()
        {
            if (pursuit == null || !caseRegistered)
            {
                Status = "Release denied - register the arrest case first";
                return false;
            }
            if (!pursuit.ReleaseAtStation())
            {
                Status = pursuit.Status;
                return false;
            }
            PoliceCaseLedger.Close(caseNumber, "Released from custody at " + StationName);
            TrafficPoliceCheckpoint[] checkpoints = FindObjectsOfType<TrafficPoliceCheckpoint>();
            for (int i = 0; i < checkpoints.Length; i++)
                if (checkpoints[i] != null) checkpoints[i].ResetAfterRelease();
            pursuit = null;
            caseRegistered = false;
            caseNumber = 0;
            Status = "Release completed - documents and case cleared";
            return true;
        }
    }
}
