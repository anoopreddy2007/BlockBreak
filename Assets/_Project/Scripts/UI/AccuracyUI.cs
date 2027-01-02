using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays live player accuracy percentage from GameManager.
    /// </summary>
    public class AccuracyUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text accuracyText;

        private void Update()
        {
            if (accuracyText == null || GameManager.Instance == null) return;
            accuracyText.text = $"ACC: {GameManager.Instance.Accuracy01 * 100f:0.0}%";
        }
    }
}
