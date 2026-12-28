using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Live world-space dealership placard for one showroom slot.</summary>
    [DisallowMultipleComponent]
    public sealed class CarShowroomDisplayLabel : MonoBehaviour
    {
        [SerializeField] private CarShowroom showroom;
        [SerializeField] private TextMesh textMesh;
        [SerializeField, Range(0, CarShowroom.DisplaySlotCount - 1)] private int slot;
        private GarageSelection garage;

        public void Configure(CarShowroom source, TextMesh label, int displaySlot)
        {
            showroom = source;
            textMesh = label;
            slot = Mathf.Clamp(displaySlot, 0, CarShowroom.DisplaySlotCount - 1);
            Refresh();
        }

        private void OnEnable()
        {
            if (showroom != null) showroom.SlotStateChanged += OnSlotStateChanged;
            garage = FindObjectOfType<GarageSelection>();
            Refresh();
            InvokeRepeating(nameof(Refresh), 0.5f, 0.5f);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(Refresh));
            if (showroom != null) showroom.SlotStateChanged -= OnSlotStateChanged;
        }

        private void OnSlotStateChanged(int changedSlot, VehicleDefinition vehicle, bool owned)
        {
            if (changedSlot == slot) Refresh();
        }

        private void Refresh()
        {
            if (showroom == null || textMesh == null || !showroom.TryGetVehicle(slot, out VehicleDefinition vehicle)) return;
            if (garage == null) garage = FindObjectOfType<GarageSelection>();
            string status = showroom.GetSlotStatus(slot, garage);
            textMesh.text = GarageCatalog.GetMakeName(vehicle).ToUpperInvariant() + " " + vehicle.displayName +
                "\nRs " + vehicle.unlockCost + "   " + status +
                "\nACC " + Mathf.RoundToInt(vehicle.acceleration * 100f) +
                "  HND " + Mathf.RoundToInt(vehicle.handling * 100f) +
                "  SPD " + Mathf.RoundToInt(vehicle.topSpeed * 100f);
            textMesh.color = status == "OWNED - SELECT" ? new Color(0.35f, 1f, 0.55f) :
                status == "BUY NOW" ? new Color(1f, 0.88f, 0.38f) :
                status.StartsWith("NEED Rs") ? new Color(1f, 0.55f, 0.42f) : Color.white;
        }
    }
}