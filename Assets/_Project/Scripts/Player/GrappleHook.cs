using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Optional grapple hook traversal mechanic (PRD Stretch).
    /// Press E to latch onto geometry and pull toward the grapple point.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class GrappleHook : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform ropeOrigin;
        [SerializeField] private LineRenderer ropeRenderer;

        [Header("Grapple Settings")]
        [SerializeField] private float maxRange = 28f;
        [SerializeField] private float pullSpeed = 24f;
        [SerializeField] private float releaseDistance = 2.5f;
        [SerializeField] private float cooldown = 2.0f;
        [SerializeField] private LayerMask grappleMask = ~0;
        [SerializeField] private InputActionReference grappleActionRef;

        private PlayerMovement _movement;
        private InputAction _grappleAction;
        private Vector3 _grapplePoint;
        private bool _isGrappling;
        private float _nextGrappleTime;

        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            if (ropeOrigin == null) ropeOrigin = transform;
            if (ropeRenderer != null) ropeRenderer.enabled = false;

            _grappleAction = grappleActionRef != null
                ? grappleActionRef.action
                : new InputAction("Grapple", InputActionType.Button, "<Keyboard>/e");
        }

        private void OnEnable()
        {
            if (grappleActionRef == null) _grappleAction?.Enable();
        }

        private void OnDisable()
        {
            if (grappleActionRef == null) _grappleAction?.Disable();
            StopGrapple();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                StopGrapple();
                return;
            }

            if (_grappleAction != null && _grappleAction.WasPressedThisFrame())
            {
                if (_isGrappling)
                {
                    StopGrapple();
                }
                else
                {
                    TryStartGrapple();
                }
            }

            if (_isGrappling)
            {
                UpdateGrapplePull();
                UpdateRopeVisual();
            }
        }

        private void TryStartGrapple()
        {
            if (Time.time < _nextGrappleTime || playerCamera == null)
            {
                return;
            }

            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRange, grappleMask, QueryTriggerInteraction.Ignore))
            {
                _grapplePoint = hit.point;
                _isGrappling = true;
                _nextGrappleTime = Time.time + cooldown;
                if (ropeRenderer != null) ropeRenderer.enabled = true;
            }
        }

        private void UpdateGrapplePull()
        {
            Vector3 toPoint = _grapplePoint - transform.position;
            if (toPoint.magnitude <= releaseDistance)
            {
                StopGrapple();
                return;
            }

            Vector3 pullImpulse = toPoint.normalized * (pullSpeed * Time.deltaTime);
            _movement.AddImpulse(pullImpulse, resetVerticalVelocity: false);
        }

        private void UpdateRopeVisual()
        {
            if (ropeRenderer == null) return;
            ropeRenderer.positionCount = 2;
            ropeRenderer.SetPosition(0, ropeOrigin.position);
            ropeRenderer.SetPosition(1, _grapplePoint);
        }

        private void StopGrapple()
        {
            _isGrappling = false;
            if (ropeRenderer != null) ropeRenderer.enabled = false;
        }
    }
}
