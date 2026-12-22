using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Trigger volume for arena pitfalls or lava floors that either damages or respawns at checkpoint.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HazardZone : MonoBehaviour
    {
        [SerializeField] private bool respawnAtCheckpoint = true;
        [SerializeField] private float damagePerSecond = 35f;
        [SerializeField] private float fallDamage = 20f;

        private CheckpointManager _checkpointManager;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            _checkpointManager = FindFirstObjectByType<CheckpointManager>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!respawnAtCheckpoint || !other.CompareTag("Player")) return;

            if (other.TryGetComponent<IDamageable>(out var damageable) && !damageable.IsDead && fallDamage > 0f)
            {
                damageable.TakeDamage(new DamageInfo
                {
                    Amount = fallDamage,
                    HitPoint = other.transform.position,
                    HitNormal = Vector3.up,
                    Origin = transform.position,
                    Instigator = gameObject
                });
            }

            if (other.TryGetComponent<IDamageable>(out var check) && !check.IsDead)
            {
                _checkpointManager?.RespawnAtLastCheckpoint();
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (respawnAtCheckpoint || !other.CompareTag("Player")) return;

            if (other.TryGetComponent<IDamageable>(out var damageable) && !damageable.IsDead)
            {
                damageable.TakeDamage(new DamageInfo
                {
                    Amount = damagePerSecond * Time.deltaTime,
                    HitPoint = other.transform.position,
                    HitNormal = Vector3.up,
                    Origin = transform.position,
                    Instigator = gameObject
                });
            }
        }
    }
}
