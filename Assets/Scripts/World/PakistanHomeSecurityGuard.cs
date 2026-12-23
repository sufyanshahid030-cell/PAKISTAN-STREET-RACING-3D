using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Trusted estate guard who patrols the entrance and is excluded from the intruder alarm.</summary>
    public sealed class PakistanHomeSecurityGuard : MonoBehaviour
    {
        private Vector3 patrolA;
        private Vector3 patrolB;
        private bool movingToB = true;
        private float idleTimer;

        public void Configure(Vector3 pointA,Vector3 pointB)
        {
            patrolA = pointA;
            patrolB = pointB;
            transform.position = patrolA;
        }

        private void Update()
        {
            if (idleTimer > 0f)
            {
                idleTimer -= Time.deltaTime;
                return;
            }
            Vector3 target = movingToB ? patrolB : patrolA;
            Vector3 delta = target-transform.position;
            delta.y = 0f;
            if (delta.magnitude < 0.15f)
            {
                movingToB = !movingToB;
                idleTimer = 1.5f;
                return;
            }
            Vector3 direction = delta.normalized;
            transform.position += direction*(1.0f*Time.deltaTime);
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),5f*Time.deltaTime);
        }
    }
}