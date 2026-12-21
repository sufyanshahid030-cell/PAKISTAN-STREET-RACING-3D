using UnityEngine;

namespace PakistanStreetRacing
{
    public enum TrafficSignalState { Green, Yellow, Red }

    /// <summary>
    /// Lightweight timed traffic signal. Place a non-trigger stop-line collider
    /// carrying this component across the lane so waypoint AI can obey it.
    /// </summary>
    public sealed class TrafficSignalController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float greenDuration = 12f;
        [SerializeField, Min(1f)] private float yellowDuration = 3f;
        [SerializeField, Min(1f)] private float redDuration = 12f;
        [SerializeField, Min(0f)] private float startOffset;
        [SerializeField] private bool startOnGreen = true;
        [SerializeField] private GameObject greenLamp;
        [SerializeField] private GameObject yellowLamp;
        [SerializeField] private GameObject redLamp;

        private float elapsed;
        private TrafficSignalState state;

        public TrafficSignalState State => state;
        public bool RequiresStop => state != TrafficSignalState.Green;
        public float CycleDuration => Mathf.Max(1f, greenDuration) + Mathf.Max(1f, yellowDuration) + Mathf.Max(1f, redDuration);

        private void OnEnable()
        {
            elapsed = Mathf.Max(0f, startOffset);
            if (!startOnGreen) elapsed += Mathf.Max(1f, greenDuration) + Mathf.Max(1f, yellowDuration);
            UpdateState(true);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            UpdateState(false);
        }

        public void Configure(float greenSeconds, float yellowSeconds, float redSeconds,
            GameObject greenVisual = null, GameObject yellowVisual = null, GameObject redVisual = null,
            float phaseOffset = 0f)
        {
            greenDuration = Mathf.Max(1f, greenSeconds);
            yellowDuration = Mathf.Max(1f, yellowSeconds);
            redDuration = Mathf.Max(1f, redSeconds);
            greenLamp = greenVisual;
            yellowLamp = yellowVisual;
            redLamp = redVisual;
            startOffset = Mathf.Max(0f, phaseOffset);
            elapsed = startOffset;
            UpdateState(true);
        }

        private void UpdateState(bool force)
        {
            greenDuration = Mathf.Max(1f, greenDuration);
            yellowDuration = Mathf.Max(1f, yellowDuration);
            redDuration = Mathf.Max(1f, redDuration);
            float cycle = CycleDuration;
            float time = Mathf.Repeat(elapsed, cycle);
            TrafficSignalState next = time < greenDuration ? TrafficSignalState.Green
                : time < greenDuration + yellowDuration ? TrafficSignalState.Yellow
                : TrafficSignalState.Red;
            if (!force && next == state) return;
            state = next;
            if (greenLamp != null) greenLamp.SetActive(state == TrafficSignalState.Green);
            if (yellowLamp != null) yellowLamp.SetActive(state == TrafficSignalState.Yellow);
            if (redLamp != null) redLamp.SetActive(state == TrafficSignalState.Red);
        }
    }
}
