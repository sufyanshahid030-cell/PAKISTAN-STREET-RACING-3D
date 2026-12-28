using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class PakistanRoadMapData{public int schemaVersion;public string cityId;public string coordinateSystem;public string source;public string attribution;public int roadCount;public PakistanRoadFeature[] roads;public PakistanRoadGraph graph;}
[Serializable] public class PakistanRoadGraph{public PakistanRoadNode[] nodes;public PakistanRoadEdge[] edges;public int directedEdgeCount;public int connectedComponentCount;public int largestComponentNodes;}
[Serializable] public class PakistanRoadNode{public string id;public float x;public float z;public int layer;}
[Serializable] public class PakistanRoadEdge{public string fromNode;public string toNode;public string osmWayId;public string name;public string highway;public float widthMeters;public string surface;public int layer;}
[Serializable] public class PakistanRoadFeature{public string osmWayId;public int segmentIndex;public string name;public string highway;public float widthMeters;public string oneway;public string surface;public string bridge;public string tunnel;public int layer;public float[][] points;}

/// <summary>Runtime road graph imported from verified OpenStreetMap-derived city data.</summary>
public sealed class PakistanImportedRoadGraph : MonoBehaviour
{
    [SerializeField] private PakistanRoadGraph graph;
    public PakistanRoadNode[] Nodes => graph == null || graph.nodes == null ? Array.Empty<PakistanRoadNode>() : graph.nodes;
    public PakistanRoadEdge[] Edges => graph == null || graph.edges == null ? Array.Empty<PakistanRoadEdge>() : graph.edges;
    public int ConnectedComponentCount => graph == null ? 0 : graph.connectedComponentCount;
    public void Initialize(PakistanRoadGraph value) { graph = value; }

    /// <summary>Finds the shortest directed path by distance. One-way edges remain directional.</summary>
    public bool FindShortestPath(string startId, string endId, out string[] path, out float distance)
    {
        path = Array.Empty<string>(); distance = 0f;
        if (graph == null || graph.nodes == null || graph.edges == null || string.IsNullOrEmpty(startId) || string.IsNullOrEmpty(endId)) return false;
        int count = graph.nodes.Length, start = -1, end = -1;
        var indices = new Dictionary<string, int>(count);
        for (int i = 0; i < count; i++) { if (graph.nodes[i] == null || string.IsNullOrEmpty(graph.nodes[i].id) || indices.ContainsKey(graph.nodes[i].id)) return false; indices.Add(graph.nodes[i].id, i); }
        if (!indices.TryGetValue(startId, out start) || !indices.TryGetValue(endId, out end)) return false;
        float[] costs = new float[count]; int[] previous = new int[count]; bool[] visited = new bool[count];
        for (int i = 0; i < count; i++) { costs[i] = float.PositiveInfinity; previous[i] = -1; } costs[start] = 0f;
        for (int step = 0; step < count; step++)
        {
            int current = -1; float best = float.PositiveInfinity;
            for (int i = 0; i < count; i++) if (!visited[i] && costs[i] < best) { best = costs[i]; current = i; }
            if (current < 0 || current == end) break;
            visited[current] = true;
            foreach (var edge in graph.edges)
            {
                if (edge == null || edge.fromNode != graph.nodes[current].id || !indices.TryGetValue(edge.toNode, out int next) || visited[next]) continue;
                float dx = graph.nodes[current].x - graph.nodes[next].x, dz = graph.nodes[current].z - graph.nodes[next].z;
                float candidate = costs[current] + Mathf.Sqrt(dx * dx + dz * dz);
                if (candidate < costs[next]) { costs[next] = candidate; previous[next] = current; }
            }
        }
        if (float.IsInfinity(costs[end])) return false;
        var reverse = new List<string>(); int cursor = end;
        while (cursor >= 0) { reverse.Add(graph.nodes[cursor].id); if (cursor == start) break; cursor = previous[cursor]; }
        if (reverse.Count == 0 || reverse[reverse.Count - 1] != startId) return false;
        reverse.Reverse(); path = reverse.ToArray(); distance = costs[end]; return true;
    }
}
