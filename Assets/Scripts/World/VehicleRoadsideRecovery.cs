using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>
    /// Paid roadside towing for a stranded player vehicle. A scene-authored safe recovery
    /// anchor is mandatory; the system never invents a destination or teleports to an unverified point.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ArcadeVehicleController))]
    public sealed class VehicleRoadsideRecovery : MonoBehaviour
    {
        public const int DefaultRecoveryFee = 2500;

        [SerializeField] private Transform safeRecoveryPoint;
        [SerializeField, Min(0)] private int recoveryFee = DefaultRecoveryFee;
        [SerializeField, Min(0f)] private float stoppedSpeedKph = 2f;

        private ArcadeVehicleController vehicle;
        private Rigidbody body;
        private FuelTankController fuel;
        private VehicleEngineController engine;
        private VehicleConditionController condition;
        private bool destinationResolved;
        private TowTruckRoadDispatchController activeDispatch;
        private PlayerProgression paidWallet;
        private bool failureRefunded;

        public int RecoveryFee => Mathf.Max(0, recoveryFee);
        public bool IsRecoveryInProgress => activeDispatch != null && activeDispatch.IsDispatching;
        public bool IsRecoveryComplete => activeDispatch != null && activeDispatch.IsComplete;
        public bool HasRecoveryFailed => activeDispatch != null && activeDispatch.HasFailed;
        public float RecoveryProgress01 => activeDispatch != null ? activeDispatch.Progress01 : 0f;
        public bool IsBreakdown => !string.IsNullOrEmpty(BreakdownReason);
        public string BreakdownReason
        {
            get
            {
                if (fuel != null && !fuel.HasFuel) return "OUT OF FUEL";
                if (engine != null && engine.State == VehicleEngineState.Stalled) return "ENGINE STALLED";
                if (engine != null && engine.BatteryChargePercent < 8f) return "BATTERY DEAD";
                if (condition != null && condition.HasPuncture) return "TYRE FAILURE";
                if (condition != null && condition.BodyHealth < 10f) return "CRITICAL BODY DAMAGE";
                if (condition != null && condition.EngineTemperatureC >= 120f) return "ENGINE OVERHEATED";
                return "";
            }
        }

        public string RecoveryStatus
        {
            get
            {
                if (activeDispatch != null)
                {
                    if (activeDispatch.IsComplete) return activeDispatch.Status;
                    if (activeDispatch.HasFailed) return activeDispatch.Status + (failureRefunded ? " | FEE REFUNDED" : "");
                    if (activeDispatch.IsDispatching) return activeDispatch.Status;
                }
                if (safeRecoveryPoint == null) return "NO SAFE TOW DESTINATION CONFIGURED";
                if (!IsBreakdown) return "VEHICLE IS NOT BROKEN DOWN";
                if (vehicle != null && vehicle.SpeedKph > stoppedSpeedKph) return "STOP THE VEHICLE FIRST";
                return "CONNECTED ROAD TOW ROUTE READY";
            }
        }

        private void Awake()
        {
            ResolveComponents();
        }

        private void ResolveComponents()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (body == null) body = GetComponent<Rigidbody>();
            if (fuel == null) fuel = GetComponent<FuelTankController>();
            if (engine == null) engine = GetComponent<VehicleEngineController>();
            if (condition == null) condition = GetComponent<VehicleConditionController>();
            ResolveNearestRecoveryPoint();
        }

        private void ResolveNearestRecoveryPoint()
        {
            if (safeRecoveryPoint != null || destinationResolved) return;
            VehicleRecoveryPoint[] points = FindObjectsOfType<VehicleRecoveryPoint>();
            float bestDistance = float.PositiveInfinity;
            for (int i = 0; i < points.Length; i++)
            {
                if (points[i] == null || !points[i].isActiveAndEnabled ||
                    !points[i].IsSafeForVehiclePlacement) continue;
                float distance = (points[i].transform.position - transform.position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    safeRecoveryPoint = points[i].transform;
                }
            }
            destinationResolved = safeRecoveryPoint != null;
        }

        public void ConfigureRecoveryPoint(Transform point)
        {
            safeRecoveryPoint = point;
            destinationResolved = point != null;
            activeDispatch = null;
            paidWallet = null;
            failureRefunded = false;
        }

        public bool CanRequestRecovery(PlayerProgression wallet)
        {
            ResolveComponents();
            return (activeDispatch == null || (!activeDispatch.IsDispatching && !activeDispatch.IsComplete)) && wallet != null && safeRecoveryPoint != null &&
                IsBreakdown && vehicle != null && vehicle.SpeedKph <= Mathf.Max(0f, stoppedSpeedKph) &&
                RecoveryFee > 0 && wallet.Cash >= RecoveryFee;
        }

        public bool TryRequestRecovery(PlayerProgression wallet)
        {
            if (!CanRequestRecovery(wallet)) return false;
            VehicleRecoveryPoint recoveryPoint = safeRecoveryPoint.GetComponent<VehicleRecoveryPoint>();
            TowTruckRoadDispatchController dispatch = recoveryPoint != null
                ? recoveryPoint.GetComponentInChildren<TowTruckRoadDispatchController>(true) : null;
            if (dispatch == null || !dispatch.CanDispatchTo(transform)) return false;
            if (!dispatch.BeginDispatch(transform)) return false;
            if (!wallet.TrySpendCash(RecoveryFee))
            {
                dispatch.CancelDispatch("Tow cancelled - insufficient cash");
                return false;
            }
            vehicle.ClearInputs();
            activeDispatch = dispatch;
            paidWallet = wallet;
            failureRefunded = false;
            return true;
        }

        private void Update()
        {
            if (activeDispatch == null || !activeDispatch.HasFailed || failureRefunded) return;
            if (paidWallet != null) paidWallet.RefundCash(RecoveryFee);
            failureRefunded = true;
        }
    }
}