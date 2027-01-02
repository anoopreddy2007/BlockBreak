using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the player's live headshot kill count.
    /// </summary>
    public class HeadshotCountUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text headshotText;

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
            if (isHeadshot) Refresh();
        }

        private void Refresh()
        {
            if (headshotText == null) return;
            int hs = GameManager.Instance != null ? GameManager.Instance.Headshots : 0;
            headshotText.text = $"HS: {hs}";
        }
    }
}
