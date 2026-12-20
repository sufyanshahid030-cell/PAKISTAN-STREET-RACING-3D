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
        public void SetTarget(Transform newTarget) => target = newTarget;
        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.TransformPoint(localOffset);
            float p = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, p);
            Vector3 lookPoint = target.position + target.forward * lookAhead + Vector3.up * 1.1f;
            Vector3 direction = lookPoint - transform.position;
            if (direction.sqrMagnitude < 0.001f) return;
            Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            float r = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, r);
        }
    }
}
