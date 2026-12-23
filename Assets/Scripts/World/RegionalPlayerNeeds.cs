using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight persisted hunger/thirst loop for on-foot regional exploration.</summary>
    public sealed class RegionalPlayerNeeds : MonoBehaviour
    {
        private const string HungerKey = "PSR_Needs_Hunger";
        private const string ThirstKey = "PSR_Needs_Thirst";
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;
        [SerializeField] private float hungerDrainPerMinute = 0.65f;
        [SerializeField] private float thirstDrainPerMinute = 0.95f;
        private float saveAt;
        public float Hunger => hunger;
        public float Thirst => thirst;
        public bool IsCritical => hunger <= 15f || thirst <= 15f;

        private void Awake()
        {
            hunger = Mathf.Clamp(PlayerPrefs.GetFloat(HungerKey, 100f), 0f, 100f);
            thirst = Mathf.Clamp(PlayerPrefs.GetFloat(ThirstKey, 100f), 0f, 100f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            hunger = Mathf.Max(0f, hunger - hungerDrainPerMinute * Time.deltaTime / 60f);
            thirst = Mathf.Max(0f, thirst - thirstDrainPerMinute * Time.deltaTime / 60f);
            if (Time.time >= saveAt)
            {
                Save();
                saveAt = Time.time + 10f;
            }
        }

        public void ConsumeWater() { thirst = Mathf.Min(100f, thirst + 38f); Save(); }
        public void ConsumeSnack() { hunger = Mathf.Min(100f, hunger + 28f); Save(); }
        public void ConsumeFruit() { hunger = Mathf.Min(100f, hunger + 18f); thirst = Mathf.Min(100f, thirst + 12f); Save(); }

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() { Save(); }
        private void Save()
        {
            PlayerPrefs.SetFloat(HungerKey, hunger);
            PlayerPrefs.SetFloat(ThirstKey, thirst);
            PlayerPrefs.Save();
        }
    }
}
