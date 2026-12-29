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
    private Dictionary<string, int> nodeIndices;
    private List<KeyValuePair<int, float>>[] adjacency;
    private bool cacheBuilt;
    private bool cacheValid;

    public PakistanRoadNode[] Nodes => graph == null || graph.nodes == null ? Array.Empty<PakistanRoadNode>() : graph.nodes;
    public PakistanRoadEdge[] Edges => graph == null || graph.edges == null ? Array.Empty<PakistanRoadEdge>() : graph.edges;
    public int ConnectedComponentCount => graph == null ? 0 : graph.connectedComponentCount;

    public void Initialize(PakistanRoadGraph value)
    {
        graph = value;
        nodeIndices = null;
        adjacency = null;
        cacheBuilt = false;
        cacheValid = false;
    }

    private bool EnsureGraphCache()
    {
        if (cacheBuilt) return cacheValid;
        cacheBuilt = true;
        if (graph == null || graph.nodes == null || graph.edges == null || graph.nodes.Length == 0 || graph.edges.Length == 0)
            return false;

        int count = graph.nodes.Length;
        var indices = new Dictionary<string, int>(count);
        for (int i = 0; i < count; i++)
        {
            PakistanRoadNode node = graph.nodes[i];
            if (node == null || string.IsNullOrWhiteSpace(node.id) || indices.ContainsKey(node.id) ||
                float.IsNaN(node.x) || float.IsInfinity(node.x) || float.IsNaN(node.z) || float.IsInfinity(node.z))
                return false;
            indices.Add(node.id, i);
        }

        var builtAdjacency = new List<KeyValuePair<int, float>>[count];
        for (int i = 0; i < count; i++) builtAdjacency[i] = new List<KeyValuePair<int, float>>();
        foreach (PakistanRoadEdge edge in graph.edges)
        {
            if (edge == null || string.IsNullOrWhiteSpace(edge.fromNode) || string.IsNullOrWhiteSpace(edge.toNode) ||
                !indices.TryGetValue(edge.fromNode, out int from) || !indices.TryGetValue(edge.toNode, out int to) || from == to)
                return false;
            float cost = edge.lengthMeters;
            if (cost == 0f)
            {
                float dx = graph.nodes[from].x - graph.nodes[to].x;
                float dz = graph.nodes[from].z - graph.nodes[to].z;
                cost = Mathf.Sqrt(dx * dx + dz * dz);
            }
            if (float.IsNaN(cost) || float.IsInfinity(cost) || cost <= 0f) return false;
            builtAdjacency[from].Add(new KeyValuePair<int, float>(to, cost));
        }

        nodeIndices = indices;
        adjacency = builtAdjacency;
        cacheValid = true;
        return true;
    }

    private struct HeapEntry { public int Node; public float Cost; public HeapEntry(int node, float cost) { Node = node; Cost = cost; } }
    private sealed class MinHeap
    {
        private readonly List<HeapEntry> items = new List<HeapEntry>();
        public int Count => items.Count;
        public void Push(int node, float cost)
        {
            items.Add(new HeapEntry(node, cost));
            int child = items.Count - 1;
            while (child > 0)
            {
                int parent = (child - 1) / 2;
                if (items[parent].Cost <= items[child].Cost) break;
                HeapEntry swap = items[parent]; items[parent] = items[child]; items[child] = swap; child = parent;
            }
        }
        public HeapEntry Pop()
        {
            HeapEntry result = items[0], last = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);
            if (items.Count == 0) return result;
            items[0] = last;
            int parent = 0;
            while (true)
            {
                int left = parent * 2 + 1, right = left + 1, smallest = parent;
                if (left < items.Count && items[left].Cost < items[smallest].Cost) smallest = left;
                if (right < items.Count && items[right].Cost < items[smallest].Cost) smallest = right;
                if (smallest == parent) break;
                HeapEntry swap = items[parent]; items[parent] = items[smallest]; items[smallest] = swap; parent = smallest;
            }
            return result;
        }
    }

    /// <summary>Finds a shortest directed path using cached adjacency and exported metric edge costs.</summary>
    public bool FindShortestPath(string startId, string endId, out string[] path, out float distance)
    {
        path = Array.Empty<string>();
        distance = 0f;
        if (string.IsNullOrEmpty(startId) || string.IsNullOrEmpty(endId) || !EnsureGraphCache()) return false;
        if (!nodeIndices.TryGetValue(startId, out int start) || !nodeIndices.TryGetValue(endId, out int end)) return false;

        int count = graph.nodes.Length;
        float[] costs = new float[count];
        int[] previous = new int[count];
        for (int i = 0; i < count; i++) { costs[i] = float.PositiveInfinity; previous[i] = -1; }
        costs[start] = 0f;
        var frontier = new MinHeap();
        frontier.Push(start, 0f);
        while (frontier.Count > 0)
        {
            HeapEntry current = frontier.Pop();
            if (current.Cost > costs[current.Node]) continue;
            if (current.Node == end) break;
            foreach (KeyValuePair<int, float> nextEdge in adjacency[current.Node])
            {
                int next = nextEdge.Key;
                float candidate = current.Cost + nextEdge.Value;
                if (candidate < costs[next])
                {
                    costs[next] = candidate;
                    previous[next] = current.Node;
                    frontier.Push(next, candidate);
                }
            }
        }
        if (float.IsInfinity(costs[end])) return false;
        var reverse = new List<string>();
        int cursor = end;
        while (cursor >= 0)
        {
            reverse.Add(graph.nodes[cursor].id);
            if (cursor == start) break;
            cursor = previous[cursor];
        }
        if (reverse.Count == 0 || reverse[reverse.Count - 1] != startId) return false;
        reverse.Reverse();
        path = reverse.ToArray();
        distance = costs[end];
        return true;
    }
}
