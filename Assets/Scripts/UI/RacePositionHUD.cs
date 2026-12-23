using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class RacePositionHUD : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private Transform player;
        [SerializeField] private Text positionText;
        [SerializeField] private Text overtakeText;
        private int lastKnownPosition;
        private float messageUntil;

        public void Configure(RaceSessionManager session, Transform playerRoot, Text label)
        {
            race = session;
            player = playerRoot;
            positionText = label;
            lastKnownPosition = 0;
            if (overtakeText != null) overtakeText.text = string.Empty;
        }

        private void Update()
        {
            if (race == null || player == null || positionText == null) return;
            int position = race.GetRacePosition(player);
            positionText.text = position > 0 ? "POSITION  " + position + " / " + race.CompetitorCount : "POSITION  --";
            if (!race.HasStarted && !race.IsFinished) { lastKnownPosition = position; messageUntil = 0f; if (overtakeText != null) overtakeText.text = string.Empty; return; }
            {
                if (overtakeText != null)
                {
                    overtakeText.text = position < lastKnownPosition ? "OVERTAKE!  P" + position : "POSITION LOST  P" + position;
                    messageUntil = Time.unscaledTime + 2.2f;
                }
            }
            lastKnownPosition = position;
            if (overtakeText != null && Time.unscaledTime >= messageUntil) overtakeText.text = string.Empty;
        }
    }
}
