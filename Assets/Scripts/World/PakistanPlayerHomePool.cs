using System.Collections.Generic;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Poolside relaxation interaction with animated water and locally saved session count.</summary>
    public sealed class PakistanPlayerHomePool : MonoBehaviour
    {
        private const string SessionsKey = "PSR_PlayerHome_PoolSessions";
        private Transform water;
        private Vector3 waterScale;
        private Vector3 waterPosition;
        private bool playerNearby;
        private bool sessionActive;
        private float sessionEndsAt;
        private readonly HashSet<int> playerColliderIds = new HashSet<int>();
        private readonly Dictionary<int,PlayerOnFootController> swimmers = new Dictionary<int,PlayerOnFootController>();
        private float WaterSurfaceY => water != null ? water.position.y + 0.05f : transform.position.y;

        public void Configure(Transform waterSurface)
        {
            water = waterSurface;
            if (water != null)
            {
                waterScale = water.localScale;
                waterPosition = water.localPosition;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other))
            {
                int id = other.GetInstanceID();
                playerColliderIds.Add(id);
                PlayerOnFootController swimmer = other.GetComponentInParent<PlayerOnFootController>();
                if (swimmer != null)
                {
                    swimmers[id] = swimmer;
                    swimmer.SetSwimming(true,WaterSurfaceY);
                }
                playerNearby = playerColliderIds.Count > 0;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other))
            {
                int id = other.GetInstanceID();
                playerColliderIds.Remove(id);
                if (swimmers.TryGetValue(id,out PlayerOnFootController swimmer))
                {
                    swimmers.Remove(id);
                    bool stillInside = false;
                    foreach (PlayerOnFootController remaining in swimmers.Values)
                        if (remaining == swimmer) { stillInside = true; break; }
                    if (!stillInside && swimmer != null) swimmer.SetSwimming(false,WaterSurfaceY);
                }
                playerNearby = playerColliderIds.Count > 0;
            }
        }

        private static bool IsPlayer(Collider other)
        {
            return other != null && (other.GetComponentInParent<PlayerVehicleExitController>() != null ||
                other.GetComponentInParent<PlayerOnFootController>() != null ||
                other.GetComponentInParent<ArcadeVehicleController>() != null);
        }

        private void Update()
        {
            if (water != null)
            {
                float wave = Mathf.Sin(Time.time*1.7f)*0.025f;
                water.localScale = waterScale + new Vector3(0f,wave,0f);
                water.localPosition = waterPosition + Vector3.up*(Mathf.Sin(Time.time*1.2f)*0.025f);
            }
            if (sessionActive && Time.time >= sessionEndsAt)
            {
                sessionActive = false;
                sessionEndsAt = 0f;
                PlayerPrefs.SetInt(SessionsKey,PlayerPrefs.GetInt(SessionsKey,0)+1);
                PlayerPrefs.Save();
            }
        }

        private void OnGUI()
        {
            if (!playerNearby) return;
            float width = Mathf.Min(330f,Screen.width-32f);
            float x = (Screen.width-width)*0.5f;
            float y = Screen.height*0.70f;
            GUI.Box(new Rect(x,y,width,104f),"PRIVATE SWIMMING POOL");
            GUI.Label(new Rect(x+12f,y+27f,width-24f,22f),sessionActive?"Relaxing session: "+Mathf.CeilToInt(Mathf.Max(0f,sessionEndsAt-Time.time))+" sec":"Swim freely or start a 30-second relaxation session");
            if (!sessionActive && GUI.Button(new Rect(x+12f,y+58f,width-24f,32f),"START 30-SECOND POOL SESSION"))
                sessionActive = true;
            if (sessionActive) sessionEndsAt = sessionEndsAt <= 0f ? Time.time+30f : sessionEndsAt;
        }
    }
}