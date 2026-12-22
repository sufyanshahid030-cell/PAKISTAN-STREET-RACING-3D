from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def read(path):
    return (ROOT / path).read_text(encoding="utf-8")

def test_tour_mode_is_wired_into_the_playable_prototype():
    prototype = read("Assets/Editor/PrototypeSceneBuilder.cs")
    contract = read("Assets/Scripts/World/PakistanCityExperienceContract.cs")
    assert "car.AddComponent<TourModeController>();" in prototype
    assert "Relaxed Tour Mode with Scenery Photos and Selfies" in contract

def test_tour_mode_supports_photo_selfie_and_camera_restore():
    tour = read("Assets/Scripts/World/TourModeController.cs")
    camera = read("Assets/Scripts/Camera/VehicleCameraFollow.cs")
    assert "public void SetTourMode(bool enabled)" in tour
    assert "public void TakeSceneryPhoto()" in tour
    assert "public void TakeSelfie()" in tour
    assert "ScreenCapture.CaptureScreenshot(lastPhotoPath, 2)" in tour
    assert "Application.persistentDataPath" in tour
    assert "followCamera.SetPhotoComposition(subject, false)" in tour
    assert "followCamera.SetPhotoComposition(player.HumanTransform, true)" in tour
    assert "public void EndPhotoComposition()" in camera

def test_selfie_requires_player_to_be_on_foot():
    tour = read("Assets/Scripts/World/TourModeController.cs")
    assert "player.HumanTransform == null" in tour
    assert "SELFIE: EXIT THE CAR FIRST" in tour
