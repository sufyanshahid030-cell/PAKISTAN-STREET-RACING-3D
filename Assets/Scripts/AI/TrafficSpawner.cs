using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class TrafficSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject vehiclePrefab;
        [SerializeField] private Transform[] route;
        [SerializeField, Min(1)] private int vehicleCount = 6;
        [SerializeField, Min(2f)] private float spawnSpacing = 18f;
        [SerializeField] private bool loopRoute = true;
        [SerializeField] private bool spawnOnStart = true;
        private readonly List<GameObject> spawned = new List<GameObject>();

        private void Start()
        {
            if (spawnOnStart) SpawnTraffic();
        }

        public void SpawnTraffic()
        {
            ClearTraffic();
            if (vehiclePrefab == null || route == null || route.Length < 2) return;
            for (int i = 0; i < vehicleCount; i++)
            {
                Transform start = route[i % route.Length];
                if (start == null) continue;
                Transform next = route[(i + 1) % route.Length];
                Vector3 direction = next != null ? (next.position - start.position).normalized : start.forward;
                int routePass = i / route.Length;
                Vector3 spawnPosition = start.position - direction * spawnSpacing * routePass;
                Quaternion spawnRotation = direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(direction, Vector3.up) : start.rotation;
                GameObject car = Instantiate(vehiclePrefab, spawnPosition, spawnRotation, transform);
                car.name = "Traffic Vehicle " + (i + 1);
                car.SetActive(true);
                WaypointAIDriver driver = car.GetComponent<WaypointAIDriver>();
                if (driver == null) driver = car.AddComponent<WaypointAIDriver>();
                driver.Configure(route, loopRoute);
                spawned.Add(car);
            }
        }

        public void ClearTraffic()
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] == null) continue;
                if (Application.isPlaying) Destroy(spawned[i]);
                else DestroyImmediate(spawned[i]);
            }
            spawned.Clear();
        }

        public void Configure(GameObject prefab, Transform[] waypoints, int count, bool loop = true)
        {
            vehiclePrefab = prefab;
            route = waypoints;
            vehicleCount = Mathf.Max(1, count);
            loopRoute = loop;
        }

        private void OnDestroy() { ClearTraffic(); }
    }
}