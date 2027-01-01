using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the active weapon name and slot index when switching weapons.
    /// </summary>
    public class WeaponNameUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text weaponText;

        private void OnEnable()
        {
            GameEvents.OnWeaponSwitched += HandleWeaponSwitched;
        }

        private void OnDisable()
        {
            GameEvents.OnWeaponSwitched -= HandleWeaponSwitched;
        }

        private void HandleWeaponSwitched(string weaponName, int slotIndex)
        {
            if (weaponText == null) return;
            weaponText.text = $"[{slotIndex + 1}] {weaponName}";
        }
    }
}
