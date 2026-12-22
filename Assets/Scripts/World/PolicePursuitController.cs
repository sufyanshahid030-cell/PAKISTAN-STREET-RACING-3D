using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Checkpoint evasion escalates into a police vehicle pursuit and station arrest.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PolicePursuitController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float pursuitSpeed = 24f;
        [SerializeField, Min(1f)] private float catchDistance = 5f;
        [SerializeField, Min(1f)] private float trafficStopDistance = 5f;
        [SerializeField, Min(0.2f)] private float trafficDetectionRadius = 1.25f;
        private readonly RaycastHit[] trafficHits = new RaycastHit[16];
        [SerializeField, Min(0.5f)] private float roadRouteRefreshSeconds = 2f;
        [SerializeField, Min(1f)] private float roadWaypointReachRadius = 5f;
        private AmbulanceRoadLink[] roadLinks;
        private readonly List<Vector3> pursuitRoadPath = new List<Vector3>();
        private int pursuitPathIndex;
        private float routeRefreshTimer;
        [SerializeField, Min(0.1f)] private float arrestDelay = 1.5f;
        [SerializeField, Min(1f)] private float stationEscortSpeed = 18f;
        private bool escortingToStation;
        private bool evasionFinePaid;
        [SerializeField, Min(1)] private int evasionFine = 5000;
        private PlayerProgression progression;
        private ArcadeVehicleController target;
        private Transform stationArrival;
        private Transform cruiser;
        private AudioSource siren;
        private Light redBeacon;
        private Light blueBeacon;
        private Renderer redBeaconRenderer;
        private Renderer blueBeaconRenderer;
        private float arrestTimer;
        private bool active;
        private bool arrested;
        public string Status { get; private set; } = "Police checkpoint: stop for inspection";
        public bool IsPursuing => active && !arrested;
        public bool IsReadyForStationRelease => arrested && !active && !escortingToStation && target != null;
        public bool IsAssignedToStation(Transform arrival) => arrival != null && stationArrival == arrival;

        public void Configure(Transform policeStationArrival) { stationArrival = policeStationArrival; }

        public void StartPursuit(ArcadeVehicleController vehicle)
        {
            if (vehicle == null || active || arrested) return;
            target = vehicle;
            progression = FindObjectOfType<PlayerProgression>();
            active = true;
            Status = "POLICE PURSUIT! Siren on - pull over!";
            ResolveRoadNetwork();
            SpawnCruiser();
            TryBuildRoadPursuitPath();
        }

        private void SpawnCruiser()
        {
            if (target == null) return;
            GameObject root = new GameObject("Punjab Police Pursuit Cruiser");
            cruiser = root.transform;
            cruiser.position = target.transform.position - target.transform.forward * 13f + target.transform.right * 2.5f;
            cruiser.rotation = target.transform.rotation;
            CreateCruiserPart("Police Cruiser Body", new Vector3(0f, 0.85f, 0f), new Vector3(2f, 1.05f, 4.3f), new Color(0.035f, 0.12f, 0.34f));
            CreateCruiserPart("Police Cruiser Cabin", new Vector3(0f, 1.55f, -0.25f), new Vector3(1.72f, 0.72f, 2.2f), new Color(0.12f, 0.22f, 0.34f));
            CreateCruiserPart("Police White Door Stripe", new Vector3(0f, 0.95f, -0.25f), new Vector3(2.02f, 0.28f, 2.7f), Color.white);
            CreateCruiserPart("POLICE Roof Bar", new Vector3(0f, 2.02f, 0.1f), new Vector3(1.25f, 0.12f, 0.3f), Color.black);
            redBeacon = CreateCruiserBeacon("Police Red Beacon", new Vector3(-0.38f, 2.13f, 0.1f), Color.red);
            blueBeacon = CreateCruiserBeacon("Police Blue Beacon", new Vector3(0.38f, 2.13f, 0.1f), new Color(0.05f, 0.2f, 1f));
            CreateCruiserWheel(-0.95f, 0.42f, 1.35f);
            CreateCruiserWheel(0.95f, 0.42f, 1.35f);
            CreateCruiserWheel(-0.95f, 0.42f, -1.35f);
            CreateCruiserWheel(0.95f, 0.42f, -1.35f);
            siren = root.AddComponent<AudioSource>();
            siren.clip = CreatePoliceSirenClip();
            siren.loop = true;
            siren.volume = 0.38f;
            siren.spatialBlend = 1f;
            siren.rolloffMode = AudioRolloffMode.Linear;
            siren.minDistance = 8f;
            siren.maxDistance = 120f;
            siren.dopplerLevel = 0.12f;
            siren.Play();
        }

        private void CreateCruiserPart(string label, Vector3 localPosition, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(cruiser, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }

        private Light CreateCruiserBeacon(string label, Vector3 localPosition, Color color)
        {
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beacon.name = label;
            beacon.transform.SetParent(cruiser, false);
            beacon.transform.localPosition = localPosition;
            beacon.transform.localScale = new Vector3(0.42f, 0.16f, 0.28f);
            Collider collider = beacon.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = beacon.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
                if (label.Contains("Red")) redBeaconRenderer = renderer;
                else if (label.Contains("Blue")) blueBeaconRenderer = renderer;
            }
            Light light = beacon.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = 2.6f;
            light.range = 13f;
            return light;
        }

        private void CreateCruiserWheel(float x, float y, float z)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Police Cruiser Tyre";
            wheel.transform.SetParent(cruiser, false);
            wheel.transform.localPosition = new Vector3(x, y, z);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.5f, 0.17f, 0.5f);
            Collider collider = wheel.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = wheel.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.025f, 0.025f, 0.03f);
        }

        private static AudioClip CreatePoliceSirenClip()
        {
            const int rate = 22050;
            const int count = rate * 2;
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float sweep = 0.5f + 0.5f * Mathf.Sin(t * Mathf.PI * 1.3f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(760f, 1180f, sweep) * t) * 0.2f;
            }
            AudioClip clip = AudioClip.Create("PSR Punjab Police Siren", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            UpdateEmergencyLights();
            if (arrested && escortingToStation) { UpdateStationEscort(); return; }
            if (!active || arrested) return;
            if (target == null || cruiser == null)
            {
                CleanupCruiser();
                active = false;
                Status = "Police pursuit ended - vehicle unavailable";
                return;
            }
            routeRefreshTimer += Time.deltaTime;
            if (routeRefreshTimer >= roadRouteRefreshSeconds)
            {
                routeRefreshTimer = 0f;
                TryBuildRoadPursuitPath();
            }
            Vector3 destination = target.transform.position - target.transform.forward * 3.2f;
            if (pursuitRoadPath.Count > 0 && pursuitPathIndex < pursuitRoadPath.Count)
                destination = pursuitRoadPath[pursuitPathIndex];
            destination.y = cruiser.position.y;
            Vector3 delta = destination - cruiser.position;
            if (delta.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
                cruiser.rotation = Quaternion.Slerp(cruiser.rotation, look, Time.deltaTime * 3.5f);
                if (HasTrafficVehicleAhead(delta))
                {
                    Status = "Police cruiser slowing for traffic";
                }
                else
                {
                    float targetSpeed = target.SpeedKph / 3.6f;
                    float effectiveSpeed = Mathf.Max(pursuitSpeed, targetSpeed * 1.35f);
                    cruiser.position = Vector3.MoveTowards(cruiser.position, destination, effectiveSpeed * Time.deltaTime);
                    if (pursuitRoadPath.Count > 0 &&
                        Vector3.Distance(cruiser.position, destination) <= roadWaypointReachRadius)
                        pursuitPathIndex++;
                }
            }
            if (Vector3.Distance(cruiser.position, target.transform.position) <= catchDistance)
            {
                target.SetTrafficStop(true);
                arrestTimer += Time.deltaTime;
                Status = "Police ne car rok li - arrest in progress";
                if (arrestTimer >= arrestDelay) ArrestAtStation();
            }
        }


        private void ResolveRoadNetwork()
        {
            AmbulanceRoadNetwork[] networks = FindObjectsOfType<AmbulanceRoadNetwork>();
            for (int i = 0; i < networks.Length; i++)
            {
                if (networks[i] == null || networks[i].Links == null || networks[i].Links.Length == 0) continue;
                roadLinks = networks[i].Links;
                return;
            }
        }

        private bool TryBuildRoadPursuitPath()
        {
            if (target == null) return false;
            return TryBuildRoadPath(target.transform.position);
        }

        private bool TryBuildRoadPath(Vector3 destinationPosition)
        {
            pursuitRoadPath.Clear();
            pursuitPathIndex = 0;
            if (cruiser == null) return false;
            if (roadLinks == null || roadLinks.Length == 0) ResolveRoadNetwork();
            if (roadLinks == null || roadLinks.Length == 0 || roadLinks.Length > 4096) return false;

            List<Transform> nodes = new List<Transform>();
            List<List<int>> neighbours = new List<List<int>>();
            List<List<float>> costs = new List<List<float>>();
            for (int i = 0; i < roadLinks.Length; i++)
            {
                Transform a = roadLinks[i].pointA;
                Transform b = roadLinks[i].pointB;
                if (a == null || b == null || a == b) continue;
                int ai = GetRoadNode(a, nodes, neighbours, costs);
                int bi = GetRoadNode(b, nodes, neighbours, costs);
                float length = Vector3.Distance(a.position, b.position);
                if (length <= 0.1f) continue;
                AddRoadEdge(ai, bi, length, neighbours, costs);
                AddRoadEdge(bi, ai, length, neighbours, costs);
            }
            if (nodes.Count < 2) return false;
            int start = NearestRoadNode(cruiser.position, nodes);
            int finish = NearestRoadNode(destinationPosition, nodes);
            if (start < 0 || finish < 0 || start == finish ||
                (nodes[start].position - cruiser.position).sqrMagnitude > 45f * 45f ||
                (nodes[finish].position - destinationPosition).sqrMagnitude > 45f * 45f)
                return false;

            float[] distance = new float[nodes.Count];
            int[] previous = new int[nodes.Count];
            bool[] visited = new bool[nodes.Count];
            for (int i = 0; i < nodes.Count; i++) { distance[i] = float.MaxValue; previous[i] = -1; }
            distance[start] = 0f;
            for (int pass = 0; pass < nodes.Count; pass++)
            {
                int current = -1;
                float best = float.MaxValue;
                for (int i = 0; i < nodes.Count; i++)
                    if (!visited[i] && distance[i] < best) { current = i; best = distance[i]; }
                if (current < 0 || current == finish) break;
                visited[current] = true;
                for (int e = 0; e < neighbours[current].Count; e++)
                {
                    int next = neighbours[current][e];
                    float candidate = distance[current] + costs[current][e];
                    if (!visited[next] && candidate < distance[next])
                    {
                        distance[next] = candidate;
                        previous[next] = current;
                    }
                }
            }
            if (distance[finish] == float.MaxValue) return false;
            List<int> reverse = new List<int>();
            int cursor = finish;
            while (cursor >= 0 && reverse.Count <= nodes.Count)
            {
                reverse.Add(cursor);
                if (cursor == start) break;
                cursor = previous[cursor];
            }
            if (reverse.Count == 0 || reverse[reverse.Count - 1] != start) return false;
            pursuitRoadPath.Add(cruiser.position);
            for (int i = reverse.Count - 1; i >= 0; i--)
                pursuitRoadPath.Add(nodes[reverse[i]].position);
            pursuitRoadPath.Add(destinationPosition);
            pursuitPathIndex = pursuitRoadPath.Count > 1 ? 1 : 0;
            return true;
        }

        private static int GetRoadNode(Transform point, List<Transform> nodes,
            List<List<int>> neighbours, List<List<float>> costs)
        {
            int index = nodes.IndexOf(point);
            if (index >= 0) return index;
            nodes.Add(point);
            neighbours.Add(new List<int>());
            costs.Add(new List<float>());
            return nodes.Count - 1;
        }

        private static void AddRoadEdge(int from, int to, float cost,
            List<List<int>> neighbours, List<List<float>> costs)
        {
            int index = neighbours[from].IndexOf(to);
            if (index >= 0) { if (cost < costs[from][index]) costs[from][index] = cost; return; }
            neighbours[from].Add(to);
            costs[from].Add(cost);
        }

        private static int NearestRoadNode(Vector3 position, List<Transform> nodes)
        {
            int nearest = -1;
            float best = float.MaxValue;
            for (int i = 0; i < nodes.Count; i++)
            {
                float d = (nodes[i].position - position).sqrMagnitude;
                if (d < best) { best = d; nearest = i; }
            }
            return nearest;
        }

        private bool HasTrafficVehicleAhead(Vector3 direction)
        {
            if (cruiser == null || direction.sqrMagnitude < 0.04f) return false;
            Vector3 origin = cruiser.position + Vector3.up * 0.8f;
            int count = Physics.SphereCastNonAlloc(origin, trafficDetectionRadius,
                direction.normalized, trafficHits, Mathf.Min(direction.magnitude, 18f),
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = trafficHits[i].collider;
                if (hit == null) continue;
                ArcadeVehicleController other = hit.GetComponentInParent<ArcadeVehicleController>();
                if (other != null && other != target)
                    return trafficHits[i].distance < trafficStopDistance + 4f;
            }
            return false;
        }

        private void UpdateEmergencyLights()
        {
            bool redOn = Mathf.Sin(Time.time * 18f) > 0f;
            if (redBeacon != null) redBeacon.enabled = redOn;
            if (blueBeacon != null) blueBeacon.enabled = !redOn;
            if (redBeaconRenderer != null) redBeaconRenderer.enabled = redOn;
            if (blueBeaconRenderer != null) blueBeaconRenderer.enabled = !redOn;
        }

        private void CleanupCruiser()
        {
            if (siren != null)
            {
                siren.Stop();
                AudioClip generated = siren.clip;
                siren.clip = null;
                if (generated != null) Destroy(generated);
                siren = null;
            }
            if (cruiser != null)
            {
                Destroy(cruiser.gameObject);
                cruiser = null;
            }
            pursuitRoadPath.Clear();
            pursuitPathIndex = 0;
        }

        private void ArrestAtStation()
        {
            if (target == null) { CleanupCruiser(); active = false; arrested = true; escortingToStation = false; return; }
            arrested = true;
            active = false;
            arrestTimer = 0f;
            target.SetTrafficStop(true);
            evasionFinePaid = progression != null && progression.TrySpendCash(evasionFine);
            Transform destination = stationArrival != null ? stationArrival : transform;
            escortingToStation = cruiser != null;
            if (escortingToStation)
            {
                TryBuildRoadPath(destination.position);
                Status = "ARRESTED - police escort is taking your vehicle to the station";
                return;
            }
            CompleteStationArrival(destination);
        }

        private void UpdateStationEscort()
        {
            if (target == null || cruiser == null)
            {
                escortingToStation = false;
                CompleteStationArrival(stationArrival != null ? stationArrival : transform);
                return;
            }
            Transform destination = stationArrival != null ? stationArrival : transform;
            Vector3 waypoint = destination.position;
            if (pursuitRoadPath.Count > 0 && pursuitPathIndex < pursuitRoadPath.Count)
                waypoint = pursuitRoadPath[pursuitPathIndex];
            waypoint.y = cruiser.position.y;
            Vector3 delta = waypoint - cruiser.position;
            if (delta.sqrMagnitude > 0.01f)
            {
                cruiser.rotation = Quaternion.Slerp(cruiser.rotation,
                    Quaternion.LookRotation(delta.normalized, Vector3.up), Time.deltaTime * 3f);
                if (!HasTrafficVehicleAhead(delta))
                    cruiser.position = Vector3.MoveTowards(cruiser.position, waypoint, stationEscortSpeed * Time.deltaTime);
                if (Vector3.Distance(cruiser.position, waypoint) <= roadWaypointReachRadius)
                    pursuitPathIndex++;
            }
            Vector3 escortedPosition = cruiser.position - cruiser.forward * 6f;
            escortedPosition.y = target.transform.position.y;
            Rigidbody body = target.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.MovePosition(escortedPosition);
                body.MoveRotation(cruiser.rotation);
            }
            else target.transform.SetPositionAndRotation(escortedPosition, cruiser.rotation);

            if (Vector3.Distance(cruiser.position, destination.position) <= 7f ||
                (pursuitRoadPath.Count > 0 && pursuitPathIndex >= pursuitRoadPath.Count))
                CompleteStationArrival(destination);
        }

        private void CompleteStationArrival(Transform destination)
        {
            if (target != null)
            {
                Rigidbody body = target.GetComponent<Rigidbody>();
                Vector3 arrival = destination.position + destination.forward * 5f + Vector3.up * 0.8f;
                if (body != null)
                {
                    body.velocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                    body.position = arrival;
                    body.rotation = destination.rotation;
                }
                else target.transform.SetPositionAndRotation(arrival, destination.rotation);
            }
            escortingToStation = false;
            Status = evasionFinePaid
                ? "ARRESTED - Rs " + evasionFine + " evasion fine paid. Police escort reached station."
                : "ARRESTED - Rs " + evasionFine + " fine outstanding. Pay at station before release.";

            // On arrival, move the player out of the stopped vehicle so the station
            // interaction represents custody on foot rather than a driver trapped in the car.
            if (target != null)
            {
                PlayerVehicleExitController exitController =
                    target.GetComponent<PlayerVehicleExitController>();
                if (exitController != null)
                {
                    exitController.SetPoliceCustodyLock(true);
                    exitController.ExitVehicle();
                }
            }

            PoliceStationFacility facility = destination.GetComponentInParent<PoliceStationFacility>();
            if (facility != null) facility.RegisterArrest(this);
            CleanupCruiser();
        }

        private void OnDestroy()
        {
            CleanupCruiser();
        }

        public bool ReleaseAtStation()
        {
            if (!arrested || target == null) return false;
            if (escortingToStation)
            {
                Status = "Station release unavailable - police escort has not arrived yet.";
                return false;
            }
            if (!evasionFinePaid)
            {
                if (progression == null || !progression.TrySpendCash(evasionFine))
                {
                    Status = "Station release denied - outstanding fine Rs " + evasionFine + " must be paid.";
                    return false;
                }
                evasionFinePaid = true;
            }
            PlayerVehicleExitController exitController = target.GetComponent<PlayerVehicleExitController>();
            if (exitController != null) exitController.SetPoliceCustodyLock(false);
            target.SetTrafficStop(false);
            target = null;
            progression = null;
            arrested = false;
            arrestTimer = 0f;
            Status = "Police station se release - drive safe";
            return true;
        }
    }
}
