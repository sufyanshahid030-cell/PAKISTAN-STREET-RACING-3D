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
        [SerializeField, Min(0.5f)] private float spawnVehicleClearanceRadius = 3.8f;
        private readonly Collider[] spawnOverlaps = new Collider[24];

        private void Awake() { NormalizeSettings(); }

        private void OnValidate() { NormalizeSettings(); }

        private void NormalizeSettings()
        {
            vehicleCount = Mathf.Clamp(vehicleCount, 1, 32);
            spawnSpacing = float.IsNaN(spawnSpacing) || float.IsInfinity(spawnSpacing)
                ? 18f : Mathf.Clamp(spawnSpacing, 2f, 100f);
            spawnVehicleClearanceRadius = float.IsNaN(spawnVehicleClearanceRadius) || float.IsInfinity(spawnVehicleClearanceRadius)
                ? 3.8f : Mathf.Clamp(spawnVehicleClearanceRadius, 0.5f, 15f);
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
            NormalizeSettings();
            float routeLength = CalculateRouteLength();
            if (routeLength < 0.1f) return;
            int routeCapacity = loopRoute
                ? Mathf.Max(1, Mathf.FloorToInt(routeLength / spawnSpacing))
                : Mathf.Max(1, Mathf.CeilToInt(routeLength / spawnSpacing));
            int spawnCount = Mathf.Min(vehicleCount, routeCapacity);
            for (int i = 0; i < spawnCount; i++)
            {
                Vector3 spawnPosition;
                Quaternion spawnRotation;
                if (!TryGetSpawnPose(i * spawnSpacing, out spawnPosition, out spawnRotation)) break;
                if (!IsVehicleSpawnClear(spawnPosition)) continue;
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


        private bool IsVehicleSpawnClear(Vector3 position)
        {
            int count = Physics.OverlapSphereNonAlloc(position + Vector3.up * 0.7f,
                spawnVehicleClearanceRadius, spawnOverlaps, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = spawnOverlaps[i];
                if (hit == null || hit.transform.IsChildOf(transform)) continue;
                ArcadeVehicleController vehicle = hit.GetComponentInParent<ArcadeVehicleController>();
                if (vehicle != null && vehicle.gameObject.activeInHierarchy) return false;
            }
            return true;
        }

        private float CalculateRouteLength()
        {
            if (route == null || route.Length < 2) return 0f;
            float totalLength = 0f;
            int segmentCount = loopRoute ? route.Length : route.Length - 1;
            for (int i = 0; i < segmentCount; i++)
            {
                Transform from = route[i];
                Transform to = route[(i + 1) % route.Length];
                if (from != null && to != null)
                    totalLength += Vector3.Distance(from.position, to.position);
            }
            return totalLength;
        }

        private bool TryGetSpawnPose(float distanceAlongRoute, out Vector3 position, out Quaternion rotation)
        {
            position = transform.position;
            rotation = transform.rotation;
            if (route == null || route.Length < 2) return false;

            float totalLength = CalculateRouteLength();
            if (totalLength < 0.1f) return false;
            if (loopRoute) distanceAlongRoute = Mathf.Repeat(distanceAlongRoute, totalLength);
            else if (distanceAlongRoute >= totalLength) return false;

            float traversed = 0f;
            int segmentCount = loopRoute ? route.Length : route.Length - 1;
            for (int i = 0; i < segmentCount; i++)
            {
                Transform from = route[i];
                Transform to = route[(i + 1) % route.Length];
                if (from == null || to == null) continue;
                Vector3 delta = to.position - from.position;
                float segmentLength = delta.magnitude;
                if (segmentLength < 0.01f) continue;
                if (distanceAlongRoute <= traversed + segmentLength || i == segmentCount - 1)
                {
                    float segmentT = Mathf.Clamp01((distanceAlongRoute - traversed) / segmentLength);
                    position = Vector3.Lerp(from.position, to.position, segmentT);
                    rotation = Quaternion.LookRotation(delta / segmentLength, Vector3.up);
                    return true;
                }
                traversed += segmentLength;
            }
            return false;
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
            vehicleCount = count;
            NormalizeSettings();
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