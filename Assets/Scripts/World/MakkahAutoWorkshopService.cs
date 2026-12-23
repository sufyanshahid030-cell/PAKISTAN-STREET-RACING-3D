using System;
using UnityEngine;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Local paid workshop service desk for the Makkah Auto fitting bay.</summary>
    public sealed class MakkahAutoWorkshopService : MonoBehaviour
    {
        private static readonly string[] ServiceNames = { "Exterior wash", "Premium detailing", "Tyre inspection" };
        private static readonly int[] ServicePrices = { 1200, 3500, 800 };
        private static readonly int[] ServiceSeconds = { 12, 25, 8 };
        private const string ActiveKey = "PSR_MakkahWorkshop_Active";
        private const string FinishKey = "PSR_MakkahWorkshop_FinishUtc";
        private const string CompletedKey = "PSR_MakkahWorkshop_Completed";
        private PlayerProgression progression;
        private Transform actor;
        private Transform serviceVehicle;
        private bool nearby;
        private bool active;
        private int selectedService;
        private float remaining;
        private int completed;
        private string status = "Workshop service desk: qeemat dekh kar service select karein.";
        private Vector2 scroll;
        private readonly HashSet<int> actorColliderIds = new HashSet<int>();
        private bool completeOnStart;

        private void Awake()
        {
            completed = Mathf.Max(0, PlayerPrefs.GetInt(CompletedKey, 0));
            active = PlayerPrefs.GetInt(ActiveKey, 0) == 1;
            selectedService = Mathf.Clamp(PlayerPrefs.GetInt("PSR_MakkahWorkshop_Selected", 0), 0, ServiceNames.Length - 1);
            if (active)
            {
                long ticks;
                if (!long.TryParse(PlayerPrefs.GetString(FinishKey, "0"), out ticks) ||
                    ticks <= DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
                {
                    ClearPending();
                    status = "Invalid service record reset.";
                }
                else
                {
                    remaining = Mathf.Max(0f, (float)(new DateTime(ticks, DateTimeKind.Utc) - DateTime.UtcNow).TotalSeconds);
                    if (remaining <= 0f) completeOnStart = true;
                    else status = "Paid workshop service restored.";
                }
            }
        }

        private void Start()
        {
            if (completeOnStart) CompleteService();
        }

        private void OnTriggerEnter(Collider other)
        {
            Transform found = FindActor(other);
            if (found == null) return;
            actor = found;
            ArcadeVehicleController vehicleController = other.GetComponentInParent<ArcadeVehicleController>();
            PlayerVehicleExitController exitController = other.GetComponentInParent<PlayerVehicleExitController>();
            if (vehicleController != null) serviceVehicle = vehicleController.transform;
            else if (exitController != null) serviceVehicle = exitController.transform;
            actorColliderIds.Add(other.GetInstanceID());
            progression = other.GetComponentInParent<PlayerProgression>();
            if (progression == null && other.attachedRigidbody != null)
                progression = other.attachedRigidbody.GetComponent<PlayerProgression>();
            nearby = true;
            if (active) BeginVehicleEffects();
        }

        private void OnTriggerExit(Collider other)
        {
            Transform found = FindActor(other);
            if (found == null || actor == null) return;
            if (found == actor || found.IsChildOf(actor) || actor.IsChildOf(found))
            {
                actorColliderIds.Remove(other.GetInstanceID());
                if (actorColliderIds.Count == 0)
                {
                    nearby = false;
                    actor = null;
                    serviceVehicle = null;
                    progression = null;
                }
            }
        }

        private static Transform FindActor(Collider other)
        {
            if (other.GetComponentInParent<PlayerOnFootController>() != null)
                return other.GetComponentInParent<PlayerOnFootController>().transform;
            if (other.GetComponentInParent<PlayerVehicleExitController>() != null)
                return other.GetComponentInParent<PlayerVehicleExitController>().transform;
            if (other.GetComponentInParent<ArcadeVehicleController>() != null)
                return other.GetComponentInParent<ArcadeVehicleController>().transform;
            return null;
        }

        private void Update()
        {
            if (!active) return;
            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            if (remaining <= 0f) CompleteService();
        }

        private void OnGUI()
        {
            if (!nearby || actor == null) return;
            float width = Mathf.Min(420f, Screen.width - 32f);
            GUILayout.BeginArea(new Rect(16f, Screen.height * 0.28f, width, Screen.height * 0.48f), GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("MAKKAH AUTO - WORKSHOP SERVICE");
            GUILayout.Label(status);
            GUILayout.Label("Completed services: " + completed);
            if (active)
            {
                GUILayout.Label(ServiceNames[selectedService] + " in progress");
                GUILayout.Label("Remaining: " + Mathf.CeilToInt(remaining) + " sec");
            }
            else
            {
                for (int i = 0; i < ServiceNames.Length; i++)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(ServiceNames[i] + " | Rs " + ServicePrices[i]);
                    if (GUILayout.Button("BOOK", GUILayout.Width(90f))) StartService(i);
                    GUILayout.EndHorizontal();
                }
                GUILayout.Label("Services are timed workshop activities; tyre inspection is a check, not a tyre replacement.");
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void StartService(int index)
        {
            if (active || index < 0 || index >= ServiceNames.Length) return;
            if (progression == null)
            {
                status = "Player wallet nahi mila. Player ke qareeb aa kar dobara try karein.";
                return;
            }
            if (!progression.TrySpendCash(ServicePrices[index]))
            {
                status = "Cash kam hai. " + ServiceNames[index] + " ke liye Rs " + ServicePrices[index] + " chahiye.";
                return;
            }
            selectedService = index;
            remaining = ServiceSeconds[index];
            active = true;
            PlayerPrefs.SetInt(ActiveKey, 1);
            PlayerPrefs.SetInt("PSR_MakkahWorkshop_Selected", selectedService);
            PlayerPrefs.SetString(FinishKey, DateTime.UtcNow.AddSeconds(remaining).Ticks.ToString());
            PlayerPrefs.Save();
            BeginVehicleEffects();
            status = "Payment received. Workshop service shuru ho gayi.";
        }

        private void BeginVehicleEffects()
        {
            if (serviceVehicle == null || !active) return;
            MakkahAutoWorkshopEffects effects = serviceVehicle.GetComponent<MakkahAutoWorkshopEffects>();
            if (effects == null) effects = serviceVehicle.gameObject.AddComponent<MakkahAutoWorkshopEffects>();
            effects.Begin(selectedService, Mathf.Max(1f, remaining));
        }

        private void CompleteService()
        {
            active = false;
            remaining = 0f;
            completed = Mathf.Min(2000000000, completed + 1);
            PlayerPrefs.SetInt(CompletedKey, completed);
            MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
            if (business != null) business.RecordWorkshopServiceSale(ServicePrices[Mathf.Clamp(selectedService, 0, ServicePrices.Length - 1)]);
            ClearPending();
            status = ServiceNames[Mathf.Clamp(selectedService, 0, ServiceNames.Length - 1)] + " complete. Workshop receipt ready.";
        }

        private void ClearPending()
        {
            active = false;
            PlayerPrefs.DeleteKey(ActiveKey);
            PlayerPrefs.DeleteKey(FinishKey);
            PlayerPrefs.Save();
        }
    }
}
