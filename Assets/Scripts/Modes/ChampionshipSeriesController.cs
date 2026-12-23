using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Offline championship with resumable event results and idempotent series rewards.</summary>
    public sealed class ChampionshipSeriesController : MonoBehaviour
    {
        private static readonly int[] PositionPoints = { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 };
        private const string SavePrefix = "PSR_Championship_";
        private const string BestSeriesKey = "PSR_Championship_BestPoints";
        [SerializeField, Min(2)] private int eventsRequired = 5;
        [SerializeField] private int completionCashReward = 2500;
        [SerializeField, Min(0)] private int eventEntryFee = 300;
        [SerializeField] private int completionReputationReward = 100;
        [SerializeField] private string seriesId = "national";
        [SerializeField] private PlayerProgression progression;
        private int[] eventPoints;
        private int[] eventPositions;
        private float[] eventTimes;
        private bool[] eventRecorded;
        private int currentEvent;
        private int runNumber;
        private bool completionRewardApplied;

        public int EventsRequired => eventsRequired;
        public int EventsCompleted { get; private set; }
        public int TotalPoints { get; private set; }
        public int BestSeriesPoints => Mathf.Max(0, PlayerPrefs.GetInt(Key("Best"), Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0))));
        public bool IsComplete => EventsCompleted >= eventsRequired;
        public int CurrentEvent => currentEvent;
        public int RunNumber => runNumber;
        public string SeriesId => seriesId;
        public int CompletionRewardCash => completionCashReward;
        public int EventEntryFee => eventEntryFee;
        public bool CanAffordEntry => progression != null && (PlayerProgression.UnlimitedMoneyEnabled || progression.Cash >= eventEntryFee);
        public bool TryPayEventEntryFee() => CanAffordEntry && (eventEntryFee <= 0 || progression.TrySpendCash(eventEntryFee));
        public void RefundEventEntryFee() { if (progression != null && eventEntryFee > 0) progression.RefundCash(eventEntryFee); }
        public int CompletionRewardReputation => completionReputationReward;
        public string Status => IsComplete ? "RUN " + runNumber + " COMPLETE" :
            "RUN " + runNumber + " | EVENT " + (currentEvent + 1) + " / " + eventsRequired + "  •  " + TotalPoints + " PTS";
        public string StandingsSummary
        {
            get
            {
                if (EventsCompleted <= 0) return "NO EVENT RESULTS YET";
                System.Text.StringBuilder summary = new System.Text.StringBuilder(96);
                for (int i = 0; i < EventsCompleted; i++)
                {
                    if (i > 0) summary.Append("  ");
                    summary.Append("E").Append(i + 1).Append(":").Append(eventPoints[i]).Append("pt");
                    if (eventPositions != null && eventPositions[i] > 0)
                        summary.Append(" P").Append(eventPositions[i]).Append(" ").Append(RaceSessionManager.FormatTime(eventTimes[i]));
                }
                return summary.ToString();
            }
        }

        private static string SafeId(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "national";
            System.Text.StringBuilder safe = new System.Text.StringBuilder(40);
            string source = value.Trim().ToLowerInvariant();
            for (int i = 0; i < source.Length && safe.Length < 40; i++)
            {
                char c = source[i];
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_') safe.Append(c);
            }
            return safe.Length == 0 ? "national" : safe.ToString();
        }

        private string Key(string suffix) => SavePrefix + SafeId(seriesId) + "_" + suffix;

        private void NormalizeSettings()
        {
            eventsRequired = Mathf.Clamp(eventsRequired, 2, 20);
            completionCashReward = Mathf.Max(0, completionCashReward);
            eventEntryFee = Mathf.Clamp(eventEntryFee, 0, 1000000);
            completionReputationReward = Mathf.Max(0, completionReputationReward);
            seriesId = SafeId(seriesId);
        }

        private void Awake()
        {
            NormalizeSettings();
            LoadOrBeginSeries();
        }

#if UNITY_EDITOR
        private void OnValidate() { NormalizeSettings(); }
