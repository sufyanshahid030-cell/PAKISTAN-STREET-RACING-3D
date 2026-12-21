using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class RacePauseMenu : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        private bool isPaused;

        public void Configure(RaceSessionManager session, GameObject menuPanel, Button pause, Button resume, Button restart)
        {
            if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
            if (resumeButton != null) resumeButton.onClick.RemoveListener(Resume);
            if (restartButton != null) restartButton.onClick.RemoveListener(Restart);
            race = session;
            panel = menuPanel;
            pauseButton = pause;
            resumeButton = resume;
            restartButton = restart;

            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
            if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
            if (restartButton != null) restartButton.onClick.AddListener(Restart);
            if (panel != null) panel.SetActive(false);
            SetPaused(false);
        }

        private void OnDisable()
        {
            // Never leave the game frozen when the HUD or scene is disabled/unloaded.
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
            }
        }

        private void OnDestroy()
        {
            if (isPaused) Time.timeScale = 1f;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && Time.timeScale > 0.0001f && race != null && !race.IsFinished) Pause();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && Time.timeScale > 0.0001f && race != null && !race.IsFinished) Pause();
        }

        public void TogglePause()
        {
            if (isPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (race != null && race.IsFinished) return;
            SetPaused(true);
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void Restart()
        {
            SetPaused(false);
            if (race != null)
            {
                if (race.CareerRewardsEnabled) race.SetResultLabel("FREE RACE");
                race.ResetRace();
            }
        }

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (panel != null) panel.SetActive(paused);
        }
    }
}