using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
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
        private readonly List<string> audioPlaylist = new List<string>();
        private int audioIndex;
        private string videoPath = string.Empty;
        private string status = "MEDIA CENTER READY";
        private bool audioLoading;
        private Coroutine audioLoadRoutine;
        private bool audioPaused;
        private bool audioStopped;
        private bool videoPreparing;
        private bool screenOn = true;
        private bool resumeAudioAfterAppPause;
        private bool resumeVideoAfterAppPause;
        private MaterialPropertyBlock propertyBlock;
        private Transform audioVisualizerRoot;
        private TextMesh audioVisualizerTitle;
        private readonly Transform[] audioVisualizerBars = new Transform[9];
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
            audioSource.spatialBlend = 0.38f;
            audioSource.minDistance = 3f;
            audioSource.maxDistance = 32f;
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
            if (videoPlayer == null) videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = true;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.SetTargetAudioSource(0, audioSource);
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.skipOnDrop = true;
            videoPlayer.waitForFirstFrame = true;
            audioPath = PlayerPrefs.GetString(AudioPrefsKey, string.Empty);
            string savedPlaylist = PlayerPrefs.GetString(AudioPrefsKey + "_LIST", string.Empty);
            if (!string.IsNullOrEmpty(savedPlaylist))
                audioPlaylist.AddRange(savedPlaylist.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
            if (audioPlaylist.Count == 0 && !string.IsNullOrEmpty(audioPath)) audioPlaylist.Add(audioPath);
            audioIndex = Mathf.Clamp(PlayerPrefs.GetInt(AudioPrefsKey + "_INDEX", 0), 0, Mathf.Max(0, audioPlaylist.Count - 1));
            videoPath = PlayerPrefs.GetString(VideoPrefsKey, string.Empty);
            propertyBlock = new MaterialPropertyBlock();
            CreateScreenTexture();
        }

        public void ConfigureScreen(Renderer screen)
        {
            ledScreen = screen;
            ApplyScreenTexture();
            CreateAudioVisualizer();
        }


        private void CreateAudioVisualizer()
        {
            if (ledScreen == null || audioVisualizerRoot != null) return;
            GameObject root = new GameObject("Car LED Music Visualizer");
            root.transform.SetParent(ledScreen.transform, false);
            Vector3 screenScale = ledScreen.transform.localScale;
            root.transform.localScale = new Vector3(1f / Mathf.Max(0.001f, screenScale.x), 1f / Mathf.Max(0.001f, screenScale.y), 1f);
            root.transform.localPosition = new Vector3(0f, 0f, 0.56f);
            root.transform.localRotation = Quaternion.identity;
            audioVisualizerRoot = root.transform;

            GameObject titleObject = new GameObject("Now Playing Title");
            titleObject.transform.SetParent(audioVisualizerRoot, false);
            titleObject.transform.localPosition = new Vector3(0f, 0.055f, 0f);
            audioVisualizerTitle = titleObject.AddComponent<TextMesh>();
            audioVisualizerTitle.anchor = TextAnchor.MiddleCenter;
            audioVisualizerTitle.alignment = TextAlignment.Center;
            audioVisualizerTitle.fontSize = 42;
            audioVisualizerTitle.characterSize = 0.012f;
            audioVisualizerTitle.color = new Color(0.28f, 0.9f, 1f);
            audioVisualizerTitle.text = "NOW PLAYING";

            for (int i = 0; i < audioVisualizerBars.Length; i++)
            {
                GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bar.name = "Music Equalizer Bar " + i;
                bar.transform.SetParent(audioVisualizerRoot, false);
                bar.transform.localPosition = new Vector3((i - 4) * 0.026f, -0.035f, 0f);
                bar.transform.localScale = new Vector3(0.012f, 0.025f, 0.006f);
                Collider collider = bar.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
                Renderer renderer = bar.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                    if (shader == null) shader = Shader.Find("Standard");
                    if (shader != null)
                    {
                        Material material = new Material(shader);
                        material.color = new Color(0.12f, 0.78f, 1f);
                        renderer.sharedMaterial = material;
                    }
                }
                audioVisualizerBars[i] = bar.transform;
            }
            root.SetActive(false);
        }

        private void UpdateAudioVisualizer()
        {
            if (audioVisualizerRoot == null) return;
            bool visible = screenOn && audioSource != null && audioSource.isPlaying &&
                           (videoPlayer == null || !videoPlayer.isPlaying);
            if (audioVisualizerRoot.gameObject.activeSelf != visible)
                audioVisualizerRoot.gameObject.SetActive(visible);
            if (!visible) return;
            if (audioVisualizerTitle != null)
            {
                string title = Path.GetFileNameWithoutExtension(audioPath);
                if (title.Length > 19) title = title.Substring(0, 18) + "…";
                audioVisualizerTitle.text = title.ToUpperInvariant();
            }
            for (int i = 0; i < audioVisualizerBars.Length; i++)
            {
                Transform bar = audioVisualizerBars[i];
                if (bar == null) continue;
                float wave = Mathf.Abs(Mathf.Sin(Time.time * (4.2f + i * 0.31f) + i * 1.17f));
                float height = 0.012f + wave * 0.042f;
                bar.localScale = new Vector3(0.012f, height, 0.006f);
                Vector3 position = bar.localPosition;
                position.y = -0.035f + height * 0.5f;
                bar.localPosition = position;
            }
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

        private void Start()
        {
            if (!string.IsNullOrEmpty(videoPath) && File.Exists(videoPath)) PrepareVideo(videoPath);
            else if (!string.IsNullOrEmpty(videoPath)) status = "SAVED VIDEO FILE IS MISSING";
        }

        private void Update()
        {
            if (videoPlayer != null && videoPlayer.isPlaying && !screenOn) videoPlayer.Pause();
            else if (videoPlayer != null && screenOn && videoPlayer.isPaused) videoPlayer.Play();
            UpdateAudioVisualizer();
            if (!audioLoading && !audioPaused && !audioStopped && audioSource != null &&
                audioSource.clip != null && !audioSource.isPlaying && audioSource.time >= audioSource.clip.length - 0.2f)
            {
                if (audioPlaylist.Count > 1) NextSong();
                else audioStopped = true;
            }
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
            if (parts.Length != 2 || string.IsNullOrEmpty(parts[1])) { status = "UNABLE TO READ SELECTED FILE"; return; }
            string kind = parts[0];
            string[] selectedPaths = parts[1].Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (kind == "audio")
            {
                audioPlaylist.Clear();
                for (int i = 0; i < selectedPaths.Length; i++)
                    if (File.Exists(selectedPaths[i])) audioPlaylist.Add(selectedPaths[i]);
                if (audioPlaylist.Count == 0) { status = "NO READABLE SONGS SELECTED"; return; }
                if (videoPlayer != null) videoPlayer.Stop();
                audioIndex = 0;
                SaveAudioPlaylist();
                PlayAudioAt(audioIndex);
            }
            else if (kind == "video")
            {
                string path = selectedPaths.Length > 0 ? selectedPaths[0] : string.Empty;
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) { status = "VIDEO FILE UNAVAILABLE"; return; }
                StopAudio();
                videoPath = path;
                PlayerPrefs.SetString(VideoPrefsKey, videoPath);
                PlayerPrefs.Save();
                PrepareVideo(videoPath);
            }
        }

        private void SaveAudioPlaylist()
        {
            audioPath = audioPlaylist[audioIndex];
            PlayerPrefs.SetString(AudioPrefsKey, audioPath);
            PlayerPrefs.SetString(AudioPrefsKey + "_LIST", string.Join("\n", audioPlaylist));
            PlayerPrefs.SetInt(AudioPrefsKey + "_INDEX", audioIndex);
            PlayerPrefs.Save();
        }

        private void PlayAudioAt(int index)
        {
            if (audioPlaylist.Count == 0) { status = "ADD SONGS FROM PHONE STORAGE"; return; }
            // Only the newest user selection may finish loading and start playback.
            CancelAudioLoad();
            if (videoPlayer != null && (videoPlayer.isPlaying || videoPlayer.isPrepared))
                videoPlayer.Stop();
            audioIndex = (index % audioPlaylist.Count + audioPlaylist.Count) % audioPlaylist.Count;
            audioPaused = false;
            audioStopped = false;
            SaveAudioPlaylist();
            audioLoadRoutine = StartCoroutine(LoadAndPlayAudio(audioPlaylist[audioIndex]));
        }

        public void NextSong() { if (audioPlaylist.Count > 0) PlayAudioAt(audioIndex + 1); }
        public void PreviousSong() { if (audioPlaylist.Count > 0) PlayAudioAt(audioIndex - 1); }

        public void RemoveCurrentSong()
        {
            if (audioPlaylist.Count == 0) return;
            audioPlaylist.RemoveAt(Mathf.Clamp(audioIndex, 0, audioPlaylist.Count - 1));
            if (audioSource != null) audioSource.Stop();
            audioPaused = false;
            audioStopped = true;
            if (audioPlaylist.Count == 0)
            {
                audioIndex = 0;
                audioPath = string.Empty;
                PlayerPrefs.DeleteKey(AudioPrefsKey);
                PlayerPrefs.DeleteKey(AudioPrefsKey + "_LIST");
                PlayerPrefs.DeleteKey(AudioPrefsKey + "_INDEX");
                PlayerPrefs.Save();
                status = "PLAYLIST CLEARED";
                return;
            }
            audioIndex = Mathf.Clamp(audioIndex, 0, audioPlaylist.Count - 1);
            SaveAudioPlaylist();
            status = "REMOVED CURRENT SONG";
        }

        public void ClearPlaylist()
        {
            if (audioSource != null) audioSource.Stop();
            audioPlaylist.Clear();
            audioIndex = 0;
            audioPath = string.Empty;
            audioPaused = false;
            audioStopped = true;
            PlayerPrefs.DeleteKey(AudioPrefsKey);
            PlayerPrefs.DeleteKey(AudioPrefsKey + "_LIST");
            PlayerPrefs.DeleteKey(AudioPrefsKey + "_INDEX");
            PlayerPrefs.Save();
            status = "PLAYLIST CLEARED";
        }

        private void CancelAudioLoad()
        {
            if (audioLoadRoutine != null) StopCoroutine(audioLoadRoutine);
            audioLoadRoutine = null;
            audioLoading = false;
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
                audioLoadRoutine = null;
                if (request.result != UnityWebRequest.Result.Success)
                {
                    status = "AUDIO FORMAT NOT SUPPORTED";
                    yield break;
                }
                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip == null) { status = "AUDIO DECODE FAILED"; yield break; }
                audioSource.Stop();
                audioSource.clip = clip;
                audioPaused = false;
                audioStopped = false;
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
            if (audioSource.isPlaying) { audioSource.Pause(); audioPaused = true; }
            else if (audioSource.clip != null && audioPaused) { audioSource.UnPause(); audioPaused = false; audioStopped = false; }
            else if (audioPlaylist.Count > 0) PlayAudioAt(audioIndex);
        }

        public void StopAudio() { CancelAudioLoad(); if (audioSource != null) audioSource.Stop(); audioPaused = false; audioStopped = true; }
        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                resumeAudioAfterAppPause = audioSource != null && audioSource.isPlaying;
                resumeVideoAfterAppPause = videoPlayer != null && videoPlayer.isPlaying;
                if (resumeAudioAfterAppPause) audioSource.Pause();
                if (resumeVideoAfterAppPause) videoPlayer.Pause();
            }
            else
            {
                if (resumeAudioAfterAppPause && audioSource != null) audioSource.UnPause();
                if (resumeVideoAfterAppPause && screenOn && videoPlayer != null && videoPlayer.isPrepared) videoPlayer.Play();
                resumeAudioAfterAppPause = false;
                resumeVideoAfterAppPause = false;
            }
        }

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
            float y = Screen.height - 218f;
            GUI.Box(new Rect(x, y, width, 206f), "CAR HD LED / MEDIA CENTER");
            GUI.Label(new Rect(x + 12f, y + 25f, width - 24f, 24f), status);
            float buttonWidth = (width - 36f) / 3f;
            GUI.Label(new Rect(x + 12f, y + 47f, width - 24f, 20f),
                audioPlaylist.Count == 0 ? "PLAYLIST EMPTY" : "SONG " + (audioIndex + 1) + " / " + audioPlaylist.Count);
            if (GUI.Button(new Rect(x + 10f, y + 70f, buttonWidth, 34f), "ADD SONGS")) PickAudio();
            if (GUI.Button(new Rect(x + 18f + buttonWidth, y + 70f, buttonWidth, 34f), IsAudioPlaying ? "PAUSE SONG" : "PLAY SONG")) ToggleAudio();
            if (GUI.Button(new Rect(x + 26f + buttonWidth * 2f, y + 70f, buttonWidth, 34f), "STOP AUDIO")) StopAudio();
            if (GUI.Button(new Rect(x + 10f, y + 112f, buttonWidth, 34f), "PREVIOUS")) PreviousSong();
            if (GUI.Button(new Rect(x + 18f + buttonWidth, y + 112f, buttonWidth, 34f), "NEXT SONG")) NextSong();
            if (GUI.Button(new Rect(x + 26f + buttonWidth * 2f, y + 112f, buttonWidth, 34f), "ADD VIDEO")) PickVideo();
            if (GUI.Button(new Rect(x + 10f, y + 154f, buttonWidth, 34f), screenOn ? "LED SCREEN OFF" : "LED SCREEN ON")) ToggleVideo();
            if (GUI.Button(new Rect(x + 18f + buttonWidth, y + 154f, buttonWidth, 34f), "STOP VIDEO")) StopVideo();
            if (GUI.Button(new Rect(x + 26f + buttonWidth * 2f, y + 154f, buttonWidth, 34f), "REMOVE SONG")) RemoveCurrentSong();
        }

        private bool IsPlayerVehicle()
        {
            return GetComponent<ArcadeVehicleController>() != null &&
                   GetComponent<TrafficVehicleProfile>() == null;
        }

        private void OnDestroy()
        {
            CancelAudioLoad();
            if (videoTexture != null)
            {
                videoTexture.Release();
                Destroy(videoTexture);
            }
        }
    }
}
