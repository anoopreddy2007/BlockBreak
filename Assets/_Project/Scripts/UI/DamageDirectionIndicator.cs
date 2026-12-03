using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays a directional hit indicator pointing toward damage sources and a screen edge flash (PRD F5, F9).
    /// </summary>
    public class DamageDirectionIndicator : MonoBehaviour
    {
        [SerializeField] private Transform playerTransform;
        [SerializeField] private RectTransform indicatorPivot;
        [SerializeField] private CanvasGroup indicatorGroup;
        [SerializeField] private Image damageFlashOverlay;
        [SerializeField] private float indicatorDuration = 0.9f;
        [SerializeField] private float flashDuration = 0.25f;
        [SerializeField] private float maxFlashAlpha = 0.35f;

        private Vector3 _lastDamageOrigin;
        private float _indicatorTimer;
        private float _flashTimer;

        private void OnEnable()
        {
            GameEvents.OnPlayerDamaged += HandlePlayerDamaged;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerDamaged -= HandlePlayerDamaged;
        }

        private void Start()
        {
            if (indicatorGroup != null) indicatorGroup.alpha = 0f;
            SetFlashAlpha(0f);
        }

        private void Update()
        {
            if (_indicatorTimer > 0f)
            {
                _indicatorTimer -= Time.deltaTime;
                UpdateIndicatorAngle();
                if (indicatorGroup != null)
                {
                    indicatorGroup.alpha = Mathf.Clamp01(_indicatorTimer / indicatorDuration);
                }
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                float t = Mathf.Clamp01(_flashTimer / flashDuration);
                SetFlashAlpha(t * maxFlashAlpha);
            }
        }

        private void HandlePlayerDamaged(Vector3 origin)
        {
            _lastDamageOrigin = origin;
            _indicatorTimer = indicatorDuration;
            _flashTimer = flashDuration;
            UpdateIndicatorAngle();
        }

        private void UpdateIndicatorAngle()
        {
            if (indicatorPivot == null || playerTransform == null)
            {
                return;
            }

            Vector3 toOrigin = _lastDamageOrigin - playerTransform.position;
            toOrigin.y = 0f;
            if (toOrigin.sqrMagnitude < 0.001f)
            {
                return;
            }

            Vector3 forward = playerTransform.forward;
            forward.y = 0f;
            float angle = Vector3.SignedAngle(forward.normalized, toOrigin.normalized, Vector3.up);
            indicatorPivot.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }

        private void SetFlashAlpha(float alpha)
        {
            if (damageFlashOverlay == null) return;
            Color c = damageFlashOverlay.color;
            c.a = alpha;
            damageFlashOverlay.color = c;
        }
    }
}
