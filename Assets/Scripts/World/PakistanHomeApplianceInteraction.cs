using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Local on/off controls for mansion appliances, taps and shower effects.</summary>
    public sealed class PakistanHomeApplianceInteraction : MonoBehaviour
    {
        private readonly HashSet<int> playerColliders = new HashSet<int>();
        private string displayName = "Home control";
        private string saveKey = "PSR_Home_Control";
        private Light statusLight;
        private GameObject flowVisual;
        private bool isOn;

        public void Configure(string label, string persistenceKey, Light indicator, GameObject flow)
        {
            displayName = string.IsNullOrEmpty(label) ? "Home control" : label;
            saveKey = string.IsNullOrEmpty(persistenceKey) ? saveKey : persistenceKey;
            statusLight = indicator;
            flowVisual = flow;
            isOn = PlayerPrefs.GetInt(saveKey, 0) == 1;
            ApplyState();
        }

        private static bool IsPlayer(Collider other)
        {
            return other != null && (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Add(other.GetInstanceID());
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Remove(other.GetInstanceID());
        }

        private void Toggle()
        {
            isOn = !isOn;
            PlayerPrefs.SetInt(saveKey,isOn ? 1 : 0);
            PlayerPrefs.Save();
            ApplyState();
        }

        private void ApplyState()
        {
            if (statusLight != null) statusLight.enabled = isOn;
            if (flowVisual != null) flowVisual.SetActive(isOn);
        }

        private void OnGUI()
        {
            if (playerColliders.Count == 0) return;
            float width = Mathf.Min(330f,Screen.width-32f);
            float x = (Screen.width-width)*0.5f;
            float y = Mathf.Max(8f,Screen.height-116f);
            GUI.Box(new Rect(x,y,width,92f),displayName.ToUpperInvariant());
            GUI.Label(new Rect(x+12f,y+26f,width-24f,22f),"Status: " + (isOn ? "ON" : "OFF"));
            if (GUI.Button(new Rect(x+12f,y+54f,width-24f,30f),(isOn ? "TURN OFF " : "TURN ON ") + displayName.ToUpperInvariant()))
                Toggle();
        }
    }
}
