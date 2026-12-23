using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class CareerEventDefinition
    {
        public int chapter;
        public string title;
        public string district;
        public int cashReward;
        public int reputationReward;
        public int entryFee => Mathf.Clamp(cashReward / 10, 100, 2500);
        public int netCashReward => Mathf.Max(0, cashReward - entryFee);
        public float aiDifficultyMultiplier;

        public CareerEventDefinition(int chapter, string title, string district, int cashReward, int reputationReward)
        {
            this.chapter = chapter;
            this.title = title;
            this.district = district;
            this.cashReward = cashReward;
            this.reputationReward = reputationReward;
            this.aiDifficultyMultiplier = Mathf.Clamp(0.88f + chapter * 0.035f, 0.75f, 1.16f);
        }
    }

    public static class CareerEventCatalog
    {
        public static readonly CareerEventDefinition[] Events =
        {
            new CareerEventDefinition(1, "First Gear", "Old Lahore", 500, 25),
            new CareerEventDefinition(1, "Canal Sprint", "Canal Road", 650, 30),
            new CareerEventDefinition(1, "Night Practice", "Liberty Market", 800, 35),
            new CareerEventDefinition(2, "Ring Road Run", "Lahore Ring Road", 1000, 45),
            new CareerEventDefinition(2, "Rival Showdown", "Gulberg", 1200, 50),
            new CareerEventDefinition(2, "Industrial Dash", "Kot Lakhpat", 1400, 55),
            new CareerEventDefinition(3, "Capital Arrival", "Islamabad", 1700, 65),
            new CareerEventDefinition(3, "Blue Area Circuit", "Blue Area", 1900, 70),
            new CareerEventDefinition(3, "Margalla Run", "Margalla Road", 2200, 80),
            new CareerEventDefinition(4, "Port City Rush", "Karachi", 2500, 90),
            new CareerEventDefinition(4, "Seaview Sprint", "Clifton", 2800, 100),
            new CareerEventDefinition(4, "Harbour Challenge", "Keamari", 3200, 110),
            new CareerEventDefinition(5, "Desert Highway", "Cholistan", 3600, 120),
            new CareerEventDefinition(5, "Fort Road Rally", "Bahawalpur", 4000, 135),
            new CareerEventDefinition(5, "Dustline Duel", "Derawar", 4500, 150),
            new CareerEventDefinition(6, "Mountain Approach", "Abbottabad", 5000, 165),
            new CareerEventDefinition(6, "Valley Run", "Swat", 5600, 180),
            new CareerEventDefinition(6, "Highland Challenge", "Naran", 6200, 200),
            new CareerEventDefinition(7, "Northern Pass", "Karakoram Highway", 7000, 220),
            new CareerEventDefinition(7, "Hunza Sprint", "Hunza", 7800, 240),
            new CareerEventDefinition(7, "Summit Trial", "Khunjerab", 8600, 260),
            new CareerEventDefinition(8, "National Final", "Islamabad Grand Circuit", 10000, 300),
            new CareerEventDefinition(8, "Champion's Run", "Lahore Grand Boulevard", 12500, 350),
            new CareerEventDefinition(8, "Pakistan Street Legend", "National Street Circuit", 20000, 500)
        };

        public static CareerEventDefinition Get(int completedEvents)
        {
            if (Events == null || Events.Length == 0 || completedEvents >= Events.Length) return null;
            int index = (completedEvents < 0 ? 0 : completedEvents);
            return Events[index];
        }

        public static bool IsComplete(int completedEvents) =>
            Events == null || Events.Length == 0 || completedEvents >= Events.Length;

        public static bool ValidateCatalog(out string error)
        {
            if (Events == null || Events.Length != 24) { error = "Expected exactly 24 career events."; return false; }
            bool[] chaptersSeen = new bool[9];
            for (int i = 0; i < Events.Length; i++)
            {
                CareerEventDefinition item = Events[i];
                if (item == null || item.chapter < 1 || item.chapter > 8 ||
                    string.IsNullOrEmpty(item.title) || string.IsNullOrEmpty(item.district) ||
                    item.cashReward < 0 || item.reputationReward < 0 ||
                    float.IsNaN(item.aiDifficultyMultiplier) || float.IsInfinity(item.aiDifficultyMultiplier) ||
                    item.aiDifficultyMultiplier < 0.75f || item.aiDifficultyMultiplier > 1.25f)
                { error = "Career event " + (i + 1) + " has invalid event data."; return false; }
                chaptersSeen[item.chapter] = true;
                if (i > 0 && item.chapter < Events[i - 1].chapter)
                { error = "Career events must be ordered by chapter."; return false; }
            }
            for (int chapter = 1; chapter <= 8; chapter++)
            {
                if (!chaptersSeen[chapter])
                { error = "Career catalog is missing chapter " + chapter + "."; return false; }
            }
            error = null;
            return true;
        }
    }
}