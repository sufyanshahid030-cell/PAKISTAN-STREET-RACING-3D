#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class PakistanOsmRoadMapImporter
{
    [MenuItem("PSR/Maps/Import OSM Roads From Unity JSON...")]
    public static void ImportRoads()
    {
        string path = EditorUtility.OpenFilePanel("Select converted OSM road map JSON", Application.dataPath, "json");
        if (string.IsNullOrEmpty(path)) return;

        PakistanRoadMapData data;
        try { data = JsonUtility.FromJson<PakistanRoadMapData>(File.ReadAllText(path)); }
        catch (Exception ex) { EditorUtility.DisplayDialog("Map import failed", ex.Message, "OK"); return; }

        string validationError = ValidateData(data);
        if (!string.IsNullOrEmpty(validationError))
        {
            EditorUtility.DisplayDialog("Invalid map - import blocked", validationError, "OK");
            return;
        }

        // Resolve shaders before mutating the scene. Import is transactional:
        // if any road mesh fails, remove the complete temporary root.
        Material material;
        try { material = GetRoadMaterial(); }
        catch (Exception ex) { EditorUtility.DisplayDialog("Map import failed", ex.Message, "OK"); return; }

        GameObject root = new GameObject("OSM Verified Road Data - " + data.cityId);
        var meshLifetime = root.AddComponent<PakistanGeneratedRoadMeshLifetime>();
        int createdChunks = 0;
        try
        {
            // Batch roads by highway class to reduce scene objects and collider count.
            var roadsByType = new Dictionary<string, List<PakistanRoadFeature>>();
            foreach (var road in data.roads)
            {
                string highway = string.IsNullOrEmpty(road.highway) ? "road" : road.highway;
                if (!roadsByType.TryGetValue(highway, out var group))
                {
                    group = new List<PakistanRoadFeature>();
                    roadsByType.Add(highway, group);
                }
                group.Add(road);
            }

            const int roadsPerChunk = 128;
            foreach (var group in roadsByType)
            {
                for (int start = 0; start < group.Value.Count; start += roadsPerChunk)
                {
                    int count = Mathf.Min(roadsPerChunk, group.Value.Count - start);
                    var chunk = group.Value.GetRange(start, count);
                    var go = BuildRoadBatch(chunk, material, group.Key, createdChunks, meshLifetime);
                    go.transform.SetParent(root.transform, false);
                    createdChunks++;
                }
            }
            var graphRoot = new GameObject("Directed Road Graph - " + data.cityId);
            graphRoot.transform.SetParent(root.transform, false);
            graphRoot.AddComponent<PakistanImportedRoadGraph>().Initialize(data.graph);
            var note = new GameObject("Map Attribution - © OpenStreetMap contributors");
            note.transform.SetParent(root.transform, false);
        }
        catch (Exception ex)
        {
            DestroyImmediate(root);
            EditorUtility.DisplayDialog("Map import rolled back", "No partial map objects were kept. " + ex.Message, "OK");
            return;
        }

        Undo.RegisterCreatedObjectUndo(root, "Import OSM city roads");
        Selection.activeGameObject = root;
        Debug.Log("Imported " + data.roadCount + " road features in " + createdChunks + " mesh/collider chunks, " + data.graph.nodes.Length + " nodes and " + data.graph.edges.Length + " directed edges for " + data.cityId + ". Attribution: " + data.attribution);
        EditorUtility.DisplayDialog("OSM import complete", "Road features: " + data.roadCount + "\nMesh/collider chunks: " + createdChunks + "\nGraph nodes: " + data.graph.nodes.Length + "\nDirected edges: " + data.graph.edges.Length + "\nConnected components: " + data.graph.connectedComponentCount + "\nVisual/topology validation still required.", "OK");

    }

    // Fail closed: reject the complete file before creating any Unity objects.
    internal static string ValidateData(PakistanRoadMapData data)
    {
        if (data == null || data.schemaVersion != 3 || string.IsNullOrEmpty(data.cityId) ||
            data.coordinateSystem != "local-meters-xz-equirectangular" || string.IsNullOrWhiteSpace(data.attribution) ||
            data.roads == null || data.graph == null || data.graph.nodes == null || data.graph.edges == null)
            return "Expected schemaVersion 3, city ID, local-metre coordinates, attribution, roads and graph arrays.";

        if (data.roadCount != data.roads.Length)
            return "roadCount does not match the supplied roads array.";
        if (data.graph.directedEdgeCount != data.graph.edges.Length)
            return "directedEdgeCount does not match the supplied graph edge array.";
        if (data.roads.Length == 0 || data.graph.nodes.Length == 0 || data.graph.edges.Length == 0)
            return "Road, node and directed-edge arrays must all be non-empty.";

        var nodeIds = new HashSet<string>();
        foreach (var node in data.graph.nodes)
        {
            if (node == null || string.IsNullOrWhiteSpace(node.id) ||
                float.IsNaN(node.x) || float.IsInfinity(node.x) || float.IsNaN(node.z) || float.IsInfinity(node.z))
                return "Graph nodes must have unique non-empty IDs and finite X/Z coordinates.";
            if (!nodeIds.Add(node.id)) return "Duplicate graph node ID: " + node.id;
        }

        foreach (var edge in data.graph.edges)
        {
            if (edge == null || string.IsNullOrWhiteSpace(edge.fromNode) || string.IsNullOrWhiteSpace(edge.toNode) ||
                edge.fromNode == edge.toNode || !nodeIds.Contains(edge.fromNode) || !nodeIds.Contains(edge.toNode) ||
                float.IsNaN(edge.lengthMeters) || float.IsInfinity(edge.lengthMeters) || edge.lengthMeters <= 0f)
                return "Every directed edge must reference two distinct existing nodes and have a finite positive length.";
        }

        foreach (var road in data.roads)
        {
            if (road == null || road.points == null || road.points.Length < 2 ||
                float.IsNaN(road.widthMeters) || float.IsInfinity(road.widthMeters) || road.widthMeters <= 0f)
                return "Every road must contain at least two points and a finite positive width.";
            for (int i = 0; i < road.points.Length; i++)
            {
                var point = road.points[i];
                if (point == null || point.Length != 2 || float.IsNaN(point[0]) || float.IsInfinity(point[0]) ||
                    float.IsNaN(point[1]) || float.IsInfinity(point[1]))
                    return "Road coordinates must be finite X/Z pairs.";
                // Consecutive duplicate points create zero-area triangles and unstable colliders.
                if (i > 0)
                {
                    var previous = road.points[i - 1];
                    float dx = point[0] - previous[0];
                    float dz = point[1] - previous[1];
                    if (dx * dx + dz * dz < 0.000001f)
                        return "Road geometry contains consecutive duplicate points.";
                }
            }
        }
        return null;
    }

    // One mesh and collider per bounded road chunk instead of one per OSM way.
    static GameObject BuildRoadBatch(List<PakistanRoadFeature> roads, Material material, string highway, int batchIndex, PakistanGeneratedRoadMeshLifetime meshLifetime)
    {
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        foreach (var road in roads)
        {
            int n = road.points.Length;
            int vertexOffset = vertices.Count;
            for (int i = 0; i < n; i++)
            {
                Vector2 prev = ToV2(road.points[Mathf.Max(0, i - 1)]);
                Vector2 next = ToV2(road.points[Mathf.Min(n - 1, i + 1)]);
                Vector2 dir = (next - prev).normalized;
                if (dir.sqrMagnitude < .0001f) dir = Vector2.right;
                Vector2 side = new Vector2(-dir.y, dir.x) * (Mathf.Max(2, road.widthMeters) * .5f);
                Vector2 point = ToV2(road.points[i]);
                vertices.Add(new Vector3(point.x + side.x, 0, point.y + side.y));
                vertices.Add(new Vector3(point.x - side.x, 0, point.y - side.y));
            }
            for (int i = 0; i < n - 1; i++)
            {
                int j = vertexOffset + i * 2;
                triangles.Add(j); triangles.Add(j + 2); triangles.Add(j + 1);
                triangles.Add(j + 1); triangles.Add(j + 2); triangles.Add(j + 3);
            }
        }

        Mesh mesh = new Mesh { name = "OSM " + highway + " road batch " + batchIndex };
        meshLifetime.Register(mesh);
        mesh.indexFormat = vertices.Count > 65535
            ? UnityEngine.Rendering.IndexFormat.UInt32
            : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0, true);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject go = new GameObject("OSM " + highway + " road chunk " + batchIndex);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
        go.AddComponent<MeshCollider>().sharedMesh = mesh;
        go.isStatic = true;
        return go;
    }

    static Vector2 ToV2(float[] p) { return new Vector2(p[0], p[1]); }
    static Material roadMaterial;
    static Material GetRoadMaterial()
    {
        if (roadMaterial != null) return roadMaterial;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) throw new InvalidOperationException("No supported URP/Lit or Standard shader is available for imported roads.");
        roadMaterial = new Material(shader) { name = "OSM Road Asphalt - Imported", color = new Color(.105f, .11f, .12f) };
        return roadMaterial;
    }
}
#endif
