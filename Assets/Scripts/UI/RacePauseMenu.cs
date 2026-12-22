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
        private float previousTimeScale = 1f;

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
            // Restore the time scale that existed before this component paused
            // gameplay; never assume another menu's pause should be cleared.
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = previousTimeScale;
                if (panel != null) panel.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (isPaused) Time.timeScale = previousTimeScale;
            isPaused = false;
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
            if (paused)
            {
                if (!isPaused)
                {
                    previousTimeScale = Mathf.Max(0f, Time.timeScale);
                    isPaused = true;
                    if (race != null && race.PlayerTransform != null)
                    {
                        MobileVehicleInput mobileInput = race.PlayerTransform.GetComponent<MobileVehicleInput>();
                        if (mobileInput != null)
                            mobileInput.ReleaseAll();
                        else
                        {
                            ArcadeVehicleController vehicle = race.PlayerTransform.GetComponent<ArcadeVehicleController>();
                            if (vehicle != null) vehicle.ClearInputs();
                            NitroBoostController nitro = race.PlayerTransform.GetComponent<NitroBoostController>();
                            if (nitro != null) nitro.SetBoost(false);
                        }
                    }
                    Time.timeScale = 0f;
                }
            }
            else if (isPaused)
            {
                isPaused = false;
                Time.timeScale = previousTimeScale;
            }

            if (panel != null) panel.SetActive(isPaused);
        }
    }
}