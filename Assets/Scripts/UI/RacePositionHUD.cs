using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class RacePositionHUD : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private Transform player;
        [SerializeField] private Text positionText;

        public void Configure(RaceSessionManager session, Transform playerRoot, Text label)
        {
            race = session;
            player = playerRoot;
            positionText = label;
        }

        private void Update()
        {
            if (race == null || player == null || positionText == null) return;
            int position = race.GetRacePosition(player);
            positionText.text = position > 0 ? "POSITION  " + position + " / " + race.CompetitorCount : "POSITION  --";
        }
    }
}
