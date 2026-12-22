using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleLightingController : MonoBehaviour
    {
        [SerializeField] private bool headlightsOn;
        [SerializeField] private bool highBeamOn;
        [SerializeField] private bool hazardsOn;
        [SerializeField] private float indicatorFlashRate = 1.8f;
        private ArcadeVehicleController vehicle;
        private VehicleTransmissionController transmission;
        private Light[] headlights;
        private Light[] tailLights;
        private Light[] brakeLights;
        private Light[] reverseLights;
        private Light[] leftIndicators;
        private Light[] rightIndicators;
        private Light[] rearLeftIndicators;
        private Light[] rearRightIndicators;
        private AudioSource hornSource;
        private AudioClip hornClip;
        private float hornTimer;
        private float indicatorClock;
        private bool leftOn;
        private bool rightOn;

        public bool HeadlightsOn => headlightsOn;
        public bool HighBeamOn => highBeamOn;
        public bool HazardsOn => hazardsOn;
        public bool LeftIndicatorOn => leftOn;
        public bool RightIndicatorOn => rightOn;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            transmission = GetComponent<VehicleTransmissionController>();
            headlights = CreatePair("Headlight", new Vector3(0.72f, 0.36f, 1f), LightType.Spot, 18f, 38f, Color.white);
            tailLights = CreatePair("TailLight", new Vector3(0.72f, 0.32f, -1f), LightType.Point, 2.2f, 4f, new Color(1f, 0.08f, 0.04f));
            brakeLights = CreatePair("BrakeLight", new Vector3(0.72f, 0.32f, -1.02f), LightType.Point, 4f, 5.5f, new Color(1f, 0.02f, 0.01f));
            reverseLights = CreatePair("ReverseLight", new Vector3(0.42f, 0.32f, -1.04f), LightType.Point, 3.5f, 6f, Color.white);
            leftIndicators = CreatePair("LeftIndicator", new Vector3(-0.78f, 0.3f, 1f), LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f));
            rightIndicators = CreatePair("RightIndicator", new Vector3(0.78f, 0.3f, 1f), LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f));
            rearLeftIndicators = CreatePair("RearLeftIndicator", new Vector3(0.78f, 0.3f, -1f), LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f));
            rearRightIndicators = CreatePair("RearRightIndicator", new Vector3(0.78f, 0.3f, -1f), LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f));
            hornSource = gameObject.AddComponent<AudioSource>();
            hornSource.playOnAwake = false;
            hornSource.spatialBlend = 1f;
            hornSource.minDistance = 4f;
            hornSource.maxDistance = 55f;
            hornClip = CreateHornClip();
            hornSource.clip = hornClip;
            ApplyLights();
        }

        private Light[] CreatePair(string label, Vector3 offset, LightType type, float intensity, float range, Color color)
        {
            var result = new Light[2];
            Bounds bounds = new Bounds(transform.position, Vector3.one * 2f);
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            }
            for (int i = 0; i < 2; i++)
            {
                GameObject lamp = new GameObject(label + (i == 0 ? "_L" : "_R"));
                lamp.transform.SetParent(transform, false);
                float side = i == 0 ? -1f : 1f;
                lamp.transform.localPosition = new Vector3(offset.x * side * bounds.extents.x,
                    Mathf.Max(0.15f, bounds.extents.y * offset.y * 2f),
                    offset.z * bounds.extents.z);
                lamp.transform.localRotation = type == LightType.Spot && offset.z > 0f
                    ? Quaternion.Euler(4f, 0f, 0f) : Quaternion.identity;
                Light light = lamp.AddComponent<Light>();
                light.type = type;
                light.color = color;
                light.intensity = intensity;
                light.range = range;
                light.spotAngle = 62f;
                light.enabled = false;
                result[i] = light;
            }
            return result;
        }

        private AudioClip CreateHornClip()
        {
            const int rate = 22050;
            const int samples = 11025;
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)rate;
                float envelope = Mathf.Min(1f, i / 220f) * Mathf.Min(1f, (samples - i) / 700f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.55f +
                    Mathf.Sin(2f * Mathf.PI * 554.37f * t) * 0.35f) * envelope * 0.35f;
            }
            AudioClip clip = AudioClip.Create("PSR3D_Horn", samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void ToggleHeadlights() { headlightsOn = !headlightsOn; ApplyLights(); }
        public void ToggleHighBeam() { highBeamOn = !highBeamOn; ApplyLights(); }
        public void ToggleHazards()
        {
            hazardsOn = !hazardsOn;
            if (hazardsOn) { leftOn = false; rightOn = false; }
            ApplyLights();
        }
        public void ToggleLeftIndicator()
        {
            hazardsOn = false;
            leftOn = !leftOn;
            if (leftOn) rightOn = false;
            ApplyLights();
        }
        public void ToggleRightIndicator()
        {
            hazardsOn = false;
            rightOn = !rightOn;
            if (rightOn) leftOn = false;
            ApplyLights();
        }
        public void Honk()
        {
            if (hornSource != null && hornClip != null)
            {
                hornSource.Stop();
                hornSource.PlayOneShot(hornClip);
            }
        }

        private void Update()
        {
            indicatorClock += Time.deltaTime;
            if (hornTimer > 0f) hornTimer -= Time.deltaTime;
            bool flash = Mathf.Repeat(indicatorClock * indicatorFlashRate, 1f) < 0.5f;
            SetEnabled(headlights, headlightsOn);
            bool braking = vehicle != null && vehicle.BrakeInput > 0.08f;
            SetEnabled(tailLights, true);
            SetEnabled(brakeLights, braking);
            SetEnabled(leftIndicators, flash && (hazardsOn || leftOn));
            SetEnabled(rightIndicators, flash && (hazardsOn || rightOn));
            SetEnabled(rearLeftIndicators, flash && (hazardsOn || leftOn));
            SetEnabled(rearRightIndicators, flash && (hazardsOn || rightOn));
        }

        private void ApplyLights()
        {
            SetEnabled(headlights, headlightsOn);
            SetEnabled(tailLights, true);
        }

        private void ApplyHeadlightMode()\n        {\n            if (headlights == null) return;\n            for (int i = 0; i < headlights.Length; i++)\n            {\n                if (headlights[i] == null) continue;\n                headlights[i].enabled = headlightsOn;\n                headlights[i].intensity = highBeamOn ? 28f : 18f;\n                headlights[i].range = highBeamOn ? 58f : 38f;\n                headlights[i].spotAngle = highBeamOn ? 78f : 52f;\n            }\n        }\n\n        private static void SetEnabled(Light[] lamps, bool enabled)
        {
            if (lamps == null) return;
            for (int i = 0; i < lamps.Length; i++) if (lamps[i] != null) lamps[i].enabled = enabled;
        }

        private void OnDestroy()
        {
            if (hornClip != null) Destroy(hornClip);
        }
    }
}
