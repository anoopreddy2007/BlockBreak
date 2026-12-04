using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.AI
{
    /// <summary>
    /// Drops an occasional health or ammo pickup when a bot dies (PRD Core Gameplay Loop).
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class LootDropper : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float dropChance = 0.3f;
        [SerializeField] private GameObject[] pickupPrefabs;
        [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.75f, 0f);

        private Health _health;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            _health.OnDied -= HandleDied;
        }

        private void HandleDied(DamageInfo killingBlow)
        {
            if (pickupPrefabs == null || pickupPrefabs.Length == 0)
            {
                return;
            }

            if (Random.value > dropChance)
            {
                return;
            }

            GameObject prefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];
            if (prefab != null)
            {
                Instantiate(prefab, transform.position + spawnOffset, Quaternion.identity);
            }
        }
    }
}
