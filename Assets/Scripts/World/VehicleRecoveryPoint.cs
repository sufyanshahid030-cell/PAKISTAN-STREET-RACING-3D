using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Scene-authored, validated roadside location where a disabled vehicle may be recovered.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleRecoveryPoint : MonoBehaviour
    {
        [SerializeField] private string pointId = "recovery-point";
        [SerializeField] private bool safeForVehiclePlacement = true;
        public string PointId => pointId;
        public bool IsSafeForVehiclePlacement => safeForVehiclePlacement;

        public void Configure(string id, bool safe)
        {
            pointId = string.IsNullOrWhiteSpace(id) ? "recovery-point" : id.Trim();
            safeForVehiclePlacement = safe;
        }
    }
}