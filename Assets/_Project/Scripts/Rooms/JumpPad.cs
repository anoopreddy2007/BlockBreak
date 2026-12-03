using UnityEngine;
using Blockbreak.Player;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Launches the player upward/forward when entering the trigger (PRD F7).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class JumpPad : MonoBehaviour
    {
        [SerializeField] private Vector3 launchVelocity = new Vector3(0f, 18f, 0f);
        [SerializeField] private bool useLocalDirection;
        [SerializeField] private float cooldown = 0.25f;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip launchClip;

        private float _nextTriggerTime;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < _nextTriggerTime)
            {
                return;
            }

            if (other.TryGetComponent<PlayerMovement>(out var movement))
            {
                Vector3 impulse = useLocalDirection ? transform.TransformDirection(launchVelocity) : launchVelocity;
                movement.AddImpulse(impulse, resetVerticalVelocity: true);
                _nextTriggerTime = Time.time + cooldown;

                if (audioSource != null && launchClip != null)
                {
                    audioSource.PlayOneShot(launchClip);
                }
            }
        }
    }
}
