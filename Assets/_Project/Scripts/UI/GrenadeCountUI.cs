using TMPro;
using UnityEngine;
using Blockbreak.Weapons;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the number of remaining frag grenades from GrenadeThrower.
    /// </summary>
    public class GrenadeCountUI : MonoBehaviour
    {
        [SerializeField] private GrenadeThrower thrower;
        [SerializeField] private TMP_Text grenadeText;

        private void Awake()
        {
            if (thrower == null)
            {
                thrower = FindFirstObjectByType<GrenadeThrower>();
            }
        }

        private void Update()
        {
            if (grenadeText == null || thrower == null) return;
            grenadeText.text = $"[G] {thrower.GrenadesRemaining}";
        }
    }
}
