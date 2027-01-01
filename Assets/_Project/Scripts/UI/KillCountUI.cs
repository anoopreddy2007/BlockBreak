using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the player's live kill count during a run.
    /// </summary>
    public class KillCountUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text killText;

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
            if (killText == null) return;
            int kills = GameManager.Instance != null ? GameManager.Instance.Kills : 0;
            killText.text = $"KILLS: {kills}";
        }
    }
}
