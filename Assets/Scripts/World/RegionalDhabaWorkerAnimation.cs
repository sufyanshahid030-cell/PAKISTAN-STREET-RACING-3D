using UnityEngine;
using System.Collections;

namespace PakistanStreetRacing
{
    /// <summary>Counter worker carries a tray between the serving counter and outdoor tables.</summary>
    public sealed class RegionalDhabaWorkerAnimation : MonoBehaviour
    {
        private Vector3 counterPosition;
        private Vector3[] tables;
        private Transform servingArm;
        private Transform tray;
        private bool configured;
        private float phase;

        public void Configure(Vector3 counter, Vector3[] servicePoints)
        {
            counterPosition = counter;
            tables = servicePoints;
            configured = tables != null && tables.Length > 0;
        }

        private void Awake()
        {
            phase = Random.Range(0f, 6.28f);
            servingArm = transform.Find("Serving Arm");
            tray = transform.Find("Serving Tray");
        }

        private IEnumerator Start()
        {
            if (!configured) yield break;
            while (true)
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    if (tray != null) tray.gameObject.SetActive(true);
                    yield return WalkTo(tables[i]);
                    yield return ServeAtTable();
                    yield return WalkTo(counterPosition);
                    if (tray != null) tray.gameObject.SetActive(false);
                    yield return new WaitForSeconds(1.5f);
                }
            }
        }

        private IEnumerator WalkTo(Vector3 destination)
        {
            while ((transform.position - destination).sqrMagnitude > 0.12f)
            {
                Vector3 delta = destination - transform.position;
                Vector3 flat = new Vector3(delta.x, 0f, delta.z);
                if (flat.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), Time.deltaTime * 5f);
                transform.position = Vector3.MoveTowards(transform.position, destination, 1.25f * Time.deltaTime);
                if (servingArm != null) servingArm.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 8f + phase) * 12f, 0f, 0f);
                yield return null;
            }
            transform.position = destination;
        }

        private IEnumerator ServeAtTable()
        {
            Vector3 look = counterPosition - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(-look);
            float elapsed = 0f;
            while (elapsed < 2.8f)
            {
                elapsed += Time.deltaTime;
                if (servingArm != null)
                    servingArm.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -65f, Mathf.PingPong(elapsed * 1.5f, 1f)), 0f, 0f);
                yield return null;
            }
        }
    }
}
