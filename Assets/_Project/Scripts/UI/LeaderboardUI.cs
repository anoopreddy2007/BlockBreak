using System.Text;
using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the top local runs from SaveSystem (PRD Stretch).
    /// </summary>
    public class LeaderboardUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text leaderboardText;

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            if (leaderboardText == null)
            {
                return;
            }

            SaveData data = SaveSystem.Load();
            if (data.leaderboard == null || data.leaderboard.Count == 0)
            {
                leaderboardText.text = "No runs recorded yet.";
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < data.leaderboard.Count; i++)
            {
                LeaderboardEntry entry = data.leaderboard[i];
                sb.AppendLine($"#{i + 1}  {entry.score} pts  |  {entry.timeSeconds:0.0}s  |  {entry.kills} kills");
            }
            leaderboardText.text = sb.ToString();
        }
    }
}
