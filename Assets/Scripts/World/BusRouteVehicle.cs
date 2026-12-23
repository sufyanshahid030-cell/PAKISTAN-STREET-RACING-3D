using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Passenger bus behaviour for authored regional stop triggers.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BusRouteVehicle : MonoBehaviour
    {
        [SerializeField, Min(1)] private int passengerCapacity = 28;
        [SerializeField, Min(0.5f)] private float dwellSeconds = 4f;
        [SerializeField] private Transform passengerDoor;
        private WaypointAIDriver driver;
        private Rigidbody body;
        private bool servicingStop;
        private int passengers;
        private int completedStops;

        public int PassengerCount => passengers;
        public int PassengerCapacity => passengerCapacity;
        public bool IsServicingStop => servicingStop;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            driver = GetComponent<WaypointAIDriver>();
        }

        public void ConfigureDoor(Transform door)
        {
            passengerDoor = door;
        }

        public bool TryServiceStop(BusPassengerStop stop)
        {
            if (stop == null || servicingStop || !isActiveAndEnabled) return false;
            StartCoroutine(ServiceStop(stop));
            return true;
        }

        private IEnumerator ServiceStop(BusPassengerStop stop)
        {
            servicingStop = true;
            if (driver != null) driver.enabled = false;
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            if (passengerDoor != null)
                passengerDoor.localRotation = Quaternion.Euler(0f, 0f, -72f);

            yield return new WaitForSeconds(dwellSeconds);
            int leaving = passengers > 0 ? Mathf.Min(passengers, Mathf.Max(1, passengers / 4)) : 0;
            passengers -= leaving;
            int boarded = Mathf.Min(stop.TakeWaitingPassengers(passengerCapacity - passengers),
                passengerCapacity - passengers);
            passengers += boarded;
            completedStops++;
            stop.CompleteBusExchange(boarded, leaving, passengers, completedStops);

            if (passengerDoor != null)
                passengerDoor.localRotation = Quaternion.identity;
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            if (driver != null) driver.enabled = true;
            servicingStop = false;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            servicingStop = false;
            if (driver != null) driver.enabled = true;
        }
    }
}