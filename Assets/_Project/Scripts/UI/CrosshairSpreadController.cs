using UnityEngine;
using Blockbreak.Player;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Animates 4 directional crosshair ticks based on weapon spread and player movement speed (PRD F8).
    /// </summary>
    public class CrosshairSpreadController : MonoBehaviour
    {
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private RectTransform topTick;
        [SerializeField] private RectTransform bottomTick;
        [SerializeField] private RectTransform leftTick;
        [SerializeField] private RectTransform rightTick;

        [SerializeField] private float baseGap = 8f;
        [SerializeField] private float spreadMultiplier = 6f;
        [SerializeField] private float speedMultiplier = 0.6f;
        [SerializeField] private float smoothSpeed = 16f;

        private float _currentGap;

        private void Start()
        {
            _currentGap = baseGap;
        }

        private void Update()
        {
            float weaponSpread = (weaponHolder != null && weaponHolder.CurrentWeapon != null)
                ? weaponHolder.CurrentWeapon.CurrentSpreadDegrees
                : 0f;

            float moveSpeed = playerMovement != null ? playerMovement.HorizontalSpeed : 0f;
            float targetGap = baseGap + weaponSpread * spreadMultiplier + moveSpeed * speedMultiplier;

            _currentGap = Mathf.Lerp(_currentGap, targetGap, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));

            if (topTick != null) topTick.anchoredPosition = new Vector2(0f, _currentGap);
            if (bottomTick != null) bottomTick.anchoredPosition = new Vector2(0f, -_currentGap);
            if (leftTick != null) leftTick.anchoredPosition = new Vector2(-_currentGap, 0f);
            if (rightTick != null) rightTick.anchoredPosition = new Vector2(_currentGap, 0f);
        }
    }
}
