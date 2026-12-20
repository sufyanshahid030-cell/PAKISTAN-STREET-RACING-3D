using UnityEngine;

namespace PakistanStreetRacing
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class NitroBoostController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float boostForce = 4200f;
        [SerializeField, Min(1f)] private float capacitySeconds = 5f;
        [SerializeField, Min(0.1f)] private float rechargePerSecond = 0.65f;
        [SerializeField] private float minimumSpeedKph = 12f;
        private Rigidbody body;
        private float charge = 1f;
        private bool requested;

        public float Charge01 => charge;
        public bool IsBoosting { get; private set; }

        private void Awake() { body = GetComponent<Rigidbody>(); }

        private void FixedUpdate()
        {
            // Nitro activation is based on road speed, not vertical jump/fall velocity.
            float roadSpeedKph = Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f;
            bool canBoost = requested && charge > 0f && roadSpeedKph >= minimumSpeedKph;
            IsBoosting = canBoost;
            if (canBoost)
            {
                body.AddForce(transform.forward * boostForce, ForceMode.Force);
                charge = Mathf.Max(0f, charge - Time.fixedDeltaTime / capacitySeconds);
            }
            else
            {
                charge = Mathf.Min(1f, charge + rechargePerSecond * Time.fixedDeltaTime);
            }
        }

        public void SetBoost(bool active) { requested = active; }
    }
}