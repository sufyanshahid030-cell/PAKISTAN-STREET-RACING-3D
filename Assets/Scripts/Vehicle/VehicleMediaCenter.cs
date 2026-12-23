using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class VehicleMediaCenter : MonoBehaviour
    {
        private const string PickerClass = "com.psr.media.PSRMediaPickerActivity";
        private const string AudioPrefsKey = "PSR_MEDIA_AUDIO_PATH";
        private const string VideoPrefsKey = "PSR_MEDIA_VIDEO_PATH";
        [SerializeField] private Renderer ledScreen;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private int maximumTextureSize = 1280;
        private RenderTexture videoTexture;
        private string audioPath = string.Empty;
        private string videoPath = string.Empty;
        private string status = "MEDIA CENTER READY";
        private bool audioLoading;
        private bool videoPreparing;
        private bool screenOn = true;
        private MaterialPropertyBlock propertyBlock;
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        public string Status => status;
        public bool IsAudioPlaying => audioSource != null && audioSource.isPlaying;
        public bool IsVideoPlaying => videoPlayer != null && videoPlayer.isPlaying;

        private void Awake()
        {
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 0f;
            if (videoPlayer == null) videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = true;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.SetTargetAudioSource(0, audioSource);
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.skipOnDrop = true;
            videoPlayer.waitForFirstFrame = true;
            audioPath = PlayerPrefs.GetString(AudioPrefsKey, string.Empty);
            videoPath = PlayerPrefs.GetString(VideoPrefsKey, string.Empty);
            propertyBlock = new MaterialPropertyBlock();
            CreateScreenTexture();
        }

        public void ConfigureScreen(Renderer screen)
        {
            ledScreen = screen;
            ApplyScreenTexture();
        }

        private void CreateScreenTexture()
        {
            if (videoTexture != null) return;
            videoTexture = new RenderTexture(maximumTextureSize, 720, 0, RenderTextureFormat.ARGB32);
            videoTexture.name = "PSR HD Infotainment LED";
            videoTexture.useMipMap = false;
            videoTexture.autoGenerateMips = false;
            videoTexture.Create();
            if (videoPlayer != null) videoPlayer.targetTexture = videoTexture;
            ApplyScreenTexture();
        }

        private void ApplyScreenTexture()
        {
            if (ledScreen == null || videoTexture == null) return;
            if (propertyBlock == null) propertyBlock = new MaterialPropertyBlock();
            ledScreen.GetPropertyBlock(propertyBlock);
            propertyBlock.SetTexture(BaseMapId, videoTexture);
            propertyBlock.SetTexture(MainTexId, videoTexture);
            ledScreen.SetPropertyBlock(propertyBlock);
        }

        private void Update()
        {
            if (videoPlayer != null && videoPlayer.isPlaying && !screenOn) videoPlayer.Pause();
            else if (videoPlayer != null && screenOn && videoPlayer.isPaused) videoPlayer.Play();
        }

        public void PickAudio() => OpenPicker("audio/*", "OnMediaFilePicked");
        public void PickVideo() => OpenPicker("video/*", "OnMediaFilePicked");

        private void OpenPicker(string mimeType, string callback)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass picker = new AndroidJavaClass(PickerClass))
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    picker.CallStatic("launch", activity, gameObject.name, callback, mimeType);
                status = "SELECT A FILE FROM PHONE STORAGE";
            }
            catch (Exception ex) { status = "PICKER ERROR: " + ex.GetType().Name; }
#else
            status = "PHONE STORAGE PICKER IS ANDROID ONLY";
