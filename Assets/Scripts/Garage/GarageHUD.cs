using UnityEngine;
using UnityEngine.UI;

namespace PakistanStreetRacing
{
    public sealed class GarageHUD : MonoBehaviour
    {
        [SerializeField] private GarageSelection garage;
        [SerializeField] private Text vehicleText;
        [SerializeField] private Text paintText;

        public void Configure(GarageSelection selection, Text vehicleLabel, Text paintLabel)
        {
            garage = selection;
            vehicleText = vehicleLabel;
            paintText = paintLabel;
            Refresh();
            if (garage != null) garage.SelectionChanged += OnSelectionChanged;
        }

        private void OnDestroy()
        {
            if (garage != null) garage.SelectionChanged -= OnSelectionChanged;
        }

        public void NextVehicle() { if (garage != null) garage.SelectNextVehicle(); }
        public void PreviousVehicle() { if (garage != null) garage.SelectPreviousVehicle(); }
        public void NextPaint() { if (garage != null) garage.SelectPaint(garage.SelectedPaintIndex + 1); }

        private void OnSelectionChanged(VehicleDefinition vehicle, int paintIndex) => Refresh();
        private void Refresh()
        {
            if (garage == null) return;
            if (vehicleText != null)
            {
                VehicleDefinition data = garage.SelectedVehicle;
                vehicleText.text = data.displayName + "  |  " + data.className + "  |  " + (garage.SelectedVehicleIndex + 1) + "/" + GarageCatalog.VehicleCount;
            }
            if (paintText != null) paintText.text = "PAINT " + (garage.SelectedPaintIndex + 1) + "/20";
        }
    }
}