using System;

namespace PakistanStreetRacing
{
    [Serializable]
    public struct RaceModeRuleset
    {
        public GameMode mode;
        public int laps;
        public int checkpointCount;
        public bool hasOpponents;
        public bool awardsCareerProgress;
        public RaceModeRuleset(GameMode mode, int laps, int gates, bool opponents, bool career)
        { this.mode = mode; this.laps = laps; checkpointCount = gates; hasOpponents = opponents; awardsCareerProgress = career; }
    }

    public static class RaceModeRules
    {
        public static RaceModeRuleset Get(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Circuit: return new RaceModeRuleset(mode, 3, 6, true, true);
                case GameMode.Championship: return new RaceModeRuleset(mode, 3, 6, true, true);
                case GameMode.StreetRace: return new RaceModeRuleset(mode, 1, 8, true, true);
                case GameMode.QuickRace: return new RaceModeRuleset(mode, 2, 6, true, true);
                case GameMode.TimeTrial: return new RaceModeRuleset(mode, 1, 8, false, false);
                case GameMode.Drag: return new RaceModeRuleset(mode, 1, 2, true, false);
                case GameMode.Drift: return new RaceModeRuleset(mode, 1, 1, false, false);
                case GameMode.Parking: return new RaceModeRuleset(mode, 1, 1, false, false);
                case GameMode.PoliceChase: return new RaceModeRuleset(mode, 1, 1, false, false);
                case GameMode.DrivingChallenges: return new RaceModeRuleset(mode, 1, 4, false, false);
                case GameMode.OnlineRace:
                case GameMode.PrivateFriendMatch: return new RaceModeRuleset(mode, 3, 6, true, false);
                default: return new RaceModeRuleset(mode, 1, 4, false, true);
            }
        }

        public static bool IsPlayableOffline(GameMode mode)
        {
            return Enum.IsDefined(typeof(GameMode), mode) &&
                mode != GameMode.OnlineRace && mode != GameMode.PrivateFriendMatch;
        }

        public static bool Validate(RaceModeRuleset rules, out string error)
        {
            if (!Enum.IsDefined(typeof(GameMode), rules.mode))
            { error = "Unknown game mode."; return false; }
            if (rules.checkpointCount < 1) { error = "Checkpoint count must be positive."; return false; }
            if (rules.laps < 1) { error = "Lap count must be positive."; return false; }
            if ((rules.mode == GameMode.TimeTrial || rules.mode == GameMode.Drift ||
                 rules.mode == GameMode.Parking || rules.mode == GameMode.PoliceChase) && rules.hasOpponents)
            { error = "Solo challenge mode cannot require race opponents."; return false; }
            if ((rules.mode == GameMode.OnlineRace || rules.mode == GameMode.PrivateFriendMatch) && rules.awardsCareerProgress)
            { error = "Network modes must not award offline career progress without verified results."; return false; }
            error = null;
            return true;
        }
    }
}