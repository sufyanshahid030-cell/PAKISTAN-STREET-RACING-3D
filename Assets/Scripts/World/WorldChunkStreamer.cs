using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Distance-based activation for authored open-world district chunks.</summary>
    public sealed class WorldChunkStreamer : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;
        [SerializeField] private Transform[] chunks = new Transform[0];
        [SerializeField, Min(80f)] private float loadDistance = 360f;
        [SerializeField, Min(20f)] private float unloadBuffer = 100f;
        [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;
        private float nextRefresh;

        private void OnValidate()
        {
            loadDistance = SafeFinite(loadDistance, 360f, 80f, 5000f);
            unloadBuffer = SafeFinite(unloadBuffer, 100f, 20f, 2000f);
            refreshInterval = SafeFinite(refreshInterval, 0.5f, 0.1f, 10f);
        }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

        public void Configure(Transform target, Transform[] districtChunks, float radius)
        {
            followTarget = target;
            chunks = districtChunks ?? new Transform[0];
            loadDistance = SafeFinite(radius, 360f, 80f, 5000f);
            unloadBuffer = SafeFinite(unloadBuffer, 100f, 20f, 2000f);
            refreshInterval = SafeFinite(refreshInterval, 0.5f, 0.1f, 10f);
            RefreshChunks(true);
        }

        private void LateUpdate()
        {
            if (followTarget == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) followTarget = player.transform;
                else if (Camera.main != null) followTarget = Camera.main.transform;
            }
            if (followTarget == null || Time.unscaledTime < nextRefresh) return;
            refreshInterval = SafeFinite(refreshInterval, 0.5f, 0.1f, 10f);
            nextRefresh = Time.unscaledTime + refreshInterval;
            RefreshChunks(false);
        }

        private void RefreshChunks(bool force)
        {
            if (followTarget == null || chunks == null) return;
            loadDistance = SafeFinite(loadDistance, 360f, 80f, 5000f);
            unloadBuffer = SafeFinite(unloadBuffer, 100f, 20f, 2000f);
            float unloadDistance = loadDistance + unloadBuffer;
            float loadSqr = loadDistance * loadDistance;
            float unloadSqr = unloadDistance * unloadDistance;
            for (int i = 0; i < chunks.Length; i++)
            {
                Transform chunk = chunks[i];
                // A malformed chunk list must never deactivate the streamer or player.
                if (chunk == null || chunk == transform || transform.IsChildOf(chunk) ||
                    chunk == followTarget || followTarget.IsChildOf(chunk)) continue;
                float distanceSqr = (chunk.position - followTarget.position).sqrMagnitude;
                bool shouldBeActive = chunk.gameObject.activeSelf
                    ? distanceSqr <= unloadSqr
                    : distanceSqr <= loadSqr;
                if (force || chunk.gameObject.activeSelf != shouldBeActive)
                    chunk.gameObject.SetActive(shouldBeActive);
            }
        }
    }
}