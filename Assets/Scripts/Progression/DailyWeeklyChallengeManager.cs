using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    [Serializable]
    internal sealed class LocalRaceRecord
    {
        public string label;
        public float seconds;
        public string recordedUtc;
    }

    [Serializable]
    internal sealed class LocalRaceRecordList
    {
        public List<LocalRaceRecord> records = new List<LocalRaceRecord>();
    }

    public sealed class DailyWeeklyChallengeManager : MonoBehaviour
    {
        private const string StatsKey = "PSR_Challenge_Stats_v1";
        private const string LeaderboardKey = "PSR_Local_Leaderboard_v1";
        private const string DailyKey = "PSR_Daily_Challenge_v1";
        private const string WeeklyKey = "PSR_Weekly_Challenge_v1";

        [Serializable]
        private sealed class Stats
        {
            public int totalRaces;
            public int wins;
            public int podiums;
            public int topFive;
            public float bestTime;
            public int currentWinStreak;
            public int bestWinStreak;
            public string lastRaceUtc;
            public List<string> achievements = new List<string>();
        }

        [Serializable]
        private sealed class ChallengePeriod
        {
            public string periodId;
            public int races;
            public int podiums;
            public int wins;
            public string claimed = "|";
        }

        [SerializeField] private RaceSessionManager race;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private Text boardText;
        private Stats stats;
        private ChallengePeriod daily;
        private ChallengePeriod weekly;
        private bool recordedCurrentFinish;
        private string currentUtcDate;
        private string currentIsoWeek;

        public int TotalRaces => stats != null ? stats.totalRaces : 0;
        public int TotalWins => stats != null ? stats.wins : 0;
        public int TotalPodiums => stats != null ? stats.podiums : 0;
        public float PersonalBestSeconds => stats != null ? stats.bestTime : 0f;

        public void Configure(RaceSessionManager session, PlayerProgression playerProfile, Text display)
        {
            race = session;
            progression = playerProfile;
            boardText = display;
            LoadAll();
            RefreshBoard();
        }

        private void Awake() { LoadAll(); }

        private void Update()
        {
            EnsurePeriods();
            if (race == null) { RefreshBoard(); return; }
            if (!race.IsFinished)
            {
                recordedCurrentFinish = false;
                return;
            }
            if (!recordedCurrentFinish)
            {
                recordedCurrentFinish = true;
                RecordRace(race.GetRacePosition(race.PlayerTransform), race.ElapsedSeconds);
            }
            RefreshBoard();
        }

        private static string UtcDate()
        {
            return DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        private static string IsoWeek(DateTime utc)
        {
            System.Globalization.Calendar calendar = System.Globalization.CultureInfo.InvariantCulture.Calendar;
            int week = calendar.GetWeekOfYear(utc, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            DateTime thursday = utc.AddDays(4 - (((int)utc.DayOfWeek + 6) % 7));
            return thursday.Year.ToString("0000") + "-W" + week.ToString("00");
        }

        private static ChallengePeriod LoadPeriod(string key, string id)
        {
            ChallengePeriod value = null;
            string json = PlayerPrefs.GetString(key, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try { value = JsonUtility.FromJson<ChallengePeriod>(json); }
                catch { value = null; }
            }
            if (value == null || value.periodId != id)
                value = new ChallengePeriod { periodId = id };
            value.races = Mathf.Clamp(value.races, 0, 1000000);
            value.podiums = Mathf.Clamp(value.podiums, 0, value.races);
            value.wins = Mathf.Clamp(value.wins, 0, value.podiums);
            if (string.IsNullOrEmpty(value.claimed)) value.claimed = "|";
            return value;
        }

        private static Stats LoadStats()
        {
            Stats value = null;
            string json = PlayerPrefs.GetString(StatsKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try { value = JsonUtility.FromJson<Stats>(json); }
                catch { value = null; }
            }
            if (value == null) value = new Stats();
            if (value.achievements == null) value.achievements = new List<string>();
            value.totalRaces = Mathf.Max(0, value.totalRaces);
            value.wins = Mathf.Clamp(value.wins, 0, value.totalRaces);
            value.podiums = Mathf.Clamp(value.podiums, value.wins, value.totalRaces);
            value.topFive = Mathf.Clamp(value.topFive, value.podiums, value.totalRaces);
            value.bestTime = IsValidTime(value.bestTime) ? value.bestTime : 0f;
            value.currentWinStreak = Mathf.Max(0, value.currentWinStreak);
            value.bestWinStreak = Mathf.Max(value.currentWinStreak, value.bestWinStreak);
            return value;
        }

        private void LoadAll()
        {
            stats = LoadStats();
            EnsurePeriods();
        }

        private void EnsurePeriods()
        {
            string date = UtcDate();
            string week = IsoWeek(DateTime.UtcNow);
            if (date != currentUtcDate)
            {
                currentUtcDate = date;
                daily = LoadPeriod(DailyKey, date);
            }
            if (week != currentIsoWeek)
            {
                currentIsoWeek = week;
                weekly = LoadPeriod(WeeklyKey, week);
            }
            if (stats == null) stats = LoadStats();
        }

        private static bool IsValidTime(float seconds)
        {
            return !float.IsNaN(seconds) && !float.IsInfinity(seconds) && seconds > 0f && seconds < 86400f;
        }

        private void RecordRace(int position, float seconds)
        {
            if (position < 1 || position > 100 || !IsValidTime(seconds)) return;
            EnsurePeriods();
            stats.totalRaces = SafeAdd(stats.totalRaces, 1);
            if (position == 1)
            {
                stats.wins = SafeAdd(stats.wins, 1);
                stats.currentWinStreak = SafeAdd(stats.currentWinStreak, 1);
                stats.bestWinStreak = Mathf.Max(stats.bestWinStreak, stats.currentWinStreak);
            }
            else stats.currentWinStreak = 0;
            if (position <= 3) stats.podiums = SafeAdd(stats.podiums, 1);
            if (position <= 5) stats.topFive = SafeAdd(stats.topFive, 1);
            if (stats.bestTime <= 0f || seconds < stats.bestTime) stats.bestTime = seconds;
            stats.lastRaceUtc = DateTime.UtcNow.ToString("o");
            daily.races = SafeAdd(daily.races, 1);
            weekly.races = SafeAdd(weekly.races, 1);
            if (position <= 3)
            {
                daily.podiums = SafeAdd(daily.podiums, 1);
                weekly.podiums = SafeAdd(weekly.podiums, 1);
            }
            if (position == 1)
            {
                daily.wins = SafeAdd(daily.wins, 1);
                weekly.wins = SafeAdd(weekly.wins, 1);
            }
            SaveAll();
            UpdateLeaderboard(seconds);
            EvaluateAchievements();
            TryClaimDaily("finish", daily.races >= 1, 200, 5);
            TryClaimDaily("podium", daily.podiums >= 2, 400, 10);
            TryClaimDaily("win", daily.wins >= 1, 600, 15);
            TryClaimWeekly("races", weekly.races >= 5, 1000, 20);
            TryClaimWeekly("podiums", weekly.podiums >= 3, 1500, 30);
            TryClaimWeekly("wins", weekly.wins >= 3, 2000, 40);
            SaveAll();
        }

        private void EvaluateAchievements()
        {
            if (progression == null || stats == null) return;
            TryUnlockAchievement("first_race", stats.totalRaces >= 1, 100, 3);
            TryUnlockAchievement("first_win", stats.wins >= 1, 250, 5);
            TryUnlockAchievement("podium_10", stats.podiums >= 10, 500, 10);
            TryUnlockAchievement("races_25", stats.totalRaces >= 25, 750, 15);
            TryUnlockAchievement("wins_10", stats.wins >= 10, 1000, 20);
            TryUnlockAchievement("personal_best_90", stats.bestTime > 0f && stats.bestTime <= 90f, 1200, 25);
        }

        private void TryUnlockAchievement(string id, bool condition, int cash, int reputation)
        {
            if (!condition || stats.achievements.Contains(id)) return;
            if (progression.TryAwardUniqueReward("achievement:" + id, cash, reputation))
            {
                stats.achievements.Add(id);
                SaveAll();
            }
        }

        private string GetProfileRank()
        {
            int score = stats.totalRaces + stats.wins * 3 + stats.podiums * 2;
            int level = Mathf.Clamp(1 + score / 10, 1, 50);
            if (level >= 40) return "LEGEND " + level;
            if (level >= 25) return "ELITE " + level;
            if (level >= 12) return "PRO " + level;
            if (level >= 5) return "RISING " + level;
            return "ROOKIE " + level;
        }

        private string GetTrophyRoomText()
        {
            string[] ids = { "first_race", "first_win", "podium_10", "races_25", "wins_10", "personal_best_90" };
            string[] names = { "FIRST RACE", "FIRST WIN", "10 PODIUMS", "25 RACES", "10 WINS", "SUB-90 SECOND PB" };
            System.Text.StringBuilder result = new System.Text.StringBuilder("TROPHY ROOM");
            for (int i = 0; i < ids.Length; i++)
                result.Append("\n").Append(stats.achievements.Contains(ids[i]) ? "[GOLD] " : "[LOCKED] ").Append(names[i]);
            return result.ToString();
        }

        private static int SafeAdd(int current, int amount)
        {
            long total = (long)Mathf.Max(0, current) + Mathf.Max(0, amount);
            return total > int.MaxValue ? int.MaxValue : (int)total;
        }

        private static bool IsClaimed(ChallengePeriod period, string id)
        {
            return period != null && period.claimed.Contains("|" + id + "|");
        }

        private void TryClaimDaily(string id, bool complete, int cash, int reputation)
        {
            if (!complete || progression == null || IsClaimed(daily, id)) return;
            if (progression.TryAwardUniqueReward("daily:" + daily.periodId.Replace("-", string.Empty) + ":" + id, cash, reputation))
                daily.claimed += id + "|";
        }

        private void TryClaimWeekly(string id, bool complete, int cash, int reputation)
        {
            if (!complete || progression == null || IsClaimed(weekly, id)) return;
            if (progression.TryAwardUniqueReward("weekly:" + weekly.periodId.Replace("-", string.Empty) + ":" + id, cash, reputation))
                weekly.claimed += id + "|";
        }

        private void SaveAll()
        {
            PlayerPrefs.SetString(StatsKey, JsonUtility.ToJson(stats));
            if (daily != null) PlayerPrefs.SetString(DailyKey, JsonUtility.ToJson(daily));
            if (weekly != null) PlayerPrefs.SetString(WeeklyKey, JsonUtility.ToJson(weekly));
            PlayerPrefs.Save();
        }

        private void UpdateLeaderboard(float seconds)
        {
            LocalRaceRecordList board = LoadLeaderboard();
            board.records.Add(new LocalRaceRecord
            {
                label = "PLAYER",
                seconds = seconds,
                recordedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd")
            });
            board.records.Sort((a, b) => a.seconds.CompareTo(b.seconds));
            if (board.records.Count > 10) board.records.RemoveRange(10, board.records.Count - 10);
            PlayerPrefs.SetString(LeaderboardKey, JsonUtility.ToJson(board));
            PlayerPrefs.Save();
        }

        private static LocalRaceRecordList LoadLeaderboard()
        {
            LocalRaceRecordList value = null;
            string json = PlayerPrefs.GetString(LeaderboardKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try { value = JsonUtility.FromJson<LocalRaceRecordList>(json); }
                catch { value = null; }
            }
            if (value == null || value.records == null) value = new LocalRaceRecordList();
            value.records.RemoveAll(item => item == null || !IsValidTime(item.seconds));
            return value;
        }

        private static string FormatTime(float seconds)
        {
            return seconds > 0f ? RaceSessionManager.FormatTime(seconds) : "--:--.--";
        }

        private void RefreshBoard()
        {
            if (boardText == null || stats == null) return;
            EnsurePeriods();
            LocalRaceRecordList board = LoadLeaderboard();
            string text = "DAILY CHALLENGES  [" + daily.periodId + "]"
                + "\nFinish 1 race: " + Mathf.Min(1, daily.races) + "/1  " + (IsClaimed(daily, "finish") ? "CLAIMED" : "Rs 200")
                + "\nGet 2 podiums: " + Mathf.Min(2, daily.podiums) + "/2  " + (IsClaimed(daily, "podium") ? "CLAIMED" : "Rs 400")
                + "\nWin 1 race: " + Mathf.Min(1, daily.wins) + "/1  " + (IsClaimed(daily, "win") ? "CLAIMED" : "Rs 600")
                + "\nWEEKLY CHALLENGES  [" + weekly.periodId + "]"
                + "\nFinish 5 races: " + Mathf.Min(5, weekly.races) + "/5  " + (IsClaimed(weekly, "races") ? "CLAIMED" : "Rs 1,000")
                + "\nGet 3 podiums: " + Mathf.Min(3, weekly.podiums) + "/3  " + (IsClaimed(weekly, "podiums") ? "CLAIMED" : "Rs 1,500")
                + "\nWin 3 races: " + Mathf.Min(3, weekly.wins) + "/3  " + (IsClaimed(weekly, "wins") ? "CLAIMED" : "Rs 2,000")
                + "\nSTATS  RACES " + stats.totalRaces + " | WINS " + stats.wins + " | PODIUMS " + stats.podiums + " | PB " + FormatTime(stats.bestTime)
                + "\nPROFILE  " + GetProfileRank() + " | STREAK " + stats.currentWinStreak + " | BEST " + stats.bestWinStreak\n                + "\n" + GetTrophyRoomText()\n                + "\nLOCAL TOP 10";
            for (int i = 0; i < board.records.Count; i++)
                text += "\n" + (i + 1) + ". " + FormatTime(board.records[i].seconds) + "  " + board.records[i].recordedUtc;
            boardText.text = text;
        }
    }
}