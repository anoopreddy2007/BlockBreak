using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Automatically destroys a temporary GameObject (e.g., grenade explosion VFX) after a delay.
    /// </summary>
    public class AutoDestroy : MonoBehaviour
    {
        [SerializeField] private float lifetime = 2.0f;

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}
