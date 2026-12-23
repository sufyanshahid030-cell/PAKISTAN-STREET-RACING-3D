using UnityEngine;
using System.Collections;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight stove flame, pot movement and steam visuals for roadside dhabas.</summary>
    public sealed class RegionalDhabaCookingVisuals : MonoBehaviour
    {
        private Transform pot;
        private Transform flame;
        private ParticleSystem steam;
        private Vector3 potBaseScale;
        private Vector3 potBasePosition;
        private float phase;
        private bool cooking;
        private float cookingUntil;
        private string currentRecipe = "Idle";
        public string CurrentRecipe => currentRecipe;
        public bool IsCooking => cooking;

        public void Configure(Transform cookingPot)
        {
            pot = cookingPot;
            if (pot != null)
            {
                potBaseScale = pot.localScale;
                potBasePosition = pot.localPosition;
            }
        }

        private void Awake()
        {
            phase = Random.Range(0f, 6.28f);
            GameObject fire = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fire.name = "Stove Flame Visual";
            fire.transform.SetParent(transform, false);
            fire.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            fire.transform.localScale = new Vector3(0.72f, 0.16f, 0.72f);
            Collider fireCollider = fire.GetComponent<Collider>();
            if (fireCollider != null) Destroy(fireCollider);
            flame = fire.transform;
            Renderer fireRenderer = fire.GetComponent<Renderer>();
            if (fireRenderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null)
                {
                    Material material = new Material(shader);
                    material.color = new Color(1f, 0.28f, 0.035f);
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", new Color(1f, 0.16f, 0.015f) * 1.8f);
                    fireRenderer.sharedMaterial = material;
                }
            }

            GameObject steamObject = new GameObject("Cooking Steam");
            steamObject.transform.SetParent(transform, false);
            steamObject.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            steam = steamObject.AddComponent<ParticleSystem>();
            var main = steam.main;
            main.loop = true;
            main.duration = 2f;
            main.startLifetime = 1.1f;
            main.startSpeed = 0.42f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.22f);
            main.startColor = new Color(0.88f, 0.88f, 0.82f, 0.42f);
            main.maxParticles = 28;
            var emission = steam.emission;
            emission.rateOverTime = 5f;
            var shape = steam.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;
            shape.radius = 0.18f;
            var velocity = steam.velocityOverLifetime;
            velocity.enabled = true;
            velocity.y = new ParticleSystem.MinMaxCurve(0.22f, 0.48f);
            steam.Play();
        }

        public IEnumerator PrepareOrder(bool meal)
        {
            cooking = true;
            currentRecipe = meal ? "Preparing meal" : "Boiling chai";
            float duration = meal ? 9f : 5f;
            cookingUntil = Time.time + duration;
            if (steam != null) { var emission = steam.emission; emission.rateOverTime = meal ? 9f : 6f; }
            while (Time.time < cookingUntil) yield return null;
            currentRecipe = meal ? "Meal ready" : "Chai ready";
            yield return new WaitForSeconds(0.7f);
            cooking = false;
            currentRecipe = "Idle";
            if (steam != null) { var emission = steam.emission; emission.rateOverTime = 5f; }
        }

        private void Update()
        {
            float t = Time.time * (cooking ? 10f : 7f) + phase;
            if (flame != null)
            {
                float pulse = 0.82f + Mathf.Abs(Mathf.Sin(t)) * 0.32f;
                flame.localScale = new Vector3(0.72f * pulse, 0.14f + Mathf.Abs(Mathf.Sin(t * 1.37f)) * 0.08f, 0.72f * pulse);
            }
            if (pot != null)
            {
                pot.localPosition = potBasePosition + Vector3.up * (Mathf.Sin(t * 0.35f) * 0.012f);
                pot.localScale = potBaseScale * (1f + Mathf.Sin(t * 0.5f) * 0.004f);
            }
        }

        private void OnDisable()
        {
            if (steam != null) steam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}