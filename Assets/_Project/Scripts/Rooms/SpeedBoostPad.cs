using UnityEngine;
using Blockbreak.Player;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Floor pad that gives the player a forward velocity boost for fast room transitions.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SpeedBoostPad : MonoBehaviour
    {
        [SerializeField] private float boostSpeed = 14f;
        [SerializeField] private float cooldown = 0.5f;

        private float _nextBoostTime;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < _nextBoostTime) return;

            if (other.TryGetComponent<PlayerMovement>(out var movement))
            {
                Vector3 boost = transform.forward * boostSpeed;
                movement.AddImpulse(boost, resetVerticalVelocity: false);
                _nextBoostTime = Time.time + cooldown;
            }
        }
    }
}
