using UnityEngine;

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
        [SerializeField, Min(0.1f)] private float arrestDelay = 1.5f;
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

        public void Configure(Transform policeStationArrival) { stationArrival = policeStationArrival; }

        public void StartPursuit(ArcadeVehicleController vehicle)
        {
            if (vehicle == null || active || arrested) return;
            target = vehicle;
            progression = FindObjectOfType<PlayerProgression>();
            active = true;
            Status = "POLICE PURSUIT! Siren on - pull over!";
            SpawnCruiser();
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
            if (!active || arrested) return;
            if (target == null || cruiser == null)
            {
                CleanupCruiser();
                active = false;
                Status = "Police pursuit ended - vehicle unavailable";
                return;
            }
            Vector3 destination = target.transform.position - target.transform.forward * 3.2f;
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
        }

        private void ArrestAtStation()
        {
            arrested = true;
            active = false;
            Rigidbody body = target.GetComponent<Rigidbody>();
            Transform destination = stationArrival != null ? stationArrival : transform;
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.position = destination.position + Vector3.up * 0.8f;
                body.rotation = destination.rotation;
            }
            else target.transform.SetPositionAndRotation(destination.position + Vector3.up * 0.8f, destination.rotation);
            if (progression != null) progression.TrySpendCash(evasionFine);
            Status = "ARRESTED - Rs " + evasionFine + " evasion fine issued. Police station pohanch gaye.";
            CleanupCruiser();
        }

        private void OnDestroy()
        {
            CleanupCruiser();
        }

        public void ReleaseAtStation()
        {
            if (!arrested || target == null) return;
            target.SetTrafficStop(false);
            target = null;
            progression = null;
            arrested = false;
            arrestTimer = 0f;
            Status = "Police station se release - drive safe";
        }
    }
}
