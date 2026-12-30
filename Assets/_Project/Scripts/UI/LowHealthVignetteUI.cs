using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Pulses a red vignette overlay when player health drops below a threshold.
    /// </summary>
    public class LowHealthVignetteUI : MonoBehaviour
    {
        [SerializeField] private Image vignetteImage;
        [SerializeField, Range(0.1f, 0.5f)] private float lowHealthRatio = 0.3f;
        [SerializeField] private float maxAlpha = 0.35f;
        [SerializeField] private float pulseSpeed = 4f;

        private bool _isLowHealth;

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
        }

        private void Update()
        {
            if (vignetteImage == null) return;

            float targetAlpha = _isLowHealth
                ? (0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed)) * maxAlpha
                : 0f;

            Color c = vignetteImage.color;
            c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * 8f);
            vignetteImage.color = c;
        }

        private void HandleHealthChanged(float current, float max)
        {
            float ratio = max > 0f ? current / max : 1f;
            _isLowHealth = ratio > 0f && ratio <= lowHealthRatio;
        }
    }
}
