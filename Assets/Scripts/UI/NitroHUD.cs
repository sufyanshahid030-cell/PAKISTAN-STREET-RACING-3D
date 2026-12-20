using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class NitroHUD : MonoBehaviour
    {
        [SerializeField] private NitroBoostController nitro;
        [SerializeField] private Text statusText;

        public void Configure(NitroBoostController controller, Text label)
        {
            nitro = controller;
            statusText = label;
        }

        private void Update()
        {
            if (nitro == null || statusText == null) return;
            int percent = Mathf.RoundToInt(nitro.Charge01 * 100f);
            statusText.text = nitro.IsBoosting ? "NITRO " + percent + "%" : "NITRO " + percent + "%";
        }
    }
}