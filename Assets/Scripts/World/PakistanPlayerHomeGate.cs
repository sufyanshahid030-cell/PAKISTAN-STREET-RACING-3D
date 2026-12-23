using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Slides the estate's two-panel style gate between closed and open positions.</summary>
    public sealed class PakistanPlayerHomeGate : MonoBehaviour
    {
        [SerializeField] private float slideDistance = 9f;
        [SerializeField] private float slideSpeed = 4.5f;
        private Vector3 closedLocalPosition;
        private Vector3 targetLocalPosition;
        private bool initialized;
        private Collider gateCollider;

        private void Awake()
        {
            closedLocalPosition = transform.localPosition;
            targetLocalPosition = closedLocalPosition;
            gateCollider = GetComponent<Collider>();
            initialized = true;
        }

        public void SetOpen(bool open, bool instant = false)
        {
            if (!initialized)
            {
                closedLocalPosition = transform.localPosition;
                initialized = true;
            }
            targetLocalPosition = closedLocalPosition + (open ? Vector3.right * slideDistance : Vector3.zero);
            if (gateCollider != null) gateCollider.enabled = !open;
            if (instant) transform.localPosition = targetLocalPosition;
        }

        private void Update()
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition, targetLocalPosition, slideSpeed * Time.deltaTime);
        }
    }
}