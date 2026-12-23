using UnityEngine;
using System;
using System.Collections.Generic;

namespace PakistanStreetRacing
{
    /// <summary>Flagship Sahiwal Railway Road decoration shop: quote negotiation and fitting orders.</summary>
    public sealed class MakkahAutoDecorationShop : MonoBehaviour
    {
        [System.Serializable]
        private sealed class DecorationJob
        {
            public string title;
            public int parts;
            public int labour;
        }

        private readonly DecorationJob[] jobs =
        {
            new DecorationJob { title = "LED / HID Light Set", parts = 8500, labour = 1800 },
            new DecorationJob { title = "Seat Covers + Floor Mats", parts = 12500, labour = 2500 },
            new DecorationJob { title = "Android HD Panel", parts = 18500, labour = 3000 },
            new DecorationJob { title = "Ambient Cabin Lighting", parts = 6500, labour = 1800 },
            new DecorationJob { title = "Spoiler + Exterior Trim", parts = 11000, labour = 2800 },
            new DecorationJob { title = "Full Interior + Exterior Package", parts = 42000, labour = 8500 }
        };

        private static readonly Dictionary<int, Material> DecorationMaterials = new Dictionary<int, Material>();
        private PlayerProgression progression;
        private readonly HashSet<int> nearbyActorColliderIds = new HashSet<int>();
        private Transform nearbyVehicleRoot;
        private Transform nearbyActorRoot;
        private MakkahAutoNpcIdentity nearestNpc;
        private const float NpcInteractionRange = 3.5f;
        private string nearbyVehicleId = "player";
        private Transform fittingVehicleRoot;
        private string fittingVehicleId = "player";
        private bool playerNearby;
        private int selectedJob;
        private int negotiationStep;
        private int agreedTotal;
        private long fittingEndsAtUtcTicks;
        private const string PendingJobKey = "PSR_MakkahAuto_PendingJob";
        private const string PendingVehicleKey = "PSR_MakkahAuto_PendingVehicle";
        private const string PendingFinishKey = "PSR_MakkahAuto_PendingFinishUtc";
        private const string PendingAmountKey = "PSR_MakkahAuto_PendingAmount";
        private const string PendingBusinessSaleKey = "PSR_MakkahAuto_PendingBusinessSale";
        private bool pendingBusinessSale;
        private bool completeOnStart;
        private string status = "Owner se decoration package select karein.";
        private bool fitting;
        private Vector2 uiScrollPosition;

        public string Status => status;
        public bool IsFitting => fitting;

        private void Awake()
        {
            int pendingJob = PlayerPrefs.GetInt(PendingJobKey, -1);
            long finishTicks = long.TryParse(PlayerPrefs.GetString(PendingFinishKey, "0"), out long parsed) ? parsed : 0L;
            bool validFinishTicks = finishTicks > DateTime.MinValue.Ticks && finishTicks <= DateTime.MaxValue.Ticks;
            if (pendingJob >= 0 && pendingJob < jobs.Length && validFinishTicks)
            {
                selectedJob = pendingJob;
                fittingVehicleId = PlayerPrefs.GetString(PendingVehicleKey, "player");
                agreedTotal = Mathf.Max(0, PlayerPrefs.GetInt(PendingAmountKey, 0));
                fittingEndsAtUtcTicks = finishTicks;
                pendingBusinessSale = PlayerPrefs.GetInt(PendingBusinessSaleKey, 0) == 1;
                fitting = DateTime.UtcNow.Ticks < fittingEndsAtUtcTicks;
                if (!fitting) completeOnStart = true;
                else status = "Pehle se paid fitting job restore ho gaya hai.";
                SetFittersWorking(fitting);
            }
            else if (pendingJob != -1 || PlayerPrefs.HasKey(PendingFinishKey))
            {
                PlayerPrefs.DeleteKey(PendingJobKey);
                PlayerPrefs.DeleteKey(PendingVehicleKey);
                PlayerPrefs.DeleteKey(PendingFinishKey);
                PlayerPrefs.DeleteKey(PendingAmountKey);
                PlayerPrefs.Save();
                status = "Invalid pending fitting record safely reset ho gaya.";
            }
        }

