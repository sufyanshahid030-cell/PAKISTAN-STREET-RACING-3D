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

        public int TotalScore { get; private set; }
        public float CurrentMultiplier { get; private set; } = 1f;
        public bool IsDrifting { get; private set; }
        public int LastBankedScore { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            progression = GetComponent<PlayerProgression>();
        }

        private void Update()
        {
            Vector3 velocity = body.velocity;
            float speed = velocity.magnitude * 3.6f;
            float slip = 0f;
            if (speed >= minimumSpeedKph && velocity.sqrMagnitude > 0.5f)
                slip = Vector3.Angle(transform.forward, velocity.normalized);

            bool validDrift = speed >= minimumSpeedKph &&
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
                    TotalScore += gained;
                    scoreBuffer -= gained;
                }
            }
            else if (IsDrifting)
            {
                comboTimer -= Time.deltaTime;
                if (comboTimer <= 0f) BankCombo();
            }
        }

        private void BankCombo()
        {
            IsDrifting = false;
            LastBankedScore = Mathf.Max(0, Mathf.RoundToInt(comboDuration * 0f) + Mathf.FloorToInt(scoreBuffer));
            int comboPoints = Mathf.Max(0, Mathf.RoundToInt(comboDuration * pointsPerSecond * CurrentMultiplier));
            LastBankedScore = Mathf.Max(LastBankedScore, comboPoints);
            if (LastBankedScore > 0 && progression != null)
                progression.AwardDrift(LastBankedScore / 10, Mathf.Max(1, LastBankedScore / 100));
            comboDuration = 0f;
            comboTimer = 0f;
            scoreBuffer = 0f;
            CurrentMultiplier = 1f;
        }
    }
}