#endif

        public void Configure(PlayerProgression player, int eventCount)
        {
            progression = player;
            eventsRequired = Mathf.Clamp(eventCount, 2, 20);
            NormalizeSettings();
            LoadOrBeginSeries();
        }

        public void Configure(PlayerProgression player, int eventCount, string id)
        {
            progression = player;
            eventsRequired = Mathf.Clamp(eventCount, 2, 20);
            seriesId = SafeId(id);
            NormalizeSettings();
            LoadOrBeginSeries();
        }

        private void LoadOrBeginSeries()
        {
            if (!PlayerPrefs.HasKey(Key("Run")) || PlayerPrefs.GetInt(Key("EventsRequired"), 0) != eventsRequired)
            {
                BeginSeries();
                return;
            }

            runNumber = Mathf.Max(1, PlayerPrefs.GetInt(Key("Run"), 1));
            EventsCompleted = Mathf.Clamp(PlayerPrefs.GetInt(Key("Completed"), 0), 0, eventsRequired);
            eventPoints = new int[eventsRequired];
            eventPositions = new int[eventsRequired];
            eventTimes = new float[eventsRequired];
            eventRecorded = new bool[eventsRequired];
            TotalPoints = 0;
            for (int i = 0; i < EventsCompleted; i++)
            {
                eventPoints[i] = Mathf.Clamp(PlayerPrefs.GetInt(Key("Points_" + i), 0), 0, PositionPoints[0]);
                eventPositions[i] = Mathf.Clamp(PlayerPrefs.GetInt(Key("Position_" + i), 0), 0, 100);
                float savedTime = PlayerPrefs.GetFloat(Key("Time_" + i), 0f);
                eventTimes[i] = float.IsNaN(savedTime) || float.IsInfinity(savedTime) ? 0f : Mathf.Clamp(savedTime, 0f, 599999f);
                eventRecorded[i] = true;
                TotalPoints += eventPoints[i];
            }
            currentEvent = EventsCompleted;
            completionRewardApplied = PlayerPrefs.GetInt(Key("RewardApplied"), 0) == 1;
            TryApplyCompletionReward();
        }

        public void BeginSeries()
        {
            NormalizeSettings();
            runNumber = Mathf.Max(0, PlayerPrefs.GetInt(Key("Run"), 0)) + 1;
            eventPoints = new int[eventsRequired];
            eventPositions = new int[eventsRequired];
            eventTimes = new float[eventsRequired];
            eventRecorded = new bool[eventsRequired];
            EventsCompleted = 0;
            TotalPoints = 0;
            currentEvent = 0;
            completionRewardApplied = false;
            SaveSeries();
        }

        private void SaveSeries()
        {
            PlayerPrefs.SetInt(Key("Run"), runNumber);
            PlayerPrefs.SetInt(Key("EventsRequired"), eventsRequired);
            PlayerPrefs.SetInt(Key("Completed"), EventsCompleted);
            PlayerPrefs.SetInt(Key("TotalPoints"), TotalPoints);
            PlayerPrefs.SetInt(Key("RewardApplied"), completionRewardApplied ? 1 : 0);
            if (eventPoints != null)
                for (int i = 0; i < eventPoints.Length; i++)
                    PlayerPrefs.SetInt(Key("Points_" + i), eventPoints[i]);
            if (eventPositions != null && eventTimes != null)
                for (int i = 0; i < eventPositions.Length; i++)
                {
                    PlayerPrefs.SetInt(Key("Position_" + i), eventPositions[i]);
                    PlayerPrefs.SetFloat(Key("Time_" + i), eventTimes[i]);
                }
            PlayerPrefs.Save();
        }

        private void TryApplyCompletionReward()
        {
            if (!IsComplete || completionRewardApplied || progression == null) return;
            // This idempotent claim replaces the old non-idempotent AwardRace completion call.
            progression.TryAwardUniqueReward("championship:" + SafeId(seriesId) + ":" + runNumber,
                completionCashReward, completionReputationReward);
            completionRewardApplied = true;
            SaveSeries();
        }

        public bool RecordEventResult(int finishingPosition, bool finishedRace, float elapsedSeconds = 0f)
        {
            if (IsComplete || eventRecorded == null || currentEvent < 0 || currentEvent >= eventRecorded.Length ||
                eventRecorded[currentEvent]) return false;
            int points = finishedRace && finishingPosition > 0
                ? (finishingPosition <= PositionPoints.Length ? PositionPoints[finishingPosition - 1] : 0)
                : 0;
            eventPoints[currentEvent] = points;
            eventPositions[currentEvent] = finishedRace ? Mathf.Clamp(finishingPosition, 1, 100) : 0;
            eventTimes[currentEvent] = float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds)
                ? 0f : Mathf.Clamp(elapsedSeconds, 0f, 599999f);
            eventRecorded[currentEvent] = true;
            TotalPoints += points;
            EventsCompleted++;
            currentEvent = EventsCompleted;
            int previousBest = Mathf.Max(0, PlayerPrefs.GetInt(Key("Best"), Mathf.Max(0, PlayerPrefs.GetInt(BestSeriesKey, 0))));
            if (TotalPoints > previousBest)
            {
                PlayerPrefs.SetInt(Key("Best"), TotalPoints);
                PlayerPrefs.SetInt(BestSeriesKey, Mathf.Max(PlayerPrefs.GetInt(BestSeriesKey, 0), TotalPoints));
            }
            SaveSeries();
            AwardEventPodiumReward(finishingPosition, finishedRace);
            TryApplyCompletionReward();
            return true;
        }

        private void AwardEventPodiumReward(int finishingPosition, bool finishedRace)
        {
            if (!finishedRace || progression == null || finishingPosition < 1 || finishingPosition > 3) return;
            int cash = finishingPosition == 1 ? 500 : finishingPosition == 2 ? 300 : 150;
            int reputation = finishingPosition == 1 ? 20 : finishingPosition == 2 ? 12 : 6;
            progression.TryAwardUniqueReward("championship:" + SafeId(seriesId) + ":" + runNumber + ":event:" + Mathf.Max(0, currentEvent - 1), cash, reputation);
        }

        public int GetEventPosition(int eventIndex) => eventPositions == null || eventIndex < 0 || eventIndex >= eventPositions.Length ? 0 : eventPositions[eventIndex];
        public float GetEventTime(int eventIndex) => eventTimes == null || eventIndex < 0 || eventIndex >= eventTimes.Length ? 0f : eventTimes[eventIndex];

        public int GetEventPoints(int eventIndex)
        {
            if (eventPoints == null || eventIndex < 0 || eventIndex >= eventPoints.Length) return 0;
            return eventPoints[eventIndex];
        }
    }
}
