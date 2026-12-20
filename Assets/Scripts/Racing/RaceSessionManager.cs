using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class RaceSessionManager : MonoBehaviour
    {
        [SerializeField, Min(1)] private int checkpointCount = 2;
        private int nextGate;
        private float elapsed;
        private bool finished;
        public float ElapsedSeconds => elapsed;
        public int NextGate => nextGate;
        public bool IsFinished => finished;
        public string Status { get; private set; } = "RACE IN PROGRESS";
        private void Update()
        {
            if (!finished) elapsed += Time.deltaTime;
        }
        public void Configure(int checkpoints) { checkpointCount = Mathf.Max(1, checkpoints); }
        public void TryPassGate(int gateIndex)
        {
            if (finished || gateIndex != nextGate) return;
            nextGate++;
            if (nextGate >= checkpointCount)
            {
                finished = true;
                Status = "FINISH — " + FormatTime(elapsed);
            }
            else Status = "CHECKPOINT " + nextGate + " / " + checkpointCount;
        }
        public static string FormatTime(float seconds)
        {
            int minutes = Mathf.FloorToInt(seconds / 60f);
            float remainder = seconds - minutes * 60f;
            return minutes.ToString("00") + ":" + remainder.ToString("00.00");
        }
    }
}
