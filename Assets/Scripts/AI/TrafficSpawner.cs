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
        private GameObject pooledPrefab;
        private bool hasStarted;

        private void Awake()
        {
            vehicleCount = Mathf.Clamp(vehicleCount, 1, 32);
            spawnSpacing = float.IsNaN(spawnSpacing) || float.IsInfinity(spawnSpacing)
                ? 18f : Mathf.Clamp(spawnSpacing, 2f, 100f);
        }

        private void Start()
        {
            hasStarted = true;
            if (spawnOnStart) SpawnTraffic();
        }

        private void OnEnable()
        {
            // Streamed district objects can be re-enabled after Start has already run.
            if (hasStarted && spawnOnStart) SpawnTraffic();
        }

        private void OnDisable()
        {
            ClearTraffic();
        }

        public void SpawnTraffic()
        {
            ClearTraffic();
            if (vehiclePrefab == null || route == null || route.Length < 2) return;
            if (pooledPrefab != vehiclePrefab)
            {
                DiscardPool();
                pooledPrefab = vehiclePrefab;
            }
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
                    if (i < spawned.Count) spawned[i] = car;
                    else spawned.Add(car);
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
            if (vehiclePrefab != prefab) DiscardPool();
            vehiclePrefab = prefab;
            pooledPrefab = prefab;
            route = waypoints;
            vehicleCount = Mathf.Clamp(count, 1, 32);
            spawnSpacing = float.IsNaN(spawnSpacing) || float.IsInfinity(spawnSpacing)
                ? 18f : Mathf.Clamp(spawnSpacing, 2f, 100f);
            loopRoute = loop;
        }

        public void SetTrafficEnabled(bool enabled)
        {
            if (enabled) SpawnTraffic();
            else ClearTraffic();
        }

        public int ActiveVehicleCount => activeCount;
        public int PooledVehicleCount => spawned.Count;

        private void DiscardPool()
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] == null) continue;
                spawned[i].SetActive(false);
                if (Application.isPlaying) Destroy(spawned[i]);
                else DestroyImmediate(spawned[i]);
            }
            spawned.Clear();
            activeCount = 0;
        }

        private void OnDestroy() { spawned.Clear(); }
    }
}