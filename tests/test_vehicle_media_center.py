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

    def test_phone_picker_supports_multi_song_selection_and_returns_playlist_paths(self):
        self.assertIn("Intent.EXTRA_ALLOW_MULTIPLE", self.java)
        self.assertIn("data.getClipData()", self.java)
        self.assertIn("String.join", self.java)
        self.assertIn("audioPlaylist.AddRange", self.media)
        self.assertIn("SaveAudioPlaylist()", self.media)

    def test_in_car_media_controls_include_previous_and_next_track(self):
        self.assertIn("public void NextSong()", self.media)
        self.assertIn("public void PreviousSong()", self.media)
        self.assertIn('"NEXT SONG"', self.media)
        self.assertIn('"PREVIOUS"', self.media)

    def test_playlist_advances_automatically_after_natural_track_end(self):
        self.assertIn("audioSource.time >= audioSource.clip.length - 0.2f", self.media)
        self.assertIn("if (audioPlaylist.Count > 1) NextSong();", self.media)
        self.assertIn("audioPaused", self.media)
        self.assertIn("audioStopped", self.media)


    def test_saved_video_restores_and_plays_on_the_car_led_screen(self):
        self.assertIn("private void Start()", self.media)
        self.assertIn("File.Exists(videoPath)", self.media)
        self.assertIn("PrepareVideo(videoPath)", self.media)

    def test_audio_loading_is_cancelled_when_switching_media_or_stopping(self):
        self.assertIn("private void CancelAudioLoad()", self.media)
        self.assertIn("StopCoroutine(audioLoadRoutine)", self.media)
        self.assertIn("CancelAudioLoad();", self.media)
        self.assertIn("audioLoadRoutine = StartCoroutine", self.media)

    def test_music_uses_car_speakers_and_shows_track_visualizer_on_led_screen(self):
        self.assertIn("audioSource.spatialBlend = 0.38f", self.media)
        self.assertIn("CreateAudioVisualizer()", self.media)
        self.assertIn("UpdateAudioVisualizer()", self.media)
        self.assertIn("Car LED Music Visualizer", self.media)
        self.assertIn("audioVisualizerTitle.text", self.media)

    def test_media_playback_resumes_only_if_it_was_playing_before_app_pause(self):
        self.assertIn("resumeAudioAfterAppPause", self.media)
        self.assertIn("resumeVideoAfterAppPause", self.media)

    def test_playlist_can_remove_current_song_and_clear_saved_playlist(self):
        self.assertIn("public void RemoveCurrentSong()", self.media)
        self.assertIn("public void ClearPlaylist()", self.media)
        self.assertIn("PlayerPrefs.DeleteKey(AudioPrefsKey + \"_LIST\")", self.media)
        self.assertIn('"REMOVE SONG"', self.media)


    def test_new_track_selection_cancels_previous_load_and_stops_video(self):
        play = self.media.split("private void PlayAudioAt(int index)", 1)[1].split("public void NextSong()", 1)[0]
        self.assertIn("CancelAudioLoad();", play)
        self.assertIn("videoPlayer.Stop();", play)
        self.assertIn("StartCoroutine(LoadAndPlayAudio(audioPlaylist[audioIndex]))", play)

    def test_switching_to_video_cancels_audio_and_clears_playback_flags(self):
        picked = self.media.split("public void OnMediaFilePicked(string result)", 1)[1].split("private void SaveAudioPlaylist()", 1)[0]
        self.assertIn("StopAudio();", picked)
        stop = self.media.split("public void StopAudio()", 1)[1].split("private void OnApplicationPause", 1)[0]
        self.assertIn("CancelAudioLoad();", stop)
        self.assertIn("audioStopped = true;", stop)

    def test_media_destroy_cancels_pending_audio_load(self):
        destroy = self.media.split("private void OnDestroy()", 1)[1]
        self.assertIn("CancelAudioLoad();", destroy)



if __name__ == "__main__":
    unittest.main()
