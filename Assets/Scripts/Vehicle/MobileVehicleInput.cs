using System.Collections.Generic;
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
        private float directThrottle;
        private float directBrake;
        private bool directHandbrake;
        private bool directNitro;
        private readonly HashSet<int> leftSources = new HashSet<int>();
        private readonly HashSet<int> rightSources = new HashSet<int>();
        private readonly Dictionary<int, float> throttleSources = new Dictionary<int, float>();
        private readonly Dictionary<int, float> brakeSources = new Dictionary<int, float>();
        private readonly HashSet<int> handbrakeSources = new HashSet<int>();
        private readonly HashSet<int> nitroSources = new HashSet<int>();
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
            leftHeld = false;
            rightHeld = false;
            if (CanDrive) vehicle.SetSteering(SafeAxis(value));
            else if (vehicle != null) vehicle.SetSteering(0f);
        }

        public void SetLeftHeld(bool held)
        {
            leftHeld = CanDrive && held;
            RefreshSteering();
        }

        public void SetRightHeld(bool held)
        {
            rightHeld = CanDrive && held;
            RefreshSteering();
        }

        public void SetSteeringHeld(int sourceId, bool left, bool held)
        {
            HashSet<int> sources = left ? leftSources : rightSources;
            if (held && CanDrive) sources.Add(sourceId);
            else sources.Remove(sourceId);
            RefreshSteering();
        }

        private void RefreshSteering()
        {
            if (vehicle != null)
                vehicle.SetSteering(CanDrive && (leftHeld || leftSources.Count > 0) != (rightHeld || rightSources.Count > 0)
                    ? ((leftHeld || leftSources.Count > 0) ? -1f : 1f) : 0f);
        }

        public void SetThrottle(float value)
        {
            directThrottle = SafeAxis(value);
            RefreshThrottle();
        }

        public void SetThrottleHeld(int sourceId, float value, bool held)
        {
            if (held && CanDrive) throttleSources[sourceId] = SafeAxis(value);
            else throttleSources.Remove(sourceId);
            RefreshThrottle();
        }

        private void RefreshThrottle()
        {
            if (vehicle == null) return;
            bool forward = false, reverse = false;
            float strongest = 0f;
            foreach (float value in throttleSources.Values)
            {
                if (value > 0f) forward = true;
                if (value < 0f) reverse = true;
                if (Mathf.Abs(value) > Mathf.Abs(strongest)) strongest = value;
            }
            float result = throttleSources.Count == 0 ? directThrottle : forward && reverse ? 0f : strongest;
            vehicle.SetThrottle(CanDrive ? result : 0f);
        }

        public void SetBrake(float value)
        {
            directBrake = SafeAxis(value);
            RefreshBrake();
        }

        public void SetBrakeHeld(int sourceId, float value, bool held)
        {
            if (held && CanDrive) brakeSources[sourceId] = Mathf.Clamp01(SafeAxis(value));
            else brakeSources.Remove(sourceId);
            RefreshBrake();
        }

        private void RefreshBrake()
        {
            float result = directBrake;
            foreach (float value in brakeSources.Values) result = Mathf.Max(result, value);
            if (vehicle != null) vehicle.SetBrake(CanDrive ? result : 0f);
        }

        public void SetHandbrake(float value)
        {
            directHandbrake = SafeAxis(value) > 0.5f;
            RefreshHandbrake();
        }

        public void SetHandbrakeHeld(int sourceId, bool held)
        {
            if (held && CanDrive) handbrakeSources.Add(sourceId);
            else handbrakeSources.Remove(sourceId);
            RefreshHandbrake();
        }

        private void RefreshHandbrake()
        {
            if (vehicle != null) vehicle.SetHandbrake(CanDrive && (directHandbrake || handbrakeSources.Count > 0));
        }

        public void SetNitro(float value)
        {
            directNitro = SafeAxis(value) > 0.5f;
            RefreshNitro();
        }

        public void SetNitroHeld(int sourceId, bool held)
        {
            if (held && CanDrive && nitro != null && nitro.isActiveAndEnabled) nitroSources.Add(sourceId);
            else nitroSources.Remove(sourceId);
            RefreshNitro();
        }

        private void RefreshNitro()
        {
            if (nitro != null)
                nitro.SetBoost(CanDrive && nitro.isActiveAndEnabled && (directNitro || nitroSources.Count > 0));
        }

        public void ReleaseAll()
        {
            leftHeld = false;
            rightHeld = false;
            directThrottle = 0f;
            directBrake = 0f;
            directHandbrake = false;
            directNitro = false;
            leftSources.Clear();
            rightSources.Clear();
            throttleSources.Clear();
            brakeSources.Clear();
            handbrakeSources.Clear();
            nitroSources.Clear();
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