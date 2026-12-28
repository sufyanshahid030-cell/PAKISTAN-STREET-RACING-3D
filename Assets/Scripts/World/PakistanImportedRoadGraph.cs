using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class PakistanRoadMapData{public int schemaVersion;public string cityId;public string coordinateSystem;public string source;public string attribution;public int roadCount;public PakistanRoadFeature[] roads;public PakistanRoadGraph graph;}
[Serializable] public class PakistanRoadGraph{public PakistanRoadNode[] nodes;public PakistanRoadEdge[] edges;public int directedEdgeCount;public int connectedComponentCount;public int largestComponentNodes;}
[Serializable] public class PakistanRoadNode{public string id;public float x;public float z;public int layer;}
[Serializable] public class PakistanRoadEdge{public string fromNode;public string toNode;public string osmWayId;public string name;public string highway;public float widthMeters;public string surface;public int layer;public float lengthMeters;}
[Serializable] public class PakistanRoadFeature{public string osmWayId;public int segmentIndex;public string name;public string highway;public float widthMeters;public string oneway;public string surface;public string bridge;public string tunnel;public int layer;public float[][] points;}

/// <summary>Runtime road graph imported from verified OpenStreetMap-derived city data.</summary>
public sealed class PakistanImportedRoadGraph : MonoBehaviour
{
    [SerializeField] private PakistanRoadGraph graph;
    public PakistanRoadNode[] Nodes => graph == null || graph.nodes == null ? Array.Empty<PakistanRoadNode>() : graph.nodes;
    public PakistanRoadEdge[] Edges => graph == null || graph.edges == null ? Array.Empty<PakistanRoadEdge>() : graph.edges;
    public int ConnectedComponentCount => graph == null ? 0 : graph.connectedComponentCount;
    public void Initialize(PakistanRoadGraph value) { graph = value; }

    /// <summary>Finds the shortest directed path using exported metric edge costs.</summary>
    public bool FindShortestPath(string startId, string endId, out string[] path, out float distance)
    {
        path = Array.Empty<string>(); distance = 0f;
        if (graph == null || graph.nodes == null || graph.edges == null || string.IsNullOrEmpty(startId) || string.IsNullOrEmpty(endId)) return false;
        int count = graph.nodes.Length;
        var indices = new Dictionary<string, int>(count);
        for (int i = 0; i < count; i++) { if (graph.nodes[i] == null || string.IsNullOrEmpty(graph.nodes[i].id) || indices.ContainsKey(graph.nodes[i].id)) return false; if (float.IsNaN(graph.nodes[i].x) || float.IsInfinity(graph.nodes[i].x) || float.IsNaN(graph.nodes[i].z) || float.IsInfinity(graph.nodes[i].z)) return false; indices.Add(graph.nodes[i].id, i); }
        if (!indices.TryGetValue(startId, out int start) || !indices.TryGetValue(endId, out int end)) return false;
        var adjacency = new List<KeyValuePair<int, float>>[count];
        for (int i = 0; i < count; i++) adjacency[i] = new List<KeyValuePair<int, float>>();
        foreach (var edge in graph.edges) {
            if (edge == null || !indices.TryGetValue(edge.fromNode, out int from) || !indices.TryGetValue(edge.toNode, out int to) || from == to) return false;
            float cost = edge.lengthMeters;
            if (cost == 0f) { float dx = graph.nodes[from].x - graph.nodes[to].x, dz = graph.nodes[from].z - graph.nodes[to].z; cost = Mathf.Sqrt(dx * dx + dz * dz); }
            if (float.IsNaN(cost) || float.IsInfinity(cost) || cost <= 0f) return false;
            adjacency[from].Add(new KeyValuePair<int, float>(to, cost));
        }
        float[] costs = new float[count]; int[] previous = new int[count]; bool[] visited = new bool[count];
        for (int i = 0; i < count; i++) { costs[i] = float.PositiveInfinity; previous[i] = -1; } costs[start] = 0f;
        for (int step = 0; step < count; step++) {
            int current = -1; float best = float.PositiveInfinity;
            for (int i = 0; i < count; i++) if (!visited[i] && costs[i] < best) { best = costs[i]; current = i; }
            if (current < 0 || current == end) break; visited[current] = true;
            foreach (var nextEdge in adjacency[current]) { int next = nextEdge.Key; if (visited[next]) continue; float candidate = costs[current] + nextEdge.Value; if (candidate < costs[next]) { costs[next] = candidate; previous[next] = current; } }
        }
        if (float.IsInfinity(costs[end])) return false;
        var reverse = new List<string>(); int cursor = end;
        while (cursor >= 0) { reverse.Add(graph.nodes[cursor].id); if (cursor == start) break; cursor = previous[cursor]; }
        if (reverse.Count == 0 || reverse[reverse.Count - 1] != startId) return false;
        reverse.Reverse(); path = reverse.ToArray(); distance = costs[end]; return true;
    }
}
