using UnityEngine;

namespace Blockbreak.AI
{
    /// <summary>
    /// One-shot trigger volume that spawns bots when the player crosses it.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BotSpawnerTrigger : MonoBehaviour
    {
        [SerializeField] private BotController botPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private bool triggerOnce = true;

        private bool _triggered;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if ((triggerOnce && _triggered) || !other.CompareTag("Player") || botPrefab == null)
            {
                return;
            }

            _triggered = true;
            if (spawnPoints == null || spawnPoints.Length == 0)
            {
                Instantiate(botPrefab, transform.position, transform.rotation);
                return;
            }

            foreach (Transform sp in spawnPoints)
            {
                if (sp != null)
                {
                    Instantiate(botPrefab, sp.position, sp.rotation);
                }
            }
        }
    }
}
