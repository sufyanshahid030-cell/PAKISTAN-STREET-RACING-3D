using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DriftScoreController : MonoBehaviour
    {
        [SerializeField, Min(5f)] private float minimumSpeedKph = 28f;
        [SerializeField, Range(5f, 80f)] private float minimumSlipAngle = 12f;
        [SerializeField, Range(15f, 85f)] private float maximumSlipAngle = 68f;
        [SerializeField, Min(0f)] private float pointsPerSecond = 100f;
        [SerializeField, Min(1f)] private float maximumMultiplier = 5f;
        [SerializeField, Min(0.1f)] private float comboGraceSeconds = 1.1f;
        private Rigidbody body;
        private PlayerProgression progression;
        private float comboTimer;
        private float comboDuration;
        private float scoreBuffer;
        private int comboScore;

        public int TotalScore { get; private set; }
        public float CurrentMultiplier { get; private set; } = 1f;
        public bool IsDrifting { get; private set; }
        public int LastBankedScore { get; private set; }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        private void NormalizeSettings()
        {
            minimumSpeedKph = SafeFinite(minimumSpeedKph, 28f, 5f, 500f);
            minimumSlipAngle = SafeFinite(minimumSlipAngle, 12f, 1f, 80f);
            maximumSlipAngle = SafeFinite(maximumSlipAngle, 68f, minimumSlipAngle + 0.1f, 89f);
            pointsPerSecond = SafeFinite(pointsPerSecond, 100f, 0f, 10000f);
            maximumMultiplier = SafeFinite(maximumMultiplier, 5f, 1f, 20f);
            comboGraceSeconds = SafeFinite(comboGraceSeconds, 1.1f, 0.1f, 10f);
        }

#if UNITY_EDITOR
        private void OnValidate() => NormalizeSettings();
#endif

        private void Awake()
        {
            NormalizeSettings();
            body = GetComponent<Rigidbody>();
            progression = GetComponent<PlayerProgression>();
        }

        private void Update()
        {
            if (body == null) return;
            Vector3 velocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            float speed = velocity.magnitude * 3.6f;
            Vector3 planarForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (planarForward.sqrMagnitude < 0.0001f) planarForward = transform.forward;
            float forwardSpeed = Vector3.Dot(velocity, planarForward);
            float slip = 0f;
            // Reverse movement and near-pure lateral shunts must not be counted as a drift.
            if (speed >= minimumSpeedKph && velocity.sqrMagnitude > 0.5f && forwardSpeed > 0.5f)
                slip = Mathf.Abs(Vector3.SignedAngle(planarForward, velocity.normalized, Vector3.up));

            bool validDrift = speed >= minimumSpeedKph && forwardSpeed > 0.5f &&
                              slip >= minimumSlipAngle && slip <= maximumSlipAngle;

            if (validDrift)
            {
                IsDrifting = true;
                comboTimer = comboGraceSeconds;
                comboDuration += Time.deltaTime;
                CurrentMultiplier = Mathf.Clamp(1f + comboDuration / 3f, 1f, maximumMultiplier);
                scoreBuffer += pointsPerSecond * (slip / 35f) * CurrentMultiplier * Time.deltaTime;
                int gained = Mathf.FloorToInt(scoreBuffer);
                if (gained > 0)
                {
                    long totalScore = (long)TotalScore + gained;
                    long totalCombo = (long)comboScore + gained;
                    TotalScore = totalScore > int.MaxValue ? int.MaxValue : (int)totalScore;
                    comboScore = totalCombo > int.MaxValue ? int.MaxValue : (int)totalCombo;
                    scoreBuffer -= gained;
                }
            }
            else if (IsDrifting)
            {
                comboTimer -= Time.deltaTime;
                if (comboTimer <= 0f) BankCombo();
            }
        }

        private void OnDisable()
        {
            // A grace-period combo is still earned score and must be banked on teardown.
            if (IsDrifting || comboScore > 0) BankCombo();
        }

        private void BankCombo()
        {
            IsDrifting = false;
            LastBankedScore = comboScore;
            if (progression == null) progression = GetComponent<PlayerProgression>();
            if (LastBankedScore > 0 && progression != null)
                progression.AwardDrift(LastBankedScore / 10, Mathf.Max(1, LastBankedScore / 100));
            comboDuration = 0f;
            comboTimer = 0f;
            scoreBuffer = 0f;
            comboScore = 0;
            CurrentMultiplier = 1f;
        }
    }
}