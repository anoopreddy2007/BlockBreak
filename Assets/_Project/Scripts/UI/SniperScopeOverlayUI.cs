using UnityEngine;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Toggles the sniper scope reticle overlay when aiming with a scoped weapon (PRD F2).
    /// </summary>
    public class SniperScopeOverlayUI : MonoBehaviour
    {
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private GameObject scopeOverlayObject;
        [SerializeField] private GameObject hipfireCrosshairObject;
        [SerializeField] private float minScopeZoomFov = 50f;

        private bool _isScopedViewActive;

        private void Start()
        {
            SetScopedView(false);
        }

        private void Update()
        {
            Weapon current = weaponHolder != null ? weaponHolder.CurrentWeapon : null;
            bool shouldShowScope = current != null
                && current.IsAiming
                && current.Data != null
                && current.Data.supportsScope
                && current.Data.scopedFov <= minScopeZoomFov;

            if (shouldShowScope != _isScopedViewActive)
            {
                SetScopedView(shouldShowScope);
            }
        }

        private void SetScopedView(bool active)
        {
            _isScopedViewActive = active;
            if (scopeOverlayObject != null) scopeOverlayObject.SetActive(active);
            if (hipfireCrosshairObject != null) hipfireCrosshairObject.SetActive(!active);
        }
    }
}
