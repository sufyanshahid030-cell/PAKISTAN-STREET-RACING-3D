using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class PoliceChaseController : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] policeVehicles;
        [SerializeField] private float escapeDistance = 55f;
        [SerializeField] private float escapeHoldSeconds = 8f;
        [SerializeField] private float captureDistance = 5f;
        [SerializeField] private float captureHoldSeconds = 3f;
        [SerializeField] private float policeAcceleration = 24f;
        [SerializeField] private float policeMaxSpeed = 32f;
        [SerializeField] private float steeringRate = 110f;
        [SerializeField, Min(0f)] private float interceptLookAheadSeconds = 1.25f;
        [SerializeField, Min(0f)] private float speedLimitBrake = 18f;
        [SerializeField, Min(0f)] private float formationSideSpacing = 7f;
        [SerializeField, Min(0f)] private float formationRearSpacing = 9f;
        [SerializeField] private int escapeCashReward = 1200;
        [SerializeField] private int escapeReputationReward = 60;
        private Rigidbody[] policeBodies;
        private Vector3[] policeStartPositions;
        private Quaternion[] policeStartRotations;
        private float escapeTimer;
        private float captureTimer;
        private bool active;
        private bool finished;
        private bool escaped;
        private bool rewarded;
        private PlayerProgression progression;
        private Rigidbody playerBody;

        public bool IsActive => active && !finished;
        public bool IsFinished => finished;
        public bool Escaped => escaped;
        public float EscapeProgress => Mathf.Clamp01(escapeTimer / Mathf.Max(0.1f, escapeHoldSeconds));
        public string Status => !active && !finished ? "POLICE CHASE READY" : !finished ? "POLICE PURSUIT - ESCAPE!" : escaped ? "YOU ESCAPED THE POLICE" : "BUSTED! CHASE OVER";

        private void Awake() { NormalizeSettings(); }

        private void OnValidate() { NormalizeSettings(); }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void NormalizeSettings()
        {
            captureDistance = SafeFinite(captureDistance, 5f, 0.5f, 100f);
            escapeDistance = SafeFinite(escapeDistance, 55f, captureDistance + 1f, 500f);
            escapeHoldSeconds = float.IsNaN(escapeHoldSeconds) || float.IsInfinity(escapeHoldSeconds)
                ? 8f : Mathf.Clamp(escapeHoldSeconds, 0.1f, 300f);
            captureHoldSeconds = float.IsNaN(captureHoldSeconds) || float.IsInfinity(captureHoldSeconds)
                ? 3f : Mathf.Clamp(captureHoldSeconds, 0.1f, 120f);
            policeAcceleration = SafeFinite(policeAcceleration, 24f, 0f, 100f);
            policeMaxSpeed = SafeFinite(policeMaxSpeed, 32f, 1f, 100f);
            steeringRate = SafeFinite(steeringRate, 110f, 1f, 360f);
            interceptLookAheadSeconds = SafeFinite(interceptLookAheadSeconds, 1.25f, 0f, 5f);
            speedLimitBrake = SafeFinite(speedLimitBrake, 18f, 0f, 100f);
            formationSideSpacing = SafeFinite(formationSideSpacing, 7f, 0f, 50f);
            formationRearSpacing = SafeFinite(formationRearSpacing, 9f, 0f, 50f);
            escapeCashReward = Mathf.Max(0, escapeCashReward);
            escapeReputationReward = Mathf.Max(0, escapeReputationReward);
        }

        public void Configure(Transform target, Transform[] police)
        {
            DeactivatePolice();
            NormalizeSettings();
            active = false;
            finished = false;
            escaped = false;
            rewarded = false;
            escapeTimer = 0f;
            captureTimer = 0f;
            player = target;
            policeVehicles = police ?? new Transform[0];
            progression = target != null ? target.GetComponent<PlayerProgression>() : null;
            playerBody = target != null ? target.GetComponent<Rigidbody>() : null;
            policeBodies = new Rigidbody[policeVehicles != null ? policeVehicles.Length : 0];
            policeStartPositions = new Vector3[policeBodies.Length];
            policeStartRotations = new Quaternion[policeBodies.Length];
            for (int i = 0; i < policeBodies.Length; i++)
            {
                if (policeVehicles[i] == null) continue;
                policeBodies[i] = policeVehicles[i].GetComponent<Rigidbody>();
                policeStartPositions[i] = policeVehicles[i].position;
                policeStartRotations[i] = policeVehicles[i].rotation;
                policeVehicles[i].gameObject.SetActive(false);
            }
        }

        public void StartChase()
        {
            DeactivatePolice();
            if (player == null || !player.gameObject.activeInHierarchy || policeVehicles == null || policeBodies == null) return;
            finished = false;
            escaped = false;
            rewarded = false;
            active = true;
            escapeTimer = 0f;
            captureTimer = 0f;
            int activePolice = 0;
            for (int i = 0; i < policeVehicles.Length; i++)
            {
                if (policeVehicles[i] == null || i >= policeBodies.Length || policeBodies[i] == null)
                {
                    if (policeVehicles[i] != null) policeVehicles[i].gameObject.SetActive(false);
                    continue;
                }
                // Reset the Rigidbody pose directly so physics and the visible
                // Transform cannot disagree for the first simulation step.
                policeBodies[i].position = policeStartPositions[i];
                policeBodies[i].rotation = policeStartRotations[i];
                policeBodies[i].velocity = Vector3.zero;
                policeBodies[i].angularVelocity = Vector3.zero;
                policeVehicles[i].gameObject.SetActive(true);
                activePolice++;
            }
            if (activePolice == 0) active = false;
        }

        private void FixedUpdate()
        {
            if (!IsActive) return;
            if (policeVehicles == null || policeBodies == null || policeBodies.Length != policeVehicles.Length)
            {
                active = false;
                DeactivatePolice();
                return;
            }
            if (player == null || !player.gameObject.activeInHierarchy)
            {
                active = false;
                DeactivatePolice();
                return;
            }
            policeMaxSpeed = Mathf.Max(1f, policeMaxSpeed);
            policeAcceleration = Mathf.Max(0f, policeAcceleration);
            float nearest = float.MaxValue;
            bool hasActivePolice = false;
            for (int i = 0; i < policeVehicles.Length; i++)
            {
                Transform cop = policeVehicles[i];
                Rigidbody body = policeBodies[i];
                if (cop == null || body == null || !cop.gameObject.activeInHierarchy) continue;
                float distance = Vector3.Distance(cop.position, player.position);
                hasActivePolice = true;
                nearest = Mathf.Min(nearest, distance);
                Vector3 predictedPlayerPosition = player.position;
                if (playerBody != null)
                {
                    Vector3 playerPlanarVelocity = playerBody.velocity;
                    playerPlanarVelocity.y = 0f;
                    predictedPlayerPosition += playerPlanarVelocity * interceptLookAheadSeconds;
                }

                // The first unit pressures the player directly; supporting units
                // approach from staggered sides to reduce vehicle pile-ups.
                if (i > 0)
                {
                    float side = i % 2 == 0 ? -1f : 1f;
                    int rank = (i + 1) / 2;
                    predictedPlayerPosition += player.right * (side * formationSideSpacing * rank)
                        - player.forward * (formationRearSpacing * rank);
                }

                Vector3 flatTarget = predictedPlayerPosition - cop.position;
                flatTarget.y = 0f;
                if (flatTarget.sqrMagnitude < 0.1f) continue;
                Quaternion desired = Quaternion.LookRotation(flatTarget.normalized, Vector3.up);
                body.MoveRotation(Quaternion.RotateTowards(body.rotation, desired, steeringRate * Time.fixedDeltaTime));

                Vector3 planarVelocity = body.velocity;
                planarVelocity.y = 0f;
                float planarSpeed = planarVelocity.magnitude;
                if (planarSpeed < policeMaxSpeed)
                {
                    body.AddForce(cop.forward * policeAcceleration, ForceMode.Acceleration);
                }
                else
                {
                    // Apply a gentle opposing force at the speed cap rather than allowing
                    // repeated acceleration to push patrol cars indefinitely faster.
                    Vector3 brakingDirection = planarVelocity.sqrMagnitude > 0.01f
                        ? -planarVelocity.normalized : -cop.forward;
                    body.AddForce(brakingDirection * speedLimitBrake, ForceMode.Acceleration);
                }

                Vector3 updatedPlanarVelocity = body.velocity;
                updatedPlanarVelocity.y = 0f;
                if (updatedPlanarVelocity.sqrMagnitude > policeMaxSpeed * policeMaxSpeed)
                {
                    updatedPlanarVelocity = updatedPlanarVelocity.normalized * policeMaxSpeed;
                    body.velocity = new Vector3(updatedPlanarVelocity.x, body.velocity.y, updatedPlanarVelocity.z);
                }
            }

            if (!hasActivePolice)
            {
                active = false;
                return;
            }
            if (nearest >= escapeDistance) escapeTimer += Time.fixedDeltaTime;
            else escapeTimer = Mathf.Max(0f, escapeTimer - Time.fixedDeltaTime * 0.5f);
            if (nearest <= captureDistance) captureTimer += Time.fixedDeltaTime;
            else captureTimer = Mathf.Max(0f, captureTimer - Time.fixedDeltaTime);

            if (escapeTimer >= escapeHoldSeconds) Finish(true);
            else if (captureTimer >= captureHoldSeconds) Finish(false);
        }

        private void Finish(bool didEscape)
        {
            finished = true;
            escaped = didEscape;
            active = false;
            if (escaped && !rewarded && progression != null)
            {
                progression.AwardRace(escapeCashReward, escapeReputationReward);
                rewarded = true;
            }
            DeactivatePolice();
        }

        private void DeactivatePolice()
        {
            if (policeVehicles == null) return;
            for (int i = 0; i < policeVehicles.Length; i++)
                if (policeVehicles[i] != null) policeVehicles[i].gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            active = false;
            DeactivatePolice();
        }

        public void ResetChase()
        {
            active = false;
            finished = false;
            escaped = false;
            rewarded = false;
            escapeTimer = 0f;
            captureTimer = 0f;
            DeactivatePolice();
        }
    }
}