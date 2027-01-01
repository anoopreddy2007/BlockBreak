using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Briefly flashes the points awarded when an enemy is killed.
    /// </summary>
    public class ScorePopupUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text popupText;
        [SerializeField] private float displayDuration = 0.7f;

        private float _timer;

        private void OnEnable()
        {
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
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

        private void HandleEnemyKilled(string enemyName, bool isHeadshot, int points)
        {
            if (popupText == null) return;

            popupText.text = isHeadshot ? $"+{points} HS" : $"+{points}";
            popupText.enabled = true;
            _timer = displayDuration;
        }
    }
}
