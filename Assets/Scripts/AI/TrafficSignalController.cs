using System.Collections.Generic;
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
        [SerializeField] private string junctionGroupId = "default";
        [SerializeField] private string approachId = "unspecified";
        [SerializeField] private GameObject greenLamp;
        [SerializeField] private GameObject yellowLamp;
        [SerializeField] private GameObject redLamp;

        private float elapsed;
        private TrafficSignalState state;
        private static TrafficSignalController prioritySignal;
        private static UnityEngine.Object priorityOwner;
        private static readonly List<TrafficSignalController> activeSignals = new List<TrafficSignalController>(64);
        private static readonly Dictionary<string, HashSet<int>> pedestrianReservations =
            new Dictionary<string, HashSet<int>>(System.StringComparer.Ordinal);

        public TrafficSignalState State => HasPedestrianReservation(junctionGroupId)
            ? TrafficSignalState.Red
            : prioritySignal != null &&
            prioritySignal.junctionGroupId == junctionGroupId
            ? (prioritySignal == this ? TrafficSignalState.Green : TrafficSignalState.Red)
            : state;
        public bool RequiresStop => State != TrafficSignalState.Green;
        public bool HasEmergencyPriority => prioritySignal == this;
        public string JunctionGroupId => junctionGroupId;
        public string ApproachId => approachId;

        public void SetApproachId(string id)
        {
            approachId = string.IsNullOrWhiteSpace(id) ? "unspecified" : id.Trim();
        }

        public bool TryAcquirePedestrianCrossing(PedestrianWalker owner)
        {
            if (owner == null || !isActiveAndEnabled || State != TrafficSignalState.Red ||
                HasEmergencyPriorityInGroup(junctionGroupId)) return false;
            HashSet<int> owners;
            if (!pedestrianReservations.TryGetValue(junctionGroupId, out owners))
            {
                owners = new HashSet<int>();
                pedestrianReservations.Add(junctionGroupId, owners);
            }
            bool added = owners.Add(owner.GetInstanceID());
            if (added) RefreshRegisteredSignals();
            return added;
        }

        public void ReleasePedestrianCrossing(PedestrianWalker owner)
        {
            if (owner == null) return;
            HashSet<int> owners;
            if (!pedestrianReservations.TryGetValue(junctionGroupId, out owners)) return;
            if (owners.Remove(owner.GetInstanceID()))
            {
                if (owners.Count == 0) pedestrianReservations.Remove(junctionGroupId);
                RefreshRegisteredSignals();
            }
        }

        public static bool HasPedestrianReservation(string groupId)
        {
            if (string.IsNullOrWhiteSpace(groupId)) return false;
            HashSet<int> owners;
            return pedestrianReservations.TryGetValue(groupId, out owners) && owners.Count > 0;
        }

        public static bool HasEmergencyPriorityInGroup(string groupId)
        {
            return prioritySignal != null && prioritySignal.isActiveAndEnabled &&
                prioritySignal.junctionGroupId == groupId;
        }

        public static TrafficSignalController FindApproach(string groupId, string approach)
        {
            for (int i = 0; i < activeSignals.Count; i++)
            {
                TrafficSignalController signal = activeSignals[i];
                if (signal != null && signal.isActiveAndEnabled &&
                    signal.junctionGroupId == groupId && signal.approachId == approach) return signal;
            }
            return null;
        }

        public void SetJunctionGroup(string groupId)
        {
            junctionGroupId = string.IsNullOrWhiteSpace(groupId) ? "default" : groupId.Trim();
            ApplyLampState();
        }

        public bool RequestEmergencyPriority(UnityEngine.Object owner)
        {
            if (owner == null || HasPedestrianReservation(junctionGroupId)) return false;
            if (priorityOwner != null && priorityOwner != owner) return false;
            priorityOwner = owner;
            prioritySignal = this;
            RefreshRegisteredSignals();
            return true;
        }

        public void ReleaseEmergencyPriority(UnityEngine.Object owner)
        {
            if (owner == null || priorityOwner != owner) return;
            priorityOwner = null;
            prioritySignal = null;
            RefreshRegisteredSignals();
        }
        public float CycleDuration => Mathf.Max(1f, greenDuration) + Mathf.Max(1f, yellowDuration) + Mathf.Max(1f, redDuration);

        private static float SafeDuration(float value, float fallback, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, 1f, maximum);
        }

        private void NormalizeSettings()
        {
            greenDuration = SafeDuration(greenDuration, 12f, 300f);
            yellowDuration = SafeDuration(yellowDuration, 3f, 60f);
            redDuration = SafeDuration(redDuration, 12f, 300f);
            startOffset = float.IsNaN(startOffset) || float.IsInfinity(startOffset)
                ? 0f : Mathf.Clamp(startOffset, 0f, 3600f);
        }

        private void OnEnable()
        {
            NormalizeSettings();
            if (!activeSignals.Contains(this)) activeSignals.Add(this);
            elapsed = startOffset;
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
            greenDuration = SafeDuration(greenSeconds, 12f, 300f);
            yellowDuration = SafeDuration(yellowSeconds, 3f, 60f);
            redDuration = SafeDuration(redSeconds, 12f, 300f);
            greenLamp = greenVisual;
            yellowLamp = yellowVisual;
            redLamp = redVisual;
            startOffset = float.IsNaN(phaseOffset) || float.IsInfinity(phaseOffset)
                ? 0f : Mathf.Clamp(phaseOffset, 0f, 3600f);
            elapsed = startOffset;
            UpdateState(true);
        }

        private void ApplyLampState()
        {
            TrafficSignalState visible = State;
            if (greenLamp != null) greenLamp.SetActive(visible == TrafficSignalState.Green);
            if (yellowLamp != null) yellowLamp.SetActive(visible == TrafficSignalState.Yellow);
            if (redLamp != null) redLamp.SetActive(visible == TrafficSignalState.Red);
        }

        private static void RefreshRegisteredSignals()
        {
            for (int i = activeSignals.Count - 1; i >= 0; i--)
            {
                if (activeSignals[i] == null) activeSignals.RemoveAt(i);
                else activeSignals[i].ApplyLampState();
            }
        }

        private void OnDisable()
        {
            activeSignals.Remove(this);
            if (prioritySignal == this)
            {
                prioritySignal = null;
                priorityOwner = null;
                RefreshRegisteredSignals();
            }
        }

        private void UpdateState(bool force)
        {
            NormalizeSettings();
            float cycle = CycleDuration;
            float time = Mathf.Repeat(elapsed, cycle);
            TrafficSignalState next = time < greenDuration ? TrafficSignalState.Green
                : time < greenDuration + yellowDuration ? TrafficSignalState.Yellow
                : TrafficSignalState.Red;
            if (!force && next == state) return;
            state = next;
            ApplyLampState();
        }
    }
}
