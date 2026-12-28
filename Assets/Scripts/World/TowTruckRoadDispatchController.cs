using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Moves a parked tow truck to a stranded vehicle only over an authored connected road graph.</summary>
    [DisallowMultipleComponent]
    public sealed class TowTruckRoadDispatchController : MonoBehaviour
    {
        [SerializeField, Min(2f)] private float dispatchSpeed = 11f;
        [SerializeField, Min(1f)] private float waypointRadius = 3f;
        [SerializeField, Min(0.5f)] private float trafficStopDistance = 4f;
        [SerializeField, Min(0.2f)] private float trafficProbeRadius = 1.2f;
        [SerializeField, Min(0.5f)] private float signalStopDistance = 3.5f;
        [SerializeField, Min(0.2f)] private float signalProbeRadius = 1.1f;
        private readonly List<Vector3> route = new List<Vector3>();
        private readonly RaycastHit[] hits = new RaycastHit[20];
        private int routeIndex;
        private bool active;
        private bool returning;
        private bool waitingForWinch;
        private bool waitingForUnload;
        private bool waitingForReturnRoute;
        private bool completed;
        private bool failed;
        private float nextReturnRouteRetry;
        private int outboundWaypointCount;
        private Vector3 bayPosition;
        private Quaternion bayRotation;
        private Transform target;
        private TowTruckWinchController winch;
                private string status = "Tow truck parked at recovery bay";

        public bool IsDispatching => active;
        public bool IsComplete => completed;
        public bool HasFailed => failed;
        public string Status => status;
        public float Progress01
        {
            get
            {
                if (completed) return 1f;
                if (failed) return 0f;
                if (waitingForUnload) return 0.96f;
                if (returning) return 0.45f + 0.45f * RouteFraction();
                if (waitingForWinch || waitingForReturnRoute) return 0.38f;
                return 0.35f * RouteFraction();
            }
        }

        private float RouteFraction()
        {
            if (route.Count < 2) return 0f;
            return Mathf.Clamp01((float)routeIndex / Mathf.Max(1, route.Count - 1));
        }

        private void Awake()
        {
            winch = GetComponent<TowTruckWinchController>();
        }

        public bool CanDispatchTo(Transform disabledVehicle)
        {
            if (active || disabledVehicle == null || winch == null || !winch.CanAcceptVehicle) return false;
            AmbulanceRoadLink[] links = ResolveRoadLinks();
            float length;
            return TowTruckRoadRoutePlanner.TryBuildPath(links, transform.position,
                disabledVehicle.position, route, out length) && route.Count >= 2;
        }

        public bool BeginDispatch(Transform disabledVehicle)
        {
            if (!CanDispatchTo(disabledVehicle)) return false;
            AmbulanceRoadLink[] links = ResolveRoadLinks();
            float length;
            if (!TowTruckRoadRoutePlanner.TryBuildPath(links, transform.position,
                disabledVehicle.position, route, out length) || route.Count < 2) return false;
            target = disabledVehicle;
            bayPosition = transform.position;
            bayRotation = transform.rotation;
            routeIndex = 1;
            outboundWaypointCount = route.Count;
            returning = false;
            waitingForReturnRoute = false;
            completed = false;
            failed = false;
            active = true;
            status = "Tow truck driving to breakdown over connected roads";
            return true;
        }

        private AmbulanceRoadLink[] ResolveRoadLinks()
        {
            AmbulanceRoadNetwork[] networks = FindObjectsOfType<AmbulanceRoadNetwork>();
            for (int i = 0; i < networks.Length; i++)
            {
                AmbulanceRoadNetwork network = networks[i];
                if (network == null || !network.isActiveAndEnabled || network.Links == null ||
                    network.Links.Length == 0) continue;
                string validation;
                if (!network.ValidateGraph(out validation))
                {
                    Debug.LogError("Tow routing disabled: " + validation, network);
                    continue;
                }
                return network.Links;
            }
            return null;
        }

        private void Update()
        {
            if (!active) return;
            if (!returning && target == null)
            {
                Abort("Tow dispatch cancelled - breakdown vehicle unavailable");
                return;
            }
            if (waitingForReturnRoute)
            {
                if (Time.time < nextReturnRouteRetry) return;
                nextReturnRouteRetry = Time.time + 2f;
                route.Clear();
                float retryLength;
                if (!TowTruckRoadRoutePlanner.TryBuildPath(ResolveRoadLinks(), transform.position,
                    bayPosition, route, out retryLength) || route.Count < 2)
                {
                    status = "Vehicle secured - waiting for connected return road";
                    return;
                }
                waitingForReturnRoute = false;
                returning = true;
                routeIndex = 1;
                status = "Vehicle secured - tow truck returning to recovery bay";
            }
            if (waitingForWinch)
            {
                if (winch != null && winch.IsBusy) return;
                if (winch == null || !winch.HasSecuredVehicle)
                {
                    Abort("Tow loading failed - vehicle not secured");
                    return;
                }
                waitingForWinch = false;
                returning = true;
                route.Clear();
                float returnLength;
                if (!TowTruckRoadRoutePlanner.TryBuildPath(ResolveRoadLinks(), transform.position,
                    bayPosition, route, out returnLength) || route.Count < 2)
                {
                    waitingForReturnRoute = true;
                    nextReturnRouteRetry = Time.time + 2f;
                    status = "Vehicle secured - waiting for connected return road";
                    return;
                }
                routeIndex = 1;
            }
            if (waitingForUnload)
            {
                if (winch != null && winch.IsBusy) return;
                if (winch != null && winch.HasSecuredVehicle) return;
                waitingForUnload = false;
                active = false;
                returning = false;
                status = "Vehicle delivered and unloaded at recovery bay";
                completed = true;
                return;
            }
            if (routeIndex >= route.Count)
            {
                if (!returning)
                {
                    status = "Tow truck arrived - winch loading vehicle";
                    if (winch == null || !winch.BeginLoadingForTransport(target))
                    {
                        Abort("Tow truck arrived but winch could not start");
                        return;
                    }
                    target = null;
                    waitingForWinch = true;
                    routeIndex = route.Count;
                }
                else
                {
                    transform.SetPositionAndRotation(bayPosition, bayRotation);
                    status = "Tow truck arrived - unloading vehicle";
                    if (winch == null || !winch.UnloadSecuredVehicle())
                    {
                        Abort("Tow truck reached bay but vehicle could not unload");
                        return;
                    }
                    waitingForUnload = true;
                    return;
                }
            }
            MoveAlongRoute();
        }

        private void MoveAlongRoute()
        {
            if (routeIndex >= route.Count) return;
            Vector3 point = route[routeIndex];
            point.y = transform.position.y;
            Vector3 direction = point - transform.position;
            if (direction.sqrMagnitude <= waypointRadius * waypointRadius)
            {
                routeIndex++;
                if (routeIndex >= route.Count) return;
                point = route[routeIndex];
                point.y = transform.position.y;
                direction = point - transform.position;
            }
            if (direction.sqrMagnitude < 0.04f) return;
            TrafficSignalController signal;
            RaycastHit signalHit;
            if (FindSignal(direction, out signal, out signalHit) && signal.RequiresStop)
            {
                float safe = Mathf.Max(0f, signalHit.distance - signalStopDistance);
                transform.position = Vector3.MoveTowards(transform.position,
                    transform.position + direction.normalized * safe, dispatchSpeed * Time.deltaTime);
                status = "Tow truck waiting at red/yellow traffic signal";
                return;
            }

            RaycastHit trafficHit;
            if (FindTraffic(direction, out trafficHit))
            {
                float safe = Mathf.Max(0f, trafficHit.distance - trafficStopDistance);
                transform.position = Vector3.MoveTowards(transform.position,
                    transform.position + direction.normalized * safe, dispatchSpeed * Time.deltaTime);
                status = "Tow truck waiting for traffic";
                return;
            }
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction.normalized, Vector3.up), Time.deltaTime * 3f);
            transform.position = Vector3.MoveTowards(transform.position, point, dispatchSpeed * Time.deltaTime);
            status = returning ? "Tow truck returning to recovery bay" : "Tow truck responding on road";
        }

        private bool FindTraffic(Vector3 direction, out RaycastHit nearest)
        {
            nearest = default(RaycastHit);
            Vector3 origin = transform.position + Vector3.up;
            float distance = Mathf.Min(direction.magnitude, Mathf.Max(8f, dispatchSpeed * 1.4f));
            int count = Physics.SphereCastNonAlloc(origin, trafficProbeRadius, direction.normalized,
                hits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float best = float.PositiveInfinity;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null || collider.transform == transform || collider.transform.IsChildOf(transform)) continue;
                // The stranded vehicle is the destination, not an obstacle. Treating its
                // own body colliders as traffic stops the tow truck just outside winch range.
                if (target != null &&
                    (collider.transform == target || collider.transform.IsChildOf(target))) continue;
                if (collider.GetComponentInParent<ArcadeVehicleController>() == null) continue;
                if (hits[i].distance >= best) continue;
                best = hits[i].distance;
                nearest = hits[i];
                found = true;
            }
            return found;
        }

        private bool FindSignal(Vector3 direction, out TrafficSignalController signal, out RaycastHit nearest)
        {
            signal = null;
            nearest = default(RaycastHit);
            Vector3 origin = transform.position + Vector3.up;
            float distance = Mathf.Min(direction.magnitude, Mathf.Max(8f, dispatchSpeed * 1.5f));
            int count = Physics.SphereCastNonAlloc(origin, signalProbeRadius, direction.normalized,
                hits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            float best = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                TrafficSignalController candidate = hits[i].collider != null
                    ? hits[i].collider.GetComponentInParent<TrafficSignalController>() : null;
                if (candidate == null || hits[i].distance >= best) continue;
                best = hits[i].distance;
                signal = candidate;
                nearest = hits[i];
            }
            return signal != null;
        }

        public void CancelDispatch(string reason = "Tow dispatch cancelled")
        {
            Abort(reason);
        }

        private void Abort(string reason)
        {
            active = false;
            returning = false;
            waitingForWinch = false;
            waitingForUnload = false;
            waitingForReturnRoute = false;
            route.Clear();
            failed = true;
            status = reason;
        }

        private void OnDisable()
        {
            if (active) Abort("Tow dispatch stopped");
        }
    }
}