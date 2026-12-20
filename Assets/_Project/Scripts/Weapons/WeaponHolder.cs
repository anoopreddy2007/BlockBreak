using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Manages equipped weapons, firing/aiming/reload inputs, and weapon switching (keys 1-3 & scroll).
    /// </summary>
    public class WeaponHolder : MonoBehaviour
    {
        [Header("Weapons")]
        [SerializeField] private List<Weapon> weapons = new List<Weapon>();
        [SerializeField] private int startingIndex;

        [Header("Input Overrides (Optional)")]
        [SerializeField] private InputActionReference fireActionRef;
        [SerializeField] private InputActionReference aimActionRef;
        [SerializeField] private InputActionReference reloadActionRef;
        [SerializeField] private InputActionReference scrollActionRef;

        private InputAction _fireAction;
        private InputAction _aimAction;
        private InputAction _reloadAction;
        private InputAction _scrollAction;
        private InputAction _slot1Action;
        private InputAction _slot2Action;
        private InputAction _slot3Action;

        private int _currentIndex = -1;

        public Weapon CurrentWeapon =>
            (_currentIndex >= 0 && _currentIndex < weapons.Count) ? weapons[_currentIndex] : null;

        private void Awake()
        {
            if (weapons.Count == 0)
            {
                GetComponentsInChildren(true, weapons);
            }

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

        private void Start()
        {
            if (weapons.Count > 0)
            {
                EquipWeapon(Mathf.Clamp(startingIndex, 0, weapons.Count - 1));
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            HandleSwitchInput();
            HandleActiveWeaponInput();
        }

        public void EquipWeapon(int index)
        {
            if (index < 0 || index >= weapons.Count || index == _currentIndex)
            {
                return;
            }

            for (int i = 0; i < weapons.Count; i++)
            {
                if (weapons[i] != null)
                {
                    weapons[i].gameObject.SetActive(i == index);
                }
            }

            _currentIndex = index;
            Weapon active = CurrentWeapon;
            if (active != null && active.Data != null)
            {
                GameEvents.RaiseWeaponSwitched(active.Data.weaponName, _currentIndex);
            }
        }

        private void HandleActiveWeaponInput()
        {
            Weapon active = CurrentWeapon;
            if (active == null)
            {
                return;
            }

            bool aiming = _aimAction != null && _aimAction.IsPressed();
            active.SetAiming(aiming);

            bool fireHeld = _fireAction != null && _fireAction.IsPressed();
            bool firePressed = _fireAction != null && _fireAction.WasPressedThisFrame();
            active.TryFire(fireHeld, firePressed);

            if (_reloadAction != null && _reloadAction.WasPressedThisFrame())
            {
                active.StartReload();
            }
        }

        private void HandleSwitchInput()
        {
            if (weapons.Count <= 1)
            {
                return;
            }

            if (_slot1Action.WasPressedThisFrame()) EquipWeapon(0);
            else if (_slot2Action.WasPressedThisFrame()) EquipWeapon(1);
            else if (_slot3Action.WasPressedThisFrame()) EquipWeapon(2);

            if (_scrollAction != null)
            {
                float scrollY = _scrollAction.ReadValue<Vector2>().y;
                if (Mathf.Abs(scrollY) > 0.1f)
                {
                    int delta = scrollY > 0f ? -1 : 1;
                    int next = (_currentIndex + delta + weapons.Count) % weapons.Count;
                    EquipWeapon(next);
                }
            }
        }

        private void SetupInputs()
        {
            if (fireActionRef != null) _fireAction = fireActionRef.action;
            else
            {
                _fireAction = new InputAction("Fire", InputActionType.Button, "<Mouse>/leftButton");
                _fireAction.AddBinding("<Gamepad>/rightTrigger");
            }

            if (aimActionRef != null) _aimAction = aimActionRef.action;
            else
            {
                _aimAction = new InputAction("Aim", InputActionType.Button, "<Mouse>/rightButton");
                _aimAction.AddBinding("<Gamepad>/leftTrigger");
            }

            if (reloadActionRef != null) _reloadAction = reloadActionRef.action;
            else
            {
                _reloadAction = new InputAction("Reload", InputActionType.Button, "<Keyboard>/r");
                _reloadAction.AddBinding("<Gamepad>/buttonWest");
            }

            _scrollAction = scrollActionRef != null
                ? scrollActionRef.action
                : new InputAction("Scroll", InputActionType.Value, "<Mouse>/scroll");

            _slot1Action = new InputAction("Slot1", InputActionType.Button, "<Keyboard>/1");
            _slot2Action = new InputAction("Slot2", InputActionType.Button, "<Keyboard>/2");
            _slot3Action = new InputAction("Slot3", InputActionType.Button, "<Keyboard>/3");
        }

        private void ToggleDefaultInputs(bool enable)
        {
            Toggle(_fireAction, fireActionRef, enable);
            Toggle(_aimAction, aimActionRef, enable);
            Toggle(_reloadAction, reloadActionRef, enable);
            Toggle(_scrollAction, scrollActionRef, enable);
            Toggle(_slot1Action, null, enable);
            Toggle(_slot2Action, null, enable);
            Toggle(_slot3Action, null, enable);
        }

        private static void Toggle(InputAction action, InputActionReference externalRef, bool enable)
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
    }
}
