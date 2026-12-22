using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    public enum GameMode
    {
        Career, Story, FreeRoam, QuickRace, Circuit, StreetRace, Drift, Drag,
        TimeTrial, PoliceChase, Championship, OnlineRace, PrivateFriendMatch,
        DrivingChallenges, Parking
    }

    [Serializable]
    public sealed class GameModeInfo
    {
        public GameMode mode;
        public string title;
        public string description;
        public bool requiresNetwork;
        public GameModeInfo(GameMode mode, string title, string description, bool requiresNetwork = false)
        {
            this.mode = mode; this.title = title; this.description = description; this.requiresNetwork = requiresNetwork;
        }
    }

    public static class GameModeCatalog
    {
        public static readonly GameModeInfo[] All =
        {
            new GameModeInfo(GameMode.Career,"Career","Progress through events, earn cash and unlock cars."),
            new GameModeInfo(GameMode.Story,"Story","Play the planned eight-chapter street racing story."),
            new GameModeInfo(GameMode.FreeRoam,"Free Roam","Explore the available open-world districts."),
            new GameModeInfo(GameMode.QuickRace,"Quick Race","Start a short race with selected settings."),
            new GameModeInfo(GameMode.Circuit,"Circuit","Race multiple laps around a closed route."),
            new GameModeInfo(GameMode.StreetRace,"Street Race","Compete on point-to-point city routes."),
            new GameModeInfo(GameMode.Drift,"Drift","Build drift score through controlled slides."),
            new GameModeInfo(GameMode.Drag,"Drag","Race straight-line acceleration and reaction."),
            new GameModeInfo(GameMode.TimeTrial,"Time Trial","Beat a target time without opponents."),
            new GameModeInfo(GameMode.PoliceChase,"Police Chase","Escape pursuit in a dedicated chase event."),
            new GameModeInfo(GameMode.Championship,"Championship","Combine event results into a series score."),
            new GameModeInfo(GameMode.OnlineRace,"Online Race","Race other players when a verified service is configured.",true),
            new GameModeInfo(GameMode.PrivateFriendMatch,"Private Friend Match","Invite friends through a configured multiplayer service.",true),
            new GameModeInfo(GameMode.DrivingChallenges,"Driving Challenges","Complete skill, speed and control objectives."),
            new GameModeInfo(GameMode.Parking,"Parking","Complete precision parking layouts.")
        };

        public static string GetAvailabilityLabel(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.OnlineRace:
                case GameMode.PrivateFriendMatch: return "ONLINE SERVICE REQUIRED";
                case GameMode.Career: return "CAREER PROTOTYPE";
                case GameMode.Story: return "STORY PROTOTYPE";
                case GameMode.FreeRoam: return "WORLD PROTOTYPE";
                case GameMode.QuickRace:
                case GameMode.Circuit:
                case GameMode.StreetRace: return "RACE PROTOTYPE";
                case GameMode.DrivingChallenges: return "IN DEVELOPMENT";
                case GameMode.Drift:
                case GameMode.Drag:
                case GameMode.TimeTrial:
                case GameMode.PoliceChase:
                case GameMode.Championship:
                case GameMode.Parking: return "PROTOTYPE READY";
                default: return "NOT AVAILABLE";
            }
        }

        public static GameModeInfo Get(GameMode mode)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].mode == mode) return All[i];
            return All[0];
        }

        public static GameModeInfo[] GetOfflineModes()
        {
            int count = 0;
            for (int i = 0; i < All.Length; i++) if (!All[i].requiresNetwork) count++;
            GameModeInfo[] result = new GameModeInfo[count];
            int index = 0;
            for (int i = 0; i < All.Length; i++)
                if (!All[i].requiresNetwork) result[index++] = All[i];
            return result;
        }

        public static bool ValidateCatalog(out string error)
        {
            int enumCount = Enum.GetValues(typeof(GameMode)).Length;
            if (All == null || All.Length != 15 || enumCount != All.Length)
            { error = "Expected exactly 15 game modes with one catalog entry per enum value."; return false; }
            bool[] seen = new bool[enumCount];
            for (int i = 0; i < All.Length; i++)
            {
                GameModeInfo item = All[i];
                int index = (int)item.mode;
                if (index < 0 || index >= seen.Length || seen[index])
                { error = "Duplicate or invalid game mode entry."; return false; }
                if (string.IsNullOrEmpty(item.title) || string.IsNullOrEmpty(item.description))
                { error = "Every game mode needs a title and description."; return false; }
                if ((item.mode == GameMode.OnlineRace || item.mode == GameMode.PrivateFriendMatch) && !item.requiresNetwork)
                { error = "Online modes must be marked as network-required."; return false; }
                seen[index] = true;
            }
            error = null;
            return true;
        }
    }
}