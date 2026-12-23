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
        private Vector3 bayPosition;
        private Quaternion bayRotation;
        private Transform target;
        private TowTruckWinchController winch;
        private TrafficSignalController prioritySignal;
        private string status = "Tow truck parked at recovery bay";

        public bool IsDispatching => active;
        public string Status => status;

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
            returning = false;
            active = true;
            status = "Tow truck driving to breakdown over connected roads";
            return true;
        }

        private AmbulanceRoadLink[] ResolveRoadLinks()
        {
            AmbulanceRoadNetwork[] networks = FindObjectsOfType<AmbulanceRoadNetwork>();
            for (int i = 0; i < networks.Length; i++)
                if (networks[i] != null && networks[i].isActiveAndEnabled &&
                    networks[i].Links != null && networks[i].Links.Length > 0)
                    return networks[i].Links;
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
            if (routeIndex >= route.Count)
            {
                if (!returning)
                {
                    status = "Tow truck arrived - winch loading vehicle";
                    if (winch == null || !winch.BeginLoadingSequence(target))
                    {
                        Abort("Tow truck arrived but winch could not start");
                        return;
                    }
                    target = null;
                    returning = true;
                    route.Clear();
                    float length;
                    if (!TowTruckRoadRoutePlanner.TryBuildPath(ResolveRoadLinks(), transform.position,
                        bayPosition, route, out length) || route.Count < 2)
                    {
                        active = false;
                        status = "Vehicle winched at roadside; return route unavailable";
                        ReleasePriority();
                        return;
                    }
                    routeIndex = 1;
                }
                else
                {
                    active = false;
                    returning = false;
                    transform.SetPositionAndRotation(bayPosition, bayRotation);
                    status = "Tow truck returned to recovery bay";
                    ReleasePriority();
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
                if (!signal.RequestEmergencyPriority(this))
                {
                    float safe = Mathf.Max(0f, signalHit.distance - signalStopDistance);
                    transform.position = Vector3.MoveTowards(transform.position,
                        transform.position + direction.normalized * safe, dispatchSpeed * Time.deltaTime);
                    status = "Tow truck waiting at traffic signal";
                    return;
                }
                prioritySignal = signal;
            }
            else ReleasePriority();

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
                if (collider == null || collider.transform.IsChildOf(transform)) continue;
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

        private void ReleasePriority()
        {
            if (prioritySignal != null) prioritySignal.ReleaseEmergencyPriority(this);
            prioritySignal = null;
        }

        private void Abort(string reason)
        {
            active = false;
            returning = false;
            route.Clear();
            ReleasePriority();
            status = reason;
        }

        private void OnDisable()
        {
            Abort("Tow dispatch stopped");
        }
    }
}