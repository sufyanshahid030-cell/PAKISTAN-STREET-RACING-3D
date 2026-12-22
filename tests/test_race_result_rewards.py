from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_free_race_rewards_are_position_based_and_only_first_place_counts_as_win():
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    race = read("Assets/Scripts/Racing/RaceSessionManager.cs")
    assert "public bool AwardRaceResult(int finishingPosition)" in progression
    assert "finishingPosition == 1 ? 500 : finishingPosition == 2 ? 300 : finishingPosition == 3 ? 150 : 50" in progression
    assert "finishingPosition == 1 ? 25 : finishingPosition == 2 ? 15 : finishingPosition == 3 ? 8 : 2" in progression
    assert "if (finishingPosition == 1) Wins = AddNonNegative(Wins, 1);" in progression
    assert "progression.AwardRaceResult(GetRacePosition(player))" in race

def test_race_reward_receipt_is_saved_and_shown_only_for_rewarded_free_races():
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    race = read("Assets/Scripts/Racing/RaceSessionManager.cs")
    hud = read("Assets/Scripts/UI/RaceResultsHUD.cs")
    for token in ("LastRacePositionKey", "LastRaceCashRewardKey", "LastRaceReputationRewardKey",
                  "LastRacePosition { get; private set; }", "LastRaceCashReward { get; private set; }",
                  "LastRaceReputationReward { get; private set; }"):
        assert token in progression
    assert "LastRaceRewardApplied" in race
    assert "RACE REWARD" in hud and "race.LastRaceRewardApplied" in hud

def test_invalid_race_positions_do_not_grant_rewards():
    progression = read("Assets/Scripts/Progression/PlayerProgression.cs")
    assert "if (finishingPosition < 1 || finishingPosition > 100) return false;" in progression
