using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the live run stopwatch formatted as MM:SS.f.
    /// </summary>
    public class RoomTimerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;

        private void Update()
        {
            if (timerText == null || GameManager.Instance == null) return;

            float t = GameManager.Instance.RunTimer;
            int mins = Mathf.FloorToInt(t / 60f);
            float secs = t % 60f;
            timerText.text = $"{mins:00}:{secs:00.0}";
        }
    }
}
