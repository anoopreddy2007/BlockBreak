using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Minimal Week 1 HUD displaying dynamic crosshair spread, hit marker flash, ammo, and FPS.
    /// </summary>
    public class Week1CrosshairHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private RectTransform crosshairContainer;
        [SerializeField] private Graphic hitMarkerGraphic;
        [SerializeField] private TMP_Text ammoText;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text fpsText;

        [Header("Crosshair & Hit Marker")]
        [SerializeField] private float baseCrosshairSize = 24f;
        [SerializeField] private float spreadToPixels = 10f;
        [SerializeField] private float hitMarkerDuration = 0.12f;
        [SerializeField] private Color normalHitColor = Color.white;
        [SerializeField] private Color headshotHitColor = Color.red;

        private float _hitMarkerTimer;
        private float _fpsSampleTimer;
        private int _fpsFrames;

        private void OnEnable()
        {
            GameEvents.OnAmmoChanged += HandleAmmoChanged;
            GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
            GameEvents.OnHitConfirmed += HandleHitConfirmed;
        }

        private void OnDisable()
        {
            GameEvents.OnAmmoChanged -= HandleAmmoChanged;
            GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
            GameEvents.OnHitConfirmed -= HandleHitConfirmed;
        }

        private void Start()
        {
            if (hitMarkerGraphic != null)
            {
                hitMarkerGraphic.enabled = false;
            }
        }

        private void Update()
        {
            UpdateCrosshairSpread();
            UpdateHitMarker();
            UpdateFpsCounter();
        }

        private void UpdateCrosshairSpread()
        {
            if (crosshairContainer == null || weaponHolder == null || weaponHolder.CurrentWeapon == null)
            {
                return;
            }

            float spread = weaponHolder.CurrentWeapon.CurrentSpreadDegrees;
            float size = baseCrosshairSize + spread * spreadToPixels;
            crosshairContainer.sizeDelta = new Vector2(size, size);
        }

        private void UpdateHitMarker()
        {
            if (hitMarkerGraphic == null || _hitMarkerTimer <= 0f)
            {
                return;
            }

            _hitMarkerTimer -= Time.unscaledDeltaTime;
            if (_hitMarkerTimer <= 0f)
            {
                hitMarkerGraphic.enabled = false;
            }
        }

        private void UpdateFpsCounter()
        {
            if (fpsText == null)
            {
                return;
            }

            _fpsFrames++;
            _fpsSampleTimer += Time.unscaledDeltaTime;
            if (_fpsSampleTimer >= 0.5f)
            {
                int fps = Mathf.RoundToInt(_fpsFrames / _fpsSampleTimer);
                fpsText.text = $"{fps} FPS";
                _fpsFrames = 0;
                _fpsSampleTimer = 0f;
            }
        }

        private void HandleAmmoChanged(int currentMag, int reserveAmmo, bool isReloading)
        {
            if (ammoText == null)
            {
                return;
            }

            ammoText.text = isReloading ? "RELOADING..." : $"{currentMag} / {reserveAmmo}";
        }

        private void HandleHealthChanged(float current, float max)
        {
            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)} HP";
            }
        }

        private void HandleHitConfirmed(bool isHeadshot, bool isKill)
        {
            if (hitMarkerGraphic == null)
            {
                return;
            }

            hitMarkerGraphic.color = isHeadshot ? headshotHitColor : normalHitColor;
            hitMarkerGraphic.enabled = true;
            _hitMarkerTimer = hitMarkerDuration;
        }
    }
}
