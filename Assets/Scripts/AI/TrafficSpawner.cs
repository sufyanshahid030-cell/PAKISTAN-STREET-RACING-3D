using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class TrafficSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject vehiclePrefab;
        [SerializeField] private Transform[] route;
        [SerializeField, Range(1, 32)] private int vehicleCount = 6;
        [SerializeField, Min(2f)] private float spawnSpacing = 18f;
        [SerializeField] private bool loopRoute = true;
        [SerializeField] private bool spawnOnStart = true;
        private readonly List<GameObject> spawned = new List<GameObject>();
        private int activeCount;

        private void Start()
        {
            if (spawnOnStart) SpawnTraffic();
        }

        public void SpawnTraffic()
        {
            ClearTraffic();
            if (vehiclePrefab == null || route == null || route.Length < 2) return;
            vehicleCount = Mathf.Clamp(vehicleCount, 1, 32);
            for (int i = 0; i < vehicleCount; i++)
            {
                Transform start = route[i % route.Length];
                if (start == null) continue;
                Transform next = route[(i + 1) % route.Length];
                Vector3 direction = next != null ? (next.position - start.position).normalized : start.forward;
                int routePass = i / route.Length;
                Vector3 spawnPosition = start.position - direction * spawnSpacing * routePass;
                Quaternion spawnRotation = direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(direction, Vector3.up) : start.rotation;
                GameObject car = i < spawned.Count ? spawned[i] : null;
                if (car == null)
                {
                    car = Instantiate(vehiclePrefab, transform);
                    car.name = "Traffic Vehicle " + (i + 1);
                    WaypointAIDriver driver = car.GetComponent<WaypointAIDriver>();
                    if (driver == null) driver = car.AddComponent<WaypointAIDriver>();
                    spawned.Add(car);
                }
                car.transform.SetPositionAndRotation(spawnPosition, spawnRotation);
                WaypointAIDriver ai = car.GetComponent<WaypointAIDriver>();
                if (ai != null) { ai.enabled = true; ai.Configure(route, loopRoute); }
                car.SetActive(true);
                activeCount++;
            }
        }

        public void ClearTraffic()
        {
            activeCount = 0;
            for (int i = 0; i < spawned.Count; i++)
                if (spawned[i] != null) spawned[i].SetActive(false);
        }

        public void Configure(GameObject prefab, Transform[] waypoints, int count, bool loop = true)
        {
            vehiclePrefab = prefab;
            route = waypoints;
            vehicleCount = Mathf.Clamp(count, 1, 32);
            loopRoute = loop;
        }

        public void SetTrafficEnabled(bool enabled)
        {
            if (enabled) SpawnTraffic();
            else ClearTraffic();
        }

        public int ActiveVehicleCount => activeCount;
        public int PooledVehicleCount => spawned.Count;

        private void OnDestroy() { spawned.Clear(); }
    }
}