using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Lightweight sidewalk pedestrian following an authored sidewalk segment.</summary>
    public sealed class PedestrianWalker : MonoBehaviour
    {
        private Transform[] route;
        private float walkSpeed = 1.25f;
        private int targetIndex;
        private int direction = 1;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private float animationPhase;

        public void Configure(Transform[] waypoints, float speed, float startAlongRoute, int travelDirection,
            Transform armLeft, Transform armRight, Transform legLeft, Transform legRight)
        {
            route = waypoints;
            walkSpeed = Mathf.Clamp(speed, 0.4f, 2.2f);
            direction = travelDirection >= 0 ? 1 : -1;
            leftArm = armLeft;
            rightArm = armRight;
            leftLeg = legLeft;
            rightLeg = legRight;
            if (route == null || route.Length < 2 || route[0] == null || route[1] == null) return;
            float t = Mathf.Clamp01(startAlongRoute);
            transform.position = Vector3.Lerp(route[0].position, route[1].position, t);
            targetIndex = direction > 0 ? 1 : 0;
            animationPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            if (route == null || route.Length < 2 || route[targetIndex] == null) return;
            Vector3 destination = route[targetIndex].position;
            Vector3 delta = destination - transform.position;
            if (delta.sqrMagnitude <= 0.45f * 0.45f)
            {
                direction = -direction;
                targetIndex = direction > 0 ? 1 : 0;
                return;
            }

            Vector3 directionVector = delta.normalized;
            transform.position = Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime);
            Quaternion facing = Quaternion.LookRotation(directionVector, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, Time.deltaTime * 7f);

            float swing = Mathf.Sin(Time.time * 6.5f + animationPhase) * 24f;
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        }
    }
}
