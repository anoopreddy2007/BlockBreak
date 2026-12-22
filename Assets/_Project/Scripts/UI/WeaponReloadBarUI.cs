using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays a reload progress bar while the active weapon is reloading (PRD F8).
    /// </summary>
    public class WeaponReloadBarUI : MonoBehaviour
    {
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private Slider reloadSlider;

        private bool _reloading;
        private float _elapsed;
        private float _duration;

        private void OnEnable()
        {
            GameEvents.OnAmmoChanged += HandleAmmoChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnAmmoChanged -= HandleAmmoChanged;
        }

        private void Start()
        {
            if (reloadSlider != null) reloadSlider.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_reloading || reloadSlider == null) return;

            _elapsed += Time.deltaTime;
            reloadSlider.value = _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 1f;
        }

        private void HandleAmmoChanged(int currentMag, int reserveAmmo, bool isReloading)
        {
            _reloading = isReloading;
            if (reloadSlider == null) return;

            reloadSlider.gameObject.SetActive(isReloading);
            if (isReloading)
            {
                _elapsed = 0f;
                Weapon current = weaponHolder != null ? weaponHolder.CurrentWeapon : null;
                _duration = (current != null && current.Data != null) ? current.Data.reloadTime : 1.5f;
                reloadSlider.value = 0f;
            }
        }
    }
}
