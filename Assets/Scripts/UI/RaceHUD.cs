using UnityEngine;
using UnityEngine.UI;
namespace PakistanStreetRacing
{
    public sealed class RaceHUD : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private Text timerText;
        [SerializeField] private Text statusText;
        public void Configure(RaceSessionManager session, Text timer, Text status)
        {
            race = session; timerText = timer; statusText = status;
        }
        private void Update()
        {
            if (race == null) return;
            if (timerText != null) timerText.text = !race.HasStarted && !race.IsFinished
                ? "START IN " + Mathf.CeilToInt(race.CountdownRemaining).ToString()
                : RaceSessionManager.FormatTime(race.ElapsedSeconds);
            if (statusText != null) statusText.text = race.Status;
        }
    }
}
