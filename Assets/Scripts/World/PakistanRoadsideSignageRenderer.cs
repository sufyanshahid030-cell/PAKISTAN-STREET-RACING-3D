using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Builds physical roadside destination boards at authored road anchors and updates
    /// the in-car remaining-distance display from the measured road-chainage profile.
    /// </summary>
    public sealed class PakistanRoadsideSignageRenderer : MonoBehaviour
    {
        [Serializable]
        public sealed class BoardPlacement
        {
            public Transform anchor;
            [Min(0f)] public float routeChainageKm;
            public string boardLabel = "DESTINATIONS";
        }

        [SerializeField] private Transform player;
        [SerializeField] private Transform[] roadWaypoints = Array.Empty<Transform>();
        [SerializeField] private string[] orderedStopNames = Array.Empty<string>();
        [SerializeField] private PakistanSettlementKind[] stopKinds = Array.Empty<PakistanSettlementKind>();
        [SerializeField] private float[] cumulativeRoadKm = Array.Empty<float>();
        [SerializeField] private BoardPlacement[] boardPlacements = Array.Empty<BoardPlacement>();
        [SerializeField] private Text routeDistanceHud;
        [SerializeField] private string roadLabel = "ROAD";
        [SerializeField] private Color boardColor = new Color(0.02f, 0.22f, 0.15f);
        [SerializeField] private Color letteringColor = Color.white;
        [SerializeField] private float refreshInterval = 0.25f;

        private PakistanRouteProgressTracker tracker;
        private float nextRefresh;
        private readonly List<GameObject> generatedBoards = new List<GameObject>();

        public void Configure(Transform target, Transform[] waypoints, string[] names,
            PakistanSettlementKind[] kinds, float[] chainageKm, BoardPlacement[] placements,
            Text distanceHud, string routeName)
        {
            player = target;
            roadWaypoints = waypoints ?? Array.Empty<Transform>();
            orderedStopNames = names ?? Array.Empty<string>();
            stopKinds = kinds ?? Array.Empty<PakistanSettlementKind>();
            cumulativeRoadKm = chainageKm ?? Array.Empty<float>();
            boardPlacements = placements ?? Array.Empty<BoardPlacement>();
            routeDistanceHud = distanceHud;
            roadLabel = routeName ?? string.Empty;
            Rebuild();
        }

        private void Start() { Rebuild(); }

        private void Update()
        {
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + Mathf.Max(0.1f, refreshInterval);
            if (tracker == null || !tracker.IsConfigured) return;
            UpdateDistanceHud();
        }

        private void Rebuild()
        {
            for (int i = 0; i < generatedBoards.Count; i++)
                if (generatedBoards[i] != null) Destroy(generatedBoards[i]);
            generatedBoards.Clear();
            tracker = GetComponent<PakistanRouteProgressTracker>();
            if (tracker == null) tracker = gameObject.AddComponent<PakistanRouteProgressTracker>();
            tracker.Configure(player, roadWaypoints, cumulativeRoadKm);
            if (!PakistanRouteProgressTracker.IsProfileValid(roadWaypoints, cumulativeRoadKm) ||
                orderedStopNames.Length != cumulativeRoadKm.Length ||
                stopKinds.Length != cumulativeRoadKm.Length)
            {
                Debug.LogWarning("Road signage disabled: measured route profile is incomplete or invalid.", this);
                return;
            }

            for (int i = 0; i < boardPlacements.Length; i++)
                BuildBoard(boardPlacements[i]);
            UpdateDistanceHud();
        }

        private void BuildBoard(BoardPlacement placement)
        {
            if (placement == null || placement.anchor == null) return;
            PakistanRoadSignEntry[] entries;
            if (!TryGetBoardEntries(placement.routeChainageKm, out entries))
            {
                Debug.LogWarning("Skipping roadside sign with invalid chainage: " + placement.boardLabel, this);
                return;
            }
            GameObject root = new GameObject("Road Destination Sign - " + placement.boardLabel);
            root.transform.SetParent(placement.anchor, false);
            generatedBoards.Add(root);
            CreatePart(root.transform, "Left Post", new Vector3(-1.35f, 1.25f, 0f),
                new Vector3(0.12f, 2.5f, 0.12f), new Color(0.22f, 0.22f, 0.2f));
            CreatePart(root.transform, "Right Post", new Vector3(1.35f, 1.25f, 0f),
                new Vector3(0.12f, 2.5f, 0.12f), new Color(0.22f, 0.22f, 0.2f));
            CreatePart(root.transform, "Green Sign Panel", new Vector3(0f, 2.35f, 0f),
                new Vector3(2.9f, 1.65f, 0.16f), boardColor);
            TextMesh heading = CreateText(root.transform, placement.boardLabel,
                new Vector3(0f, 2.92f, -0.095f), 0.22f, TextAlignment.Center);
            heading.color = letteringColor;
            for (int line = 0; line < entries.Length && line < 3; line++)
            {
                TextMesh label = CreateText(root.transform, PakistanRoadSignage.FormatBoardLine(entries[line]),
                    new Vector3(0f, 2.55f - line * 0.42f, -0.1f), 0.25f, TextAlignment.Center);
                label.color = letteringColor;
            }
        }

        private bool TryGetBoardEntries(float boardChainageKm, out PakistanRoadSignEntry[] entries)
        {
            return PakistanRoadSignage.TryBuildUpcomingSigns(roadLabel, orderedStopNames,
                stopKinds, cumulativeRoadKm, boardChainageKm, 3, out entries);
        }

        private void UpdateDistanceHud()
        {
            if (routeDistanceHud == null || tracker == null) return;
            PakistanRoadSignEntry[] upcoming;
            if (tracker.OffRouteDistanceMeters > 60f)
            {
                routeDistanceHud.text = roadLabel + "  |  OFF ROUTE";
                return;
            }
            if (tracker.RouteProgressKm >= cumulativeRoadKm[cumulativeRoadKm.Length - 1] - 0.05f)
            {
                routeDistanceHud.text = roadLabel + "  |  ARRIVED";
                return;
            }
            if (!PakistanRoadSignage.TryBuildUpcomingSigns(roadLabel, orderedStopNames,
                stopKinds, cumulativeRoadKm, tracker.RouteProgressKm, 1, out upcoming))
            {
                routeDistanceHud.text = roadLabel + "  |  ROUTE DATA UNAVAILABLE";
                return;
            }
            routeDistanceHud.text = PakistanRoadSignage.FormatRouteConfirmation(
                roadLabel, upcoming[0].placeName, upcoming[0].distanceFromPlayerKm);
        }

        private static void CreatePart(Transform parent, string name, Vector3 position,
            Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }

        private static TextMesh CreateText(Transform parent, string value, Vector3 position,
            float characterSize, TextAlignment alignment)
        {
            GameObject label = new GameObject("Sign Text");
            label.transform.SetParent(parent, false);
            label.transform.localPosition = position;
            TextMesh mesh = label.AddComponent<TextMesh>();
            mesh.text = value;
            mesh.characterSize = characterSize;
            mesh.fontSize = 48;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = alignment;
            mesh.fontStyle = FontStyle.Bold;
            mesh.color = Color.white;
            return mesh;
        }
    }
}
