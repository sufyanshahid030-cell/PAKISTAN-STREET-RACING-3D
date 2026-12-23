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

def test_race_results_include_final_standings():
    race = read("Assets/Scripts/Racing/RaceSessionManager.cs")
    hud = read("Assets/Scripts/UI/RaceResultsHUD.cs")
    assert "public string GetStandingsSummary(int maximumRows = 6)" in race
    assert "ordered.Sort" in race
    assert "FINISHED" in race and "LAP " in race and "CP " in race
    assert 'race.GetStandingsSummary(8)' in hud

def test_race_position_hud_announces_overtakes_and_position_losses():
    position = read("Assets/Scripts/UI/RacePositionHUD.cs")
    assert "lastKnownPosition" in position
    assert "OVERTAKE!" in position
    assert "POSITION LOST" in position
    assert "messageUntil = Time.unscaledTime + 2.2f" in position

def test_race_countdown_locks_player_at_grid():
    race = read("Assets/Scripts/Racing/RaceSessionManager.cs")
    assert "HoldPlayerAtGrid();" in race
    assert "body.velocity = Vector3.zero;" in race
    assert "body.angularVelocity = Vector3.zero;" in race
    assert "vehicle.ClearInputs();" in race

def test_race_start_finish_presentation_is_connected_to_prototype_scene():
    builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
    presentation = read("Assets/Scripts/Racing/RaceStartFinishPresentation.cs")
    assert "RaceStartFinishPresentation>().Configure(race, car.transform)" in builder
    for token in ("CountdownRemaining", "HasStarted", "IsFinished", "AudioSource", "Emit(96)", "RACE FINISHED"):
        assert token in presentation

def test_prototype_race_has_physical_start_lights_and_checkered_finish_arch():
    builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
    presentation = read("Assets/Scripts/Racing/RaceStartFinishPresentation.cs")
    assert "CreateRaceStartGantry()" in builder
    assert "CreateRaceFinishArch()" in builder
    assert "Finish Check Tile " in builder
    assert "Start Light Red" in builder and "Start Light Amber" in builder and "Start Light Green" in builder
    assert "UpdateStartLights()" in presentation
    assert "startLights[i].enabled = i == active" in presentation

def test_race_countdown_revving_is_connected_to_player_engine_audio():
    audio = read("Assets/Scripts/Vehicle/VehicleEngineAudio.cs")
    presentation = read("Assets/Scripts/Racing/RaceStartFinishPresentation.cs")
    builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
    assert "SetRaceLaunchRev(bool active)" in audio
    assert "raceLaunchRev ? 0.52f" in audio
    assert "playerEngineAudio.SetRaceLaunchRev(" in presentation
    assert "car.AddComponent<VehicleEngineAudio>();" in builder


def test_race_position_banner_is_bound_and_only_triggers_on_position_change():
    position = read("Assets/Scripts/UI/RacePositionHUD.cs")
    builder = read("Assets/Editor/PrototypeSceneBuilder.cs")
    assert "Text overtakeLabel = null" in position
    assert "overtakeText = overtakeLabel;" in position
    assert "position != lastKnownPosition" in position
    assert "messageUntil = Time.unscaledTime + 2.2f" in position
    assert 'CreateText(canvasObject.transform, "Race Position Change"' in builder
    assert "positionHud.Configure(race, car.transform, positionText, overtakeText);" in builder
