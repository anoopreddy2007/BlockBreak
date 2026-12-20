using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// First-person mouse look with sensitivity control, recoil recovery, FOV kick, and subtle tilt.
    /// Attach to the Player root or camera pivot; rotates playerBody horizontally and cameraPivot vertically.
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        private const string SensitivityPrefKey = "Blockbreak_MouseSensitivity";

        [Header("References")]
        [SerializeField] private Transform playerBody;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Camera playerCamera;

        [Header("Look Settings")]
        [SerializeField, Range(0.02f, 2f)] private float sensitivity = 0.18f;
        [SerializeField] private float minPitch = -89f;
        [SerializeField] private float maxPitch = 89f;
        [SerializeField] private bool invertY;

        [Header("Camera Feel")]
        [SerializeField] private float baseFov = 90f;
        [SerializeField] private float fovLerpSpeed = 12f;
        [SerializeField] private float recoilRecoverySpeed = 14f;
        [SerializeField] private float maxTiltDegrees = 2.5f;
        [SerializeField] private float tiltLerpSpeed = 10f;

        [Header("Input (Optional Override)")]
        [SerializeField] private InputActionReference lookActionRef;

        private InputAction _lookAction;
        private float _yaw;
        private float _pitch;
        private float _recoilPitch;
        private float _recoilYaw;
        private float _targetFovBoost;
        private float? _scopedFovOverride;
        private float _targetRoll;
        private float _currentRoll;

        public float Sensitivity => sensitivity;
        public Camera PlayerCamera => playerCamera;

        private void Awake()
        {
            if (playerBody == null)
            {
                playerBody = transform;
            }

            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }

            if (cameraPivot == null && playerCamera != null)
            {
                cameraPivot = playerCamera.transform.parent != null ? playerCamera.transform.parent : playerCamera.transform;
            }

            if (PlayerPrefs.HasKey(SensitivityPrefKey))
            {
                sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityPrefKey, sensitivity), 0.02f, 2f);
            }

            _yaw = playerBody.eulerAngles.y;
            if (lookActionRef != null)
            {
                _lookAction = lookActionRef.action;
            }
            else
            {
                _lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
                _lookAction.AddBinding("<Gamepad>/rightStick").WithProcessor("scaleVector2(x=15,y=15)");
            }
        }

        private void OnEnable()
        {
            if (lookActionRef == null)
            {
                _lookAction?.Enable();
            }
        }

        private void OnDisable()
        {
            if (lookActionRef == null)
            {
                _lookAction?.Disable();
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            ReadLookInput();
            RecoverRecoil();
            UpdateCameraEffects();
            ApplyRotation();
        }

        public void SetSensitivity(float newSensitivity)
        {
            sensitivity = Mathf.Clamp(newSensitivity, 0.02f, 2f);
            PlayerPrefs.SetFloat(SensitivityPrefKey, sensitivity);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Applies an upward/sideways recoil kick (degrees) that smoothly recovers.
        /// </summary>
        public void AddRecoil(float pitchKick, float yawKick)
        {
            _recoilPitch += pitchKick;
            _recoilYaw += yawKick;
        }

        public void SetFovBoost(float boost)
        {
            _targetFovBoost = boost;
        }

        public void SetScopedFov(float? scopedFov)
        {
            _scopedFovOverride = scopedFov;
        }

        public void SetCameraTilt(float normalizedTilt)
        {
            _targetRoll = Mathf.Clamp(normalizedTilt, -1f, 1f) * maxTiltDegrees;
        }

        private void ReadLookInput()
        {
            if (_lookAction == null)
            {
                return;
            }

            Vector2 delta = _lookAction.ReadValue<Vector2>();
            float effectiveSensitivity = _scopedFovOverride.HasValue
                ? sensitivity * (_scopedFovOverride.Value / baseFov)
                : sensitivity;

            float ySign = invertY ? 1f : -1f;
            _yaw += delta.x * effectiveSensitivity;
            _pitch = Mathf.Clamp(_pitch + delta.y * effectiveSensitivity * ySign, minPitch, maxPitch);
        }

        private void RecoverRecoil()
        {
            float t = 1f - Mathf.Exp(-recoilRecoverySpeed * Time.deltaTime);
            _recoilPitch = Mathf.Lerp(_recoilPitch, 0f, t);
            _recoilYaw = Mathf.Lerp(_recoilYaw, 0f, t);
        }

        private void UpdateCameraEffects()
        {
            if (playerCamera != null)
            {
                float targetFov = _scopedFovOverride ?? (baseFov + _targetFovBoost);
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov, 1f - Mathf.Exp(-fovLerpSpeed * Time.deltaTime));
            }

            _currentRoll = Mathf.Lerp(_currentRoll, _targetRoll, 1f - Mathf.Exp(-tiltLerpSpeed * Time.deltaTime));
        }

        private void ApplyRotation()
        {
            if (playerBody != null)
            {
                playerBody.rotation = Quaternion.Euler(0f, _yaw + _recoilYaw, 0f);
            }

            if (cameraPivot != null)
            {
                float finalPitch = Mathf.Clamp(_pitch - _recoilPitch, minPitch, maxPitch);
                cameraPivot.localRotation = Quaternion.Euler(finalPitch, 0f, _currentRoll);
            }
        }
    }
}
