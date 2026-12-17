using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Plays ground footsteps scaled by movement speed, plus jump and landing SFX (PRD F10).
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip[] footstepClips;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip landClip;
        [SerializeField] private float baseStepInterval = 0.42f;
        [SerializeField] private float minSpeedForSteps = 1.5f;

        private PlayerMovement _movement;
        private float _stepTimer;
        private bool _wasGrounded;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            bool grounded = _movement.IsGrounded;
            if (grounded && !_wasGrounded)
            {
                PlayClip(landClip);
            }
            else if (!grounded && _wasGrounded && _movement.Velocity.y > 1f)
            {
                PlayClip(jumpClip);
            }
            _wasGrounded = grounded;

            if (!grounded || _movement.IsSliding || _movement.HorizontalSpeed < minSpeedForSteps)
            {
                _stepTimer = 0f;
                return;
            }

            float speedFactor = Mathf.Clamp(_movement.HorizontalSpeed / 10f, 0.7f, 1.6f);
            _stepTimer -= Time.deltaTime * speedFactor;
            if (_stepTimer <= 0f)
            {
                _stepTimer = baseStepInterval;
                PlayRandomFootstep();
            }
        }

        private void PlayRandomFootstep()
        {
            if (footstepClips == null || footstepClips.Length == 0)
            {
                return;
            }

            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            PlayClip(clip);
        }

        private void PlayClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
