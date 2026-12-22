using System;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Distance-based fuel use for a player vehicle. Attach beside ArcadeVehicleController.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class FuelTankController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float capacityLitres = 42f;
        [SerializeField, Min(0f)] private float currentLitres = 32f;
        [SerializeField, Min(0f)] private float litresPer100Km = 8.5f;
        [SerializeField, Min(0f)] private float idleLitresPerMinute = 0.025f;

        private Rigidbody body;
        private ArcadeVehicleController vehicle;
        private VehicleEngineController engine;
        public float CapacityLitres => Mathf.Max(1f, capacityLitres);
        public float CurrentLitres => Mathf.Clamp(currentLitres, 0f, CapacityLitres);
        public float Fuel01 => CurrentLitres / CapacityLitres;
        public bool HasFuel => CurrentLitres > 0.001f;
        public event Action<float, float> FuelChanged;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            vehicle = GetComponent<ArcadeVehicleController>();
            engine = GetComponent<VehicleEngineController>();
            capacityLitres = Mathf.Max(1f, capacityLitres);
            currentLitres = Mathf.Clamp(currentLitres, 0f, capacityLitres);
            ApplyEngineState();
        }

        private void FixedUpdate()
        {
            if (currentLitres <= 0f) { ApplyEngineState(); return; }
            bool engineRunning = engine == null || engine.CanDrive;
            if (!engineRunning) return;
            float roadSpeedMetersPerSecond = Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude;
            float distanceKm = roadSpeedMetersPerSecond * Time.fixedDeltaTime / 1000f;
            float movingUse = distanceKm * Mathf.Max(0f, litresPer100Km) / 100f;
            float idleUse = Mathf.Abs(vehicle != null ? vehicle.SpeedKph : 0f) < 1f
                ? Mathf.Max(0f, idleLitresPerMinute) * Time.fixedDeltaTime / 60f : 0f;
            float next = Mathf.Max(0f, currentLitres - movingUse - idleUse);
            if (!Mathf.Approximately(next, currentLitres))
            {
                currentLitres = next;
                ApplyEngineState();
                FuelChanged?.Invoke(CurrentLitres, CapacityLitres);
            }
        }

        public float GetRefillLitres() => Mathf.Max(0f, CapacityLitres - CurrentLitres);

        public void AddFuel(float litres)
        {
            if (float.IsNaN(litres) || float.IsInfinity(litres) || litres <= 0f) return;
            currentLitres = Mathf.Clamp(currentLitres + litres, 0f, CapacityLitres);
            ApplyEngineState();
            FuelChanged?.Invoke(CurrentLitres, CapacityLitres);
        }

        private void ApplyEngineState()
        {
            if (vehicle != null) vehicle.SetFuelCutoff(!HasFuel);
            if (engine == null) engine = GetComponent<VehicleEngineController>();
            if (engine != null) engine.SetFuelAvailable(HasFuel);
        }
    }
}
