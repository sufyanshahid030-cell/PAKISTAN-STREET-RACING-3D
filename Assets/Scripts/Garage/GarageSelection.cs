using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    public sealed class GarageSelection : MonoBehaviour
    {
        private const string SelectedKey = "PSR_Garage_SelectedVehicle";
        private const string PaintKey = "PSR_Garage_SelectedPaint";
        [SerializeField] private ArcadeVehicleController vehicleController;
        [SerializeField] private Renderer[] paintRenderers;
        [SerializeField] private ProceduralCarVisual carVisual;
        [SerializeField] private int selectedVehicleIndex;
        [SerializeField] private int selectedPaintIndex;
        public event Action<VehicleDefinition, int> SelectionChanged;
        public VehicleDefinition SelectedVehicle => GarageCatalog.GetVehicle(selectedVehicleIndex);
        public int SelectedPaintIndex => selectedPaintIndex;
        public int SelectedVehicleIndex => selectedVehicleIndex;

        private void Awake()
        {
            selectedVehicleIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedKey, 0), 0, GarageCatalog.VehicleCount - 1);
            selectedPaintIndex = Mathf.Clamp(PlayerPrefs.GetInt(PaintKey, 0), 0, GarageCatalog.Paints.Length - 1);
            if (carVisual == null) carVisual = GetComponent<ProceduralCarVisual>();
            ApplySelection();
        }

        public void SelectNextVehicle() => SelectVehicle(selectedVehicleIndex + 1);
        public void SelectPreviousVehicle() => SelectVehicle(selectedVehicleIndex - 1);

        public void SelectVehicle(int index)
        {
            selectedVehicleIndex = (index % GarageCatalog.VehicleCount + GarageCatalog.VehicleCount) % GarageCatalog.VehicleCount;
            PlayerPrefs.SetInt(SelectedKey, selectedVehicleIndex);
            PlayerPrefs.Save();
            ApplySelection();
        }

        public void SelectPaint(int index)
        {
            selectedPaintIndex = (index % GarageCatalog.Paints.Length + GarageCatalog.Paints.Length) % GarageCatalog.Paints.Length;
            PlayerPrefs.SetInt(PaintKey, selectedPaintIndex);
            PlayerPrefs.Save();
            ApplyPaint();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        public void Configure(ArcadeVehicleController controller, Renderer[] renderers)
        {
            vehicleController = controller;
            paintRenderers = renderers;
            if (carVisual == null) carVisual = GetComponent<ProceduralCarVisual>();
            ApplySelection();
        }

        private void ApplySelection()
        {
            if (vehicleController != null)
            {
                VehicleDefinition data = SelectedVehicle;
                vehicleController.ApplyGarageStats(Mathf.Lerp(6500f, 14500f, data.acceleration),
                    Mathf.Lerp(140f, 330f, data.topSpeed));
            }
            if (carVisual != null) carVisual.ApplyDefinition(SelectedVehicle, GarageCatalog.Paints[selectedPaintIndex]);
            if (carVisual != null) paintRenderers = carVisual.GetPaintRenderers();
            ApplyPaint();
            SelectionChanged?.Invoke(SelectedVehicle, selectedPaintIndex);
        }

        private void ApplyPaint()
        {
            if (paintRenderers == null) return;
            Color color = GarageCatalog.Paints[selectedPaintIndex];
            if (carVisual != null) carVisual.SetPaint(color);
            foreach (Renderer target in paintRenderers)
            {
                if (target == null) continue;
                foreach (Material material in target.materials)
                {
                    if (material != null && material.HasProperty("_Color")) material.color = color;
                }
            }
        }
    }
}