using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Projects the player's position onto an ordered, measured road centreline.</summary>
    public sealed class PakistanRouteProgressTracker : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] roadWaypoints = Array.Empty<Transform>();
        [SerializeField] private float[] cumulativeRoadKm = Array.Empty<float>();
        [SerializeField] private float routeProgressKm;
        [SerializeField] private float offRouteDistanceMeters;

        public float RouteProgressKm => routeProgressKm;
        public float OffRouteDistanceMeters => offRouteDistanceMeters;
        public bool IsConfigured => IsProfileValid(roadWaypoints, cumulativeRoadKm);

        public void Configure(Transform target, Transform[] waypoints, float[] chainageKm)
        {
            player = target;
            roadWaypoints = waypoints ?? Array.Empty<Transform>();
            cumulativeRoadKm = chainageKm ?? Array.Empty<float>();
            routeProgressKm = 0f;
            offRouteDistanceMeters = 0f;
        }

        private void Update()
        {
            if (player == null || !IsConfigured) return;
            Vector3 point = player.position;
            float bestSqr = float.PositiveInfinity;
            float bestKm = 0f;
            for (int i = 0; i < roadWaypoints.Length - 1; i++)
            {
                Vector3 a = roadWaypoints[i].position;
                Vector3 b = roadWaypoints[i + 1].position;
                Vector3 segment = b - a;
                float lengthSqr = segment.sqrMagnitude;
                if (lengthSqr < 0.0001f) continue;
                float t = Mathf.Clamp01(Vector3.Dot(point - a, segment) / lengthSqr);
                Vector3 nearest = a + segment * t;
                float sqr = (point - nearest).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    bestKm = Mathf.Lerp(cumulativeRoadKm[i], cumulativeRoadKm[i + 1], t);
                }
            }

            if (float.IsInfinity(bestSqr)) return;
            // Progress is monotonic so reversing or a temporary GPS snap cannot rewind signs.
            routeProgressKm = Mathf.Max(routeProgressKm, bestKm);
            offRouteDistanceMeters = Mathf.Sqrt(bestSqr);
        }

        public static bool IsProfileValid(Transform[] waypoints, float[] chainageKm)
        {
            if (waypoints == null || chainageKm == null || waypoints.Length < 2 ||
                waypoints.Length != chainageKm.Length) return false;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] == null || float.IsNaN(chainageKm[i]) ||
                    float.IsInfinity(chainageKm[i]) || chainageKm[i] < 0f ||
                    (i == 0 && chainageKm[i] != 0f) ||
                    (i > 0 && chainageKm[i] <= chainageKm[i - 1])) return false;
            }
            return true;
        }
    }
}
