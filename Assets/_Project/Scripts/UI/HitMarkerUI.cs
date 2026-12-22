using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Dedicated hit-marker UI with scale punch and color coding for body, headshot, and kill hits (PRD F8, F9).
    /// </summary>
    public class HitMarkerUI : MonoBehaviour
    {
        [SerializeField] private Graphic hitMarkerGraphic;
        [SerializeField] private float displayDuration = 0.14f;
        [SerializeField] private float punchScale = 1.35f;
        [SerializeField] private float killPunchScale = 1.65f;
        [SerializeField] private Color bodyColor = Color.white;
        [SerializeField] private Color headshotColor = new Color(1f, 0.25f, 0.2f);
        [SerializeField] private Color killColor = new Color(1f, 0.8f, 0.15f);

        private float _timer;

        private void OnEnable()
        {
            GameEvents.OnHitConfirmed += HandleHitConfirmed;
        }

        private void OnDisable()
        {
            GameEvents.OnHitConfirmed -= HandleHitConfirmed;
        }

        private void Start()
        {
            if (hitMarkerGraphic != null) hitMarkerGraphic.enabled = false;
        }

        private void Update()
        {
            if (hitMarkerGraphic == null || _timer <= 0f) return;

            _timer -= Time.unscaledDeltaTime;
            hitMarkerGraphic.rectTransform.localScale = Vector3.Lerp(
                hitMarkerGraphic.rectTransform.localScale,
                Vector3.one,
                1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));

            if (_timer <= 0f)
            {
                hitMarkerGraphic.enabled = false;
            }
        }

        private void HandleHitConfirmed(bool isHeadshot, bool isKill)
        {
            if (hitMarkerGraphic == null) return;

            hitMarkerGraphic.color = isKill ? killColor : (isHeadshot ? headshotColor : bodyColor);
            hitMarkerGraphic.rectTransform.localScale = Vector3.one * (isKill ? killPunchScale : punchScale);
            hitMarkerGraphic.enabled = true;
            _timer = displayDuration;
        }
    }
}
