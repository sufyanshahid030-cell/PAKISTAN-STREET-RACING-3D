using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class MobileVehicleInput : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private NitroBoostController nitro;
        private bool leftHeld;
        private bool rightHeld;
        private bool inputSuppressed;
        private bool applicationFocused = true;
        private bool applicationPaused;
        private bool CanDrive => !inputSuppressed && vehicle != null && vehicle.isActiveAndEnabled;

        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (nitro == null) nitro = GetComponent<NitroBoostController>();
        }

        private static float SafeAxis(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? 0f : Mathf.Clamp(value, -1f, 1f);
        }

        public void SetSteer(float value)
        {
            if (!CanDrive)
            {
                leftHeld = false;
                rightHeld = false;
                return;
            }
            leftHeld = false;
            rightHeld = false;
            vehicle.SetSteering(SafeAxis(value));
        }

        public void SetLeftHeld(bool held)
        {
            if (!CanDrive)
            {
                leftHeld = false;
                rightHeld = false;
                return;
            }
            leftHeld = held;
            RefreshSteering();
        }

        public void SetRightHeld(bool held)
        {
            if (!CanDrive)
            {
                leftHeld = false;
                rightHeld = false;
                return;
            }
            rightHeld = held;
            RefreshSteering();
        }

        private void RefreshSteering()
        {
            if (CanDrive)
                vehicle.SetSteering(leftHeld == rightHeld ? 0f : leftHeld ? -1f : 1f);
        }

        public void SetThrottle(float value)
        {
            if (CanDrive) vehicle.SetThrottle(SafeAxis(value));
        }

        public void SetBrake(float value)
        {
            if (CanDrive) vehicle.SetBrake(SafeAxis(value));
        }

        public void SetHandbrake(float value)
        {
            if (CanDrive) vehicle.SetHandbrake(SafeAxis(value) > 0.5f);
        }

        public void SetNitro(float value)
        {
            if (nitro != null)
                nitro.SetBoost(CanDrive && nitro.isActiveAndEnabled && SafeAxis(value) > 0.5f);
        }

        public void ReleaseAll()
        {
            leftHeld = false;
            rightHeld = false;
            if (vehicle != null) vehicle.ClearInputs();
            if (nitro != null) nitro.SetBoost(false);
        }

        private void SetInputSuppressed(bool suppressed)
        {
            if (inputSuppressed == suppressed) return;
            inputSuppressed = suppressed;
            if (inputSuppressed) ReleaseAll();
        }

        private void RefreshApplicationInputState()
        {
            SetInputSuppressed(!applicationFocused || applicationPaused);
        }

        private void OnDisable()
        {
            SetInputSuppressed(true);
            ReleaseAll();
        }

        private void OnEnable()
        {
            RefreshApplicationInputState();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            applicationFocused = hasFocus;
            RefreshApplicationInputState();
        }

        private void OnApplicationPause(bool paused)
        {
            applicationPaused = paused;
            RefreshApplicationInputState();
        }
    }
}