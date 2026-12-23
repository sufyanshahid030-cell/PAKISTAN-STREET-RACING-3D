using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class WaypointAIDriver : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float reachDistance = 7f;
        [SerializeField] private float cruiseThrottle = 0.72f;
        [SerializeField] private float cornerBrake = 0.25f;
        [SerializeField, Range(0f, 1f)] private float cornerThrottle = 0.38f;
        [SerializeField, Range(0f, 0.08f)] private float raceCatchUpPerPosition = 0.025f;
        private RaceSessionManager raceSession;
        private float raceDifficultyMultiplier = 1f;
        [SerializeField, Min(10f)] private float fullCornerAngle = 65f;
        [SerializeField] private float steeringSensitivity = 1.8f;
        [SerializeField, Range(0.2f, 1f)] private float obstacleCrawlThrottle = 0.28f;
        [SerializeField, Min(0f)] private float obstacleBrakeStrength = 0.55f;
        [SerializeField, Range(0f, 1f)] private float obstacleAvoidanceStrength = 0.7f;
        [SerializeField, Min(0f)] private float obstacleSlowDistance = 6f;
        [SerializeField, Min(0.1f)] private float obstacleReactionSeconds = 1.25f;
        [SerializeField, Min(0f)] private float obstacleStoppingMargin = 3f;
        [SerializeField, Min(0f)] private float laneChangeDistance = 2.4f;
        [SerializeField, Min(0.1f)] private float laneChangeSpeed = 2.8f;
        [SerializeField, Min(0.1f)] private float laneReturnSpeed = 1.4f;
        [SerializeField, Min(0f)] private float laneReturnHoldSeconds = 1.5f;
        [SerializeField, Min(0f)] private float laneClearanceLookaheadSeconds = 0.45f;
        [SerializeField, Min(0f)] private float laneChangeCooldown = 1.2f;
        [SerializeField, Min(1f)] private float obstacleDetectionDistance = 9f;
        [SerializeField, Min(0.1f)] private float obstacleDetectionRadius = 0.65f;
        [SerializeField, Min(1f)] private float stuckSpeedThreshold = 1.2f;
        [SerializeField, Min(0.5f)] private float stuckRecoveryDelay = 3f;
        [SerializeField, Min(0.5f)] private float reverseRecoveryDuration = 1.1f;
        [SerializeField, Min(1f)] private float reverseSafetyDistance = 5f;
        private float stuckTimer;
        private float reverseRecoveryTimer;
        private float currentLaneOffset;
        private float targetLaneOffset;
        private float laneChangeCooldownTimer;
        private float laneReturnHoldTimer;
        private Vector3 lastPosition;
        [SerializeField] private bool loopPath = true;
        [SerializeField, Range(0, 10)] private int junctionPriority = 5;
        private bool junctionAllowed = true;
        public int JunctionPriority => junctionPriority;
        public void SetJunctionPriority(int priority) { junctionPriority = Mathf.Clamp(priority, 0, 10); }
        public void SetJunctionPermission(bool allowed) { junctionAllowed = allowed; }
        private ArcadeVehicleController vehicle;
        private VehicleLightingController routeLighting;
        private int indicatorWaypointIndex = -1;
        private int targetIndex;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private readonly RaycastHit[] obstacleHits = new RaycastHit[12];
        private readonly RaycastHit[] sideHits = new RaycastHit[12];

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void Awake() { NormalizeSettings(); }

        private void OnValidate() { NormalizeSettings(); }

        private void NormalizeSettings()
        {
            // Inspector and runtime overrides can bypass attribute ranges; normalize before physics starts.
            reachDistance = SafeFinite(reachDistance, 7f, 0.5f, 100f);
            cruiseThrottle = SafeFinite(cruiseThrottle, 0.72f, 0f, 1f);
            cornerBrake = SafeFinite(cornerBrake, 0.25f, 0f, 1f);
            cornerThrottle = SafeFinite(cornerThrottle, 0.38f, 0f, 1f);
            raceCatchUpPerPosition = SafeFinite(raceCatchUpPerPosition, 0.025f, 0f, 0.08f);
            fullCornerAngle = SafeFinite(fullCornerAngle, 65f, 10f, 120f);
            steeringSensitivity = SafeFinite(steeringSensitivity, 1.8f, 0.1f, 5f);
            obstacleCrawlThrottle = SafeFinite(obstacleCrawlThrottle, 0.28f, 0.05f, 1f);
            obstacleBrakeStrength = SafeFinite(obstacleBrakeStrength, 0.55f, 0f, 1f);
            obstacleAvoidanceStrength = SafeFinite(obstacleAvoidanceStrength, 0.7f, 0f, 1f);
            obstacleSlowDistance = SafeFinite(obstacleSlowDistance, 6f, 0.5f, 100f);
            obstacleReactionSeconds = SafeFinite(obstacleReactionSeconds, 1.25f, 0.1f, 5f);
            obstacleStoppingMargin = SafeFinite(obstacleStoppingMargin, 3f, 0f, 20f);
            laneChangeDistance = SafeFinite(laneChangeDistance, 2.4f, 0f, 20f);
            laneChangeSpeed = SafeFinite(laneChangeSpeed, 2.8f, 0.1f, 20f);
            laneReturnSpeed = SafeFinite(laneReturnSpeed, 1.4f, 0.1f, 20f);
            laneReturnHoldSeconds = SafeFinite(laneReturnHoldSeconds, 1.5f, 0f, 10f);
            laneClearanceLookaheadSeconds = SafeFinite(laneClearanceLookaheadSeconds, 0.45f, 0f, 2f);
            laneChangeCooldown = SafeFinite(laneChangeCooldown, 1.2f, 0f, 30f);
            obstacleDetectionDistance = SafeFinite(obstacleDetectionDistance, 9f, 1f, 100f);
            obstacleDetectionRadius = SafeFinite(obstacleDetectionRadius, 0.65f, 0.1f, 5f);
            stuckSpeedThreshold = SafeFinite(stuckSpeedThreshold, 1.2f, 0.1f, 20f);
            stuckRecoveryDelay = SafeFinite(stuckRecoveryDelay, 3f, 0.5f, 60f);
            reverseRecoveryDuration = SafeFinite(reverseRecoveryDuration, 1.1f, 0.5f, 15f);
            reverseSafetyDistance = SafeFinite(reverseSafetyDistance, 5f, 1f, 30f);
            junctionPriority = Mathf.Clamp(junctionPriority, 0, 10);
            vehicle = GetComponent<ArcadeVehicleController>();
            routeLighting = GetComponent<VehicleLightingController>();
            lastPosition = transform.position;
        }

        private void FixedUpdate()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (routeLighting == null) routeLighting = GetComponent<VehicleLightingController>();
            if (vehicle == null) return;
            if (!junctionAllowed)
            {
                vehicle.SetSteering(0f);
                vehicle.SetThrottle(0f);
                vehicle.SetBrake(1f);
                return;
            }
            if (!TrySelectWaypoint())
            {
                if (routeLighting != null) routeLighting.SetAIIndicator(0);
                vehicle.ClearInputs();
                enabled = false;
                return;
            }

            UpdateRouteIndicator();

            // Traffic-signal stops must take priority over stuck recovery. A car
            // waiting at a red light is intentionally stationary, not trapped.
            TrafficSignalController signal;
            float obstacleDistance;
            float obstacleSteering;
            bool pedestrianAhead;
            ScanForward(out signal, out obstacleDistance, out obstacleSteering, out pedestrianAhead);
            if (pedestrianAhead)
            {
                stuckTimer = 0f;
                reverseRecoveryTimer = 0f;
                lastPosition = transform.position;
                vehicle.SetSteering(0f);
                vehicle.SetThrottle(0f);
                vehicle.SetBrake(1f);
                return;
            }
            if (signal != null && signal.RequiresStop)
            {
                stuckTimer = 0f;
                reverseRecoveryTimer = 0f;
                lastPosition = transform.position;
                vehicle.SetSteering(0f);
                vehicle.SetThrottle(0f);
                vehicle.SetBrake(1f);
                return;
            }

            if (reverseRecoveryTimer > 0f)
            {
                // Re-check every physics step because traffic can enter the rear path.
                if (!IsRearPathClear())
                {
                    reverseRecoveryTimer = 0f;
                    stuckTimer = 0f;
                    vehicle.SetSteering(0f);
                    vehicle.SetThrottle(0f);
                    vehicle.SetBrake(1f);
                    lastPosition = transform.position;
                    return;
                }
                reverseRecoveryTimer = Mathf.Max(0f, reverseRecoveryTimer - Time.fixedDeltaTime);
                vehicle.SetSteering(0.65f);
                vehicle.SetThrottle(-0.42f);
                vehicle.SetBrake(0f);
                lastPosition = transform.position;
                return;
            }

            float moved = Vector3.Distance(transform.position, lastPosition);
            lastPosition = transform.position;
            if (moved < 0.08f && vehicle.SpeedKph < stuckSpeedThreshold * 3.6f)
                stuckTimer += Time.fixedDeltaTime;
            else
                stuckTimer = Mathf.Max(0f, stuckTimer - Time.fixedDeltaTime * 2f);
            if (stuckTimer >= stuckRecoveryDelay)
            {
                stuckTimer = 0f;
                if (!IsRearPathClear())
                {
                    // Wait and retry rather than backing into a vehicle or wall.
                    vehicle.SetSteering(0f);
                    vehicle.SetThrottle(0f);
                    vehicle.SetBrake(1f);
                    return;
                }
                reverseRecoveryTimer = reverseRecoveryDuration;
                vehicle.SetSteering(0.65f);
                vehicle.SetThrottle(-0.42f);
                vehicle.SetBrake(0f);
                return;
            }

            laneChangeCooldownTimer = Mathf.Max(0f, laneChangeCooldownTimer - Time.fixedDeltaTime);
            laneReturnHoldTimer = Mathf.Max(0f, laneReturnHoldTimer - Time.fixedDeltaTime);

            if (obstacleDistance >= 0f)
            {
                // Keep the overtake lane briefly after clearing the obstacle; this
                // prevents an immediate weave back into the same vehicle's path.
                laneReturnHoldTimer = laneReturnHoldSeconds;
                // Commit to the clearer adjacent lane briefly, then return smoothly.
                if (laneChangeCooldownTimer <= 0f && Mathf.Abs(obstacleSteering) > 0.01f)
                {
                    targetLaneOffset = obstacleSteering * laneChangeDistance;
                    laneChangeCooldownTimer = laneChangeCooldown;
                }
                currentLaneOffset = Mathf.MoveTowards(currentLaneOffset, targetLaneOffset,
                    laneChangeSpeed * Time.fixedDeltaTime);
                // Slow down behind traffic instead of permanently stopping at any detected collider.
                float speedMetersPerSecond = Mathf.Max(0f, vehicle.SpeedKph) / 3.6f;
                float safeObstacleDistance = Mathf.Max(obstacleSlowDistance,
                    (speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *
                    GetRaceAwarenessMultiplier());
                float slowFactor = 1f - Mathf.Clamp01(obstacleDistance / safeObstacleDistance);
                float laneShiftSteer = laneChangeDistance > 0.01f
                    ? Mathf.Clamp(currentLaneOffset / laneChangeDistance, -1f, 1f) * 0.32f : 0f;
                float avoidanceSteer = Mathf.Clamp(obstacleSteering * obstacleAvoidanceStrength + laneShiftSteer, -1f, 1f);
                vehicle.SetSteering(avoidanceSteer);
                float raceCruiseThrottle = Mathf.Clamp01(cruiseThrottle * GetRacePaceMultiplier());
                vehicle.SetThrottle(Mathf.Lerp(raceCruiseThrottle, obstacleCrawlThrottle, slowFactor));
                vehicle.SetBrake(Mathf.Lerp(0f, obstacleBrakeStrength, slowFactor));
                return;
            }

            // Return to the route centre only when the adjacent space is clear.
            // A car that has just overtaken must not sideswipe traffic occupying its lane.
            if (Mathf.Abs(currentLaneOffset) > 0.05f)
            {
                if (laneReturnHoldTimer > 0f)
                {
                    targetLaneOffset = currentLaneOffset;
                }
                else
                {
                    Vector3 returnOrigin = transform.position + Vector3.up * 0.55f + transform.forward * 1.1f;
                    Vector3 returnDirection = currentLaneOffset > 0f ? -transform.right : transform.right;
                    float returnClearance = GetSideClearance(returnOrigin, returnDirection);
                    // Also inspect the forward-diagonal merge corridor for traffic
                    // approaching in the lane the AI is trying to re-enter.
                    Vector3 mergeDirection = (transform.forward + returnDirection).normalized;
                    float forwardMergeClearance = GetSideClearance(returnOrigin, mergeDirection);
                    float speedMetersPerSecond = Mathf.Max(0f, vehicle != null ? vehicle.SpeedKph : 0f) / 3.6f;
                    float minimumReturnClearance = obstacleDetectionRadius * 2f + 0.5f +
                        speedMetersPerSecond * laneClearanceLookaheadSeconds;
                    if (returnClearance >= minimumReturnClearance &&
                        forwardMergeClearance >= minimumReturnClearance)
                    {
                        targetLaneOffset = 0f;
                        currentLaneOffset = Mathf.MoveTowards(currentLaneOffset, 0f,
                            laneReturnSpeed * Time.fixedDeltaTime);
                    }
                    else
                    {
                        // Keep the current offset until the lane back to the route is safe.
                        targetLaneOffset = currentLaneOffset;
                    }
                }
            }
            else
            {
                targetLaneOffset = 0f;
                currentLaneOffset = 0f;
            }
            Vector3 laneTarget = waypoints[targetIndex].position + transform.right * currentLaneOffset;
            Vector3 localTarget = transform.InverseTransformPoint(laneTarget);
            float distance = localTarget.magnitude;
            if (distance <= reachDistance)
            {
                targetIndex++;
                if (!TrySelectWaypoint())
                {
                    vehicle.ClearInputs();
                    enabled = false;
                    return;
                }
                laneTarget = waypoints[targetIndex].position + transform.right * currentLaneOffset;
                localTarget = transform.InverseTransformPoint(laneTarget);
            }

            float angle = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angle / 55f * steeringSensitivity, -1f, 1f);
            // Scale corner speed continuously with turn severity instead of
            // waiting for one fixed steering-angle threshold before braking.
            float cornerSeverity = Mathf.Clamp01(Mathf.Abs(angle) / fullCornerAngle);
            float racePaceMultiplier = GetRacePaceMultiplier();
            float effectiveCruiseThrottle = Mathf.Clamp01(cruiseThrottle * racePaceMultiplier);
            float cornerThrottleTarget = Mathf.Lerp(effectiveCruiseThrottle, cornerThrottle, cornerSeverity);
            float brake = cornerSeverity > 0.55f
                ? cornerBrake * Mathf.InverseLerp(0.55f, 1f, cornerSeverity) : 0f;
            vehicle.SetSteering(steer);
            vehicle.SetThrottle(cornerThrottleTarget);
            vehicle.SetBrake(brake);
        }

        private void UpdateRouteIndicator()
        {
            if (routeLighting == null || waypoints == null || waypoints.Length < 2) return;
            if (indicatorWaypointIndex == targetIndex) return;
            int nextIndex = targetIndex + 1;
            if (nextIndex >= waypoints.Length)
            {
                if (!loopPath) { routeLighting.SetAIIndicator(0); indicatorWaypointIndex = targetIndex; return; }
                nextIndex = 0;
            }
            Transform current = waypoints[targetIndex];
            Transform next = waypoints[nextIndex];
            if (current == null || next == null) return;
            Vector3 incoming;
            if (targetIndex > 0 && waypoints[targetIndex - 1] != null)
                incoming = Vector3.ProjectOnPlane(current.position - waypoints[targetIndex - 1].position, Vector3.up);
            else if (loopPath && waypoints[waypoints.Length - 1] != null)
                incoming = Vector3.ProjectOnPlane(current.position - waypoints[waypoints.Length - 1].position, Vector3.up);
            else
                incoming = Vector3.ProjectOnPlane(current.position - transform.position, Vector3.up);
            Vector3 outgoing = Vector3.ProjectOnPlane(next.position - current.position, Vector3.up);
            if (incoming.sqrMagnitude < 0.25f || outgoing.sqrMagnitude < 0.25f) return;
            float turnAngle = Vector3.SignedAngle(incoming, outgoing, Vector3.up);
            float speedMps = Mathf.Max(0f, vehicle != null ? vehicle.SpeedKph : 0f) / 3.6f;
            float signalDistance = Mathf.Max(28f, speedMps * 3.5f);
            float distanceToJunction = Vector3.ProjectOnPlane(current.position - transform.position, Vector3.up).magnitude;
            if (distanceToJunction > signalDistance) return;
            int direction = Mathf.Abs(turnAngle) < 24f ? 0 : (turnAngle > 0f ? 1 : -1);
            routeLighting.SetAIIndicator(direction);
            indicatorWaypointIndex = targetIndex;
        }

        private bool TrySelectWaypoint()
        {
            if (waypoints == null || waypoints.Length == 0) return false;
            int candidate = Mathf.Max(0, targetIndex);
            for (int checkedCount = 0; checkedCount < waypoints.Length; checkedCount++)
            {
                if (candidate >= waypoints.Length)
                {
                    if (!loopPath) return false;
                    candidate = 0;
                }
                if (waypoints[candidate] != null)
                {
                    targetIndex = candidate;
                    return true;
                }
                candidate++;
            }
            return false;
        }

        private void ScanForward(out TrafficSignalController nearestSignal, out float obstacleDistance,
            out float avoidanceSteer, out bool pedestrianAhead)
        {
            Vector3 origin = transform.position + Vector3.up * 0.55f + transform.forward * 1.1f;
            float speedMetersPerSecond = Mathf.Max(0f, vehicle != null ? vehicle.SpeedKph : 0f) / 3.6f;
            float forwardDetectionDistance = Mathf.Min(200f, Mathf.Max(obstacleDetectionDistance,
                (speedMetersPerSecond * obstacleReactionSeconds + obstacleStoppingMargin) *
                GetRaceAwarenessMultiplier()));
            int hitCount = Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, transform.forward,
                obstacleHits, forwardDetectionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // A saturated fixed buffer means the lane is too crowded to classify
            // every hit safely. Fail closed with a hard stop instead of allocating
            // a SphereCastAll array on the physics thread.
            nearestSignal = null;
            pedestrianAhead = hitCount >= obstacleHits.Length;
            avoidanceSteer = 0f;
            if (pedestrianAhead)
            {
                obstacleDistance = 0f;
                return;
            }
            RaycastHit[] hits = obstacleHits;
            float nearestSignalDistance = float.PositiveInfinity;
            RaycastHit nearestObstacle = new RaycastHit();
            obstacleDistance = float.PositiveInfinity;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform) ||
                    transform.IsChildOf(hitCollider.transform)) continue;

                TrafficSignalController signal = hitCollider.GetComponentInParent<TrafficSignalController>();
                if (signal != null)
                {
                    if (hits[i].distance < nearestSignalDistance)
                    {
                        nearestSignal = signal;
                        nearestSignalDistance = hits[i].distance;
                    }
                    continue;
                }

                // A pedestrian in the projected vehicle path is a hard-stop
                // hazard, never an obstacle to overtake or steer around.
                if (hitCollider.GetComponentInParent<PedestrianWalker>() != null)
                {
                    pedestrianAhead = true;
                    obstacleDistance = Mathf.Min(obstacleDistance, hits[i].distance);
                    continue;
                }

                if (hits[i].distance < obstacleDistance)
                {
                    nearestObstacle = hits[i];
                    obstacleDistance = hits[i].distance;
                }
            }

            if (float.IsPositiveInfinity(obstacleDistance))
            {
                obstacleDistance = -1f;
                avoidanceSteer = 0f;
                return;
            }

            Vector3 localHit = transform.InverseTransformPoint(nearestObstacle.point);
            float preferredSide = Mathf.Abs(localHit.x) > 0.15f
                ? -Mathf.Sign(localHit.x)
                : -Mathf.Sign(transform.InverseTransformDirection(nearestObstacle.normal).x);
            if (Mathf.Approximately(preferredSide, 0f)) preferredSide = 1f;

            float leftClearance = GetSideClearance(origin, -transform.right);
            float rightClearance = GetSideClearance(origin, transform.right);
            // A side can be empty at the car's flank but occupied just ahead.
            // Check the forward-diagonal entry corridor before committing to either lane.
            Vector3 leftMergeDirection = (transform.forward - transform.right).normalized;
            Vector3 rightMergeDirection = (transform.forward + transform.right).normalized;
            float leftForwardClearance = GetSideClearance(origin, leftMergeDirection);
            float rightForwardClearance = GetSideClearance(origin, rightMergeDirection);
            float speedMetersPerSecond = Mathf.Max(0f, vehicle != null ? vehicle.SpeedKph : 0f) / 3.6f;
            float minimumLaneClearance = obstacleDetectionRadius * 2f + 0.5f +
                speedMetersPerSecond * laneClearanceLookaheadSeconds;
            // Do not steer into a lane when its flank or forward entry corridor is blocked.
            bool leftLaneSafe = leftClearance >= minimumLaneClearance &&
                leftForwardClearance >= minimumLaneClearance;
            bool rightLaneSafe = rightClearance >= minimumLaneClearance &&
                rightForwardClearance >= minimumLaneClearance;
            if (!leftLaneSafe && !rightLaneSafe)
                avoidanceSteer = 0f;
            else if (leftLaneSafe && !rightLaneSafe)
                avoidanceSteer = -1f;
            else if (rightLaneSafe && !leftLaneSafe)
                avoidanceSteer = 1f;
            else
            {
                // Compare the weakest part of each merge corridor, not just the flank;
                // a wide side gap is not useful if the diagonal entry path is tighter.
                float leftLaneScore = Mathf.Min(leftClearance, leftForwardClearance);
                float rightLaneScore = Mathf.Min(rightClearance, rightForwardClearance);
                avoidanceSteer = leftLaneScore > rightLaneScore + 0.25f ? -1f
                    : rightLaneScore > leftLaneScore + 0.25f ? 1f : GetRacePassingSide(preferredSide);
            }
        }

        private float GetRaceAwarenessMultiplier()
        {
            if (raceSession == null) return 1f;
            // Harder race rivals scan and react earlier; ambient traffic keeps
            // the original reaction distance and timing.
            return Mathf.Lerp(0.9f, 1.15f,
                Mathf.InverseLerp(0.75f, 1.25f, raceDifficultyMultiplier));
        }

        private float GetRacePassingSide(float fallbackSide)
        {
            if (raceSession == null) return fallbackSide;
            int racePosition = raceSession.GetRacePosition(transform);
            if (racePosition <= 0) return fallbackSide;
            // Alternate tie-break passing sides by race position so a pack of
            // rivals does not all choose the same side when both gaps are equal.
            return racePosition % 2 == 0 ? 1f : -1f;
        }

        private bool IsRearPathClear()
        {
            Vector3 origin = transform.position + Vector3.up * 0.55f - transform.forward * 0.8f;
            int hitCount = Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, -transform.forward,
                sideHits, reverseSafetyDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // Unknown rear occupancy is unsafe: do not allocate an unbounded
            // result array or begin reverse recovery when the fixed buffer fills.
            if (hitCount >= sideHits.Length) return false;
            RaycastHit[] hits = sideHits;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform) ||
                    transform.IsChildOf(hitCollider.transform) ||
                    hitCollider.GetComponentInParent<TrafficSignalController>() != null)
                    continue;
                return false;
            }
            return true;
        }

        private float GetSideClearance(Vector3 origin, Vector3 direction)
        {
            float maxDistance = obstacleDetectionDistance * 0.55f;
            int hitCount = Physics.SphereCastNonAlloc(origin, obstacleDetectionRadius, direction,
                sideHits, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            // A saturated side buffer cannot establish a safe merge corridor.
            // Return zero clearance so lane-change logic refuses the manoeuvre.
            if (hitCount >= sideHits.Length) return 0f;
            RaycastHit[] hits = sideHits;
            float nearest = maxDistance;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform) ||
                    transform.IsChildOf(hitCollider.transform) ||
                    hitCollider.GetComponentInParent<TrafficSignalController>() != null)
                    continue;
                if (hits[i].distance < nearest) nearest = hits[i].distance;
            }
            return nearest;
        }

        private void OnEnable()
        {
            stuckTimer = 0f;
            reverseRecoveryTimer = 0f;
            currentLaneOffset = 0f;
            targetLaneOffset = 0f;
            laneChangeCooldownTimer = 0f;
            laneReturnHoldTimer = 0f;
            lastPosition = transform.position;
            junctionAllowed = true;
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (vehicle != null) vehicle.ClearInputs();
        }


        public void ResetForRace()
        {
            targetIndex = 0;
            indicatorWaypointIndex = -1;
            if (routeLighting != null) routeLighting.SetAIIndicator(0);
            stuckTimer = 0f;
            reverseRecoveryTimer = 0f;
            currentLaneOffset = 0f;
            targetLaneOffset = 0f;
            laneChangeCooldownTimer = 0f;
            laneReturnHoldTimer = 0f;
            junctionAllowed = true;
            lastPosition = spawnPosition;
            Rigidbody body = GetComponent<Rigidbody>();
            if (body != null)
            {
                // Reset the physics pose as well as velocity so pooled AI cars do
                // not retain a stale Rigidbody position for the next simulation step.
                body.position = spawnPosition;
                body.rotation = spawnRotation;
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            else
            {
                transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            }
            if (vehicle != null) vehicle.ClearInputs();
        }

        public void SetRaceSession(RaceSessionManager session)
        {
            raceSession = session;
        }

        public void SetRaceDifficulty(float multiplier)
        {
            raceDifficultyMultiplier = SafeFinite(multiplier, 1f, 0.75f, 1.25f);
        }

        private float GetRacePaceMultiplier()
        {
            float catchUpMultiplier = 1f;
            if (raceSession != null && raceCatchUpPerPosition > 0f)
            {
                int position = raceSession.GetRacePosition(transform);
                int fieldSize = raceSession.CompetitorCount;
                if (position > 0 && fieldSize > 1)
                {
                    int placesBehindLeader = Mathf.Clamp(position - 1, 0, fieldSize - 1);
                    catchUpMultiplier += Mathf.Min(0.12f, placesBehindLeader * raceCatchUpPerPosition);
                }
            }
            return Mathf.Clamp(raceDifficultyMultiplier * catchUpMultiplier, 0.75f, 1.35f);
        }

        private void OnDisable()
        {
            junctionAllowed = true;
            if (vehicle != null) vehicle.ClearInputs();
            stuckTimer = 0f;
            reverseRecoveryTimer = 0f;
        }

        public void Configure(Transform[] route, bool shouldLoop = true)
        {
            junctionAllowed = true;
            waypoints = route;
            loopPath = shouldLoop;
            indicatorWaypointIndex = -1;
            if (routeLighting == null) routeLighting = GetComponent<VehicleLightingController>();
            if (routeLighting != null) routeLighting.SetAIIndicator(0);
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            ResetForRace();
        }
    }
}