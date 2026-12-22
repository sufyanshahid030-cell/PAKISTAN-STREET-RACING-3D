using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Offline multi-event championship standings and one-time series rewards.</summary>
    public sealed class ChampionshipSeriesController : MonoBehaviour
    {
        private static readonly int[] PositionPoints = { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 };
        private const string BestSeriesKey = "PSR_Championship_BestPoints";
        [SerializeField, Min(2)] private int eventsRequired = 5;
        [SerializeField] private int completionCashReward = 2500;
        [SerializeField] private int completionReputationReward = 100;
        [SerializeField] private PlayerProgression progression;
        private int[] eventPoints;
        private bool[] eventRecorded;
        private int currentEvent;

        public int EventsRequired => eventsRequired;
        public int EventsCompleted { get; private set; }
        public int TotalPoints { get; private set; }
        public int BestSeriesPoints => PlayerPrefs.GetInt(BestSeriesKey, 0);
        public bool IsComplete => EventsCompleted >= eventsRequired;
        public int CurrentEvent => currentEvent;
        public string Status => IsComplete ? "CHAMPIONSHIP COMPLETE" :
            "EVENT " + (currentEvent + 1) + " / " + eventsRequired + "  •  " + TotalPoints + " PTS";

        private void NormalizeSettings()
        {
            eventsRequired = Mathf.Clamp(eventsRequired, 2, 20);
            completionCashReward = Mathf.Max(0, completionCashReward);
            completionReputationReward = Mathf.Max(0, completionReputationReward);
        }

        private void Awake()
        {
            NormalizeSettings();
            BeginSeries();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            NormalizeSettings();
        }
#endif

        public void Configure(PlayerProgression player, int eventCount)
        {
            progression = player;
            eventsRequired = Mathf.Clamp(eventCount, 2, 20);
            NormalizeSettings();
            BeginSeries();
        }

        public void BeginSeries()
        {
            // Re-normalize before allocating arrays, including calls made outside the Inspector.
            NormalizeSettings();
            eventPoints = new int[eventsRequired];
            eventRecorded = new bool[eventsRequired];
            EventsCompleted = 0;
            TotalPoints = 0;
            currentEvent = 0;
        }

        public bool RecordEventResult(int finishingPosition, bool finishedRace)
        {
            if (IsComplete || eventRecorded == null || currentEvent < 0 || currentEvent >= eventRecorded.Length ||
                eventRecorded[currentEvent]) return false;
            int points = finishedRace && finishingPosition > 0
                ? (finishingPosition <= PositionPoints.Length ? PositionPoints[finishingPosition - 1] : 0)
                : 0;
            eventPoints[currentEvent] = points;
            eventRecorded[currentEvent] = true;
            TotalPoints += points;
            EventsCompleted++;
            currentEvent = EventsCompleted;
            if (IsComplete)
            {
                int previousBest = Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0));
                if (TotalPoints > previousBest)
                {
                    PlayerPrefs.SetInt(BestSeriesKey, TotalPoints);
                    PlayerPrefs.Save();
                }
                if (progression != null)
                    progression.AwardRace(completionCashReward, completionReputationReward);
            }
            return true;
        }

        public int GetEventPoints(int eventIndex)
        {
            if (eventPoints == null || eventIndex < 0 || eventIndex >= eventPoints.Length) return 0;
            return eventPoints[eventIndex];
        }
    }
}