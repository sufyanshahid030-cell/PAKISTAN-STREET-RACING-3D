using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Temporary visible wash/detail/tyre-service effects attached to a vehicle.</summary>
    public sealed class MakkahAutoWorkshopEffects : MonoBehaviour
    {
        private ParticleSystem spray;
        private ParticleSystem polish;
        private Transform[] wheels = new Transform[0];
        private int activeService = -1;
        private float remaining;
        private bool wheelSpin;

        private void Awake()
        {
            Transform[] children = GetComponentsInChildren<Transform>(true);
            System.Collections.Generic.List<Transform> found = new System.Collections.Generic.List<Transform>();
            foreach (Transform child in children)
                if (child != transform && child.name.ToLowerInvariant().Contains("wheel"))
                    found.Add(child);
            wheels = found.ToArray();
        }

        public void Begin(int serviceIndex, float duration)
        {
            activeService = Mathf.Clamp(serviceIndex, 0, 2);
            remaining = Mathf.Max(1f, duration);
            wheelSpin = activeService == 2;
            StopParticles();
            if (activeService == 0)
            {
                spray = CreateEmitter("Exterior Wash Water Spray", new Color(0.28f, 0.72f, 1f), 34f, 5.5f, 0.09f);
                spray.transform.localPosition = new Vector3(0f, 1.15f, 1.7f);
            }
            else if (activeService == 1)
            {
                polish = CreateEmitter("Premium Detailing Shine", new Color(0.72f, 0.92f, 1f), 16f, 1.4f, 0.055f);
                ParticleSystem.ShapeModule shineShape = polish.shape;
                shineShape.shapeType = ParticleSystemShapeType.Sphere;
                shineShape.radius = 1.6f;
                polish.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            }
        }

        private ParticleSystem CreateEmitter(string objectName, Color color, float rate, float speed, float size)
        {
            GameObject emitter = new GameObject(objectName);
            emitter.transform.SetParent(transform, false);
            ParticleSystem system = emitter.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = 0.65f;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 22f;
            shape.radius = 0.18f;
            system.Play();
            return system;
        }

        private void Update()
        {
            if (activeService < 0) return;
            remaining -= Time.deltaTime;
            if (wheelSpin)
                for (int i = 0; i < wheels.Length; i++)
                    if (wheels[i] != null) wheels[i].Rotate(Vector3.right, 360f * Time.deltaTime, Space.Self);
            if (remaining <= 0f)
            {
                activeService = -1;
                wheelSpin = false;
                StopParticles();
            }
        }

        private void StopParticles()
        {
            if (spray != null) { spray.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); Destroy(spray.gameObject); spray = null; }
            if (polish != null) { polish.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); Destroy(polish.gameObject); polish = null; }
        }
    }
}
