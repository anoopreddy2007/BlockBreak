using UnityEngine;
using UnityEngine.UI;
using Blockbreak.Core;

namespace Blockbreak.AI
{
    /// <summary>
    /// World-space health bar above bots that billboards toward the camera.
    /// </summary>
    public class BotHealthBarUI : MonoBehaviour
    {
        [SerializeField] private Health targetHealth;
        [SerializeField] private Slider slider;
        [SerializeField] private bool hideWhenFull = true;

        private Camera _mainCam;

        private void Awake()
        {
            if (targetHealth == null) targetHealth = GetComponentInParent<Health>();
            _mainCam = Camera.main;
        }

        private void OnEnable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged += HandleHealthChanged;
                HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
            }
        }

        private void OnDisable()
        {
            if (targetHealth != null)
            {
                targetHealth.OnHealthChanged -= HandleHealthChanged;
            }
        }

        private void LateUpdate()
        {
            if (_mainCam == null) _mainCam = Camera.main;
            if (_mainCam != null)
            {
                transform.forward = _mainCam.transform.forward;
            }
        }

        private void HandleHealthChanged(float current, float max)
        {
            if (slider == null) return;

            slider.maxValue = max;
            slider.value = current;

            bool visible = current > 0f && (!hideWhenFull || current < max);
            slider.gameObject.SetActive(visible);
        }
    }
}
