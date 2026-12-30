using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Briefly flashes a HEADSHOT popup when the player lands a headshot.
    /// </summary>
    public class HeadshotPopupUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text popupText;
        [SerializeField] private float displayDuration = 0.65f;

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
            if (popupText != null) popupText.enabled = false;
        }

        private void Update()
        {
            if (popupText == null || _timer <= 0f) return;

            _timer -= Time.unscaledDeltaTime;
            if (_timer <= 0f)
            {
                popupText.enabled = false;
            }
        }

        private void HandleHitConfirmed(bool isHeadshot, bool isKill)
        {
            if (!isHeadshot || popupText == null) return;

            popupText.text = isKill ? "HEADSHOT KILL!" : "HEADSHOT!";
            popupText.enabled = true;
            _timer = displayDuration;
        }
    }
}
