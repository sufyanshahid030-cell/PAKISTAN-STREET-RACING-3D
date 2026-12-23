#!/usr/bin/env python3
"""Static Phase 7 career/story checks; does not compile or run Unity."""
from pathlib import Path
import sys

root = Path(__file__).resolve().parents[1]
files = {
    "career_catalog": root / "Assets/Scripts/Modes/CareerEventCatalog.cs",
    "story_catalog": root / "Assets/Scripts/Modes/StoryChapterCatalog.cs",
    "career_controller": root / "Assets/Scripts/Modes/CareerEventController.cs",
    "story_controller": root / "Assets/Scripts/Modes/StoryChapterController.cs",
    "progression": root / "Assets/Scripts/Progression/PlayerProgression.cs",
    "career_hud": root / "Assets/Scripts/UI/CareerEventControllerHUD.cs",
    "story_hud": root / "Assets/Scripts/UI/StoryChapterHUD.cs",
    "parking_controller": root / "Assets/Scripts/Modes/ParkingChallengeController.cs",
}
errors = []
src = {}
for key, path in files.items():
    if not path.is_file():
        errors.append(f"missing {key}: {path.relative_to(root)}")
    else:
        src[key] = path.read_text(encoding="utf-8")

checks = {
    "career_catalog": ("Events", "ValidateCatalog", "Events.Length != 24", "Events == null || Events.Length == 0 || completedEvents >= Events.Length", "cashReward", "reputationReward", "chaptersSeen", "Career catalog is missing chapter", "completedEvents >= Events.Length) return null"),
    "story_catalog": ("Chapters", "ValidateCatalog", "Chapters.Length != 8", "rivalName", "introLine", "outroLine", "eventType", "IsSupportedEventType"),
    "career_controller": ("StartNextEvent", "CompleteCareerEvent", "SetCareerRewardsEnabled(false)", "resultApplied", "CancelEvent", "OnDisable", "!race.CareerRewardsEnabled", "private bool HasValidCatalog => CareerEventCatalog.ValidateCatalog(out _)", "public bool CanStart => HasValidCatalog && Current != null && race != null", "Current == null", "!race.IsRunning", "if (eventActive && race != null)", 'race.SetResultLabel("FREE RACE")', "bool wasActive = eventActive", 'race.SetResultLabel("FREE RACE")', 'race.SetResultLabel("CAREER: " + Current.title)', "race.GetRacePosition(race.PlayerTransform)", "CAREER FAILED - ENTRY FEE LOST Rs ", "CurrentEntryFee", "CurrentNetCashReward", "progression.TrySpendCash(Current.entryFee)"),
    "story_controller": ("StartChapter", "CompleteStoryChapter", "nextChapterCount", "CompletedStoryChapters", "OnDisable", "IntroLine", "OutroLine", "!HasValidCatalog || completedChapters <= 0", "race.CareerRewardsEnabled", "private bool HasValidCatalog => StoryChapterCatalog.ValidateCatalog(out _)", "public bool CanStart => HasValidCatalog", "Current != null", "STORY DATA UNAVAILABLE", "!race.IsRunning", "if (chapterStarted && race != null)", 'race.SetResultLabel("FREE RACE")', "bool wasStarted = chapterStarted", 'race.SetResultLabel("FREE RACE")', 'race.SetResultLabel("STORY: " + Current.title)', "requiresFirstPlace", "race.GetRacePosition(race.PlayerTransform)", "STORY FAILED - FINISH FIRST"),
    "progression": ("Load()", "Save()", "TrySpendCash", "CompleteCareerEvent", "UnlockedChapter", "CompletedCareerEvents", "CompletedStoryChapters", "CompleteStoryChapter", "LegacyStoryProgressKey", "StoryChaptersKey", "AddNonNegative", "long total", "Wins = AddNonNegative(Wins, 1)", "CareerEventCatalog.ValidateCatalog(out _)", "CareerEventDefinition nextEvent = CareerEventCatalog.Get(CompletedCareerEvents)", "UnlockedChapter = Mathf.Max(UnlockedChapter, careerChapter)", "UnlockChapter(nextEvent != null ? nextEvent.chapter : completed.chapter)"),
    "career_hud": ("StartEvent", "START CAREER EVENT", "CareerEventController"),
    "story_hud": ("START STORY MISSION", "RIVAL:", "EVENT:", "StoryChapterController", "story.OutroLine", "story.Current == null"),

    "parking_controller": ("StartChallenge", "HoldProgress", "parkingRadius", "maximumAngleError", "holdSecondsRequired", "progression.AwardRace(600, 30)"),
}
for key, tokens in checks.items():
    if key in src:
        for token in tokens:
            if token not in src[key]:
                errors.append(f"{key} missing contract: {token}")

if "career_catalog" in src and src["career_catalog"].count("new CareerEventDefinition(") != 24:
    errors.append("expected exactly 24 career events")
if "story_catalog" in src and src["story_catalog"].count("new StoryChapterDefinition(") != 8:
    errors.append("expected exactly eight story chapters")
if "career_controller" in src and "progression.CompleteCareerEvent();" not in src["career_controller"]:
    errors.append("career event completion must advance progression")
if "story_controller" in src and "progression.CompleteStoryChapter(chapter.cashReward, chapter.reputationReward, nextChapterCount)" not in src["story_controller"]:
    errors.append("story reward and progress must use the atomic profile save")
if "parking_controller" in src and "RewardClaimedKey" in src["parking_controller"]:
    errors.append("parking rewards must not be globally locked after the first lifetime completion")

if errors:
    print("\\n".join("ERROR: " + item for item in errors))
    sys.exit(1)
print("Phase 7 static checks passed: 24-event career ladder, entry-fee economy, eight narrative chapters, mission start/completion, persistent progression and HUD controls.")
print("Note: scene wiring, mission route/content, cinematic presentation and Unity/Android play tests remain outstanding.")
