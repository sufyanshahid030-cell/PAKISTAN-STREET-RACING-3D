using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Procedural front windshield wipers with manual and rain-responsive modes.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleWiperController : MonoBehaviour
    {
        [SerializeField] private bool wipersOn;
        [SerializeField] private bool automaticMode = true;
        [SerializeField, Range(0.25f, 3f)] private float sweepCyclesPerSecond = 0.85f;
        [SerializeField, Range(20f, 75f)] private float sweepAngle = 54f;
        private Transform leftPivot;
        private Transform rightPivot;
        private WeatherController weather;
        private float phase;
        public bool WipersOn => wipersOn;
        public bool AutomaticMode => automaticMode;

        private void Awake()
        {
            BuildWipers();
            weather = FindObjectOfType<WeatherController>();
        }

        private void Update()
        {
            if (weather == null) weather = FindObjectOfType<WeatherController>();
            if (automaticMode)
            {
                bool rain = weather != null && weather.CurrentPreset == WeatherController.WeatherPreset.Rain;
                if (rain != wipersOn) wipersOn = rain;
            }
            if (wipersOn) phase += Time.deltaTime * Mathf.Max(0.25f, sweepCyclesPerSecond) * Mathf.PI * 2f;
            float sweep = wipersOn ? Mathf.Sin(phase) * sweepAngle : 0f;
            if (leftPivot != null) leftPivot.localRotation = Quaternion.Euler(0f, sweep, 0f);
            if (rightPivot != null) rightPivot.localRotation = Quaternion.Euler(0f, -sweep, 0f);
        }

        public void ToggleWipers()
        {
            automaticMode = false;
            wipersOn = !wipersOn;
        }
        public void SetWipers(bool enabled)
        {
            automaticMode = false;
            wipersOn = enabled;
        }
        public void ToggleAutomaticMode()
        {
            automaticMode = !automaticMode;
            if (!automaticMode) wipersOn = false;
        }
        public void SetAutomaticMode(bool enabled)
        {
            automaticMode = enabled;
            if (!enabled) wipersOn = false;
        }

        private void BuildWipers()
        {
            Material rubber = MakeMaterial(new Color(0.025f, 0.03f, 0.035f));
            leftPivot = BuildBlade("Left Windshield Wiper", -0.34f, rubber);
            rightPivot = BuildBlade("Right Windshield Wiper", 0.34f, rubber);
        }

        private Transform BuildBlade(string label, float x, Material material)
        {
            GameObject pivot = new GameObject(label + " Pivot");
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = new Vector3(x, 0.60f, 0.73f);
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = label;
            blade.transform.SetParent(pivot.transform, false);
            blade.transform.localPosition = new Vector3(x < 0f ? 0.20f : -0.20f, 0.015f, 0.18f);
            blade.transform.localScale = new Vector3(0.055f, 0.035f, 0.58f);
            Renderer renderer = blade.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = blade.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return pivot.transform;
        }

        private void OnGUI()
        {
            // AI traffic also has this controller; only the player vehicle should draw controls.
            if (GetComponent<PlayerVehicleExitController>() == null) return;
            float width = 132f;
            float x = 18f;
            float y = Screen.height - 176f;
            if (GUI.Button(new Rect(x, y, width, 48f), wipersOn ? "WIPERS: ON" : "WIPERS: OFF"))
                ToggleWipers();
            if (GUI.Button(new Rect(x, y + 54f, width, 48f), automaticMode ? "AUTO: ON" : "AUTO: OFF"))
                ToggleAutomaticMode();
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}