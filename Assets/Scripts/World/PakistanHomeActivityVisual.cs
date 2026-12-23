using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class PakistanHomeActivityVisual : MonoBehaviour
    {
        public enum ActivityKind { Television, Gaming, Gym, Rest }
        private ActivityKind kind;
        private Vector3 restScale;
        private Quaternion restRotation;
        private float activeUntil;
        private Light activityLight;
        private Material runtimeMaterial;
        private Color idleColor;
        private Color activeColor;

        public void Configure(ActivityKind activityKind)
        {
            kind = activityKind;
            restScale = transform.localScale;
            restRotation = transform.localRotation;
            Renderer screen = GetComponent<Renderer>();
            if (screen != null)
            {
                runtimeMaterial = screen.material;
                idleColor = runtimeMaterial.color;
                activeColor = kind == ActivityKind.Television ? new Color(0.12f, 0.62f, 0.92f) : new Color(0.18f, 0.88f, 0.72f);
            }
            if (kind == ActivityKind.Television || kind == ActivityKind.Gaming)
            {
                GameObject glow = new GameObject("Activity Screen Glow");
                glow.transform.SetParent(transform, false);
                glow.transform.localPosition = new Vector3(0f, 0f, -0.3f);
                activityLight = glow.AddComponent<Light>();
                activityLight.type = LightType.Point;
                activityLight.range = kind == ActivityKind.Television ? 7f : 4f;
                activityLight.intensity = 0f;
                activityLight.color = kind == ActivityKind.Television ? new Color(0.12f, 0.55f, 1f) : new Color(0.12f, 1f, 0.72f);
            }
        }

        public void Play()
        {
            activeUntil = Time.time + (kind == ActivityKind.Rest ? 8f : 12f);
        }

        private void Update()
        {
            bool active = Time.time < activeUntil;
            float pulse = active ? 0.5f + 0.5f * Mathf.Sin(Time.time * 5f) : 0f;
            if (activityLight != null) activityLight.intensity = active ? 1.1f + pulse * 0.8f : 0f;
            if (runtimeMaterial != null) runtimeMaterial.color = active ? Color.Lerp(idleColor, activeColor, 0.45f + pulse * 0.45f) : idleColor;
            if (kind == ActivityKind.Gym && active)
                transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 9f) * 5f);
            else if (kind == ActivityKind.Rest && active)
                transform.localScale = restScale * (1f + pulse * 0.012f);
            else
            {
                transform.localScale = restScale;
                if (kind == ActivityKind.Gym) transform.localRotation = restRotation;
            }
        }

        private void OnDestroy()
        {
            if (runtimeMaterial != null) Destroy(runtimeMaterial);
        }
    }
}
