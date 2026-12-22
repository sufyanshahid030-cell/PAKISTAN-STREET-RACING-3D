using System;
using System.IO;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Relaxed free-roam touring and screenshot/selfie camera controls.</summary>
    public sealed class TourModeController : MonoBehaviour
    {
        [SerializeField] private ArcadeVehicleController vehicle;
        [SerializeField] private PlayerVehicleExitController player;
        [SerializeField] private VehicleCameraFollow followCamera;
        private bool tourMode;
        private bool photoView;
        private string status = "TOUR MODE OFF";
        private string lastPhotoPath = "";
        public bool IsTourMode => tourMode;
        public string LastPhotoPath => lastPhotoPath;

        private void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<ArcadeVehicleController>();
            if (player == null) player = GetComponent<PlayerVehicleExitController>();
            if (Camera.main != null && followCamera == null) followCamera = Camera.main.GetComponent<VehicleCameraFollow>();
        }

        public void SetTourMode(bool enabled)
        {
            tourMode = enabled;
            status = enabled ? "TOUR MODE: EXPLORE AT YOUR OWN PACE" : "TOUR MODE OFF";
            if (!enabled) RestoreDrivingCamera();
        }

        public void TakeSceneryPhoto()
        {
            if (!tourMode) return;
            Transform subject = player != null && player.HumanTransform != null ? player.HumanTransform : transform;
            if (followCamera != null) { followCamera.SetPhotoComposition(subject, false); photoView = true; }
            Capture("SCENERY");
        }

        public void TakeSelfie()
        {
            if (!tourMode || player == null || player.HumanTransform == null)
            {
                status = "SELFIE: EXIT THE CAR FIRST";
                return;
            }
            if (followCamera != null) { followCamera.SetPhotoComposition(player.HumanTransform, true); photoView = true; }
            Capture("SELFIE");
        }

        public void RestoreDrivingCamera()
        {
            if (followCamera != null)
            {
                followCamera.EndPhotoComposition();
                followCamera.SetTarget(player != null && player.IsWalking && player.HumanTransform != null
                    ? player.HumanTransform : transform);
            }
            photoView = false;
        }

        private void Capture(string label)
        {
            string fileName = "PSR_" + label + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            lastPhotoPath = Path.Combine(Application.persistentDataPath, fileName);
            ScreenCapture.CaptureScreenshot(lastPhotoPath, 2);
            status = label + " SAVED: " + fileName;
        }

        private void OnGUI()
        {
            float width = Mathf.Min(300f, Screen.width * 0.38f);
            float x = Screen.width - width - 16f;
            float y = Screen.height - 220f;
            GUI.Box(new Rect(x, y, width, 204f), tourMode ? "PAKISTAN TOUR MODE" : "FREE ROAM");
            if (GUI.Button(new Rect(x + 12f, y + 28f, width - 24f, 38f), tourMode ? "END TOUR" : "START TOUR MODE"))
                SetTourMode(!tourMode);
            if (!tourMode) return;
            if (GUI.Button(new Rect(x + 12f, y + 72f, (width - 30f) * 0.5f, 38f), "PHOTO"))
                TakeSceneryPhoto();
            if (GUI.Button(new Rect(x + 18f + (width - 30f) * 0.5f, y + 72f, (width - 30f) * 0.5f, 38f), "SELFIE"))
                TakeSelfie();
            if (GUI.Button(new Rect(x + 12f, y + 116f, width - 24f, 34f), photoView ? "RETURN CAMERA" : "CAMERA READY"))
                RestoreDrivingCamera();
            GUI.Label(new Rect(x + 12f, y + 154f, width - 24f, 40f), status);
        }
    }
}
