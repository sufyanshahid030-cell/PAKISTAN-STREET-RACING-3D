using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class VehicleThermalEffects : MonoBehaviour
    {
        [SerializeField] private Transform engineBayAnchor;
        [SerializeField] private Transform coolingFan;
        [SerializeField, Min(0.1f)] private float fanIdleRpm = 420f;
        [SerializeField, Min(0.1f)] private float fanMaxRpm = 1800f;
        [SerializeField, Range(0f, 1f)] private float steamAtThreshold = 0.12f;
        private ParticleSystem steam;
        private ParticleSystem coolantMist;
        private Material effectMaterial;
        private float temperatureC = 25f;
        private float coolant = 100f;
        private float thresholdC = 108f;
        private bool initialized;

        private void Awake()
        {
            ResolveAnchors();
            CreateEffects();
            initialized = true;
        }

        private void Update()
        {
            if (!initialized) return;
            float overheating = Mathf.InverseLerp(thresholdC, 130f, temperatureC);
            float leakSeverity = Mathf.InverseLerp(85f, 35f, coolant) *
                Mathf.InverseLerp(82f, 112f, temperatureC);
            SetEmission(steam, overheating > 0f,
                Mathf.Lerp(0f, 24f, overheating) + steamAtThreshold * (temperatureC >= thresholdC ? 1f : 0f));
            SetEmission(coolantMist, coolant < 65f && temperatureC > 82f,
                Mathf.Lerp(0f, 12f, leakSeverity));
            if (coolingFan != null)
            {
                float fanLoad = Mathf.Clamp01(Mathf.InverseLerp(72f, thresholdC, temperatureC));
                float rpm = Mathf.Lerp(fanIdleRpm, fanMaxRpm, fanLoad);
                coolingFan.Rotate(Vector3.up, rpm * 6f * Time.deltaTime, Space.Self);
            }
        }

        public void SetThermalState(float currentTemperatureC, float coolantHealth, float overheatThreshold)
        {
            temperatureC = Mathf.Clamp(currentTemperatureC, 20f, 130f);
            coolant = Mathf.Clamp01(coolantHealth / 100f) * 100f;
            thresholdC = Mathf.Clamp(overheatThreshold, 70f, 125f);
        }

        private void ResolveAnchors()
        {
            if (engineBayAnchor == null)
            {
                Transform[] children = GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < children.Length; i++)
                {
                    string n = children[i].name.ToLowerInvariant();
                    if (n.Contains("enginebay") || n.Contains("engine_bay") ||
                        n.Contains("radiator") || n.Contains("hood"))
                    {
                        engineBayAnchor = children[i];
                        break;
                    }
                }
            }
            if (coolingFan == null)
            {
                Transform[] children = GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < children.Length; i++)
                {
                    string n = children[i].name.ToLowerInvariant();
                    if (n.Contains("coolingfan") || n.Contains("radiatorfan") || n == "fan")
                    {
                        coolingFan = children[i];
                        break;
                    }
                }
            }
            if (engineBayAnchor == null)
            {
                Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
                Bounds bounds = new Bounds(transform.position, Vector3.one);
                bool found = false;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] is ParticleSystemRenderer) continue;
                    if (!found) { bounds = renderers[i].bounds; found = true; }
                    else bounds.Encapsulate(renderers[i].bounds);
                }
                GameObject anchor = new GameObject("Generated_EngineBay_EffectAnchor");
                anchor.transform.SetParent(transform, false);
                if (found)
                {
                    Vector3 world = new Vector3(bounds.center.x, bounds.max.y + 0.12f, bounds.center.z) +
                        transform.forward * Mathf.Max(0.25f, bounds.extents.z * 0.55f);
                    anchor.transform.position = world;
                }
                else anchor.transform.localPosition = new Vector3(0f, 0.65f, 1.1f);
                engineBayAnchor = anchor.transform;
            }
        }

        private void CreateEffects()
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) return;
            effectMaterial = new Material(shader);
            effectMaterial.name = "Vehicle_Thermal_Effect_Material";
            steam = CreateParticleSystem("Engine_Overheat_Steam", new Color(0.78f, 0.84f, 0.88f, 0.42f),
                0.55f, 1.35f, 0.9f, 1.7f);
            coolantMist = CreateParticleSystem("Radiator_Coolant_Mist", new Color(0.45f, 0.82f, 0.95f, 0.48f),
                0.35f, 0.9f, 0.45f, 1.1f);
        }

        private ParticleSystem CreateParticleSystem(string objectName, Color color, float lifetime,
            float speed, float minSize, float maxSize)
        {
            GameObject go = new GameObject(objectName);
            go.transform.SetParent(engineBayAnchor, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            var main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
            main.startColor = color;
            main.gravityModifier = -0.12f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = system.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            var shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 18f;
            shape.radius = 0.16f;
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = effectMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            system.Play();
            return system;
        }

        private static void SetEmission(ParticleSystem system, bool enabled, float rate)
        {
            if (system == null) return;
            var emission = system.emission;
            emission.rateOverTime = enabled ? Mathf.Clamp(rate, 0f, 30f) : 0f;
            if (enabled && !system.isPlaying) system.Play();
            if (!enabled && system.isPlaying && system.particleCount == 0) system.Stop();
        }

        private void OnDestroy()
        {
            if (effectMaterial != null)
            {
                if (Application.isPlaying) Destroy(effectMaterial);
                else DestroyImmediate(effectMaterial);
            }
        }
    }
}