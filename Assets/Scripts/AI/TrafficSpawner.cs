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
        private static readonly float[] SpawnSlotOffsets = { 0f, 0.5f, -0.5f, 1f, -1f, 1.5f, -1.5f };
        private int skippedSpawnCount;
        public int SkippedSpawnCount => skippedSpawnCount;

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
            skippedSpawnCount = 0;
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
                if (!TryFindClearSpawnPose(i * spawnSpacing, out spawnPosition, out spawnRotation))
                {
                    skippedSpawnCount++;
                    continue;
                }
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



        private bool TryFindClearSpawnPose(float preferredDistance, out Vector3 position, out Quaternion rotation)
        {
            position = transform.position;
            rotation = transform.rotation;
            // Check the nominal route slot first, then nearby half-spacing alternatives.
            // Every accepted spawn is activated before the next query, so the overlap
            // test also reserves space against vehicles spawned earlier in this batch.
            for (int i = 0; i < SpawnSlotOffsets.Length; i++)
            {
                float candidateDistance = preferredDistance + SpawnSlotOffsets[i] * spawnSpacing;
                if (candidateDistance < 0f && !loopRoute) continue;
                if (!TryGetSpawnPose(candidateDistance, out position, out rotation)) continue;
                if (IsVehicleSpawnClear(position)) return true;
            }
            return false;
        }

        private bool IsVehicleSpawnClear(Vector3 position)
        {
            int count = Physics.OverlapSphereNonAlloc(position + Vector3.up * 0.7f,
                spawnVehicleClearanceRadius, spawnOverlaps, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            // A full fixed buffer may have truncated an active vehicle. Refuse
            // the spawn rather than treating an incomplete overlap set as clear.
            if (count >= spawnOverlaps.Length) return false;
            for (int i = 0; i < count; i++)
            {
                Collider hit = spawnOverlaps[i];
                if (hit == null) continue;
                // Spawned traffic is parented under this spawner, but must still
                // reserve its physical space for later vehicles in this batch.
                ArcadeVehicleController vehicle = hit.GetComponentInParent<ArcadeVehicleController>();
                if (vehicle != null && vehicle.gameObject.activeInHierarchy) return false;
                if (hit.transform.IsChildOf(transform)) continue;
            }
            return true;
        }

        private static bool IsFiniteVector(Vector3 value)
        {
            return !float.IsNaN(value.x) && !float.IsInfinity(value.x) &&
                !float.IsNaN(value.y) && !float.IsInfinity(value.y) &&
                !float.IsNaN(value.z) && !float.IsInfinity(value.z);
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
                if (from == null || to == null ||
                    !IsFiniteVector(from.position) || !IsFiniteVector(to.position))
                    return 0f;
                float segmentLength = Vector3.Distance(from.position, to.position);
                if (float.IsNaN(segmentLength) || float.IsInfinity(segmentLength)) return 0f;
                totalLength += segmentLength;
                if (float.IsNaN(totalLength) || float.IsInfinity(totalLength)) return 0f;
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