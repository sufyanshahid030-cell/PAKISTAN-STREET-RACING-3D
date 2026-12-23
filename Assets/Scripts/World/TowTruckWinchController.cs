using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Loads a disabled vehicle onto the tow deck, secures it during road travel, then unloads it.</summary>
    [DisallowMultipleComponent]
    public sealed class TowTruckWinchController : MonoBehaviour
    {
        [SerializeField] private Transform winchHook;
        [SerializeField] private Transform deckAnchor;
        [SerializeField, Min(0.2f)] private float loadDuration = 2.4f;
        [SerializeField, Min(0.2f)] private float unloadDuration = 1.2f;
        private bool busy;
        private bool secured;
        private Rigidbody activeBody;
        private ArcadeVehicleController activeController;
        private Transform activeTarget;
        private Transform originalParent;
        private bool previousKinematic;
        private bool previousControllerEnabled;
        public bool IsBusy => busy;
        public bool HasSecuredVehicle => secured && activeTarget != null;
        public bool CanAcceptVehicle => !busy && !secured && deckAnchor != null;

        public void Configure(Transform hook, Transform deck)
        {
            winchHook = hook;
            deckAnchor = deck;
        }

        public bool BeginLoadingSequence(Transform disabledVehicle)
        {
            if (!CanAcceptVehicle || disabledVehicle == null) return false;
            StartCoroutine(LoadVehicle(disabledVehicle, false));
            return true;
        }

        public bool BeginLoadingForTransport(Transform disabledVehicle)
        {
            if (!CanAcceptVehicle || disabledVehicle == null) return false;
            StartCoroutine(LoadVehicle(disabledVehicle, true));
            return true;
        }

        public bool UnloadSecuredVehicle()
        {
            if (busy || !HasSecuredVehicle) return false;
            StartCoroutine(UnloadVehicle());
            return true;
        }

        private IEnumerator LoadVehicle(Transform target, bool secureForTransport)
        {
            busy = true;
            activeTarget = target;
            activeBody = target.GetComponent<Rigidbody>();
            activeController = target.GetComponent<ArcadeVehicleController>();
            originalParent = target.parent;
            previousKinematic = activeBody != null && activeBody.isKinematic;
            previousControllerEnabled = activeController != null && activeController.enabled;
            if (activeController != null)
            {
                activeController.ClearInputs();
                activeController.enabled = false;
            }
            if (activeBody != null)
            {
                activeBody.velocity = Vector3.zero;
                activeBody.angularVelocity = Vector3.zero;
                activeBody.isKinematic = true;
            }

            Vector3 groundPosition = target.position;
            Quaternion groundRotation = target.rotation;
            Vector3 hookStart = winchHook != null ? winchHook.position : transform.position + transform.forward * 3f + Vector3.up;
            Vector3 hookEnd = target.position + Vector3.up * 0.8f;
            yield return AnimateHook(hookStart, hookEnd, loadDuration * 0.45f);

            Vector3 deckPosition = deckAnchor.position;
            Quaternion deckRotation = deckAnchor.rotation;
            yield return MoveVehicle(target, groundPosition, deckPosition, groundRotation, deckRotation, loadDuration * 0.55f);
            if (target == null)
            {
                RestoreVehicleState();
                yield break;
            }
            target.SetParent(deckAnchor, true);
            target.SetPositionAndRotation(deckPosition, deckRotation);
            if (winchHook != null) winchHook.position = deckPosition + Vector3.up * 0.8f;
            yield return new WaitForSeconds(0.45f);

            if (secureForTransport)
            {
                secured = true;
                busy = false;
                yield break;
            }

            Vector3 unloadPosition = transform.TransformPoint(new Vector3(3.4f, 0.75f, 1.2f));
            Quaternion unloadRotation = transform.rotation;
            target.SetParent(originalParent, true);
            yield return MoveVehicle(target, deckPosition, unloadPosition, deckRotation, unloadRotation, unloadDuration);
            if (target != null) target.SetPositionAndRotation(unloadPosition, unloadRotation);
            RestoreVehicleState();
            if (winchHook != null) winchHook.position = hookStart;
        }

        private IEnumerator UnloadVehicle()
        {
            busy = true;
            Transform target = activeTarget;
            Vector3 deckPosition = target.position;
            Quaternion deckRotation = target.rotation;
            Vector3 unloadPosition = transform.TransformPoint(new Vector3(3.4f, 0.75f, 1.2f));
            Quaternion unloadRotation = transform.rotation;
            target.SetParent(originalParent, true);
            yield return MoveVehicle(target, deckPosition, unloadPosition, deckRotation, unloadRotation, unloadDuration);
            if (target != null) target.SetPositionAndRotation(unloadPosition, unloadRotation);
            RestoreVehicleState();
            if (winchHook != null) winchHook.position = deckAnchor.position + Vector3.up * 0.8f;
        }

        private void RestoreVehicleState()
        {
            if (activeTarget != null && activeTarget.parent == deckAnchor)
                activeTarget.SetParent(originalParent, true);
            if (activeBody != null)
            {
                activeBody.velocity = Vector3.zero;
                activeBody.angularVelocity = Vector3.zero;
                activeBody.isKinematic = previousKinematic;
            }
            if (activeController != null) activeController.enabled = previousControllerEnabled;
            activeBody = null;
            activeController = null;
            activeTarget = null;
            originalParent = null;
            secured = false;
            busy = false;
        }

        private void OnDisable()
        {
            RestoreVehicleState();
        }

        private IEnumerator AnimateHook(Vector3 from, Vector3 to, float duration)
        {
            if (winchHook == null) yield break;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                winchHook.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration)));
                yield return null;
            }
            winchHook.position = to;
        }

        private static IEnumerator MoveVehicle(Transform target, Vector3 from, Vector3 to,
            Quaternion fromRotation, Quaternion toRotation, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration && target != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                target.SetPositionAndRotation(Vector3.Lerp(from, to, t), Quaternion.Slerp(fromRotation, toRotation, t));
                yield return null;
            }
            if (target != null) target.SetPositionAndRotation(to, toRotation);
        }
    }
}