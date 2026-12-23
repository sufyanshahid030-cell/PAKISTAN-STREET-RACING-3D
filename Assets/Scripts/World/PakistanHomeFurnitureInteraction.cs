using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Simple proximity interaction for home furniture activity points.</summary>
    public sealed class PakistanHomeFurnitureInteraction : MonoBehaviour
    {
        private readonly HashSet<int> playerColliders = new HashSet<int>();
        private PakistanPlayerHomeLifestyle lifestyle;
        private string displayName = "Home activity";
        private string activityName = "Home activity";
        private PakistanHomeActivityVisual activityVisual;

        public void Configure(string label, string activity, PakistanPlayerHomeLifestyle controller, Transform visualTarget)
        {
            displayName = string.IsNullOrEmpty(label) ? "Home activity" : label;
            activityName = string.IsNullOrEmpty(activity) ? displayName : activity;
            lifestyle = controller;
            if (visualTarget != null) activityVisual = visualTarget.GetComponent<PakistanHomeActivityVisual>();
        }

        private bool IsPlayer(Collider other)
        {
            return other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                   other.GetComponentInParent<PlayerOnFootController>() != null ||
                   other.GetComponentInParent<ArcadeVehicleController>() != null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Add(other.GetInstanceID());
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other)) playerColliders.Remove(other.GetInstanceID());
        }

        private void OnGUI()
        {
            if (playerColliders.Count == 0 || lifestyle == null) return;
            float width = Mathf.Min(320f, Screen.width - 32f);
            float x = (Screen.width - width) * 0.5f;
            float y = Mathf.Max(8f, Screen.height - 112f);
            GUI.Box(new Rect(x, y, width, 86f), displayName);
            if (GUI.Button(new Rect(x + 12f, y + 38f, width - 24f, 34f), "USE " + displayName.ToUpperInvariant()))
            {
                lifestyle.UseActivity(activityName);
                if (activityVisual != null) activityVisual.Play();
            }
        }
    }
}