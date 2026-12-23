using UnityEngine;

namespace PakistanStreetRacing
{
    [DisallowMultipleComponent]
    public sealed class RaceStartFinishPresentation : MonoBehaviour
    {
        [SerializeField] private RaceSessionManager race;
        [SerializeField] private Transform player;
        [SerializeField, Range(0f, 1f)] private float audioVolume = 0.42f;
        private AudioSource audioSource;
        private AudioClip countdownClip;
        private AudioClip goClip;
        private AudioClip finishClip;
        private ParticleSystem celebration;
        private VehicleEngineAudio playerEngineAudio;
        private Light[] startLights;
        private int lastCountdownNumber = -1;
        private bool goPlayed;
        private bool finishPlayed;
        private float goOverlayUntil;
        private float finishOverlayUntil;

        public void Configure(RaceSessionManager session, Transform playerRoot, Light[] lights = null)
        {
            race = session;
            player = playerRoot;
            playerEngineAudio = playerRoot != null ? playerRoot.GetComponent<VehicleEngineAudio>() : null;
            startLights = lights;
            EnsureEffects();
        }

        private void Awake() { EnsureEffects(); }

        private void EnsureEffects()
        {
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.loop = false;
                audioSource.spatialBlend = 0f;
                audioSource.volume = Mathf.Clamp01(audioVolume);
            }
            if (countdownClip == null) countdownClip = CreateTone("PSR_Countdown_Beep", 660f, 0.12f);
            if (goClip == null) goClip = CreateTone("PSR_Race_GO", 990f, 0.32f);
            if (finishClip == null) finishClip = CreateTone("PSR_Race_Finish", 1180f, 0.52f);
            if (celebration == null)
            {
                GameObject fx = new GameObject("Race Finish Celebration");
                fx.transform.SetParent(transform, false);
                celebration = fx.AddComponent<ParticleSystem>();
                var main = celebration.main;
                main.duration = 2.2f;
                main.loop = false;
                main.playOnAwake = false;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.8f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
                main.startColor = new ParticleSystem.MinMaxGradient(
                    new Color(1f, 0.78f, 0.12f), new Color(0.15f, 0.85f, 1f));
                main.gravityModifier = 0.65f;
                var emission = celebration.emission;
                emission.enabled = false;
                var shape = celebration.shape;
                shape.shapeType = ParticleSystemShapeType.Cone;
                shape.angle = 42f;
                shape.radius = 0.7f;
                var renderer = celebration.GetComponent<ParticleSystemRenderer>();
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
            }
        }

        private void UpdateStartLights()
        {
            if (startLights == null) return;
            int active = race.HasStarted ? 2 : race.CountdownRemaining > 2f ? 0 : 1;
            for (int i = 0; i < startLights.Length; i++)
                if (startLights[i] != null) startLights[i].enabled = i == active;
        }

        private static AudioClip CreateTone(string name, float frequency, float duration)
        {
            const int rate = 22050;
            int count = Mathf.CeilToInt(rate * duration);
            AudioClip clip = AudioClip.Create(name, count, 1, rate, false);
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / rate;
                float envelope = Mathf.Min(1f, t * 45f) * Mathf.Clamp01((duration - t) * 12f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.28f;
            }
            clip.SetData(samples, 0);
            return clip;
        }

        private void Update()
        {
            if (race == null) return;
            UpdateStartLights();
            if (playerEngineAudio != null) playerEngineAudio.SetRaceLaunchRev(!race.HasStarted && !race.IsFinished && race.CountdownRemaining > 0f);
            if (!race.HasStarted && !race.IsFinished)
            {
                int number = Mathf.CeilToInt(race.CountdownRemaining);
                if (number > 0 && number != lastCountdownNumber)
                {
                    lastCountdownNumber = number;
                    if (audioSource != null && countdownClip != null) audioSource.PlayOneShot(countdownClip);
                }
                goPlayed = false;
                finishPlayed = false;
            }
            else if (race.HasStarted && !goPlayed)
            {
                goPlayed = true;
                goOverlayUntil = Time.unscaledTime + 0.9f;
                if (audioSource != null && goClip != null) audioSource.PlayOneShot(goClip);
            }

            if (race.IsFinished && !finishPlayed)
            {
                finishPlayed = true;
                finishOverlayUntil = Time.unscaledTime + 2.8f;
                if (audioSource != null && finishClip != null) audioSource.PlayOneShot(finishClip);
                if (celebration != null)
                {
                    celebration.transform.position = player != null
                        ? player.position + Vector3.up * 1.6f : transform.position;
                    celebration.Play();
                    celebration.Emit(96);
                }
            }
            if (race.IsFinished) lastCountdownNumber = -1;
        }

        private void OnGUI()
        {
            if (race == null) return;
            bool countdown = !race.HasStarted && !race.IsFinished && race.CountdownRemaining > 0f;
            bool go = race.HasStarted && !race.IsFinished && Time.unscaledTime < goOverlayUntil;
            bool finished = race.IsFinished && Time.unscaledTime < finishOverlayUntil;
            if (!countdown && !go && !finished) return;
            string label = finished ? "RACE FINISHED" : go ? "GO!" : Mathf.CeilToInt(race.CountdownRemaining).ToString();
            float width = finished ? 460f : go ? 250f : 190f;
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height * 0.31f, width, 116f);
            Color previous = GUI.color;
            GUI.color = new Color(0.015f, 0.04f, 0.07f, 0.88f);
            GUI.Box(panel, GUIContent.none);
            GUI.color = go ? new Color(0.2f, 1f, 0.55f) : new Color(1f, 0.82f, 0.2f);
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = finished ? 38 : go ? 58 : 68;
            style.fontStyle = FontStyle.Bold;
            GUI.Label(panel, label, style);
            GUI.color = previous;
        }

        private void OnDestroy()
        {
            if (playerEngineAudio != null) playerEngineAudio.SetRaceLaunchRev(false);
            if (countdownClip != null) Destroy(countdownClip);
            if (goClip != null) Destroy(goClip);
            if (finishClip != null) Destroy(finishClip);
        }
    }
}