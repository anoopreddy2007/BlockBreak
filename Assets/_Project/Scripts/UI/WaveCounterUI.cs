using TMPro;
using UnityEngine;
using Blockbreak.Rooms;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the active wave number and remaining bot count from a WaveSpawner.
    /// </summary>
    public class WaveCounterUI : MonoBehaviour
    {
        [SerializeField] private WaveSpawner activeSpawner;
        [SerializeField] private TMP_Text waveText;

        private void Update()
        {
            if (waveText == null) return;

            if (activeSpawner == null || activeSpawner.TotalWaves == 0)
            {
                waveText.text = string.Empty;
                return;
            }

            waveText.text = $"WAVE {activeSpawner.CurrentWaveNumber} / {activeSpawner.TotalWaves}  |  {activeSpawner.AliveBotCount} LEFT";
        }

        public void SetSpawner(WaveSpawner spawner)
        {
            activeSpawner = spawner;
        }
    }
}
