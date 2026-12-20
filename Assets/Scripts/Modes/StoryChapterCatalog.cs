using System;

namespace PakistanStreetRacing
{
    [Serializable]
    public sealed class StoryChapterDefinition
    {
        public int chapter;
        public string title;
        public string district;
        public string objective;
        public int cashReward;
        public int reputationReward;

        public StoryChapterDefinition(int chapter, string title, string district, string objective, int cash, int reputation)
        {
            this.chapter = chapter;
            this.title = title;
            this.district = district;
            this.objective = objective;
            cashReward = cash;
            reputationReward = reputation;
        }
    }

    public static class StoryChapterCatalog
    {
        public static readonly StoryChapterDefinition[] Chapters =
        {
            new StoryChapterDefinition(1, "The First Invitation", "Old Lahore", "Win your first underground street race.", 1000, 50),
            new StoryChapterDefinition(2, "A Rival Appears", "Gulberg", "Beat the local rival and earn respect.", 1800, 75),
            new StoryChapterDefinition(3, "Capital Pressure", "Islamabad", "Complete the capital city challenge.", 2500, 100),
            new StoryChapterDefinition(4, "Port City Deal", "Karachi", "Win the night sprint by the harbour.", 3500, 130),
            new StoryChapterDefinition(5, "Desert Promise", "Cholistan", "Survive the desert run and finish first.", 4500, 160),
            new StoryChapterDefinition(6, "Mountain Warning", "Swat", "Conquer the mountain road challenge.", 6000, 200),
            new StoryChapterDefinition(7, "The Northern Run", "Hunza", "Defeat the northern crew.", 8000, 260),
            new StoryChapterDefinition(8, "Pakistan Street Legend", "Lahore Grand Boulevard", "Win the national final and become a street legend.", 15000, 500)
        };

        public static StoryChapterDefinition Get(int index)
        {
            return Chapters[Math.Max(0, Math.Min(Chapters.Length - 1, index))];
        }
    }
}