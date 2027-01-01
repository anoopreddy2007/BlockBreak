using TMPro;
using UnityEngine;
using Blockbreak.Player;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the player's horizontal movement speed (useful for bunny-hop and slide tuning).
    /// </summary>
    public class SpeedometerUI : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private TMP_Text speedText;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = FindFirstObjectByType<PlayerMovement>();
            }
        }

        private void Update()
        {
            if (speedText == null || playerMovement == null) return;
            speedText.text = $"{playerMovement.HorizontalSpeed:0.0} m/s";
        }
    }
}
