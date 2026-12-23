using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Waiting queue and boarding counter for a regional bus shelter.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class BusPassengerStop : MonoBehaviour
    {
        [SerializeField, Min(1)] private int initialWaitingPassengers = 4;
        [SerializeField, Min(1)] private int maximumQueue = 8;
        [SerializeField] private string stopName = "Regional Bus Stop";
        private int waitingPassengers;
        private int totalBoarded;
        private int totalAlighted;
        private int busVisits;
        private float nextSpawnAt;
        private string status = "Bus stop: waiting for service.";

        public int WaitingPassengers => waitingPassengers;
        public int TotalBoarded => totalBoarded;
        public int TotalAlighted => totalAlighted;
        public int BusVisits => busVisits;

        public void Configure(string name, int initialQueue, int queueLimit)
        {
            stopName = string.IsNullOrWhiteSpace(name) ? "Regional Bus Stop" : name;
            initialWaitingPassengers = Mathf.Max(1, initialQueue);
            maximumQueue = Mathf.Max(initialWaitingPassengers, queueLimit);
        }

        private void Awake()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
            waitingPassengers = Mathf.Clamp(initialWaitingPassengers, 0, maximumQueue);
            nextSpawnAt = Time.time + 18f;
        }

        private void Update()
        {
            if (waitingPassengers < maximumQueue && Time.time >= nextSpawnAt)
            {
                waitingPassengers++;
                nextSpawnAt = Time.time + Random.Range(18f, 34f);
                status = waitingPassengers + " passengers waiting.";
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            BusRouteVehicle bus = other.GetComponentInParent<BusRouteVehicle>();
            if (bus == null) return;
            if (bus.TryServiceStop(this)) status = "Bus arrived. Boarding and drop-off...";
        }

        public int TakeWaitingPassengers(int availableSeats)
        {
            int count = Mathf.Clamp(availableSeats, 0, waitingPassengers);
            waitingPassengers -= count;
            totalBoarded += count;
            return count;
        }

        public void CompleteBusExchange(int boarded, int alighted, int onboard, int stopNumber)
        {
            totalAlighted += Mathf.Max(0, alighted);
            busVisits++;
            status = "Bus " + stopNumber + ": +" + boarded + " boarded, -" + alighted +
                " dropped. On board: " + onboard + ".";
        }

        private void OnGUI()
        {
            if (waitingPassengers <= 0 && busVisits <= 0) return;
            Vector3 screen = Camera.main != null
                ? Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.8f)
                : Vector3.zero;
            if (screen.z <= 0f) return;
            float y = Screen.height - screen.y;
            GUI.Label(new Rect(screen.x - 90f, y, 180f, 22f),
                stopName + " | WAITING: " + waitingPassengers);
        }
    }
}