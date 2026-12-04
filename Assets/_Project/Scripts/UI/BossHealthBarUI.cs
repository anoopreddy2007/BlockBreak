using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Blockbreak.AI;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the Boss Room health bar and current attack phase (PRD Week 5).
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [SerializeField] private GameObject container;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text bossLabelText;

        private void OnEnable()
        {
            BossController.OnBossHealthChanged += HandleBossHealthChanged;
            BossController.OnBossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            BossController.OnBossHealthChanged -= HandleBossHealthChanged;
            BossController.OnBossDefeated -= HandleBossDefeated;
        }

        private void Start()
        {
            if (container != null)
            {
                container.SetActive(false);
            }
        }

        private void HandleBossHealthChanged(string bossName, float current, float max, int phase)
        {
            if (container != null && !container.activeSelf)
            {
                container.SetActive(true);
            }

            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = current;
            }

            if (bossLabelText != null)
            {
                bossLabelText.text = $"{bossName}  —  PHASE {phase}";
            }
        }

        private void HandleBossDefeated()
        {
            if (container != null)
            {
                container.SetActive(false);
            }
        }
    }
}
