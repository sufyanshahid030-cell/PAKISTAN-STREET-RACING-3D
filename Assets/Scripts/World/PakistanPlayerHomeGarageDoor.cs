using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Persisted upward-sliding garage shutter.</summary>
    public sealed class PakistanPlayerHomeGarageDoor : MonoBehaviour
    {
        private string saveKey = "PSR_PlayerHome_GarageDoor";
        private Vector3 closedPosition;
        private Vector3 targetPosition;
        private Collider doorCollider;
        private bool isOpen;
        public bool IsOpen => isOpen;

        public void Configure(string key)
        {
            if (!string.IsNullOrEmpty(key)) saveKey = key;
            closedPosition = transform.localPosition;
            isOpen = PlayerPrefs.GetInt(saveKey,0)==1;
            targetPosition = closedPosition + (isOpen?Vector3.up*6.2f:Vector3.zero);
            doorCollider = GetComponent<Collider>();
            if (doorCollider != null) doorCollider.enabled = !isOpen;
            transform.localPosition = targetPosition;
        }

        public void Toggle()
        {
            isOpen = !isOpen;
            targetPosition = closedPosition + (isOpen?Vector3.up*6.2f:Vector3.zero);
            if (doorCollider != null) doorCollider.enabled = !isOpen;
            PlayerPrefs.SetInt(saveKey,isOpen?1:0);
            PlayerPrefs.Save();
        }

        private void Awake()
        {
            if (doorCollider == null) doorCollider = GetComponent<Collider>();
            if (closedPosition == Vector3.zero) closedPosition = transform.localPosition;
            targetPosition = closedPosition + (isOpen?Vector3.up*6.2f:Vector3.zero);
        }

        private void Update()
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition,targetPosition,4.5f*Time.deltaTime);
        }
    }
}