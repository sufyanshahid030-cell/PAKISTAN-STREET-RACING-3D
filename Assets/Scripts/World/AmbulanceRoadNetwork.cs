using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Scene-authored connected road graph used by ambulance and tow routing.</summary>
    public sealed class AmbulanceRoadNetwork : MonoBehaviour
    {
        [SerializeField] private AmbulanceRoadLink[] links = new AmbulanceRoadLink[0];
        [SerializeField] private bool graphConnected;
        [SerializeField, TextArea(2, 5)] private string validationReport = "Not validated";
        public AmbulanceRoadLink[] Links => links;
        public bool IsGraphConnected => graphConnected;
        public string ValidationReport => validationReport;

        public void Configure(AmbulanceRoadLink[] configuredLinks)
        {
            links = configuredLinks ?? new AmbulanceRoadLink[0];
            graphConnected = false;
            validationReport = "Not validated";
        }

        /// <summary>Checks null/zero-length edges and verifies all authored endpoints form one connected component.</summary>
        public bool ValidateGraph(out string report, float endpointTolerance = 0.5f)
        {
            report = "";
            if (links == null || links.Length == 0)
            {
                report = "Road graph has no links";
                graphConnected = false;
                validationReport = report;
                return false;
            }

            float tolerance = Mathf.Max(0.05f, endpointTolerance);
            float toleranceSquared = tolerance * tolerance;
            List<Vector3> nodes = new List<Vector3>();
            List<List<int>> adjacency = new List<List<int>>();
            int invalid = 0;

            for (int i = 0; i < links.Length; i++)
            {
                AmbulanceRoadLink link = links[i];
                if (link == null || link.pointA == null || link.pointB == null)
                {
                    invalid++;
                    continue;
                }

                Vector3 a = link.pointA.position;
                Vector3 b = link.pointB.position;
                if (!IsFinite(a) || !IsFinite(b) || (a - b).sqrMagnitude <= toleranceSquared * 0.01f)
                {
                    invalid++;
                    continue;
                }

                int nodeA = FindOrAddNode(nodes, adjacency, a, toleranceSquared);
                int nodeB = FindOrAddNode(nodes, adjacency, b, toleranceSquared);
                if (nodeA == nodeB)
                {
                    invalid++;
                    continue;
                }
                if (!adjacency[nodeA].Contains(nodeB)) adjacency[nodeA].Add(nodeB);
                if (!adjacency[nodeB].Contains(nodeA)) adjacency[nodeB].Add(nodeA);
            }

            if (nodes.Count < 2 || invalid > 0)
            {
                report = "Road graph invalid: " + invalid + " invalid links; " + nodes.Count + " nodes";
                graphConnected = false;
                validationReport = report;
                return false;
            }

            bool[] visited = new bool[nodes.Count];
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(0);
            visited[0] = true;
            int reached = 0;
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                reached++;
                for (int n = 0; n < adjacency[current].Count; n++)
                {
                    int next = adjacency[current][n];
                    if (visited[next]) continue;
                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }

            graphConnected = reached == nodes.Count;
            report = graphConnected
                ? "Road graph connected: " + nodes.Count + " nodes / " + links.Length + " links"
                : "Road graph disconnected: reached " + reached + " of " + nodes.Count + " nodes";
            validationReport = report;
            return graphConnected;
        }

        private static int FindOrAddNode(List<Vector3> nodes, List<List<int>> adjacency,
            Vector3 position, float toleranceSquared)
        {
            for (int i = 0; i < nodes.Count; i++)
                if ((nodes[i] - position).sqrMagnitude <= toleranceSquared) return i;
            nodes.Add(position);
            adjacency.Add(new List<int>());
            return nodes.Count - 1;
        }

        private static bool IsFinite(Vector3 value)
        {
            return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
