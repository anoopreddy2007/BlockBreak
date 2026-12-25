using TMPro;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Colors the ammo readout when the active weapon magazine runs low (PRD F8).
    /// </summary>
    public class AmmoIndicatorUI : MonoBehaviour
    {
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private TMP_Text ammoText;
        [SerializeField, Range(0.05f, 0.5f)] private float lowAmmoThreshold = 0.25f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color lowAmmoColor = new Color(1f, 0.3f, 0.25f);
        [SerializeField] private Color reloadingColor = new Color(1f, 0.85f, 0.2f);

        private void OnEnable()
        {
            GameEvents.OnAmmoChanged += HandleAmmoChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnAmmoChanged -= HandleAmmoChanged;
        }

        private void HandleAmmoChanged(int currentMag, int reserveAmmo, bool isReloading)
        {
            if (ammoText == null) return;

            if (isReloading)
            {
                ammoText.color = reloadingColor;
                return;
            }

            Weapon current = weaponHolder != null ? weaponHolder.CurrentWeapon : null;
            int maxMag = (current != null && current.Data != null) ? current.Data.magazineSize : 30;
            float ratio = maxMag > 0 ? (float)currentMag / maxMag : 1f;
            ammoText.color = ratio <= lowAmmoThreshold ? lowAmmoColor : normalColor;
        }
    }
}
