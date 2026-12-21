using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Optional wall-run and wall-jump parkour component for fast arena traversal.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class WallRunController : MonoBehaviour
    {
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private LayerMask wallMask = ~0;
        [SerializeField] private float wallCheckDistance = 0.85f;
        [SerializeField] private float minWallRunSpeed = 6f;
        [SerializeField] private float wallJumpUpForce = 9f;
        [SerializeField] private float wallJumpSideForce = 10f;
        [SerializeField] private float wallStickUpwardLift = 12f;

        private PlayerMovement _movement;
        private InputAction _jumpAction;
        private Vector3 _wallNormal;
        private bool _isWallRunning;

        public bool IsWallRunning => _isWallRunning;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            if (playerLook == null) playerLook = GetComponent<PlayerLook>();
            _jumpAction = new InputAction("WallJump", InputActionType.Button, "<Keyboard>/space");
            _jumpAction.AddBinding("<Gamepad>/buttonSouth");
        }

        private void OnEnable()
        {
            _jumpAction?.Enable();
        }

        private void OnDisable()
        {
            _jumpAction?.Disable();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                _isWallRunning = false;
                return;
            }

            if (_movement.IsGrounded || _movement.HorizontalSpeed < minWallRunSpeed)
            {
                _isWallRunning = false;
                return;
            }

            bool wallRight = Physics.Raycast(transform.position, transform.right, out RaycastHit rightHit, wallCheckDistance, wallMask, QueryTriggerInteraction.Ignore);
            bool wallLeft = !wallRight && Physics.Raycast(transform.position, -transform.right, out RaycastHit leftHit, wallCheckDistance, wallMask, QueryTriggerInteraction.Ignore);

            if (wallRight || wallLeft)
            {
                _isWallRunning = true;
                _wallNormal = wallRight ? rightHit.normal : leftHit.normal;

                if (_movement.Velocity.y < 0f)
                {
                    _movement.AddImpulse(Vector3.up * (wallStickUpwardLift * Time.deltaTime), resetVerticalVelocity: false);
                }

                playerLook?.SetCameraTilt(wallRight ? 1f : -1f);

                if (_jumpAction != null && _jumpAction.WasPressedThisFrame())
                {
                    Vector3 jumpImpulse = _wallNormal * wallJumpSideForce + Vector3.up * wallJumpUpForce;
                    _movement.AddImpulse(jumpImpulse, resetVerticalVelocity: true);
                    _isWallRunning = false;
                }
            }
            else
            {
                _isWallRunning = false;
            }
        }
    }
}
