using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    [System.Serializable]
    public struct AmbulanceRoadLink
    {
        public Transform pointA;
        public Transform pointB;
    }

    /// <summary>Emergency ambulance dispatch, pickup and transport to the nearest generated hospital.</summary>
    public sealed class AmbulanceResponseController : MonoBehaviour
    {
        private enum ResponseState { Idle, Responding, ReadyForPickup, Transporting }
        [SerializeField, Min(4f)] private float responseSpeed = 18f;
        [SerializeField] private AmbulanceRoadLink[] roadLinks;
        [SerializeField, Min(1f)] private float waypointReachRadius = 5f;
        private readonly List<Vector3> activeRoadPath = new List<Vector3>();
        private int pathIndex;
        private bool pathConfigured;
        [SerializeField, Min(0.5f)] private float signalStopDistance = 3.5f;
        [SerializeField, Min(0.1f)] private float signalDetectionRadius = 1.1f;
        [SerializeField, Min(1f)] private float trafficStopDistance = 4.5f;
        [SerializeField, Min(0.2f)] private float trafficDetectionRadius = 1.35f;
        private readonly RaycastHit[] signalHits = new RaycastHit[16];
        private bool waitingAtSignal;
        private TrafficSignalController prioritySignal;
        [SerializeField, Min(1f)] private float pickupRadius = 7f;
        [SerializeField, Min(1f)] private float hospitalArrivalRadius = 9f;
        [SerializeField, Min(30f)] private float maximumLegSeconds = 420f;
        private float legElapsed;
        private PlayerMedicalProfile patient;
        private ArcadeVehicleController vehicle;
        private HospitalFacility destination;
        private Transform ambulance;
        private AudioSource siren;
        private Light redBeacon;
        private Light blueBeacon;
        private Renderer redBeaconRenderer;
        private Renderer blueBeaconRenderer;
        private ResponseState state;
        private string status = "Emergency service ready";

        private void Awake()
        {
            patient = GetComponent<PlayerMedicalProfile>();
            vehicle = GetComponent<ArcadeVehicleController>();
            ResolveRoadNetwork();
        }

        private void ResolveRoadNetwork()
        {
            if (roadLinks != null && roadLinks.Length > 0) return;
            AmbulanceRoadNetwork[] networks = FindObjectsOfType<AmbulanceRoadNetwork>();
            for (int i = 0; i < networks.Length; i++)
            {
                AmbulanceRoadNetwork network = networks[i];
                if (network == null || !network.isActiveAndEnabled || network.Links == null ||
                    network.Links.Length == 0) continue;
                string validation;
                if (!network.ValidateGraph(out validation))
                {
                    Debug.LogError("Ambulance routing disabled: " + validation, network);
                    continue;
                }
                roadLinks = network.Links;
                return;
            }
            if (roadLinks == null || roadLinks.Length == 0)
                Debug.LogWarning("Ambulance routing unavailable: no validated connected road graph in this scene", this);
        }

        public bool IsDispatched => state != ResponseState.Idle;
        public string Status => status;

        public bool RequestAmbulance()
        {
            if (state != ResponseState.Idle || patient == null || patient.IsHospitalized || !patient.Checkup()) return false;
            HospitalFacility[] hospitals = FindObjectsOfType<HospitalFacility>();
            float bestRoadDistance = float.MaxValue;
            List<Vector3> bestRoute = new List<Vector3>();
            destination = null;

            // Choose the closest reachable hospital by actual authored road-graph length,
            // not by straight-line distance.
            for (int i = 0; i < hospitals.Length; i++)
            {
                HospitalFacility candidate = hospitals[i];
                if (candidate == null || !candidate.CanAcceptAmbulance(patient) || !BuildRoadPath(GetHospitalAccessPoint(candidate), transform.position)) continue;
                float routeDistance = MeasureActivePathDistance();
                if (routeDistance < bestRoadDistance)
                {
                    bestRoadDistance = routeDistance;
                    destination = candidate;
                    bestRoute.Clear();
                    bestRoute.AddRange(activeRoadPath);
                }
            }

            if (destination == null || bestRoute.Count < 2)
            {
                destination = null;
                pathConfigured = false;
                activeRoadPath.Clear();
                status = hospitals.Length == 0
                    ? "No hospital service found in this city"
                    : "No connected ambulance road route to a hospital";
                return false;
            }

            activeRoadPath.Clear();
            activeRoadPath.AddRange(bestRoute);
            pathIndex = 1;
            pathConfigured = true;
            SpawnAmbulance();
            if (ambulance == null)
            {
                ResetDispatch("Ambulance vehicle could not be created");
                return false;
            }
            state = ResponseState.Responding;
            legElapsed = 0f;
            status = "Ambulance dispatched - follow the siren";
            return true;
        }

        private static Vector3 GetHospitalAccessPoint(HospitalFacility hospital)
        {
            if (hospital == null) return Vector3.zero;
            Vector3 point = hospital.transform.position - hospital.transform.forward * 12f;
            point.y = 0.15f;
            return point;
        }

        private float MeasureActivePathDistance()
        {
            float distance = 0f;
            for (int i = 1; i < activeRoadPath.Count; i++)
                distance += Vector3.Distance(activeRoadPath[i - 1], activeRoadPath[i]);
            return distance;
        }

        private void SpawnAmbulance()
        {
            GameObject root = new GameObject("Pakistan Emergency Ambulance");
            ambulance = root.transform;
            Vector3 spawnPoint = activeRoadPath.Count > 0 ? activeRoadPath[0] : transform.position;
            ambulance.position = spawnPoint + Vector3.up * 0.1f;
            if (activeRoadPath.Count > 1)
                ambulance.rotation = Quaternion.LookRotation(activeRoadPath[1] - activeRoadPath[0], Vector3.up);
            else ambulance.rotation = transform.rotation;
            CreatePart("Ambulance Body", new Vector3(0f, 1.05f, 0f), new Vector3(2.05f, 1.65f, 4.8f), Color.white);
            CreatePart("Ambulance Cabin", new Vector3(0f, 2.05f, -0.65f), new Vector3(1.9f, 1.15f, 2.2f), new Color(0.78f, 0.88f, 0.92f));
            CreatePart("Red Medical Stripe", new Vector3(0f, 1.12f, -0.02f), new Vector3(2.08f, 0.28f, 4.82f), new Color(0.78f, 0.08f, 0.08f));
            CreatePart("Medical Cross Left", new Vector3(-1.04f, 1.55f, -0.45f), new Vector3(0.035f, 0.7f, 0.7f), Color.red);
            CreatePart("Medical Cross Right", new Vector3(1.04f, 1.55f, -0.45f), new Vector3(0.035f, 0.7f, 0.7f), Color.red);
            CreatePart("Front Windscreen", new Vector3(0f, 2.23f, 0.48f), new Vector3(1.55f, 0.62f, 0.055f), new Color(0.08f, 0.2f, 0.26f));
            CreatePart("Left Cabin Window", new Vector3(-0.97f, 2.12f, -0.62f), new Vector3(0.055f, 0.62f, 1.12f), new Color(0.08f, 0.2f, 0.26f));
            CreatePart("Right Cabin Window", new Vector3(0.97f, 2.12f, -0.62f), new Vector3(0.055f, 0.62f, 1.12f), new Color(0.08f, 0.2f, 0.26f));
            CreatePart("Rear Ambulance Doors", new Vector3(0f, 1.55f, -2.42f), new Vector3(1.55f, 1.25f, 0.06f), new Color(0.88f, 0.9f, 0.9f));
            CreatePart("Rear Medical Cross", new Vector3(0f, 1.62f, -2.47f), new Vector3(0.62f, 0.62f, 0.04f), Color.red);
            CreatePart("Front Grille", new Vector3(0f, 0.92f, 2.43f), new Vector3(0.88f, 0.32f, 0.06f), new Color(0.12f, 0.14f, 0.16f));
            CreatePart("Left Headlamp", new Vector3(-0.67f, 1.2f, 2.43f), new Vector3(0.34f, 0.28f, 0.08f), new Color(0.82f, 0.92f, 1f));
            CreatePart("Right Headlamp", new Vector3(0.67f, 1.2f, 2.43f), new Vector3(0.34f, 0.28f, 0.08f), new Color(0.82f, 0.92f, 1f));
            CreatePart("Roof Lightbar Base", new Vector3(0f, 2.66f, 0.18f), new Vector3(1.15f, 0.12f, 0.38f), new Color(0.06f, 0.07f, 0.08f));
            CreateAmbulanceSideLabel("Left Rescue Label", new Vector3(-1.055f, 1.55f, 0.78f), 90f);
            CreateAmbulanceSideLabel("Right Rescue Label", new Vector3(1.055f, 1.55f, 0.78f), -90f);
            redBeacon = CreateBeacon("Red Emergency Beacon", new Vector3(-0.38f, 2.72f, 0.2f), Color.red);
            blueBeacon = CreateBeacon("Blue Emergency Beacon", new Vector3(0.38f, 2.72f, 0.2f), new Color(0.05f, 0.25f, 1f));
            CreateWheel(-0.95f, 0.48f, 1.45f);
            CreateWheel(0.95f, 0.48f, 1.45f);
            CreateWheel(-0.95f, 0.48f, -1.45f);
            CreateWheel(0.95f, 0.48f, -1.45f);
            AudioSource source = root.AddComponent<AudioSource>();
            source.clip = CreateSirenClip();
            source.loop = true;
            source.volume = 0.42f;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 8f;
            source.maxDistance = 110f;
            source.dopplerLevel = 0.15f;
            source.Play();
            siren = source;
        }

        private void CreateAmbulanceSideLabel(string label, Vector3 localPosition, float yaw)
        {
            GameObject textObject = new GameObject(label);
            textObject.transform.SetParent(ambulance, false);
            textObject.transform.localPosition = localPosition;
            textObject.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            TextMesh text = textObject.AddComponent<TextMesh>();
            text.text = "EMERGENCY 1122";
            text.fontSize = 42;
            text.characterSize = 0.11f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = new Color(0.05f, 0.18f, 0.3f);
        }

        private void CreatePart(string label, Vector3 localPosition, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            part.transform.SetParent(ambulance, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }

        private Light CreateBeacon(string label, Vector3 localPosition, Color color)
        {
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beacon.name = label;
            beacon.transform.SetParent(ambulance, false);
            beacon.transform.localPosition = localPosition;
            beacon.transform.localScale = new Vector3(0.42f, 0.18f, 0.28f);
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
            light.intensity = 2.4f;
            light.range = 11f;
            return light;
        }

        private void CreateWheel(float x, float y, float z)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Ambulance Tyre";
            wheel.transform.SetParent(ambulance, false);
            wheel.transform.localPosition = new Vector3(x, y, z);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.52f, 0.18f, 0.52f);
            Collider collider = wheel.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = wheel.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.035f, 0.035f, 0.04f);
        }

        private static AudioClip CreateSirenClip()
        {
            const int rate = 22050;
            const int count = rate * 2;
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float sweep = 0.5f + 0.5f * Mathf.Sin(t * Mathf.PI);
                float frequency = Mathf.Lerp(680f, 1080f, sweep);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.18f;
            }
            AudioClip clip = AudioClip.Create("PSR Ambulance Emergency Siren", count, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            UpdateEmergencyLights();
            if (state == ResponseState.Responding && ambulance != null)
            {
                legElapsed += Time.deltaTime;
                if (legElapsed >= maximumLegSeconds)
                {
                    ResetDispatch("Ambulance response timed out - road route needs checking");
                    return;
                }
                MoveAlongRoadPath();
                if (Vector3.Distance(ambulance.position, transform.position) <= pickupRadius)
                {
                    state = ResponseState.ReadyForPickup;
                    legElapsed = 0f;
                    status = "Ambulance arrived - stop safely to board";
                }
            }
            else if (state == ResponseState.Transporting && ambulance != null && destination != null)
            {
                legElapsed += Time.deltaTime;
                if (legElapsed >= maximumLegSeconds)
                {
                    ResetDispatch("Hospital transport timed out - road route needs checking");
                    return;
                }
                MoveAlongRoadPath();
                if (pathIndex >= activeRoadPath.Count && Vector3.Distance(ambulance.position, destination.transform.position) <= hospitalArrivalRadius)
                    CompleteHospitalTransfer();
            }
        }

        private void UpdateEmergencyLights()
        {
            bool redOn = Mathf.Sin(Time.time * 18f) > 0f;
            if (redBeacon != null) redBeacon.enabled = redOn;
            if (blueBeacon != null) blueBeacon.enabled = !redOn;
            if (redBeaconRenderer != null) redBeaconRenderer.enabled = redOn;
            if (blueBeaconRenderer != null) blueBeaconRenderer.enabled = !redOn;
        }

        private bool BuildRoadPath(Vector3 start, Vector3 end)
        {
            activeRoadPath.Clear();
            pathConfigured = false;
            ResolveRoadNetwork();
            if (roadLinks == null || roadLinks.Length < 1 || roadLinks.Length > 4096) return false;

            List<Transform> nodes = new List<Transform>();
            List<List<int>> neighbours = new List<List<int>>();
            List<List<float>> costs = new List<List<float>>();
            for (int i = 0; i < roadLinks.Length; i++)
            {
                Transform a = roadLinks[i].pointA;
                Transform b = roadLinks[i].pointB;
                if (a == null || b == null || a == b) continue;
                int ai = GetOrAddRoadNode(a, nodes, neighbours, costs);
                int bi = GetOrAddRoadNode(b, nodes, neighbours, costs);
                float distance = Vector3.Distance(a.position, b.position);
                if (distance < 0.1f) continue;
                AddRoadEdge(ai, bi, distance, neighbours, costs);
                AddRoadEdge(bi, ai, distance, neighbours, costs);
            }
            if (nodes.Count < 2) return false;

            int startIndex = FindNearestRoadNode(start, nodes);
            int endIndex = FindNearestRoadNode(end, nodes);
            if (startIndex < 0 || endIndex < 0 || startIndex == endIndex) return false;
            if ((nodes[startIndex].position - start).sqrMagnitude > 45f * 45f ||
                (nodes[endIndex].position - end).sqrMagnitude > 45f * 45f) return false;

            int count = nodes.Count;
            float[] distances = new float[count];
            int[] previous = new int[count];
            bool[] visited = new bool[count];
            for (int i = 0; i < count; i++) { distances[i] = float.MaxValue; previous[i] = -1; }
            distances[startIndex] = 0f;

            for (int pass = 0; pass < count; pass++)
            {
                int current = -1;
                float best = float.MaxValue;
                for (int i = 0; i < count; i++)
                    if (!visited[i] && distances[i] < best) { best = distances[i]; current = i; }
                if (current < 0 || current == endIndex) break;
                visited[current] = true;
                for (int edge = 0; edge < neighbours[current].Count; edge++)
                {
                    int next = neighbours[current][edge];
                    if (visited[next]) continue;
                    float candidate = distances[current] + costs[current][edge];
                    if (candidate < distances[next])
                    {
                        distances[next] = candidate;
                        previous[next] = current;
                    }
                }
            }
            if (distances[endIndex] == float.MaxValue) return false;

            List<int> reversed = new List<int>();
            int cursor = endIndex;
            while (cursor >= 0 && reversed.Count <= count)
            {
                reversed.Add(cursor);
                if (cursor == startIndex) break;
                cursor = previous[cursor];
            }
            if (reversed.Count == 0 || reversed[reversed.Count - 1] != startIndex) return false;
            if (Vector3.Distance(start, nodes[startIndex].position) > 1f)
                activeRoadPath.Add(start);
            for (int i = reversed.Count - 1; i >= 0; i--)
                activeRoadPath.Add(nodes[reversed[i]].position);

            if (Vector3.Distance(activeRoadPath[activeRoadPath.Count - 1], end) > 45f)
            {
                activeRoadPath.Clear();
                return false;
            }
            if (Vector3.Distance(activeRoadPath[activeRoadPath.Count - 1], end) > 1f)
                activeRoadPath.Add(end);
            pathIndex = activeRoadPath.Count > 1 ? 1 : 0;
            pathConfigured = true;
            return true;
        }

        private static int GetOrAddRoadNode(Transform point, List<Transform> nodes,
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
            int existing = neighbours[from].IndexOf(to);
            if (existing >= 0)
            {
                if (cost < costs[from][existing]) costs[from][existing] = cost;
                return;
            }
            neighbours[from].Add(to);
            costs[from].Add(cost);
        }

        private static int FindNearestRoadNode(Vector3 position, List<Transform> nodes)
        {
            int nearest = -1;
            float best = float.MaxValue;
            for (int i = 0; i < nodes.Count; i++)
            {
                float distance = (nodes[i].position - position).sqrMagnitude;
                if (distance < best) { best = distance; nearest = i; }
            }
            return nearest;
        }

        private void MoveAlongRoadPath()
        {
            if (!pathConfigured || ambulance == null || pathIndex >= activeRoadPath.Count) return;
            Vector3 point = activeRoadPath[pathIndex];
            point.y = ambulance.position.y;
            Vector3 direction = point - ambulance.position;
            if (direction.sqrMagnitude <= waypointReachRadius * waypointReachRadius)
            {
                pathIndex++;
                if (pathIndex >= activeRoadPath.Count) return;
                point = activeRoadPath[pathIndex];
                point.y = ambulance.position.y;
                direction = point - ambulance.position;
            }
            if (direction.sqrMagnitude < 0.04f) return;

            ArcadeVehicleController blockingVehicle;
            RaycastHit vehicleHit;
            if (TryFindTrafficVehicleAhead(direction, out blockingVehicle, out vehicleHit))
            {
                float safeDistance = Mathf.Max(0f, vehicleHit.distance - trafficStopDistance);
                Vector3 stopPoint = ambulance.position + direction.normalized * safeDistance;
                ambulance.rotation = Quaternion.Slerp(ambulance.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up), Time.deltaTime * 2.8f);
                ambulance.position = Vector3.MoveTowards(ambulance.position, stopPoint,
                    responseSpeed * Time.deltaTime);
                waitingAtSignal = false;
                return;
            }

            TrafficSignalController signal;
            RaycastHit signalHit;
            bool hasSignal = TryFindSignalAhead(direction, out signal, out signalHit);
            if (prioritySignal != null && (!hasSignal || prioritySignal != signal))
            {
                prioritySignal.ReleaseEmergencyPriority(this);
                prioritySignal = null;
            }

            if (hasSignal && signal.RequiresStop)
            {
                if (!signal.RequestEmergencyPriority(this))
                {
                    waitingAtSignal = true;
                    float safeDistance = Mathf.Max(0f, signalHit.distance - signalStopDistance);
                    Vector3 stopPoint = ambulance.position + direction.normalized * safeDistance;
                    ambulance.rotation = Quaternion.Slerp(ambulance.rotation,
                        Quaternion.LookRotation(direction.normalized, Vector3.up), Time.deltaTime * 2.8f);
                    ambulance.position = Vector3.MoveTowards(ambulance.position, stopPoint,
                        responseSpeed * Time.deltaTime);
                    return;
                }
                prioritySignal = signal;
            }

            waitingAtSignal = false;
            ambulance.rotation = Quaternion.Slerp(ambulance.rotation,
                Quaternion.LookRotation(direction.normalized, Vector3.up), Time.deltaTime * 2.8f);
            ambulance.position = Vector3.MoveTowards(ambulance.position, point, responseSpeed * Time.deltaTime);
        }

        private bool TryFindTrafficVehicleAhead(Vector3 direction,
            out ArcadeVehicleController blockingVehicle, out RaycastHit nearestHit)
        {
            blockingVehicle = null;
            nearestHit = default(RaycastHit);
            if (ambulance == null || direction.sqrMagnitude < 0.04f) return false;
            Vector3 origin = ambulance.position + Vector3.up * 0.9f;
            float distance = Mathf.Min(direction.magnitude, Mathf.Max(7f, responseSpeed * 1.25f));
            int hitCount = Physics.SphereCastNonAlloc(origin, trafficDetectionRadius,
                direction.normalized, signalHits, distance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = signalHits[i].collider;
                if (hitCollider == null) continue;
                ArcadeVehicleController candidate = hitCollider.GetComponentInParent<ArcadeVehicleController>();
                if (candidate == null || signalHits[i].distance >= nearest) continue;
                nearest = signalHits[i].distance;
                nearestHit = signalHits[i];
                blockingVehicle = candidate;
            }
            return blockingVehicle != null;
        }

        private bool TryFindSignalAhead(Vector3 direction, out TrafficSignalController signal,
            out RaycastHit nearestHit)
        {
            signal = null;
            nearestHit = default(RaycastHit);
            if (ambulance == null || direction.sqrMagnitude < 0.04f) return false;
            Vector3 origin = ambulance.position + Vector3.up * 0.9f;
            float distance = Mathf.Min(direction.magnitude, Mathf.Max(8f, responseSpeed * 1.5f));
            int hitCount = Physics.SphereCastNonAlloc(origin, signalDetectionRadius,
                direction.normalized, signalHits, distance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            for (int i = 0; i < hitCount; i++)
            {
                TrafficSignalController candidate = signalHits[i].collider != null
                    ? signalHits[i].collider.GetComponentInParent<TrafficSignalController>() : null;
                if (candidate == null || signalHits[i].distance >= nearest) continue;
                nearest = signalHits[i].distance;
                nearestHit = signalHits[i];
                signal = candidate;
            }
            return signal != null;
        }

        private void OnGUI()
        {
            if (patient == null || !patient.Checkup()) return;
            float width = Mathf.Min(330f, Screen.width * 0.42f);
            Rect panel = new Rect(18f, Screen.height - 190f, width, 164f);
            GUI.Box(panel, "EMERGENCY MEDICAL SERVICE");
            GUILayout.BeginArea(new Rect(panel.x + 10f, panel.y + 28f, panel.width - 20f, panel.height - 34f));
            GUILayout.Label(status + " | Health " + patient.Health + "% | Injury " + patient.InjurySeverity + "%");
            if (state == ResponseState.Idle)
            {
                if (GUILayout.Button("CALL AMBULANCE", GUILayout.Height(42f)))
                    if (!RequestAmbulance()) status = "Ambulance request unavailable";
            }
            else if (state == ResponseState.ReadyForPickup)
            {
                bool stopped = vehicle == null || vehicle.SpeedKph <= 3f;
                GUI.enabled = stopped;
                if (GUILayout.Button("LOAD PATIENT - GO TO HOSPITAL", GUILayout.Height(42f)))
                {
                    if (!BuildRoadPath(ambulance.position, GetHospitalAccessPoint(destination)))
                    {
                        status = "Hospital road route unavailable - patient not loaded";
                    }
                    else
                    {
                        if (vehicle != null) vehicle.SetTrafficStop(true);
                        state = ResponseState.Transporting;
                        legElapsed = 0f;
                        status = "Patient loaded - ambulance taking you to " + destination.HospitalName;
                    }
                }
                GUI.enabled = true;
                if (!stopped) GUILayout.Label("Stop your car before boarding the ambulance");
            }
            if (state != ResponseState.Idle && GUILayout.Button("CANCEL AMBULANCE", GUILayout.Height(30f)))
                ResetDispatch("Ambulance request cancelled - vehicle released");
            GUILayout.EndArea();
        }

        private void StopSirenAndReleaseClip()
        {
            if (siren == null) return;
            siren.Stop();
            AudioClip generatedClip = siren.clip;
            siren.clip = null;
            if (generatedClip != null) Destroy(generatedClip);
            siren = null;
        }

        private void ResetDispatch(string reason)
        {
            if (vehicle != null) vehicle.SetTrafficStop(false);
            if (prioritySignal != null)
            {
                prioritySignal.ReleaseEmergencyPriority(this);
                prioritySignal = null;
            }
            waitingAtSignal = false;
            pathConfigured = false;
            pathIndex = 0;
            activeRoadPath.Clear();
            StopSirenAndReleaseClip();
            if (ambulance != null) Destroy(ambulance.gameObject);
            ambulance = null;
            destination = null;
            state = ResponseState.Idle;
            status = reason;
        }

        private void CompleteHospitalTransfer()
        {
            if (destination == null || patient == null)
            {
                ResetDispatch("Hospital transfer cancelled - patient or hospital unavailable");
                return;
            }
            bool admitted = destination.ReceiveAmbulance(patient);
            if (!admitted)
            {
                ResetDispatch("Hospital unavailable - admission could not be completed");
                return;
            }
            Rigidbody patientBody = GetComponent<Rigidbody>();
            Vector3 hospitalArrival = destination.transform.position + new Vector3(0f, -2.2f, -5f);
            if (patientBody != null)
            {
                patientBody.velocity = Vector3.zero;
                patientBody.angularVelocity = Vector3.zero;
                patientBody.position = hospitalArrival;
                patientBody.rotation = destination.transform.rotation;
            }
            else transform.position = hospitalArrival;
            if (vehicle != null) vehicle.SetTrafficStop(false);
            status = "Hospital arrival - " + destination.Status;
            state = ResponseState.Idle;
            waitingAtSignal = false;
            if (prioritySignal != null) { prioritySignal.ReleaseEmergencyPriority(this); prioritySignal = null; }
            StopSirenAndReleaseClip();
            if (ambulance != null) Destroy(ambulance.gameObject);
            ambulance = null;
            destination = null;
            pathConfigured = false;
            pathIndex = 0;
            activeRoadPath.Clear();
        }

        private void OnDestroy()
        {
            if (prioritySignal != null) prioritySignal.ReleaseEmergencyPriority(this);
            StopSirenAndReleaseClip();
        }
    }
}
