using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Player-operated sliding interior door with locally persisted open state.</summary>
    public sealed class PakistanHomeInteriorDoor : MonoBehaviour
    {
        private readonly HashSet<int> playerColliders = new HashSet<int>();
        private Transform panel;
        private Collider panelCollider;
        private Vector3 closedPosition;
        private Vector3 targetPosition;
        private string saveKey = "PSR_PlayerHome_InteriorDoor";
        private bool isOpen;

        public void Configure(Transform doorPanel, string key)
        {
            panel = doorPanel;
            if (!string.IsNullOrEmpty(key)) saveKey = key;
            if (panel == null) return;
            closedPosition = panel.localPosition;
            panelCollider = panel.GetComponent<Collider>();
            isOpen = PlayerPrefs.GetInt(saveKey, 0) == 1;
            targetPosition = closedPosition + (isOpen ? Vector3.right * 2.8f : Vector3.zero);
            panel.localPosition = targetPosition;
            if (panelCollider != null) panelCollider.enabled = !isOpen;
        }

        public void Toggle()
        {
            if (panel == null) return;
            isOpen = !isOpen;
            targetPosition = closedPosition + (isOpen ? Vector3.right * 2.8f : Vector3.zero);
            if (panelCollider != null) panelCollider.enabled = !isOpen;
            PlayerPrefs.SetInt(saveKey, isOpen ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Add(other.GetInstanceID());
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Remove(other.GetInstanceID());
        }

        private bool IsPlayer(Collider other)
        {
            return other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                   other.GetComponentInParent<PlayerOnFootController>() != null ||
                   other.GetComponentInParent<ArcadeVehicleController>() != null;
        }

        private void Update()
        {
            if (panel != null)
                panel.localPosition = Vector3.MoveTowards(panel.localPosition, targetPosition, 3.8f * Time.deltaTime);
        }

        private void OnGUI()
        {
            if (playerColliders.Count == 0 || panel == null) return;
            float width = Mathf.Min(300f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(8f, Screen.height - 112f);
            GUI.Box(new Rect(x, y, width, 86f), "HOUSE ROOM DOOR");
            if (GUI.Button(new Rect(x + 12f, y + 38f, width - 24f, 34f), isOpen ? "CLOSE ROOM DOOR" : "OPEN ROOM DOOR"))
                Toggle();
        }
    }
}