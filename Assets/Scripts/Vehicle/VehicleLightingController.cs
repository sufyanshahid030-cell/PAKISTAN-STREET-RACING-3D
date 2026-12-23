using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleLightingController : MonoBehaviour
    {
        [SerializeField] private bool headlightsOn;
        [SerializeField] private bool highBeamOn;
        [SerializeField] private bool fogLightsOn;
        [SerializeField] private bool rearFogLightOn;
        [SerializeField] private bool automaticHeadlightsOn;
        [SerializeField, Range(0.05f, 0.5f)] private float autoHeadlightDarkThreshold = 0.22f;
        [SerializeField, Range(0.1f, 0.7f)] private float autoHeadlightBrightThreshold = 0.32f;
        private bool ambientIsDark;
        [SerializeField] private bool hazardsOn;
        [SerializeField] private float indicatorFlashRate = 1.8f;
        private ArcadeVehicleController vehicle;
        private VehicleTransmissionController transmission;
        private VehicleEngineController engine;
        private VehicleLightingFaultProfile faults;
        private Light[] headlights;
        private Light[] fogLights;
        private Light[] tailLights;
        private Light[] brakeLights;
        private Light highMountBrakeLight;
        private Light rearFogLight;
        private Light[] reverseLights;
        private Light[] leftIndicators;
        private Light[] rightIndicators;
        private Light[] rearLeftIndicators;
        private Light[] rearRightIndicators;
        private float indicatorStartedAt;
        private Vector3 indicatorStartForward;
        private float travelledWhileIndicating;
        private readonly Dictionary<Light, Renderer> lampLenses = new Dictionary<Light, Renderer>();
        private readonly Dictionary<Color, Material> sharedLensMaterials = new Dictionary<Color, Material>();
        private AudioSource hornSource;
        private AudioClip hornClip;
        private float hornTimer;
        private float indicatorClock;
        private bool leftOn;
        private bool rightOn;

        public bool HeadlightsOn => headlightsOn;
        public bool HighBeamOn => highBeamOn;
        public bool FogLightsOn => fogLightsOn;
        public bool RearFogLightOn => rearFogLightOn;
        public bool AutomaticHeadlightsOn => automaticHeadlightsOn;
        public bool AutomaticHeadlightsActive => automaticHeadlightsOn && ambientIsDark;
        public bool HazardsOn => hazardsOn;
        public bool LeftIndicatorOn => leftOn;
        public bool RightIndicatorOn => rightOn;

        private void Awake()
        {
            vehicle = GetComponent<ArcadeVehicleController>();
            transmission = GetComponent<VehicleTransmissionController>();
            engine = GetComponent<VehicleEngineController>();
            faults = GetComponent<VehicleLightingFaultProfile>();
            if (faults == null) faults = gameObject.AddComponent<VehicleLightingFaultProfile>();
            headlights = CreatePair("Headlight", new Vector3(0.72f, 0.36f, 1f), LightType.Spot, 18f, 38f, Color.white);
            fogLights = CreatePair("FogLight", new Vector3(0.5f, 0.2f, 0.96f), LightType.Spot, 12f, 22f, new Color(1f, 0.86f, 0.62f));
            tailLights = CreatePair("TailLight", new Vector3(0.72f, 0.32f, -1f), LightType.Point, 2.2f, 4f, new Color(1f, 0.08f, 0.04f));
            brakeLights = CreatePair("BrakeLight", new Vector3(0.72f, 0.32f, -1.02f), LightType.Point, 4f, 5.5f, new Color(1f, 0.02f, 0.01f));
            highMountBrakeLight = CreateLamp("HighMountBrakeLight", 0f, -1.08f, LightType.Point, 5.5f, 6f, new Color(1f, 0.015f, 0.005f));
            rearFogLight = CreateLamp("RearFogLight", 0f, -1.12f, LightType.Point, 4.5f, 7f, new Color(1f, 0.025f, 0.01f));
            reverseLights = CreatePair("ReverseLight", new Vector3(0.42f, 0.32f, -1.04f), LightType.Point, 3.5f, 6f, Color.white);
            leftIndicators = new[] { CreateLamp("FrontLeftIndicator", -0.78f, 1f, LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f)) };
            rightIndicators = new[] { CreateLamp("FrontRightIndicator", 0.78f, 1f, LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f)) };
            rearLeftIndicators = new[] { CreateLamp("RearLeftIndicator", -0.78f, -1f, LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f)) };
            rearRightIndicators = new[] { CreateLamp("RearRightIndicator", 0.78f, -1f, LightType.Point, 2.4f, 3.5f, new Color(1f, 0.42f, 0.02f)) };
            hornSource = gameObject.AddComponent<AudioSource>();
            hornSource.playOnAwake = false;
            hornSource.spatialBlend = 1f;
            hornSource.minDistance = 4f;
            hornSource.maxDistance = 55f;
            hornClip = CreateHornClip();
            hornSource.clip = hornClip;
            ApplyLights();
        }


        private Transform FindAuthoredLampAnchor(string label)
        {
            string key = label.ToLowerInvariant().Replace("left", "").Replace("right", "").Replace("_", "").Replace("-", "");
            bool wantsLeft = label.ToLowerInvariant().Contains("left") || label.EndsWith("_L");
            bool wantsRight = label.ToLowerInvariant().Contains("right") || label.EndsWith("_R");
            Transform[] children = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                Transform candidate = children[i];
                if (candidate == transform || candidate.name.EndsWith("_VisibleLens")) continue;
                string rawCandidateName = candidate.name.ToLowerInvariant().Trim();
                string candidateName = rawCandidateName.Replace("_", "").Replace("-", "").Replace(" ", "");
                string candidateKey = candidateName.Replace("left", "").Replace("right", "");
                if (!candidateKey.Contains(key)) continue;
                // Preserve side markers before normalising separators: names such as
                // Headlight_L, FL_Lamp_R and Rear-Fog-Left are all valid prefab sockets.
                bool candidateLeft = rawCandidateName.Contains("left") ||
                    rawCandidateName.EndsWith("_l") || rawCandidateName.EndsWith("-l") ||
                    rawCandidateName.EndsWith(" l") || rawCandidateName.Contains("_l_") ||
                    rawCandidateName.Contains("-l-") || rawCandidateName.Contains(" l ");
                bool candidateRight = rawCandidateName.Contains("right") ||
                    rawCandidateName.EndsWith("_r") || rawCandidateName.EndsWith("-r") ||
                    rawCandidateName.EndsWith(" r") || rawCandidateName.Contains("_r_") ||
                    rawCandidateName.Contains("-r-") || rawCandidateName.Contains(" r ");
                if (wantsLeft && !candidateLeft) continue;
                if (wantsRight && !candidateRight) continue;
                return candidate;
            }
            return null;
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
                float side = i == 0 ? -1f : 1f;
                Transform authoredAnchor = FindAuthoredLampAnchor(label + (i == 0 ? "Left" : "Right"));
                if (authoredAnchor != null)
                {
                    lamp.transform.SetParent(authoredAnchor, false);
                    lamp.transform.localPosition = Vector3.zero;
                }
                else
                {
                    lamp.transform.SetParent(transform, false);
                    lamp.transform.localPosition = new Vector3(offset.x * side * bounds.extents.x,
                        Mathf.Max(0.15f, bounds.extents.y * offset.y * 2f),
                        offset.z * bounds.extents.z);
                }
                lamp.transform.localRotation = type == LightType.Spot && offset.z > 0f
                    ? Quaternion.Euler(4f, 0f, 0f) : Quaternion.identity;
                Light light = lamp.AddComponent<Light>();
                light.type = type;
                light.color = color;
                light.intensity = intensity;
                light.range = range;
                light.spotAngle = 62f;
                light.enabled = false;
                CreateVisibleLens(lamp.transform, label, color, bounds.extents.x);
                lampLenses[light] = lamp.GetComponentInChildren<Renderer>();
                
                result[i] = light;
            }
            return result;
        }

        private Light CreateLamp(string label, float side, float forward, LightType type, float intensity, float range, Color color)
        {
            Bounds bounds = new Bounds(transform.position, Vector3.one * 2f);
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            }
            GameObject lamp = new GameObject(label);
            Transform authoredAnchor = FindAuthoredLampAnchor(label);
            if (authoredAnchor != null)
            {
                lamp.transform.SetParent(authoredAnchor, false);
                lamp.transform.localPosition = Vector3.zero;
            }
            else
            {
                lamp.transform.SetParent(transform, false);
                lamp.transform.localPosition = new Vector3(side * bounds.extents.x,
                    Mathf.Max(0.15f, bounds.extents.y * 0.6f), forward * bounds.extents.z);
            }
            Light light = lamp.AddComponent<Light>();
            light.type = type;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.enabled = false;
            CreateVisibleLens(lamp.transform, label, color, bounds.extents.x);
            lampLenses[light] = lamp.GetComponentInChildren<Renderer>();
            
            return light;
        }


        private void CreateVisibleLens(Transform parent, string label, Color color, float vehicleHalfWidth)
        {
            GameObject lens = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lens.name = label + "_VisibleLens";
            lens.transform.SetParent(parent, false);
            lens.transform.localPosition = Vector3.zero;
            float radius = Mathf.Clamp(vehicleHalfWidth * 0.075f, 0.035f, 0.095f);
            lens.transform.localScale = new Vector3(radius * 1.6f, radius, radius * 0.55f);
            Collider collider = lens.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = lens.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = GetOrCreateLensMaterial(shader, color);
                renderer.sharedMaterial = material;
            }
            renderer.enabled = false;
        }

        private Material GetOrCreateLensMaterial(Shader shader, Color color)
        {
            if (sharedLensMaterials.TryGetValue(color, out Material existing) && existing != null) return existing;
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.8f);
            }
            sharedLensMaterials[color] = material;
            return material;
        }

        private void SetLensState(Light lamp, bool enabled)
        {
            if (lamp == null || !lampLenses.TryGetValue(lamp, out Renderer renderer) || renderer == null) return;
            renderer.enabled = enabled;
        }

        private void SetLensState(Light[] lamps, bool enabled)
        {
            if (lamps == null) return;
            for (int i = 0; i < lamps.Length; i++) SetLensState(lamps[i], enabled);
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

        public void SetAIIndicator(int direction)
        {
            // AI route guidance: -1 left, +1 right, 0 off. Keep this idempotent
            // so FixedUpdate calls do not repeatedly restart the indicator timer.
            direction = Mathf.Clamp(direction, -1, 1);
            bool nextLeft = direction < 0;
            bool nextRight = direction > 0;
            if (leftOn == nextLeft && rightOn == nextRight && !hazardsOn) return;
            hazardsOn = false;
            leftOn = nextLeft;
            rightOn = nextRight;
            if (leftOn || rightOn) BeginIndicatorTurn();
            ApplyLights();
        }

        public void ToggleHeadlights() { headlightsOn = !headlightsOn; ApplyLights(); }
        public void ToggleHighBeam() { highBeamOn = !highBeamOn; ApplyLights(); }
        public void ToggleFogLights() { fogLightsOn = !fogLightsOn; ApplyLights(); }
        public void ToggleRearFogLight() { rearFogLightOn = !rearFogLightOn; ApplyLights(); }
        public void ToggleAutomaticHeadlights() { automaticHeadlightsOn = !automaticHeadlightsOn; UpdateAmbientHeadlightState(); ApplyLights(); }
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
            BeginIndicatorTurn();
            ApplyLights();
        }
        public void ToggleRightIndicator()
        {
            hazardsOn = false;
            rightOn = !rightOn;
            if (rightOn) leftOn = false;
            BeginIndicatorTurn();
            ApplyLights();
        }
        private void BeginIndicatorTurn()
        {
            indicatorStartedAt = Time.time;
            indicatorStartForward = transform.forward;
            travelledWhileIndicating = 0f;
        }

        public void ApplyImpact(float impactSpeedKph) { if (faults != null) faults.ApplyImpact(impactSpeedKph); }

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
            UpdateIndicatorAutoCancel();
            UpdateAccessoryPower();
            UpdateAmbientHeadlightState();
            if (hornTimer > 0f) hornTimer -= Time.deltaTime;
            bool reversing = transmission != null && transmission.CurrentGear == -1;
            SetEnabled(reverseLights, reversing && HasElectricalPower() && faults != null && faults.RearFuseGood);
            bool flash = Mathf.Repeat(indicatorClock * indicatorFlashRate, 1f) < 0.5f;
            ApplyHeadlightMode();
            bool braking = vehicle != null && vehicle.BrakeInput > 0.08f;
            SetEnabled(fogLights, fogLightsOn && HasElectricalPower() && faults != null && faults.HeadlightFuseGood);
            SetLamp(rearFogLight, rearFogLightOn && HasElectricalPower() && faults != null && faults.RearFuseGood);
            SetEnabled(tailLights, HasElectricalPower() && faults.RearFuseGood);
            SetEnabled(brakeLights, braking && HasElectricalPower() && faults.RearFuseGood);
            SetLamp(highMountBrakeLight, braking && HasElectricalPower() && faults.RearFuseGood);
            float brakeLoad = vehicle != null ? Mathf.Clamp01(vehicle.BrakeInput) : 0f;
            if (brakeLights != null) for (int i = 0; i < brakeLights.Length; i++) if (brakeLights[i] != null) brakeLights[i].intensity = 2.2f + brakeLoad * 4.8f;
            if (highMountBrakeLight != null) highMountBrakeLight.intensity = 2.5f + brakeLoad * 5.5f;
            SetEnabled(leftIndicators, flash && (hazardsOn || leftOn) && HasElectricalPower() && faults.SignalFuseGood && faults.IndicatorRelayHealth > 5f && faults.IsBulbWorking(0));
            SetEnabled(rightIndicators, flash && (hazardsOn || rightOn) && HasElectricalPower() && faults.SignalFuseGood && faults.IndicatorRelayHealth > 5f && faults.IsBulbWorking(1));
            SetEnabled(rearLeftIndicators, flash && (hazardsOn || leftOn) && HasElectricalPower() && faults.SignalFuseGood && faults.IndicatorRelayHealth > 5f && faults.IsBulbWorking(2));
            SetEnabled(rearRightIndicators, flash && (hazardsOn || rightOn) && HasElectricalPower() && faults.SignalFuseGood && faults.IndicatorRelayHealth > 5f && faults.IsBulbWorking(3));
        }

        private void ApplyLights()
        {
            ApplyHeadlightMode();
            SetEnabled(tailLights, HasElectricalPower() && faults != null && faults.RearFuseGood);
            SetEnabled(fogLights, fogLightsOn && HasElectricalPower() && faults != null && faults.HeadlightFuseGood);
            SetLamp(rearFogLight, rearFogLightOn && HasElectricalPower() && faults != null && faults.RearFuseGood);
        }

        private void ApplyHeadlightMode()
        {
            if (headlights == null) return;
            for (int i = 0; i < headlights.Length; i++)
            {
                if (headlights[i] == null) continue;
                headlights[i].enabled = (headlightsOn || AutomaticHeadlightsActive) && HasElectricalPower() && faults != null && faults.HeadlightFuseGood;
                SetLensState(headlights[i], headlights[i].enabled);
                float batteryScale = engine != null && engine.BatteryChargePercent < 15f ? engine.BatteryChargePercent / 15f : 1f;
                float visibility = GetWeatherVisibilityFactor();
                headlights[i].intensity = (highBeamOn ? 28f : 18f) * batteryScale * visibility;
                headlights[i].range = (highBeamOn ? 58f : 38f) * visibility;
                headlights[i].spotAngle = highBeamOn ? 78f : 52f;
            }
        }


        private float GetWeatherVisibilityFactor()
        {
            if (!RenderSettings.fog) return 1f;
            if (RenderSettings.fogMode == FogMode.Linear)
                return Mathf.Clamp01((RenderSettings.fogEndDistance - RenderSettings.fogStartDistance) / 600f);
            float densityScale = RenderSettings.fogMode == FogMode.ExponentialSquared ? 20f : 12f;
            return Mathf.Clamp(1f - RenderSettings.fogDensity * densityScale, 0.35f, 1f);
        }

        private void UpdateAmbientHeadlightState()
        {
            if (!automaticHeadlightsOn) { ambientIsDark = false; return; }
            float ambient = RenderSettings.ambientLight.grayscale;
            if (RenderSettings.sun != null)
                if (RenderSettings.sun.enabled && RenderSettings.sun.intensity > 0.5f)
                    ambient = Mathf.Max(ambient, 0.35f * Mathf.Clamp01(RenderSettings.sun.intensity));
            if (!ambientIsDark && ambient <= autoHeadlightDarkThreshold) ambientIsDark = true;
            else if (ambientIsDark && ambient >= autoHeadlightBrightThreshold) ambientIsDark = false;
        }

        private bool HasElectricalPower() => engine == null || engine.BatteryChargePercent > 0.5f;

        private void UpdateAccessoryPower()
        {
            if (engine == null || engine.State == VehicleEngineState.Running) return;
            float drainPerMinute = ((headlightsOn || AutomaticHeadlightsActive) ? (highBeamOn ? 0.55f : 0.3f) : 0f) +
                (hazardsOn ? 0.12f : 0f) + ((leftOn || rightOn) ? 0.06f : 0f) + (fogLightsOn ? 0.4f : 0f) + (rearFogLightOn ? 0.35f : 0f);
            if (drainPerMinute > 0f) engine.ConsumeAccessoryPower(drainPerMinute * Time.deltaTime / 60f);
        }

        private void UpdateIndicatorAutoCancel()
        {
            if (!leftOn && !rightOn) return;
            travelledWhileIndicating += Mathf.Abs(vehicle != null ? vehicle.SpeedKph : 0f) * Time.deltaTime / 3600f;
            float turnAngle = Mathf.Abs(Vector3.SignedAngle(indicatorStartForward, transform.forward, Vector3.up));
            if (turnAngle >= 65f || Time.time - indicatorStartedAt >= 12f || travelledWhileIndicating >= 0.18f)
            {
                leftOn = false;
                rightOn = false;
                ApplyLights();
            }
        }

        private void SetLamp(Light lamp, bool enabled)
        {
            if (lamp == null) return;
            lamp.enabled = enabled;
            SetLensState(lamp, enabled);
        }

        private void SetEnabled(Light[] lamps, bool enabled)
        {
            if (lamps == null) return;
            for (int i = 0; i < lamps.Length; i++) if (lamps[i] != null)
            {
                lamps[i].enabled = enabled;
                SetLensState(lamps[i], enabled);
            }
        }

        private void OnDestroy()
        {
            if (hornClip != null) Destroy(hornClip);
            foreach (Material material in sharedLensMaterials.Values) if (material != null) Destroy(material);
            sharedLensMaterials.Clear();
        }
    }
}
