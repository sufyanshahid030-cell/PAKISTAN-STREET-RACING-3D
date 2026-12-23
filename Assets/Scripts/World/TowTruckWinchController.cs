using System.Collections;
using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Animated local winch loading/unloading sequence for a disabled vehicle at a recovery bay.</summary>
    [DisallowMultipleComponent]
    public sealed class TowTruckWinchController : MonoBehaviour
    {
        [SerializeField] private Transform winchHook;
        [SerializeField] private Transform deckAnchor;
        [SerializeField, Min(0.2f)] private float loadDuration = 2.4f;
        [SerializeField, Min(0.2f)] private float unloadDuration = 1.2f;
        private bool busy;
        public bool IsBusy => busy;

        public void Configure(Transform hook, Transform deck)
        {
            winchHook = hook;
            deckAnchor = deck;
        }

        public bool BeginLoadingSequence(Transform disabledVehicle)
        {
            if (busy || disabledVehicle == null || deckAnchor == null) return false;
            StartCoroutine(LoadAndUnload(disabledVehicle));
            return true;
        }

        private IEnumerator LoadAndUnload(Transform target)
        {
            busy = true;
            Rigidbody targetBody = target.GetComponent<Rigidbody>();
            ArcadeVehicleController controller = target.GetComponent<ArcadeVehicleController>();
            bool wasKinematic = targetBody != null && targetBody.isKinematic;
            bool wasControllerEnabled = controller != null && controller.enabled;
            if (controller != null)
            {
                controller.ClearInputs();
                controller.enabled = false;
            }
            if (targetBody != null)
            {
                targetBody.velocity = Vector3.zero;
                targetBody.angularVelocity = Vector3.zero;
                targetBody.isKinematic = true;
            }

            Vector3 groundPosition = target.position;
            Quaternion groundRotation = target.rotation;
            Vector3 hookStart = winchHook != null ? winchHook.position : transform.position + transform.forward * 3f + Vector3.up;
            Vector3 hookEnd = target.position + Vector3.up * 0.8f;
            yield return AnimateHook(hookStart, hookEnd, loadDuration * 0.45f);

            Vector3 deckPosition = deckAnchor.position;
            Quaternion deckRotation = deckAnchor.rotation;
            yield return MoveVehicle(target, groundPosition, deckPosition, groundRotation, deckRotation, loadDuration * 0.55f);
            if (winchHook != null) winchHook.position = deckPosition + Vector3.up * 0.8f;
            yield return new WaitForSeconds(0.45f);

            Vector3 unloadPosition = transform.TransformPoint(new Vector3(3.4f, 0.75f, 1.2f));
            Quaternion unloadRotation = transform.rotation;
            yield return MoveVehicle(target, deckPosition, unloadPosition, deckRotation, unloadRotation, unloadDuration);
            if (targetBody != null)
            {
                targetBody.position = unloadPosition;
                targetBody.rotation = unloadRotation;
                targetBody.velocity = Vector3.zero;
                targetBody.angularVelocity = Vector3.zero;
                targetBody.isKinematic = wasKinematic;
            }
            if (controller != null) controller.enabled = wasControllerEnabled;
            if (winchHook != null) winchHook.position = hookStart;
            busy = false;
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