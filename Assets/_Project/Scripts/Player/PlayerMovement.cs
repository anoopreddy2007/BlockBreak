using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Krunker-inspired CharacterController FPS movement: snappy ground accel, sprint,
    /// bunny-hop friendly jump buffering, crouch/slide with slope boost, and anti-jitter grounding.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private PlayerLook playerLook;

        [Header("Speeds")]
        [SerializeField] private float walkSpeed = 10f;
        [SerializeField] private float sprintSpeed = 13.5f;
        [SerializeField] private float crouchSpeed = 6f;
        [SerializeField] private float maxBhopSpeed = 19f;

        [Header("Acceleration & Friction")]
        [SerializeField] private float groundAcceleration = 85f;
        [SerializeField] private float groundFriction = 12f;
        [SerializeField] private float airAcceleration = 26f;
        [SerializeField] private float airWishSpeedCap = 3.5f;

        [Header("Jump & Gravity")]
        [SerializeField] private float jumpHeight = 1.65f;
        [SerializeField] private float gravity = 28f;
        [SerializeField] private float groundedStickForce = 4f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private bool autoBunnyHop = true;

        [Header("Crouch & Slide")]
        [SerializeField] private float standingHeight = 2.0f;
        [SerializeField] private float crouchHeight = 1.1f;
        [SerializeField] private float standingEyeOffset = 0.75f;
        [SerializeField] private float crouchEyeOffset = 0.32f;
        [SerializeField] private float heightLerpSpeed = 14f;
        [SerializeField] private float slideTriggerSpeed = 8.5f;
        [SerializeField] private float slideBoost = 16.5f;
        [SerializeField] private float slideFriction = 2.6f;
        [SerializeField] private float slideSlopeAccel = 18f;
        [SerializeField] private float slideEndSpeed = 6.2f;

        [Header("Ground Check")]
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private float groundCheckRadiusScale = 0.9f;
        [SerializeField] private float groundCheckDistance = 0.18f;

        [Header("Input Overrides (Optional)")]
        [SerializeField] private InputActionReference moveActionRef;
        [SerializeField] private InputActionReference jumpActionRef;
        [SerializeField] private InputActionReference sprintActionRef;
        [SerializeField] private InputActionReference crouchActionRef;

        private CharacterController _controller;
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _sprintAction;
        private InputAction _crouchAction;

        private Vector3 _velocity;
        private Vector3 _groundNormal = Vector3.up;
        private bool _isGrounded;
        private bool _wasGrounded;
        private bool _isCrouching;
        private bool _isSliding;
        private float _coyoteTimer;
        private float _jumpBufferTimer;

        public bool IsGrounded => _isGrounded;
        public bool IsSliding => _isSliding;
        public bool IsCrouching => _isCrouching;
        public float HorizontalSpeed => new Vector3(_velocity.x, 0f, _velocity.z).magnitude;
        public Vector3 Velocity => _velocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (playerLook == null)
            {
                playerLook = GetComponent<PlayerLook>();
            }

            ConfigureControllerDefaults();
            SetupInputs();
        }

        private void OnEnable()
        {
            ToggleDefaultInputs(true);
        }

        private void OnDisable()
        {
            ToggleDefaultInputs(false);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            UpdateGroundState();
            ReadJumpBuffer();
            UpdateCrouchAndSlideState();
            UpdateHorizontalVelocity();
            TryExecuteJump();
            ApplyGravity();

            _controller.Move(_velocity * Time.deltaTime);

            // Sync vertical velocity after hitting ceilings or floors to prevent stuck momentum.
            if ((_controller.collisionFlags & CollisionFlags.Above) != 0 && _velocity.y > 0f)
            {
                _velocity.y = 0f;
            }

            UpdateCapsuleHeight();
            UpdateLookFeedback();
        }

        /// <summary>
        /// Launches the player (used by jump pads and knockback).
        /// </summary>
        public void AddImpulse(Vector3 impulse, bool resetVerticalVelocity = true)
        {
            if (resetVerticalVelocity)
            {
                _velocity.y = 0f;
            }

            _velocity += impulse;
            _isGrounded = false;
            _coyoteTimer = 0f;
        }

        private void ConfigureControllerDefaults()
        {
            _controller.height = standingHeight;
            _controller.center = Vector3.zero;
            _controller.stepOffset = Mathf.Min(0.35f, standingHeight * 0.25f);
            _controller.slopeLimit = 50f;
        }

        private void SetupInputs()
        {
            if (moveActionRef != null)
            {
                _moveAction = moveActionRef.action;
            }
            else
            {
                _moveAction = new InputAction("Move", InputActionType.Value);
                _moveAction.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/w")
                    .With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a")
                    .With("Right", "<Keyboard>/d");
                _moveAction.AddBinding("<Gamepad>/leftStick");
            }

            if (jumpActionRef != null)
            {
                _jumpAction = jumpActionRef.action;
            }
            else
            {
                _jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
                _jumpAction.AddBinding("<Gamepad>/buttonSouth");
            }

            if (sprintActionRef != null)
            {
                _sprintAction = sprintActionRef.action;
            }
            else
            {
                _sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
                _sprintAction.AddBinding("<Gamepad>/leftStickPress");
            }

            if (crouchActionRef != null)
            {
                _crouchAction = crouchActionRef.action;
            }
            else
            {
                _crouchAction = new InputAction("Crouch", InputActionType.Button, "<Keyboard>/leftCtrl");
                _crouchAction.AddBinding("<Keyboard>/c");
                _crouchAction.AddBinding("<Gamepad>/buttonEast");
            }
        }

        private void ToggleDefaultInputs(bool enable)
        {
            ToggleIfOwned(_moveAction, moveActionRef, enable);
            ToggleIfOwned(_jumpAction, jumpActionRef, enable);
            ToggleIfOwned(_sprintAction, sprintActionRef, enable);
            ToggleIfOwned(_crouchAction, crouchActionRef, enable);
        }

        private static void ToggleIfOwned(InputAction action, InputActionReference externalRef, bool enable)
        {
            if (action == null || externalRef != null)
            {
                return;
            }

            if (enable)
            {
                action.Enable();
            }
            else
            {
                action.Disable();
            }
        }

        private void UpdateGroundState()
        {
            _wasGrounded = _isGrounded;

            float radius = _controller.radius * groundCheckRadiusScale;
            Vector3 sphereOrigin = transform.position + _controller.center - Vector3.up * (_controller.height * 0.5f - radius + 0.02f);

            bool hitGround = Physics.SphereCast(
                sphereOrigin,
                radius,
                Vector3.down,
                out RaycastHit hit,
                groundCheckDistance,
                groundMask,
                QueryTriggerInteraction.Ignore);

            bool validSlope = hitGround && Vector3.Angle(hit.normal, Vector3.up) <= _controller.slopeLimit;
            _isGrounded = (_controller.isGrounded || validSlope) && _velocity.y <= 2f;
            _groundNormal = validSlope ? hit.normal : Vector3.up;

            if (_isGrounded)
            {
                _coyoteTimer = coyoteTime;
                if (!_wasGrounded && _velocity.y < 0f)
                {
                    _velocity.y = -groundedStickForce;
                }
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }
        }

        private void ReadJumpBuffer()
        {
            bool jumpTriggered = autoBunnyHop
                ? (_jumpAction != null && _jumpAction.IsPressed())
                : (_jumpAction != null && _jumpAction.WasPressedThisFrame());

            if (jumpTriggered)
            {
                _jumpBufferTimer = jumpBufferTime;
            }
            else
            {
                _jumpBufferTimer -= Time.deltaTime;
            }
        }

        private void UpdateCrouchAndSlideState()
        {
            bool wantsCrouch = _crouchAction != null && _crouchAction.IsPressed();
            bool crouchPressedThisFrame = _crouchAction != null && _crouchAction.WasPressedThisFrame();

            if (wantsCrouch)
            {
                if (!_isCrouching && _isGrounded && HorizontalSpeed >= slideTriggerSpeed)
                {
                    StartSlide();
                }
                else if (crouchPressedThisFrame && !_isGrounded && HorizontalSpeed >= slideTriggerSpeed)
                {
                    // Queue slide momentum when crouch-hopping; slide engages cleanly on landing.
                    _isSliding = true;
                }

                _isCrouching = true;
            }
            else if (_isCrouching && CanStandUp())
            {
                _isCrouching = false;
                _isSliding = false;
            }

            if (_isSliding && _isGrounded && HorizontalSpeed < slideEndSpeed)
            {
                _isSliding = false;
            }
        }

        private void StartSlide()
        {
            _isSliding = true;
            Vector3 flatVel = new Vector3(_velocity.x, 0f, _velocity.z);
            Vector3 slideDir = flatVel.sqrMagnitude > 0.01f ? flatVel.normalized : transform.forward;
            float targetSlideSpeed = Mathf.Max(flatVel.magnitude, slideBoost);
            targetSlideSpeed = Mathf.Min(targetSlideSpeed, maxBhopSpeed);
            _velocity.x = slideDir.x * targetSlideSpeed;
            _velocity.z = slideDir.z * targetSlideSpeed;
        }

        private bool CanStandUp()
        {
            float radius = _controller.radius * 0.95f;
            Vector3 bottom = transform.position + Vector3.up * (-standingHeight * 0.5f + radius);
            Vector3 top = bottom + Vector3.up * (standingHeight - radius * 2f);
            return !Physics.CheckCapsule(bottom, top, radius, groundMask, QueryTriggerInteraction.Ignore);
        }

        private void UpdateHorizontalVelocity()
        {
            Vector2 moveInput = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            Vector3 wishDir = (transform.right * moveInput.x + transform.forward * moveInput.y);
            if (wishDir.sqrMagnitude > 1f)
            {
                wishDir.Normalize();
            }

            if (_isGrounded && _isSliding)
            {
                ApplySlidePhysics(wishDir);
                return;
            }

            if (_isGrounded)
            {
                float targetSpeed = GetGroundTargetSpeed();
                Vector3 targetHorizontal = Vector3.ProjectOnPlane(wishDir * targetSpeed, _groundNormal);
                targetHorizontal.y = 0f;

                Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);
                float rate = wishDir.sqrMagnitude > 0.001f ? groundAcceleration : groundFriction;
                horizontal = Vector3.MoveTowards(horizontal, targetHorizontal, rate * Time.deltaTime);

                _velocity.x = horizontal.x;
                _velocity.z = horizontal.z;
            }
            else
            {
                ApplyAirStrafe(wishDir);
            }
        }

        private float GetGroundTargetSpeed()
        {
            if (_isCrouching)
            {
                return crouchSpeed;
            }

            bool sprinting = _sprintAction != null && _sprintAction.IsPressed();
            return sprinting ? sprintSpeed : walkSpeed;
        }

        private void ApplySlidePhysics(Vector3 wishDir)
        {
            Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);

            // Apply downward slope acceleration while sliding downhill.
            Vector3 slopeDown = Vector3.ProjectOnPlane(Vector3.down, _groundNormal);
            slopeDown.y = 0f;
            horizontal += slopeDown * (slideSlopeAccel * Time.deltaTime);

            // Subtle steering during slide without killing momentum.
            horizontal += wishDir * (airAcceleration * 0.5f * Time.deltaTime);

            float speed = horizontal.magnitude;
            if (speed > 0f)
            {
                float drop = speed * slideFriction * Time.deltaTime;
                float newSpeed = Mathf.Clamp(speed - drop, 0f, maxBhopSpeed);
                horizontal = horizontal * (newSpeed / speed);
            }

            _velocity.x = horizontal.x;
            _velocity.z = horizontal.z;
        }

        private void ApplyAirStrafe(Vector3 wishDir)
        {
            if (wishDir.sqrMagnitude <= 0.001f)
            {
                return;
            }

            // Quake-style air acceleration preserves bunny-hop speed while allowing tight air strafing.
            Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);
            float currentSpeedAlongWish = Vector3.Dot(horizontal, wishDir);
            float addSpeed = airWishSpeedCap - currentSpeedAlongWish;
            if (addSpeed <= 0f)
            {
                return;
            }

            float accelSpeed = Mathf.Min(airAcceleration * walkSpeed * Time.deltaTime, addSpeed);
            horizontal += wishDir * accelSpeed;

            if (horizontal.magnitude > maxBhopSpeed)
            {
                horizontal = horizontal.normalized * maxBhopSpeed;
            }

            _velocity.x = horizontal.x;
            _velocity.z = horizontal.z;
        }

        private void TryExecuteJump()
        {
            if (_jumpBufferTimer <= 0f || _coyoteTimer <= 0f)
            {
                return;
            }

            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _isGrounded = false;
            _isSliding = false;
            _velocity.y = Mathf.Sqrt(2f * gravity * jumpHeight);
        }

        private void ApplyGravity()
        {
            if (_isGrounded && _velocity.y <= 0f)
            {
                _velocity.y = -groundedStickForce;
            }
            else
            {
                _velocity.y -= gravity * Time.deltaTime;
            }
        }

        private void UpdateCapsuleHeight()
        {
            float targetHeight = _isCrouching ? crouchHeight : standingHeight;
            float t = 1f - Mathf.Exp(-heightLerpSpeed * Time.deltaTime);

            float newHeight = Mathf.Lerp(_controller.height, targetHeight, t);
            _controller.height = newHeight;
            // Keep feet anchored at -standingHeight * 0.5f without mutating transform.position directly.
            _controller.center = new Vector3(0f, (newHeight - standingHeight) * 0.5f, 0f);

            if (cameraPivot != null)
            {
                float targetEye = _isCrouching ? crouchEyeOffset : standingEyeOffset;
                Vector3 localPos = cameraPivot.localPosition;
                localPos.y = Mathf.Lerp(localPos.y, targetEye, t);
                cameraPivot.localPosition = localPos;
            }
        }

        private void UpdateLookFeedback()
        {
            if (playerLook == null)
            {
                return;
            }

            float speedRatio = Mathf.Clamp01((HorizontalSpeed - walkSpeed) / Mathf.Max(1f, maxBhopSpeed - walkSpeed));
            float fovBoost = _isSliding ? 9f : speedRatio * 7f;
            playerLook.SetFovBoost(fovBoost);

            Vector2 moveInput = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            float tilt = _isSliding ? -0.8f : -moveInput.x;
            playerLook.SetCameraTilt(tilt);
        }
    }
}
