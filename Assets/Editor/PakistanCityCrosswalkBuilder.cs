#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using PakistanStreetRacing;

/// <summary>Creates one batched zebra-crossing mesh over the generated district junction grid.</summary>
public static class PakistanCityCrosswalkBuilder
{
    private static readonly float[] RoadOffsets = { -0.23f, -0.115f, 0f, 0.115f, 0.23f };
    private const int StripesPerCrossing = 6;
    private const float StripeThickness = 0.38f;

    public static void BuildCity(PakistanCityDefinition city)
    {
        if (city == null) return;
        var vertices = new List<Vector3>(6000);
        var triangles = new List<int>(9000);
        float roadWidth = Mathf.Max(8f, city.roadWidth);
        for (int x = 0; x < RoadOffsets.Length; x++)
        for (int z = 0; z < RoadOffsets.Length; z++)
        {
            float junctionX = RoadOffsets[x] * city.worldSize;
            float junctionZ = RoadOffsets[z] * city.worldSize;
            // Crossings on both sides of each road axis keep the crossing
            // immediately visible to approaching traffic in all four directions.
            AddCrossing(vertices, triangles, true, junctionX, junctionZ - roadWidth * 0.72f, roadWidth);
            AddCrossing(vertices, triangles, true, junctionX, junctionZ + roadWidth * 0.72f, roadWidth);
            AddCrossing(vertices, triangles, false, junctionX - roadWidth * 0.72f, junctionZ, roadWidth);
            AddCrossing(vertices, triangles, false, junctionX + roadWidth * 0.72f, junctionZ, roadWidth);
        }

        string rootName = city.displayName + " Zebra Crossings";
        GameObject previous = GameObject.Find(rootName);
        if (previous != null) Object.DestroyImmediate(previous);
        GameObject root = new GameObject(rootName);
        Debug.Log(city.displayName + " zebra crossings: " +
            (RoadOffsets.Length * RoadOffsets.Length * 4 * StripesPerCrossing) + " painted stripes across " +
            (RoadOffsets.Length * RoadOffsets.Length) + " junctions.", root);
        Mesh mesh = new Mesh { name = city.displayName + " Batched Zebra Crossings" };
        mesh.indexFormat = vertices.Count > 65000
            ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        MeshFilter filter = root.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = root.AddComponent<MeshRenderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null)
        {
            Material material = new Material(shader) { color = new Color(0.88f, 0.88f, 0.82f) };
            renderer.sharedMaterial = material;
        }
        GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic);
    }

    private static void AddCrossing(List<Vector3> vertices, List<int> triangles,
        bool acrossVerticalRoad, float centerX, float centerZ, float roadWidth)
    {
        float stripeSpan = roadWidth * 0.62f;
        float step = roadWidth * 0.145f;
        float start = -step * (StripesPerCrossing - 1) * 0.5f;
        for (int i = 0; i < StripesPerCrossing; i++)
        {
            float offset = start + i * step;
            if (acrossVerticalRoad)
            {
                float z = centerZ + offset;
                AddQuad(vertices, triangles,
                    new Vector3(centerX - stripeSpan * 0.5f, -0.42f, z - StripeThickness * 0.5f),
                    new Vector3(centerX + stripeSpan * 0.5f, -0.42f, z - StripeThickness * 0.5f),
                    new Vector3(centerX + stripeSpan * 0.5f, -0.42f, z + StripeThickness * 0.5f),
                    new Vector3(centerX - stripeSpan * 0.5f, -0.42f, z + StripeThickness * 0.5f));
            }
            else
            {
                float x = centerX + offset;
                AddQuad(vertices, triangles,
                    new Vector3(x - StripeThickness * 0.5f, -0.42f, centerZ - stripeSpan * 0.5f),
                    new Vector3(x + StripeThickness * 0.5f, -0.42f, centerZ - stripeSpan * 0.5f),
                    new Vector3(x + StripeThickness * 0.5f, -0.42f, centerZ + stripeSpan * 0.5f),
                    new Vector3(x - StripeThickness * 0.5f, -0.42f, centerZ + stripeSpan * 0.5f));
            }
        }
    }

    private static void AddQuad(List<Vector3> vertices, List<int> triangles,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int start = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        triangles.Add(start); triangles.Add(start + 2); triangles.Add(start + 1);
        triangles.Add(start); triangles.Add(start + 3); triangles.Add(start + 2);
    }
}
#endif
