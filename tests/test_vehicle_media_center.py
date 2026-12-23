from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class VehicleMediaCenterTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.media = (ROOT / "Assets/Scripts/Vehicle/VehicleMediaCenter.cs").read_text(encoding="utf-8")
        cls.visual = (ROOT / "Assets/Scripts/Garage/ProceduralCarVisual.cs").read_text(encoding="utf-8")
        cls.java = (ROOT / "Assets/Plugins/Android/PSRMediaPicker.androidlib/src/main/java/com/psr/media/PSRMediaPickerActivity.java").read_text(encoding="utf-8")
        cls.manifest = (ROOT / "Assets/Plugins/Android/PSRMediaPicker.androidlib/AndroidManifest.xml").read_text(encoding="utf-8")

    def test_android_storage_picker_uses_user_selected_audio_and_video_documents(self):
        self.assertIn("Intent.ACTION_OPEN_DOCUMENT", self.java)
        self.assertIn("Intent.CATEGORY_OPENABLE", self.java)
        self.assertIn("audio/*", self.java)
        self.assertIn("video/*", self.java)
        self.assertIn("takePersistableUriPermission", self.java)
        self.assertIn("getType(uri)", self.java)
        self.assertIn("queryDisplayName(uri)", self.java)
        self.assertIn("MimeTypeMap", self.java)

    def test_selected_media_is_copied_to_app_private_external_storage(self):
        self.assertIn("getExternalFilesDir(null)", self.java)
        self.assertIn("PSRMedia", self.java)
        self.assertIn("UnityPlayer.UnitySendMessage", self.java)

    def test_car_media_center_has_audio_playback_and_hd_led_video_pipeline(self):
        self.assertIn("UnityWebRequestMultimedia.GetAudioClip", self.media)
        self.assertIn("AudioSource", self.media)
        self.assertIn("VideoPlayer", self.media)
        self.assertIn("RenderTexture", self.media)
        self.assertIn("skipOnDrop = true", self.media)
        self.assertIn("maximumTextureSize = 1280", self.media)

    def test_media_is_attached_to_generated_car_interior_led_screen(self):
        self.assertIn('CreateInteriorPart("HD Infotainment LED Screen"', self.visual)
        self.assertIn("GetComponent<VehicleMediaCenter>()", self.visual)
        self.assertIn("ConfigureScreen(ledScreen)", self.visual)

    def test_unsupported_formats_and_video_decode_errors_are_reported(self):
        self.assertIn("AUDIO FORMAT NOT SUPPORTED", self.media)
        self.assertIn("VIDEO FORMAT/DECODER ERROR", self.media)
        self.assertIn("videoPlayer.errorReceived", self.media)

    def test_media_picker_is_not_exported_and_requires_user_selection(self):
        self.assertIn('android:exported="false"', self.manifest)
        self.assertIn("ACTION_OPEN_DOCUMENT", self.java)


if __name__ == "__main__":
    unittest.main()
