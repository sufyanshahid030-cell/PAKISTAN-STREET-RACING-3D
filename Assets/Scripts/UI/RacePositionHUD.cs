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

        public void Configure(RaceSessionManager session, Transform playerRoot, Text label, Text overtakeLabel = null)
        {
            race = session;
            player = playerRoot;
            positionText = label;
            overtakeText = overtakeLabel;
            lastKnownPosition = 0;
            messageUntil = 0f;
            if (overtakeText != null) overtakeText.text = string.Empty;
        }

        private void Update()
        {
            if (race == null || player == null || positionText == null) return;

            int position = race.GetRacePosition(player);
            positionText.text = position > 0
                ? "POSITION  " + position + " / " + race.CompetitorCount
                : "POSITION  --";

            if (!race.HasStarted && !race.IsFinished)
            {
                lastKnownPosition = position;
                messageUntil = 0f;
                if (overtakeText != null) overtakeText.text = string.Empty;
                return;
            }

            // Announce only an actual position change; do not restart the timer every frame.
            if (lastKnownPosition > 0 && position > 0 && position != lastKnownPosition)
            {
                if (overtakeText != null)
                {
                    overtakeText.text = position < lastKnownPosition
                        ? "OVERTAKE!  P" + position
                        : "POSITION LOST  P" + position;
                    messageUntil = Time.unscaledTime + 2.2f;
                }
            }

            if (position > 0) lastKnownPosition = position;
            if (overtakeText != null && Time.unscaledTime >= messageUntil)
                overtakeText.text = string.Empty;
        }
    }
}
