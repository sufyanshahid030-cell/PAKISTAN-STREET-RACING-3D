using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Checkpoint evasion escalates into a police vehicle pursuit and station arrest.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class PolicePursuitController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float pursuitSpeed = 24f;
        [SerializeField, Min(1f)] private float catchDistance = 5f;
        [SerializeField, Min(0.1f)] private float arrestDelay = 1.5f;
        [SerializeField, Min(1)] private int evasionFine = 5000;
        private PlayerProgression progression;
        private ArcadeVehicleController target;
        private Transform stationArrival;
        private Transform cruiser;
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
            GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.name = "Punjab Police Pursuit Cruiser";
            car.transform.position = target.transform.position - target.transform.forward * 13f + target.transform.right * 2.5f;
            car.transform.rotation = target.transform.rotation;
            car.transform.localScale = new Vector3(2f, 1.35f, 4.3f);
            Renderer renderer = car.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null)
                {
                    Material material = new Material(shader) { color = new Color(0.035f, 0.12f, 0.34f) };
                    renderer.sharedMaterial = material;
                }
            }
            Collider collider = car.GetComponent<Collider>();
            if (collider != null) collider.isTrigger = true;
            cruiser = car.transform;
        }

        private void Update()
        {
            if (!active || arrested || target == null || cruiser == null) return;
            Vector3 destination = target.transform.position - target.transform.forward * 3.2f;
            destination.y = cruiser.position.y;
            Vector3 delta = destination - cruiser.position;
            if (delta.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
                cruiser.rotation = Quaternion.Slerp(cruiser.rotation, look, Time.deltaTime * 3.5f);
                float targetSpeed = target.SpeedKph / 3.6f;
                float effectiveSpeed = Mathf.Max(pursuitSpeed, targetSpeed * 1.35f);
                cruiser.position = Vector3.MoveTowards(cruiser.position, destination, effectiveSpeed * Time.deltaTime);
            }
            if (Vector3.Distance(cruiser.position, target.transform.position) <= catchDistance)
            {
                target.SetTrafficStop(true);
                arrestTimer += Time.deltaTime;
                Status = "Police ne car rok li - arrest in progress";
                if (arrestTimer >= arrestDelay) ArrestAtStation();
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
            if (cruiser != null) Destroy(cruiser.gameObject);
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