        private void Start()
        {
            if (completeOnStart) CompleteFitting();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
            nearbyActorColliderIds.Add(other.GetInstanceID());
            PlayerOnFootController onFoot = other.GetComponentInParent<PlayerOnFootController>();
            if (onFoot != null) nearbyActorRoot = onFoot.transform;
            else
            {
                PlayerVehicleExitController exitController = other.GetComponentInParent<PlayerVehicleExitController>();
                ArcadeVehicleController actorVehicle = other.GetComponentInParent<ArcadeVehicleController>();
                nearbyActorRoot = exitController != null ? exitController.transform : actorVehicle != null ? actorVehicle.transform : other.transform;
            }
            Transform vehicleRoot = null;
            ArcadeVehicleController vehicle = other.GetComponentInParent<ArcadeVehicleController>();
            if (vehicle != null) vehicleRoot = vehicle.transform;
            if (vehicleRoot == null)
            {
                PlayerVehicleExitController owner = other.GetComponentInParent<PlayerVehicleExitController>();
                if (owner != null) vehicleRoot = owner.transform;
            }
            if (vehicleRoot != null)
            {
                nearbyVehicleRoot = vehicleRoot;
                GarageSelection garage = vehicleRoot.GetComponent<GarageSelection>();
                nearbyVehicleId = garage != null && garage.SelectedVehicle != null ? garage.SelectedVehicle.id : "player";
                RestoreInstalledDecoration(vehicleRoot, nearbyVehicleId);
            }
            progression = other.GetComponentInParent<PlayerProgression>();
            if (progression == null && other.attachedRigidbody != null)
                progression = other.attachedRigidbody.GetComponent<PlayerProgression>();
            playerNearby = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null)
            {
                nearbyActorColliderIds.Remove(other.GetInstanceID());
                if (nearbyActorColliderIds.Count == 0)
                {
                    playerNearby = false;
                    nearbyVehicleRoot = null;
                    nearbyActorRoot = null;
                    nearestNpc = null;
                    progression = null;
                }
            }
        }

        private bool IsVehicleInFittingBay()
        {
            if (nearbyVehicleRoot == null) return false;
            Vector3 localPosition = transform.InverseTransformPoint(nearbyVehicleRoot.position);
            return localPosition.x >= -0.5f && localPosition.x <= 12.5f &&
                   localPosition.z >= 6f && localPosition.z <= 14f;
        }

        private void Update()
        {
            RefreshNearestNpc();
            if (fitting && DateTime.UtcNow.Ticks >= fittingEndsAtUtcTicks) CompleteFitting();
        }

