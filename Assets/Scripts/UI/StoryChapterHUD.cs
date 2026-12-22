using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class StoryChapterHUD : MonoBehaviour
    {
        [SerializeField] private StoryChapterController story;
        [SerializeField] private Text chapterLabel;
        [SerializeField] private Button startButton;

        public void Configure(StoryChapterController controller, Text label, Button start)
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartChapter);
            story = controller;
            chapterLabel = label;
            startButton = start;
            if (startButton != null) startButton.onClick.AddListener(StartChapter);
        }

        private void OnDestroy()
        {
            if (startButton != null) startButton.onClick.RemoveListener(StartChapter);
        }

        private void StartChapter()
        {
            if (story != null) story.StartChapter();
        }

        private void Update()
        {
            if (story == null) return;
            if (chapterLabel != null)
            {
                if (story.IsComplete) chapterLabel.text = story.Status + "\n" + story.OutroLine;
                else if (story.Current == null) chapterLabel.text = story.Status;
                else chapterLabel.text = "STORY " + (story.CompletedChapters + 1) + "/8 | " +
                    story.Current.title + " - " + story.Current.district + "\n" +
                    "RIVAL: " + story.RivalName + " | EVENT: " + story.EventType + "\n" +
                    story.IntroLine + "\n" + story.Current.objective + "\n" + story.Status;
            }
            if (startButton != null)
            {
                Text label = startButton.GetComponentInChildren<Text>();
                if (label != null) label.text = story.IsComplete ? "STORY COMPLETE" : story.IsStarted ? "MISSION ACTIVE" : "START STORY MISSION";
                startButton.interactable = story.CanStart;
            }
        }
    }
}