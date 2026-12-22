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
            Status = "Vehicle and driver registered at " + StationName;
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
                    Status = "Vehicle and driver registered at " + StationName;
                    break;
                }
            }
        }

        public bool ReleasePlayer()
        {
            if (pursuit == null) return false;
            if (!pursuit.ReleaseAtStation())
            {
                Status = pursuit.Status;
                return false;
            }
            TrafficPoliceCheckpoint[] checkpoints = FindObjectsOfType<TrafficPoliceCheckpoint>();
            for (int i = 0; i < checkpoints.Length; i++)
                if (checkpoints[i] != null) checkpoints[i].ResetAfterRelease();
            pursuit = null;
            Status = "Release completed - documents and case cleared";
            return true;
        }
    }
}
