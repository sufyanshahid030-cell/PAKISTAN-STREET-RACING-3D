from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")


def test_daily_weekly_challenges_are_attached_to_prototype_race():
    builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    assert 'AddComponent<DailyWeeklyChallengeManager>()' in builder
    assert 'challengeManager.Configure(race, progression, challengeText)' in builder
    for token in ('DAILY CHALLENGES', 'WEEKLY CHALLENGES', 'LOCAL TOP 10'):
        assert token in manager


def test_challenge_periods_use_utc_day_and_iso_week_and_reset_on_rollover():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    assert 'DateTime.UtcNow.ToString("yyyy-MM-dd"' in manager
    assert 'FirstFourDayWeek' in manager and 'DayOfWeek.Monday' in manager
    assert 'if (value == null || value.periodId != id)' in manager


def test_daily_weekly_rewards_are_unique_and_claimed_only_after_progression_awards():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    assert 'TryAwardUniqueReward("daily:"' in manager
    assert 'TryAwardUniqueReward("weekly:"' in manager
    assert 'daily.claimed += id + "|"' in manager
    assert 'weekly.claimed += id + "|"' in manager
    assert 'public bool TryAwardUniqueReward(string rewardId' in progression


def test_player_race_statistics_and_personal_best_are_persisted_locally():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    for token in ('totalRaces', 'wins', 'podiums', 'topFive', 'bestTime', 'currentWinStreak', 'bestWinStreak'):
        assert token in manager
    assert 'PlayerPrefs.SetString(StatsKey, JsonUtility.ToJson(stats))' in manager
    assert 'stats.bestTime = seconds' in manager


def test_local_leaderboard_is_bounded_sorted_and_not_online_claimed():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    assert 'board.records.Sort((a, b) => a.seconds.CompareTo(b.seconds))' in manager
    assert 'if (board.records.Count > 10) board.records.RemoveRange(10, board.records.Count - 10)' in manager
    assert 'PlayerPrefs.SetString(LeaderboardKey' in manager
    assert 'ONLINE LEADERBOARD' not in manager


def test_invalid_race_times_and_positions_do_not_pollute_challenge_stats():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    assert 'position < 1 || position > 100 || !IsValidTime(seconds)' in manager
    assert 'seconds > 0f && seconds < 86400f' in manager


def test_profile_rank_and_trophy_room_unlocks_are_persisted_and_rewarded_once():
    manager = read("Assets/Scripts/Progression/DailyWeeklyChallengeManager.cs")
    assert "public List<string> achievements = new List<string>()" in manager
    assert "EvaluateAchievements();" in manager
    assert 'TryUnlockAchievement("first_race", stats.totalRaces >= 1' in manager
    assert 'TryUnlockAchievement("personal_best_90", stats.bestTime > 0f && stats.bestTime <= 90f' in manager
    assert 'progression.TryAwardUniqueReward("achievement:" + id' in manager
    assert 'stats.achievements.Add(id)' in manager
    assert 'GetProfileRank()' in manager and 'GetTrophyRoomText()' in manager


def test_unique_bonus_rewards_do_not_inflate_actual_race_win_count():
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    start = progression.index("public bool TryAwardUniqueReward")
    end = progression.index("public void AwardDrift", start)
    method = progression[start:end]
    assert "Reputation = AddNonNegative(Reputation, reputationReward);" in method
    assert "Wins = AddNonNegative(Wins, 1);" not in method
