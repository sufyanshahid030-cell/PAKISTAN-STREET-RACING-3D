using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class TimeTrialController : MonoBehaviour
    {
        private const string BestTimeKeyPrefix = "PSR_TimeTrial_BestSeconds_";
        [SerializeField] private string trialId = "default";
        private string bestTimeKey = BestTimeKeyPrefix + "default";
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private float targetSeconds = 45f;
        private bool active;
        private bool completed;
        private bool passed;
        private float resultTime;
        private float bestTime;

        public bool IsActive => active;
        public bool CanStart => !active && race != null && !race.IsRunning && race.CareerRewardsEnabled;
        public bool IsCompleted => completed;
        public float TargetSeconds => targetSeconds;
        public float ResultTime => resultTime;
        public float BestTime => bestTime;
        public bool HasBestTime => bestTime > 0f;
        public string Status => !completed ? active ? "BEAT " + targetSeconds.ToString("0.0") + " SECONDS" : "READY FOR TIME TRIAL" :
            passed ? "TARGET BEATEN!" : "TARGET MISSED";

        private static string BuildBestTimeKey(string id)
        {
            string source = string.IsNullOrWhiteSpace(id) ? "default" : id.Trim().ToLowerInvariant();
            System.Text.StringBuilder safe = new System.Text.StringBuilder(48);
            for (int i = 0; i < source.Length && safe.Length < 48; i++)
            {
                char c = source[i];
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_')
                    safe.Append(c);
            }
            return BestTimeKeyPrefix + (safe.Length == 0 ? "default" : safe.ToString());
        }

        public void Configure(RaceSessionManager session, PlayerProgression player, float target)
        {
            race = session;
            progression = player;
            bestTimeKey = BuildBestTimeKey(trialId);
            targetSeconds = float.IsNaN(target) || float.IsInfinity(target)
                ? 45f : Mathf.Clamp(target, 10f, 3600f);
            bestTime = PlayerPrefs.GetFloat(bestTimeKey, 0f);
            if (float.IsNaN(bestTime) || float.IsInfinity(bestTime) || bestTime < 0f) bestTime = 0f;
        }

        public void StartTrial()
        {
            if (active || race == null || race.IsRunning || !race.CareerRewardsEnabled) return;
            race.SetCareerRewardsEnabled(false);
            race.ResetRace();
            race.SetResultLabel("TIME TRIAL");
            active = true;
            completed = false;
            passed = false;
            resultTime = 0f;
        }

        private void Update()
        {
            if (!active || race == null || !race.IsFinished) return;
            active = false;
            completed = true;
            float elapsed = race.ElapsedSeconds;
            resultTime = float.IsNaN(elapsed) || float.IsInfinity(elapsed)
                ? 0f : Mathf.Max(0f, elapsed);
            passed = resultTime > 0f && resultTime <= targetSeconds;
            bool newBest = passed && (!HasBestTime || resultTime < bestTime);
            if (newBest)
            {
                bestTime = resultTime;
                PlayerPrefs.SetFloat(bestTimeKey, bestTime);
                PlayerPrefs.Save();
                if (progression != null) progression.AwardRace(900, 45);
            }
            race.SetCareerRewardsEnabled(true);
        }

        private void OnDisable()
        {
            // Only the mode that acquired the reward lock may release it.
            if (active && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
            active = false;
        }

        public void ResetTrial()
        {
            bool wasActive = active;
            active = false;
            completed = false;
            passed = false;
            resultTime = 0f;
            if (wasActive && race != null)
            {
                race.SetCareerRewardsEnabled(true);
                race.SetResultLabel("FREE RACE");
            }
        }
    }
}