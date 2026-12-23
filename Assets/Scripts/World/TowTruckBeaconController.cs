using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Low-cost alternating amber warning beacons for the roadside-assistance truck.</summary>
    [DisallowMultipleComponent]
    public sealed class TowTruckBeaconController : MonoBehaviour
    {
        [SerializeField] private Renderer leftBeacon;
        [SerializeField] private Renderer rightBeacon;
        [SerializeField, Min(0.05f)] private float flashInterval = 0.32f;
        private float nextToggle;
        private bool leftActive = true;
        private MaterialPropertyBlock block;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public void Configure(Renderer left, Renderer right)
        {
            leftBeacon = left;
            rightBeacon = right;
            Apply();
        }

        private void OnEnable()
        {
            Apply();
        }

        private void Update()
        {
            if (Time.time < nextToggle) return;
            nextToggle = Time.time + Mathf.Max(0.05f, flashInterval);
            leftActive = !leftActive;
            Apply();
        }

        private void Apply()
        {
            SetBeacon(leftBeacon, leftActive);
            SetBeacon(rightBeacon, !leftActive);
        }

        private void SetBeacon(Renderer target, bool active)
        {
            if (target == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            target.GetPropertyBlock(block);
            Color color = active ? new Color(1f, 0.48f, 0.025f) : new Color(0.16f, 0.075f, 0.015f);
            block.SetColor(BaseColorId, color);
            block.SetColor(ColorId, color);
            block.SetColor(EmissionId, active ? color * 2.4f : Color.black);
            target.SetPropertyBlock(block);
        }
    }
}