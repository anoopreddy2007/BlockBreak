using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the player's current kill score.
    /// </summary>
    public class ScoreTotalUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;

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
            Refresh();
        }

        private void HandleEnemyKilled(string enemyName, bool isHeadshot, int points)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (scoreText == null) return;
            int score = GameManager.Instance != null ? GameManager.Instance.KillScore : 0;
            scoreText.text = $"SCORE: {score}";
        }
    }
}
