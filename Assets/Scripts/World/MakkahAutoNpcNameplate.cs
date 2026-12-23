using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Faces the shop NPC nameplate toward the active camera.</summary>
    public sealed class MakkahAutoNpcNameplate : MonoBehaviour
    {
        private Camera cachedCamera;

        private void LateUpdate()
        {
            if (cachedCamera == null || !cachedCamera.isActiveAndEnabled)
                cachedCamera = Camera.main;
            if (cachedCamera == null) return;

            Vector3 direction = cachedCamera.transform.position - transform.position;
            if (direction.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}
