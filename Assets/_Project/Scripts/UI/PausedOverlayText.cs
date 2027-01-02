using TMPro;
using UnityEngine;

namespace Blockbreak.UI
{
    /// <summary>
    /// Adds a subtle unscaled-time blinking effect to the PAUSED title text.
    /// </summary>
    public class PausedOverlayText : MonoBehaviour
    {
        [SerializeField] private TMP_Text pausedText;
        [SerializeField] private float blinkSpeed = 3f;

        private void Update()
        {
            if (pausedText == null) return;

            float alpha = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * blinkSpeed));
            Color c = pausedText.color;
            c.a = alpha;
            pausedText.color = c;
        }
    }
}
