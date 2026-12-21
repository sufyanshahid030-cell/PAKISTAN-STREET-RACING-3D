using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class WeatherHUD : MonoBehaviour
    {
        [SerializeField] private WeatherController weather;
        [SerializeField] private Button weatherButton;
        [SerializeField] private Text weatherLabel;

        public void Configure(WeatherController controller, Button button, Text label)
        {
            if (weatherButton != null) weatherButton.onClick.RemoveListener(CycleWeather);
            weather = controller;
            weatherButton = button;
            weatherLabel = label;
            if (weatherButton != null) weatherButton.onClick.AddListener(CycleWeather);
            Refresh();
        }

        private void OnDestroy()
        {
            if (weatherButton != null) weatherButton.onClick.RemoveListener(CycleWeather);
        }

        private void CycleWeather()
        {
            if (weather != null) weather.CyclePreset();
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (weather == null) return;
            if (weatherLabel != null) weatherLabel.text = "WEATHER: " + weather.PresetLabel;
            if (weatherButton != null)
            {
                Text label = weatherButton.GetComponentInChildren<Text>();
                if (label != null) label.text = "WEATHER: " + weather.PresetLabel;
            }
        }
    }
}