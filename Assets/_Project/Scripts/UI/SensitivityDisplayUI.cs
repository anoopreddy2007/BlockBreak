using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the current mouse sensitivity slider value in the Pause/Settings menu.
    /// </summary>
    public class SensitivityDisplayUI : MonoBehaviour
    {
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TMP_Text valueText;

        private void OnEnable()
        {
            if (sensitivitySlider != null)
            {
                sensitivitySlider.onValueChanged.AddListener(UpdateLabel);
                UpdateLabel(sensitivitySlider.value);
            }
        }

        private void OnDisable()
        {
            if (sensitivitySlider != null)
            {
                sensitivitySlider.onValueChanged.RemoveListener(UpdateLabel);
            }
        }

        public void UpdateLabel(float value)
        {
            if (valueText != null)
            {
                valueText.text = $"{value:0.00}";
            }
        }
    }
}