#endif
        }

        public void OnMediaFilePicked(string result)
        {
            if (string.IsNullOrEmpty(result)) { status = "FILE SELECTION CANCELLED"; return; }
            string[] parts = result.Split(new[] { '|' }, 2);
            if (parts.Length != 2 || !File.Exists(parts[1])) { status = "UNABLE TO READ SELECTED FILE"; return; }
            string kind = parts[0];
            string path = parts[1];
            if (kind == "audio")
            {
                if (videoPlayer != null) videoPlayer.Stop();
                audioPath = path;
                PlayerPrefs.SetString(AudioPrefsKey, audioPath);
                PlayerPrefs.Save();
                StartCoroutine(LoadAndPlayAudio(audioPath));
            }
            else if (kind == "video")
            {
                if (audioSource != null) audioSource.Stop();
                videoPath = path;
                PlayerPrefs.SetString(VideoPrefsKey, videoPath);
                PlayerPrefs.Save();
                PrepareVideo(videoPath);
            }
        }

        private IEnumerator LoadAndPlayAudio(string path)
        {
            audioLoading = true;
            status = "LOADING AUDIO...";
            string uri = new Uri(path).AbsoluteUri;
            using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.UNKNOWN))
            {
                yield return request.SendWebRequest();
                audioLoading = false;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    status = "AUDIO FORMAT NOT SUPPORTED";
                    yield break;
                }
                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip == null) { status = "AUDIO DECODE FAILED"; yield break; }
                audioSource.Stop();
                audioSource.clip = clip;
                audioSource.Play();
                status = "NOW PLAYING: " + Path.GetFileName(path);
            }
        }

        private void PrepareVideo(string path)
        {
            CreateScreenTexture();
            videoPreparing = true;
            status = "PREPARING HD VIDEO...";
            videoPlayer.Stop();
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = new Uri(path).AbsoluteUri;
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.errorReceived -= OnVideoError;
            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.errorReceived += OnVideoError;
            videoPlayer.Prepare();
        }

        private void OnVideoPrepared(VideoPlayer player)
        {
            videoPreparing = false;
            player.Play();
            status = "LED VIDEO PLAYING";
        }

        private void OnVideoError(VideoPlayer player, string message)
        {
            videoPreparing = false;
            status = "VIDEO FORMAT/DECODER ERROR";
            Debug.LogWarning("PSR media video error: " + message);
        }

        public void ToggleAudio()
        {
            if (audioSource == null) return;
            if (audioSource.isPlaying) audioSource.Pause();
            else if (audioSource.clip != null) audioSource.UnPause();
            else if (!string.IsNullOrEmpty(audioPath)) StartCoroutine(LoadAndPlayAudio(audioPath));
        }

        public void StopAudio() { if (audioSource != null) audioSource.Stop(); }
        public void ToggleVideo()
        {
            screenOn = !screenOn;
            if (videoPlayer == null) return;
            if (!screenOn) videoPlayer.Pause();
            else if (videoPlayer.isPrepared) videoPlayer.Play();
            else if (!string.IsNullOrEmpty(videoPath)) PrepareVideo(videoPath);
        }
        public void StopVideo() { if (videoPlayer != null) videoPlayer.Stop(); }

        private void OnGUI()
        {
            if (!enabled || !gameObject.activeInHierarchy || !IsPlayerVehicle()) return;
            float width = Mathf.Min(520f, Screen.width - 24f);
            float x = (Screen.width - width) * 0.5f;
            float y = Screen.height - 178f;
            GUI.Box(new Rect(x, y, width, 166f), "CAR HD LED / MEDIA CENTER");
            GUI.Label(new Rect(x + 12f, y + 25f, width - 24f, 24f), status);
            float gap = 6f;
            float buttonWidth = (width - 36f) / 3f;
            if (GUI.Button(new Rect(x + 10f, y + 55f, buttonWidth, 34f), "ADD SONG"))
                PickAudio();
            if (GUI.Button(new Rect(x + 18f + buttonWidth, y + 55f, buttonWidth, 34f), IsAudioPlaying ? "PAUSE SONG" : "PLAY SONG"))
                ToggleAudio();
            if (GUI.Button(new Rect(x + 26f + buttonWidth * 2f, y + 55f, buttonWidth, 34f), "STOP AUDIO"))
                StopAudio();
            if (GUI.Button(new Rect(x + 10f, y + 98f, buttonWidth, 34f), "ADD VIDEO"))
                PickVideo();
            if (GUI.Button(new Rect(x + 18f + buttonWidth, y + 98f, buttonWidth, 34f), screenOn ? "LED SCREEN OFF" : "LED SCREEN ON"))
                ToggleVideo();
            if (GUI.Button(new Rect(x + 26f + buttonWidth * 2f, y + 98f, buttonWidth, 34f), "STOP VIDEO"))
                StopVideo();
        }

        private bool IsPlayerVehicle()
        {
            return GetComponent<ArcadeVehicleController>() != null &&
                   GetComponent<TrafficVehicleProfile>() == null;
        }

        private void OnDestroy()
        {
            if (videoTexture != null)
            {
                videoTexture.Release();
                Destroy(videoTexture);
            }
        }
    }
}