        private void RefreshNearestNpc()
        {
            nearestNpc = null;
            MakkahAutoNpcIdentity[] candidates = GetComponentsInChildren<MakkahAutoNpcIdentity>(true);
            if (!playerNearby || nearbyActorRoot == null)
            {
                foreach (MakkahAutoNpcIdentity idleNpc in candidates)
                    if (idleNpc != null) { MakkahAutoNpcBehaviour idle = idleNpc.GetComponent<MakkahAutoNpcBehaviour>(); if (idle != null) idle.SetInteractionFocus(null); }
                return;
            }
            float bestDistance = NpcInteractionRange;
            foreach (MakkahAutoNpcIdentity candidate in candidates)
            {
                if (candidate == null || !candidate.isOnDuty || !candidate.gameObject.activeInHierarchy) continue;
                float distance = Vector3.Distance(nearbyActorRoot.position, candidate.transform.position);
                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    nearestNpc = candidate;
                }
            }
            foreach (MakkahAutoNpcIdentity candidate in candidates)
            {
                if (candidate == null) continue;
                MakkahAutoNpcBehaviour behaviour = candidate.GetComponent<MakkahAutoNpcBehaviour>();
                if (behaviour != null) behaviour.SetInteractionFocus(candidate == nearestNpc ? nearbyActorRoot : null);
            }
        }

        private void CompleteFitting()
        {
            fitting = false;
            SetFittersWorking(false);
            ApplyDecoration(fittingVehicleRoot, fittingVehicleId, selectedJob);
            string key = "PSR_MakkahAuto_Completed_" + selectedJob;
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
            ShopPurchaseLedger.Record("Makkah Auto - Railway Road", "makkah_decoration_" + selectedJob,
                jobs[selectedJob].title, agreedTotal);
            if (pendingBusinessSale)
            {
                MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                if (business != null) business.RecordCustomerSale(selectedJob, agreedTotal, business.CustomerReviewForPackage(selectedJob));
            }
            pendingBusinessSale = false;
            PlayerPrefs.DeleteKey(PendingBusinessSaleKey);
            PlayerPrefs.DeleteKey(PendingJobKey);
            PlayerPrefs.DeleteKey(PendingVehicleKey);
            PlayerPrefs.DeleteKey(PendingFinishKey);
            PlayerPrefs.DeleteKey(PendingAmountKey);
            PlayerPrefs.Save();
            status = jobs[selectedJob].title + " fitting complete. Decoration car par install ho gayi.";
        }

        private void SetFittersWorking(bool working)
        {
            MakkahAutoFitterAnimation[] fitters = GetComponentsInChildren<MakkahAutoFitterAnimation>(true);
            foreach (MakkahAutoFitterAnimation fitter in fitters) fitter.SetWorking(working);
        }

        private static void RestoreInstalledDecoration(Transform vehicleRoot, string vehicleId)
        {
            if (vehicleRoot == null) return;
            for (int i = 0; i < 6; i++)
                if (PlayerPrefs.GetInt(InstalledKey(vehicleId, i), 0) == 1)
                    ApplyDecoration(vehicleRoot, vehicleId, i);
        }

        private static string InstalledKey(string vehicleId, int job)
        {
            return "PSR_MakkahAuto_Installed_" + (string.IsNullOrEmpty(vehicleId) ? "player" : vehicleId) + "_" + job;
        }

        private static void ApplyDecoration(Transform vehicleRoot, string vehicleId, int job)
        {
            if (job < 0 || job >= 6) return;
            PlayerPrefs.SetInt(InstalledKey(vehicleId, job), 1);
            PlayerPrefs.Save();
            if (vehicleRoot == null) return;
            string rootName = "Makkah Auto Installed Decoration " + job;
            if (vehicleRoot.Find(rootName) == null)
            {
                GameObject root = new GameObject(rootName);
                root.transform.SetParent(vehicleRoot, false);
                Color accent = job == 0 ? new Color(0.15f, 0.85f, 1f) :
                    job == 1 ? new Color(0.18f, 0.16f, 0.14f) :
                    job == 2 ? new Color(0.08f, 0.72f, 0.95f) :
                    job == 3 ? new Color(0.15f, 0.85f, 0.95f) :
                    job == 4 ? new Color(0.12f, 0.13f, 0.15f) : new Color(0.12f, 0.75f, 0.95f);
                if (job == 0 || job == 5)
                {
                    AddVisualPart(root.transform, "Front LED Accent", new Vector3(0f, 0.48f, 1.93f), new Vector3(1.15f, 0.07f, 0.06f), accent);
                    AddVisualPart(root.transform, "Rear LED Accent", new Vector3(0f, 0.42f, -1.93f), new Vector3(1.1f, 0.06f, 0.05f), accent);
                }
                if (job == 1 || job == 5)
                {
                    AddVisualPart(root.transform, "Seat Cover Accent Left", new Vector3(-0.42f, 0.65f, 0.15f), new Vector3(0.42f, 0.12f, 0.5f), accent);
                    AddVisualPart(root.transform, "Seat Cover Accent Right", new Vector3(0.42f, 0.65f, 0.15f), new Vector3(0.42f, 0.12f, 0.5f), accent);
                }
                if (job == 2 || job == 5)
                    AddVisualPart(root.transform, "HD Infotainment Display", new Vector3(0f, 0.82f, 0.25f), new Vector3(0.48f, 0.25f, 0.035f), accent);
                if (job == 3 || job == 5)
                {
                    AddVisualPart(root.transform, "Cabin Ambient Left Strip", new Vector3(-0.72f, 0.55f, 0f), new Vector3(0.035f, 0.035f, 1.1f), accent);
                    AddVisualPart(root.transform, "Cabin Ambient Right Strip", new Vector3(0.72f, 0.55f, 0f), new Vector3(0.035f, 0.035f, 1.1f), accent);
                }
                if (job == 4 || job == 5)
                    AddVisualPart(root.transform, "Sport Rear Spoiler", new Vector3(0f, 0.95f, -1.55f), new Vector3(1.35f, 0.09f, 0.28f), accent);
            }
        }

        private static void AddVisualPart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            int key = color.GetHashCode();
            if (!DecorationMaterials.TryGetValue(key, out Material material) || material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null)
                {
                    material = new Material(shader);
                    material.color = color;
                    DecorationMaterials[key] = material;
                }
            }
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null && material != null) renderer.sharedMaterial = material;
        }

        private void ApplyNegotiation(string negotiator)
        {
            if (fitting) return;
            DecorationJob chosen = jobs[Mathf.Clamp(selectedJob, 0, jobs.Length - 1)];
            if (negotiationStep >= 3)
            {
                status = negotiator + ": final rate Rs " + agreedTotal + ". Is se mazeed discount mumkin nahi.";
                return;
            }

            negotiationStep++;
            int discount = negotiationStep * Mathf.Max(150, chosen.labour / 5);
            agreedTotal = Mathf.Max(chosen.parts, chosen.parts + chosen.labour - discount);
            status = negotiator + " ne " + negotiationStep + " dafa negotiation ke baad final offer Rs " +
                     agreedTotal + " diya. Parts cost se kam rate nahi hoga.";
        }

        private void ShowStaffDialogue(string staffRole)
        {
            switch (staffRole)
            {
                case "owner":
                    status = "Mirza Maqsood: Assalam-o-alaikum! Pehle package aur parts check karein. Rate mein maximum 3 martaba baat ho sakti hai; fitting ke baad bill receipt milegi.";
                    break;
                case "son":
                    status = "Mahad: Android HD panel, ambient cabin lights aur LED upgrade ke options compare kar lein. Aap package select karein, main compatible upgrade samjha deta hoon.";
                    break;
                case "worker":
                    status = "Shop worker: LED/HID, Android panel, seat covers aur floor mats ke available parts aur package options yahan mil jayenge. Final stock aur quality game prototype data hai.";
                    break;
                case "hamza":
                    status = "Hamza: Main LED/HID wiring, connections aur light alignment check karta hoon. Fitting complete hone ke baad lights ka visual upgrade car par lagega.";
                    break;
                case "ahmar":
                    status = "Ahmar: Main seat-cover trim, Android panel placement aur exterior finishing sambhalta hoon. Car ko yellow marks ke andar fitting bay mein park kar dein.";
                    break;
                default:
                    status = "Makkah Auto staff aapki decoration aur fitting mein madad ke liye tayyar hai.";
                    break;
            }
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(390f, Screen.width * 0.46f);
            float height = Mathf.Min(470f, Screen.height * 0.82f);
            float x = Screen.width - width - 18f;
            float y = Screen.height * 0.24f;
            GUI.Box(new Rect(x, y, width, height), "MAKKAH AUTO - RAILWAY ROAD");
            GUILayout.BeginArea(new Rect(x + 12f, y + 28f, width - 24f, height - 40f));
            uiScrollPosition = GUILayout.BeginScrollView(uiScrollPosition);
            if (fitting)
            {
                GUILayout.Label("Hamza aur Ahmar fitting kar rahe hain...");
                float remaining = Mathf.Max(0f, (float)(new DateTime(fittingEndsAtUtcTicks, DateTimeKind.Utc) - DateTime.UtcNow).TotalSeconds);
                GUILayout.Label("WORK IN PROGRESS: " + remaining.ToString("0") + " sec");
            }
            else
            {
                GUILayout.Label("NPC ke qareeb ja kar us se direct baat karein.");
                if (nearestNpc != null)
                {
                    if (GUILayout.Button(nearestNpc.displayName.ToUpperInvariant() + " SE BAAT KAREIN", GUILayout.Height(36f)))
                        ShowStaffDialogue(nearestNpc.role);
                }
                else GUILayout.Label("Kisi staff member se baat ke liye us ke 3.5 metre andar aayein.");
                for (int i = 0; i < jobs.Length; i++)
                {
                    DecorationJob job = jobs[i];
                    MakkahAutoBusinessManager inventory = GetComponent<MakkahAutoBusinessManager>();
                    int available = inventory != null ? inventory.GetPackageStock(i) : -1;
                    GUI.enabled = !fitting && (inventory == null || available > 0);
                    if (GUILayout.Button(job.title + " | Parts Rs " + job.parts + " + Labour Rs " + job.labour + (available >= 0 ? " | Stock " + available : ""), GUILayout.Height(34f)))
                    {
                        selectedJob = i;
                        negotiationStep = 0;
                        agreedTotal = job.parts + job.labour;
                        status = "Aap ne " + job.title + " select kiya. Rate par baat karein.";
                    }
                }
                GUI.enabled = true;
                DecorationJob chosen = jobs[selectedJob];
                int discount = negotiationStep * Mathf.Max(150, chosen.labour / 5);
                agreedTotal = Mathf.Max(chosen.parts, chosen.parts + chosen.labour - discount);
                GUILayout.Label("Initial quote: Rs " + (chosen.parts + chosen.labour));
                GUILayout.Label("Negotiated quote: Rs " + agreedTotal);
                if (GUILayout.Button("MIRZA MAQSOOD SE RATE KARO", GUILayout.Height(32f)))
                    ApplyNegotiation("Mirza Maqsood");
                if (GUILayout.Button("MAHAD SE RATE KARO", GUILayout.Height(32f)))
                    ApplyNegotiation("Mahad");
                if (GUILayout.Button("MAZID NEGOTIATION", GUILayout.Height(30f)))
                    ApplyNegotiation("Makkah Auto counter");
                if (GUILayout.Button("RATE ACCEPT KARO AUR FITTING START", GUILayout.Height(40f)))
                {
                    MakkahAutoCustomerQueue customerQueue = GetComponent<MakkahAutoCustomerQueue>();
                    if (customerQueue != null && customerQueue.ActiveCustomerJobs > 0) status = "Customer workshop busy hai. Pehle unki fitting complete hone dein.";
                    else if (nearbyVehicleRoot == null) status = "Pehle apni car showroom ke andar laayein.";
                    else if (!IsVehicleInFittingBay()) status = "Car ko fitting bay ke yellow floor marks ke andar park karein.";
                    else if (progression == null) status = "Player wallet nahi mila. Player ke qareeb dobara aayein.";
                    else
                    {
                        MakkahAutoBusinessManager business = GetComponent<MakkahAutoBusinessManager>();
                        if (business != null && business.ActiveFitterCount <= 0) status = "Koi fitter duty par nahi. Business office se fitter shift ON karein.";
                        else if (business != null && !business.TryReservePackage(selectedJob)) status = "Is package ka stock khatam hai. Business office se restock karein.";
                        else if (!progression.TrySpendCash(agreedTotal))
                        {
                            if (business != null) business.TryReleasePackageReservation(selectedJob);
                            status = "Cash transaction fail. Balance check karein.";
                        }
                        else
                        {
                            fittingVehicleRoot = nearbyVehicleRoot;
                            fittingVehicleId = nearbyVehicleId;
                            float duration = business != null ? business.GetFittingDuration(12f) : 12f;
                            fittingEndsAtUtcTicks = DateTime.UtcNow.AddSeconds(duration).Ticks;
                            pendingBusinessSale = business != null;
                            PlayerPrefs.SetInt(PendingBusinessSaleKey, pendingBusinessSale ? 1 : 0);
                            PlayerPrefs.SetInt(PendingJobKey, selectedJob);
                            PlayerPrefs.SetString(PendingVehicleKey, fittingVehicleId);
                            PlayerPrefs.SetString(PendingFinishKey, fittingEndsAtUtcTicks.ToString());
                            PlayerPrefs.SetInt(PendingAmountKey, agreedTotal);
                            PlayerPrefs.Save();
                            fitting = true;
                            SetFittersWorking(true);
                            status = "Rate fix. Stock reserve ho gaya; Hamza aur Ahmar fitting shuru kar rahe hain.";
                        }
                    }
                }
            }
            GUILayout.Label(status);
            ShopPurchaseReceipt lastReceipt = ShopPurchaseLedger.Recent(0);
            if (lastReceipt != null && lastReceipt.shopName == "Makkah Auto - Railway Road")
                GUILayout.Label("LAST BILL #" + lastReceipt.receiptNumber + " | " + lastReceipt.itemName + " | Rs " + lastReceipt.amount);
            GUILayout.Label("Makkah Auto bills saved: " + ShopPurchaseLedger.CountForShop("Makkah Auto - Railway Road"));
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
