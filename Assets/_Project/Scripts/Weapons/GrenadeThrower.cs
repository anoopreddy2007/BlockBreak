using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Allows the player to throw FragGrenades with G (PRD Stretch).
    /// </summary>
    public class GrenadeThrower : MonoBehaviour
    {
        [SerializeField] private FragGrenade grenadePrefab;
        [SerializeField] private Transform throwOrigin;
        [SerializeField] private float throwForce = 18f;
        [SerializeField] private float upwardBias = 3f;
        [SerializeField] private float cooldown = 1.2f;
        [SerializeField] private int startingGrenades = 3;
        [SerializeField] private InputActionReference throwActionRef;

        private InputAction _throwAction;
        private int _grenadesRemaining;
        private float _nextThrowTime;

        public int GrenadesRemaining => _grenadesRemaining;

        private void Awake()
        {
            _grenadesRemaining = startingGrenades;
            _throwAction = throwActionRef != null
                ? throwActionRef.action
                : new InputAction("ThrowGrenade", InputActionType.Button, "<Keyboard>/g");
        }

        private void OnEnable()
        {
            if (throwActionRef == null) _throwAction?.Enable();
        }

        private void OnDisable()
        {
            if (throwActionRef == null) _throwAction?.Disable();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            if (_throwAction != null && _throwAction.WasPressedThisFrame())
            {
                TryThrow();
            }
        }

        public void AddGrenades(int count)
        {
            if (count > 0) _grenadesRemaining += count;
        }

        private void TryThrow()
        {
            if (grenadePrefab == null || _grenadesRemaining <= 0 || Time.time < _nextThrowTime)
            {
                return;
            }

            _grenadesRemaining--;
            _nextThrowTime = Time.time + cooldown;

            Transform origin = throwOrigin != null ? throwOrigin : transform;
            FragGrenade grenade = Instantiate(grenadePrefab, origin.position + origin.forward * 0.6f, origin.rotation);
            if (grenade.TryGetComponent<Rigidbody>(out var rb))
            {
                Vector3 velocity = origin.forward * throwForce + Vector3.up * upwardBias;
                rb.AddForce(velocity, ForceMode.VelocityChange);
            }
        }
    }
}
