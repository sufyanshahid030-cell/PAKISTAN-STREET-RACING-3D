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

        public void Configure(Transform target, Transform[] districtChunks, float radius)
        {
            followTarget = target;
            chunks = districtChunks ?? new Transform[0];
            loadDistance = Mathf.Max(80f, radius);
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
            nextRefresh = Time.unscaledTime + Mathf.Max(0.1f, refreshInterval);
            RefreshChunks(false);
        }

        private void RefreshChunks(bool force)
        {
            if (followTarget == null || chunks == null) return;
            float loadSqr = loadDistance * loadDistance;
            float unloadSqr = (loadDistance + unloadBuffer) * (loadDistance + unloadBuffer);
            for (int i = 0; i < chunks.Length; i++)
            {
                Transform chunk = chunks[i];
                if (chunk == null) continue;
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