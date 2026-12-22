using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Place on a trigger volume covering a junction conflict area.
    /// Grants one AI vehicle at a time; higher configured lane priority wins,
    /// with arrival order breaking ties.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class TrafficJunctionController : MonoBehaviour
    {
        private readonly List<WaypointAIDriver> waiting = new List<WaypointAIDriver>();
        private readonly Dictionary<WaypointAIDriver, int> overlapCounts = new Dictionary<WaypointAIDriver, int>();
        private readonly Dictionary<WaypointAIDriver, float> waitStartedAt = new Dictionary<WaypointAIDriver, float>();
        private readonly List<WaypointAIDriver> staleDrivers = new List<WaypointAIDriver>();
        private WaypointAIDriver activeVehicle;
        [SerializeField, Min(0f)] private float priorityClaimWindow = 0.18f;
        [SerializeField, Min(0f)] private float priorityAgingPerSecond = 0.35f;
        private float claimTimer;

        public int WaitingCount => waiting.Count;
        public bool IsOccupied => activeVehicle != null;

        private void Awake()
        {
            priorityClaimWindow = float.IsNaN(priorityClaimWindow) || float.IsInfinity(priorityClaimWindow)
                ? 0.18f : Mathf.Clamp(priorityClaimWindow, 0f, 2f);
            priorityAgingPerSecond = float.IsNaN(priorityAgingPerSecond) || float.IsInfinity(priorityAgingPerSecond)
                ? 0.35f : Mathf.Clamp(priorityAgingPerSecond, 0f, 5f);
            Collider zone = GetComponent<Collider>();
            if (zone != null) zone.isTrigger = true;
        }

        private void OnValidate()
        {
            priorityClaimWindow = float.IsNaN(priorityClaimWindow) || float.IsInfinity(priorityClaimWindow)
                ? 0.18f : Mathf.Clamp(priorityClaimWindow, 0f, 2f);
            priorityAgingPerSecond = float.IsNaN(priorityAgingPerSecond) || float.IsInfinity(priorityAgingPerSecond)
                ? 0.35f : Mathf.Clamp(priorityAgingPerSecond, 0f, 5f);
        }

        private void Update()
        {
            if (activeVehicle != null && !activeVehicle.isActiveAndEnabled)
            {
                // A pooled/temporarily disabled car must not retain a stop
                // permission when it is enabled again outside this junction.
                activeVehicle.SetJunctionPermission(true);
                overlapCounts.Remove(activeVehicle);
                activeVehicle = null;
                claimTimer = priorityClaimWindow;
            }

            for (int i = waiting.Count - 1; i >= 0; i--)
            {
                if (waiting[i] == null || !waiting[i].isActiveAndEnabled)
                {
                    if (waiting[i] != null)
                    {
                        waiting[i].SetJunctionPermission(true);
                        overlapCounts.Remove(waiting[i]);
                        waitStartedAt.Remove(waiting[i]);
                    }
                    waiting.RemoveAt(i);
                }
            }

            // Prune destroyed or disabled Unity objects retained as dictionary keys.
            staleDrivers.Clear();
            foreach (KeyValuePair<WaypointAIDriver, int> entry in overlapCounts)
            {
                WaypointAIDriver driver = entry.Key;
                if (driver == null || !driver.isActiveAndEnabled) staleDrivers.Add(driver);
            }
            for (int i = 0; i < staleDrivers.Count; i++)
            {
                overlapCounts.Remove(staleDrivers[i]);
                waitStartedAt.Remove(staleDrivers[i]);
            }
            staleDrivers.Clear();

            if (activeVehicle == null && waiting.Count > 0)
            {
                claimTimer -= Time.deltaTime;
                if (claimTimer <= 0f) PromoteNext();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            WaypointAIDriver driver = other.GetComponentInParent<WaypointAIDriver>();
            if (driver == null || !driver.isActiveAndEnabled) return;

            int overlaps;
            overlapCounts.TryGetValue(driver, out overlaps);
            overlapCounts[driver] = overlaps + 1;
            if (overlaps > 0 || driver == activeVehicle || waiting.Contains(driver)) return;

            if (!waiting.Contains(driver))
            {
                waiting.Add(driver);
                waitStartedAt[driver] = Time.time;
                driver.SetJunctionPermission(false);
                if (activeVehicle == null && waiting.Count == 1)
                    claimTimer = priorityClaimWindow;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            WaypointAIDriver driver = other.GetComponentInParent<WaypointAIDriver>();
            if (driver == null) return;

            int overlaps;
            if (!overlapCounts.TryGetValue(driver, out overlaps)) return;
            overlaps--;
            if (overlaps > 0)
            {
                overlapCounts[driver] = overlaps;
                return;
            }
            overlapCounts.Remove(driver);
            waitStartedAt.Remove(driver);

            if (driver == activeVehicle)
            {
                driver.SetJunctionPermission(true);
                activeVehicle = null;
                // Keep a short claim window after release so vehicles that arrive
                // together can enter the queue before priority is evaluated.
                claimTimer = priorityClaimWindow;
            }
            else
            {
                waiting.Remove(driver);
                driver.SetJunctionPermission(true);
            }
        }

        private void PromoteNext()
        {
            int bestIndex = -1;
            float bestPriority = float.NegativeInfinity;
            for (int i = 0; i < waiting.Count; i++)
            {
                WaypointAIDriver candidate = waiting[i];
                if (candidate == null) continue;
                float arrivedAt;
                if (!waitStartedAt.TryGetValue(candidate, out arrivedAt)) arrivedAt = Time.time;
                float effectivePriority = candidate.JunctionPriority + Mathf.Max(0f, Time.time - arrivedAt) * priorityAgingPerSecond;
                if (effectivePriority > bestPriority)
                {
                    bestPriority = effectivePriority;
                    bestIndex = i;
                }
            }

            if (bestIndex < 0) return;
            activeVehicle = waiting[bestIndex];
            waiting.RemoveAt(bestIndex);
            waitStartedAt.Remove(activeVehicle);
            claimTimer = 0f;
            activeVehicle.SetJunctionPermission(true);
        }

        private void OnDisable()
        {
            if (activeVehicle != null) activeVehicle.SetJunctionPermission(true);
            activeVehicle = null;
            for (int i = 0; i < waiting.Count; i++)
                if (waiting[i] != null) waiting[i].SetJunctionPermission(true);
            waiting.Clear();
            overlapCounts.Clear();
            waitStartedAt.Clear();
            claimTimer = 0f;
        }
    }
}