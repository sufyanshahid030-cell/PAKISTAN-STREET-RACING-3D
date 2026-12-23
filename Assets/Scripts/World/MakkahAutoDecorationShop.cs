using UnityEngine;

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

        private PlayerProgression progression;
        private bool playerNearby;
        private int selectedJob;
        private int negotiationStep;
        private int agreedTotal;
        private float fittingEndsAt;
        private string status = "Owner se decoration package select karein.";
        private bool fitting;

        public string Status => status;
        public bool IsFitting => fitting;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerVehicleExitController>() == null &&
                other.GetComponentInParent<PlayerOnFootController>() == null &&
                other.GetComponentInParent<ArcadeVehicleController>() == null) return;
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
                playerNearby = false;
        }

        private void Update()
        {
            if (fitting && Time.time >= fittingEndsAt)
            {
                fitting = false;
                string key = "PSR_MakkahAuto_Completed_" + selectedJob;
                PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
                PlayerPrefs.Save();
                status = jobs[selectedJob].title + " fitting complete. Owner se gaari check karwa lein.";
            }
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(390f, Screen.width * 0.46f);
            float height = 390f;
            float x = Screen.width - width - 18f;
            float y = Screen.height * 0.24f;
            GUI.Box(new Rect(x, y, width, height), "MAKKAH AUTO - RAILWAY ROAD");
            GUILayout.BeginArea(new Rect(x + 12f, y + 28f, width - 24f, height - 40f));
            if (fitting)
            {
                GUILayout.Label("Hamza aur Ahmar fitting kar rahe hain...");
                float remaining = Mathf.Max(0f, fittingEndsAt - Time.time);
                GUILayout.Label("WORK IN PROGRESS: " + remaining.ToString("0") + " sec");
            }
            else
            {
                GUILayout.Label("Owner, un ka beta aur staff se rate fix karein.");
                for (int i = 0; i < jobs.Length; i++)
                {
                    DecorationJob job = jobs[i];
                    GUI.enabled = i == selectedJob || !fitting;
                    if (GUILayout.Button(job.title + " | Parts Rs " + job.parts + " + Labour Rs " + job.labour, GUILayout.Height(34f)))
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
                if (GUILayout.Button("RATE FIX KARO - MAZID BAAT ( " + (3 - negotiationStep) + " )", GUILayout.Height(34f)))
                {
                    if (negotiationStep < 3) negotiationStep++;
                    status = "Naya rate Rs " + agreedTotal + " par offer hua.";
                }
                if (GUILayout.Button("RATE ACCEPT KARO AUR FITTING START", GUILayout.Height(40f)))
                {
                    if (progression == null) status = "Player wallet nahi mila. Player ke qareeb dobara aayein.";
                    else if (!progression.TrySpendCash(agreedTotal)) status = "Cash transaction fail. Balance check karein.";
                    else
                    {
                        fitting = true;
                        fittingEndsAt = Time.time + 12f;
                        status = "Rate fix. Staff ne fitting start kar di.";
                    }
                }
            }
            GUILayout.Label(status);
            GUILayout.EndArea();
        }
    }
}
