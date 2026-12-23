using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Faces the shop NPC nameplate toward the active camera.</summary>
    public sealed class MakkahAutoNpcNameplate : MonoBehaviour
    {
        private Camera cachedCamera;
        private TextMesh label;
        private string baseLabel;
        private MakkahAutoNpcBehaviour behaviour;

        private void Awake()
        {
            label = GetComponent<TextMesh>();
            if (label != null) baseLabel = label.text;
            behaviour = GetComponentInParent<MakkahAutoNpcBehaviour>();
        }

        private void LateUpdate()
        {
            if (behaviour == null) behaviour = GetComponentInParent<MakkahAutoNpcBehaviour>();
            if (label == null) label = GetComponent<TextMesh>();
            if (label != null)
            {
                if (string.IsNullOrEmpty(baseLabel)) baseLabel = label.text;
                string desired = behaviour != null && behaviour.IsInteracting ? baseLabel + "\\nWITH CUSTOMER" : baseLabel;
                if (label.text != desired) label.text = desired;
            }
            if (cachedCamera == null || !cachedCamera.isActiveAndEnabled)
                cachedCamera = Camera.main;
            if (cachedCamera == null) return;

            Vector3 direction = cachedCamera.transform.position - transform.position;
            if (direction.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}
