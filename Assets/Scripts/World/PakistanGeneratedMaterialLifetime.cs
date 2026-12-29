using System;
using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Owns and reuses generated materials for one procedural Makkah Auto scene root.</summary>
    public sealed class PakistanGeneratedMaterialLifetime : MonoBehaviour
    {
        private readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
        private Shader sharedShader;

        public Material GetOrCreate(Color color)
        {
            Material existing;
            if (materials.TryGetValue(color, out existing) && existing != null)
                return existing;

            if (sharedShader == null)
            {
                sharedShader = Shader.Find("Universal Render Pipeline/Lit");
                if (sharedShader == null) sharedShader = Shader.Find("Standard");
            }
            if (sharedShader == null)
                throw new InvalidOperationException("Makkah Auto requires URP/Lit or Standard shader to create generated materials.");

            Material created = new Material(sharedShader);
            created.name = "Makkah Auto Generated Material";
            created.color = color;
            materials[color] = created;
            return created;
        }

        public int OwnedMaterialCount { get { return materials.Count; } }

        private void OnDestroy()
        {
            foreach (Material material in materials.Values)
            {
                if (material == null) continue;
                if (Application.isPlaying) Destroy(material);
                else DestroyImmediate(material);
            }
            materials.Clear();
        }
    }
}
