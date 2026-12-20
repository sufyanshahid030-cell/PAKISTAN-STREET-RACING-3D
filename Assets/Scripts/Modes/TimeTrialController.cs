using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class TimeTrialController : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private float targetSeconds = 45f;
        private bool active;
        private bool completed;
        private bool passed;
        private float resultTime;

        public bool IsActive => active;
        public bool IsCompleted => completed;
        public float TargetSeconds => targetSeconds;
        public float ResultTime => resultTime;
        public string Status => !completed ? active ? "BEAT " + targetSeconds.ToString("0.0") + " SECONDS" : "READY FOR TIME TRIAL" :
            passed ? "TARGET BEATEN!" : "TARGET MISSED";

        public void Configure(RaceSessionManager session, PlayerProgression player, float target)
        {
            race = session;
            progression = player;
            targetSeconds = Mathf.Max(10f, target);
        }

        public void StartTrial()
        {
            if (active || completed || race == null) return;
            race.SetCareerRewardsEnabled(false);
            race.ResetRace();
            active = true;
            resultTime = 0f;
        }

        private void Update()
        {
            if (!active || race == null || !race.IsFinished) return;
            active = false;
            completed = true;
            resultTime = race.ElapsedSeconds;
            passed = resultTime <= targetSeconds;
            if (passed && progression != null) progression.AwardRace(900, 45);
            race.SetCareerRewardsEnabled(true);
        }

        public void ResetTrial()
        {
            active = false;
            completed = false;
            passed = false;
            resultTime = 0f;
            if (race != null) race.SetCareerRewardsEnabled(true);
        }
    }
}