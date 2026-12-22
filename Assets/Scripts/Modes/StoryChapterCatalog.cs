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
        public string rivalName;
        public string introLine;
        public string outroLine;
        public string eventType;
        public int cashReward;
        public int reputationReward;

        public StoryChapterDefinition(int chapter, string title, string district, string objective, int cash, int reputation, string rival, string intro, string outro, string type)
        {
            this.chapter = chapter;
            this.title = title;
            this.district = district;
            this.objective = objective;
            rivalName = rival;
            introLine = intro;
            outroLine = outro;
            eventType = type;
            cashReward = cash;
            reputationReward = reputation;
        }
    }

    public static class StoryChapterCatalog
    {
        public static readonly StoryChapterDefinition[] Chapters =
        {
            new StoryChapterDefinition(1, "The First Invitation", "Old Lahore", "Win your first underground street race.", 1000, 50, "Dani", "A new driver? Prove you belong on these streets.", "You have the pace. The city is starting to notice.", "Street Race"),
            new StoryChapterDefinition(2, "A Rival Appears", "Gulberg", "Beat the local rival and earn respect.", 1800, 75, "Hamza", "Hamza controls the night runs. He has challenged you.", "That was close. This rivalry is only beginning.", "Circuit"),
            new StoryChapterDefinition(3, "Capital Pressure", "Islamabad", "Complete the capital city challenge.", 2500, 100, "Areeb", "The capital crew wants to test your consistency.", "You handled the pressure. New roads are waiting.", "Time Trial"),
            new StoryChapterDefinition(4, "Port City Deal", "Karachi", "Win the night sprint by the harbour.", 3500, 130, "Shahzaib", "A harbour deal depends on one clean sprint.", "The port crew accepts your result. Keep moving.", "Drag"),
            new StoryChapterDefinition(5, "Desert Promise", "Cholistan", "Survive the desert run and finish first.", 4500, 160, "Mikaal", "Heat and loose roads make this a different race.", "You kept control when the road turned rough.", "Street Race"),
            new StoryChapterDefinition(6, "Mountain Warning", "Swat", "Conquer the mountain road challenge.", 6000, 200, "Zarar", "The mountain route rewards patience, not bravado.", "You made it through the valley. The north is open.", "Driving Challenge"),
            new StoryChapterDefinition(7, "The Northern Run", "Hunza", "Defeat the northern crew.", 8000, 260, "Rayan", "The northern crew has one final test for you.", "You earned their respect. One final race remains.", "Circuit"),
            new StoryChapterDefinition(8, "Pakistan Street Legend", "Lahore Grand Boulevard", "Win the national final and become a street legend.", 15000, 500, "National Champion", "Everything you built leads to this national final.", "You are the Pakistan Street Racing champion.", "Championship")
        };

        public static StoryChapterDefinition Get(int index)
        {
            return Chapters[Math.Max(0, Math.Min(Chapters.Length - 1, index))];
        }

        private static bool IsSupportedEventType(string eventType)
        {
            return eventType == "Street Race" || eventType == "Circuit" || eventType == "Time Trial" ||
                eventType == "Drag" || eventType == "Driving Challenge" || eventType == "Championship" ||
                eventType == "Drift" || eventType == "Parking" || eventType == "Police Chase";
        }

        public static bool ValidateCatalog(out string error)
        {
            if (Chapters == null || Chapters.Length != 8) { error = "Expected exactly eight story chapters."; return false; }
            for (int i = 0; i < Chapters.Length; i++)
            {
                StoryChapterDefinition chapter = Chapters[i];
                if (chapter == null || chapter.chapter != i + 1 ||
                    string.IsNullOrEmpty(chapter.title) || string.IsNullOrEmpty(chapter.district) ||
                    string.IsNullOrEmpty(chapter.objective) || string.IsNullOrEmpty(chapter.rivalName) ||
                    string.IsNullOrEmpty(chapter.introLine) || string.IsNullOrEmpty(chapter.outroLine) ||
                    !IsSupportedEventType(chapter.eventType) || chapter.cashReward < 0 || chapter.reputationReward < 0)
                { error = "Story chapter " + (i + 1) + " has incomplete or invalid mission data."; return false; }
            }
            error = null;
            return true;
        }
    }
}