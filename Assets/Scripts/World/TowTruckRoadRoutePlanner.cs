using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Fail-closed shortest-path planner for tow dispatch on authored connected road links.</summary>
    public static class TowTruckRoadRoutePlanner
    {
        public const float MaximumEndpointSnapDistance = 45f;
        public const int MaximumRoadLinks = 4096;

        public static bool TryBuildPath(AmbulanceRoadLink[] links, Vector3 start, Vector3 end,
            List<Vector3> output, out float routeLength)
        {
            routeLength = 0f;
            if (output == null) return false;
            output.Clear();
            if (links == null || links.Length == 0 || links.Length > MaximumRoadLinks) return false;

            var nodes = new List<Transform>();
            var neighbours = new List<List<int>>();
            var costs = new List<List<float>>();
            for (int i = 0; i < links.Length; i++)
            {
                Transform a = links[i].pointA;
                Transform b = links[i].pointB;
                if (a == null || b == null || a == b) continue;
                int ai = GetOrAdd(a, nodes, neighbours, costs);
                int bi = GetOrAdd(b, nodes, neighbours, costs);
                float distance = Vector3.Distance(a.position, b.position);
                if (distance < 0.1f) continue;
                AddEdge(ai, bi, distance, neighbours, costs);
                AddEdge(bi, ai, distance, neighbours, costs);
            }
            if (nodes.Count < 2) return false;
            int source = Nearest(start, nodes);
            int target = Nearest(end, nodes);
            if (source < 0 || target < 0 || source == target ||
                Vector3.Distance(start, nodes[source].position) > MaximumEndpointSnapDistance ||
                Vector3.Distance(end, nodes[target].position) > MaximumEndpointSnapDistance) return false;

            int count = nodes.Count;
            var distances = new float[count];
            var previous = new int[count];
            var visited = new bool[count];
            for (int i = 0; i < count; i++) { distances[i] = float.PositiveInfinity; previous[i] = -1; }
            distances[source] = 0f;
            for (int pass = 0; pass < count; pass++)
            {
                int current = -1;
                float best = float.PositiveInfinity;
                for (int i = 0; i < count; i++)
                    if (!visited[i] && distances[i] < best) { best = distances[i]; current = i; }
                if (current < 0 || current == target) break;
                visited[current] = true;
                for (int edge = 0; edge < neighbours[current].Count; edge++)
                {
                    int next = neighbours[current][edge];
                    if (visited[next]) continue;
                    float candidate = distances[current] + costs[current][edge];
                    if (candidate < distances[next])
                    {
                        distances[next] = candidate;
                        previous[next] = current;
                    }
                }
            }
            if (float.IsInfinity(distances[target])) return false;
            var reversed = new List<int>();
            int cursor = target;
            while (cursor >= 0 && reversed.Count <= count)
            {
                reversed.Add(cursor);
                if (cursor == source) break;
                cursor = previous[cursor];
            }
            if (reversed.Count == 0 || reversed[reversed.Count - 1] != source) return false;
            if (Vector3.Distance(start, nodes[source].position) > 1f) output.Add(start);
            for (int i = reversed.Count - 1; i >= 0; i--) output.Add(nodes[reversed[i]].position);
            if (Vector3.Distance(output[output.Count - 1], end) > MaximumEndpointSnapDistance)
            {
                output.Clear();
                return false;
            }
            if (Vector3.Distance(output[output.Count - 1], end) > 1f) output.Add(end);
            for (int i = 1; i < output.Count; i++) routeLength += Vector3.Distance(output[i - 1], output[i]);
            return output.Count >= 2 && routeLength > 0f;
        }

        private static int GetOrAdd(Transform point, List<Transform> nodes,
            List<List<int>> neighbours, List<List<float>> costs)
        {
            int index = nodes.IndexOf(point);
            if (index >= 0) return index;
            nodes.Add(point);
            neighbours.Add(new List<int>());
            costs.Add(new List<float>());
            return nodes.Count - 1;
        }

        private static void AddEdge(int from, int to, float cost,
            List<List<int>> neighbours, List<List<float>> costs)
        {
            int index = neighbours[from].IndexOf(to);
            if (index >= 0) { if (cost < costs[from][index]) costs[from][index] = cost; return; }
            neighbours[from].Add(to);
            costs[from].Add(cost);
        }

        private static int Nearest(Vector3 point, List<Transform> nodes)
        {
            int nearest = -1;
            float best = float.PositiveInfinity;
            for (int i = 0; i < nodes.Count; i++)
            {
                float distance = (nodes[i].position - point).sqrMagnitude;
                if (distance < best) { best = distance; nearest = i; }
            }
            return nearest;
        }
    }
}