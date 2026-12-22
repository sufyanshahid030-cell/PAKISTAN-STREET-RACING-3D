using UnityEngine;
namespace PakistanStreetRacing
{
    public sealed class VehicleCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 4.2f, -7.5f);
        [SerializeField] private float positionSmooth = 7f;
        [SerializeField] private float rotationSmooth = 9f;
        [SerializeField] private float lookAhead = 5f;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.28f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.18f;
        [SerializeField] private LayerMask collisionMask = ~0;
        private static readonly RaycastHit[] CollisionHits = new RaycastHit[16];
        private bool photoComposition;
        private bool selfieComposition;
        private Vector3 savedOffset;
        public void SetTarget(Transform newTarget)
        {
            if (photoComposition) localOffset = savedOffset;
            target = newTarget;
            photoComposition = false;
            selfieComposition = false;
        }
        public void SetPhotoComposition(Transform newTarget, bool selfie)
        {
            if (!photoComposition) savedOffset = localOffset;
            target = newTarget;
            photoComposition = true;
            selfieComposition = selfie;
            localOffset = selfie ? new Vector3(0f, 2.05f, 3.6f) : new Vector3(0f, 3.1f, -5.8f);
        }
        public void EndPhotoComposition()
        {
            if (photoComposition) localOffset = savedOffset;
            photoComposition = false;
            selfieComposition = false;
        }

        private static float SafeFinite(float value, float fallback, float minimum, float maximum)
        {
            return float.IsNaN(value) || float.IsInfinity(value)
                ? fallback : Mathf.Clamp(value, minimum, maximum);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            localOffset = new Vector3(
                SafeFinite(localOffset.x, 0f, -50f, 50f),
                SafeFinite(localOffset.y, 4.2f, -50f, 50f),
                SafeFinite(localOffset.z, -7.5f, -50f, 50f));
            positionSmooth = SafeFinite(positionSmooth, 7f, 0.1f, 30f);
            rotationSmooth = SafeFinite(rotationSmooth, 9f, 0.1f, 30f);
            lookAhead = SafeFinite(lookAhead, 5f, 0f, 100f);
            collisionRadius = SafeFinite(collisionRadius, 0.28f, 0.05f, 2f);
            collisionPadding = SafeFinite(collisionPadding, 0.18f, 0f, 2f);
        }
#endif

        private static float FindNearestHitDistance(
            RaycastHit[] hits, int count, Transform followedTarget, float maximumDistance)
        {
            float nearestDistance = maximumDistance;
            Rigidbody targetBody = followedTarget.GetComponent<Rigidbody>();
            for (int i = 0; i < count; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform == followedTarget ||
                    hitCollider.transform.IsChildOf(followedTarget) ||
                    (targetBody != null && hitCollider.attachedRigidbody == targetBody))
                    continue;
                nearestDistance = Mathf.Min(nearestDistance, hits[i].distance);
            }
            return nearestDistance;
        }

        private static float FindNearestHitDistance(
            RaycastHit[] hits, Transform followedTarget, float maximumDistance)
        {
            return FindNearestHitDistance(hits, hits.Length, followedTarget, maximumDistance);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.TransformPoint(localOffset);
            Vector3 castOrigin = target.position + Vector3.up * 1.2f;
            Vector3 cameraPath = desiredPosition - castOrigin;
            float cameraDistance = cameraPath.magnitude;
            if (cameraDistance > 0.01f)
            {
                Vector3 castDirection = cameraPath / cameraDistance;
                int hitCount = Physics.SphereCastNonAlloc(
                    castOrigin, collisionRadius, castDirection, CollisionHits,
                    cameraDistance, collisionMask, QueryTriggerInteraction.Ignore);
                // NonAlloc results are not guaranteed to contain the nearest hit when
                // the fixed buffer is full. Fall back to the complete result only on
                // saturation; normal camera frames remain allocation-free.
                float nearestDistance = hitCount >= CollisionHits.Length
                    ? FindNearestHitDistance(
                        Physics.SphereCastAll(castOrigin, collisionRadius, castDirection,
                            cameraDistance, collisionMask, QueryTriggerInteraction.Ignore),
                        target, cameraDistance)
                    : FindNearestHitDistance(CollisionHits, hitCount, target, cameraDistance);
                if (nearestDistance < cameraDistance)
                {
                    float safeDistance = Mathf.Max(0.1f, nearestDistance - collisionPadding);
                    desiredPosition = castOrigin + castDirection * Mathf.Min(safeDistance, cameraDistance);
                }
            }
            float p = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, p);
            Vector3 lookPoint = photoComposition
                ? target.position + Vector3.up * (selfieComposition ? 1.45f : 1.1f) + (selfieComposition ? -target.forward * 0.7f : target.forward * 1.5f)
                : target.position + target.forward * lookAhead + Vector3.up * 1.1f;
            Vector3 direction = lookPoint - transform.position;
            if (direction.sqrMagnitude < 0.001f) return;
            Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            float r = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, r);
        }
    }
}