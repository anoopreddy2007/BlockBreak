using System.Collections.Generic;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Player;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Throwable frag grenade with fuse timer and radial damage falloff (PRD Stretch).
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class FragGrenade : MonoBehaviour
    {
        [SerializeField] private float fuseSeconds = 2.0f;
        [SerializeField] private float explosionRadius = 6.5f;
        [SerializeField] private float maxDamage = 95f;
        [SerializeField] private LayerMask damageMask = ~0;
        [SerializeField] private GameObject explosionVfxPrefab;
        [SerializeField] private AudioClip explosionClip;
        [SerializeField] private float screenShakeTrauma = 0.65f;

        private bool _exploded;

        private void Start()
        {
            Invoke(nameof(Explode), fuseSeconds);
        }

        private void Explode()
        {
            if (_exploded)
            {
                return;
            }
            _exploded = true;

            if (explosionVfxPrefab != null)
            {
                Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
            }

            if (explosionClip != null)
            {
                AudioManager.Instance?.PlaySfx(explosionClip);
            }

            ScreenShake shake = FindFirstObjectByType<ScreenShake>();
            shake?.AddTrauma(screenShakeTrauma);

            Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, damageMask, QueryTriggerInteraction.Ignore);
            var damagedTargets = new HashSet<IDamageable>();

            foreach (Collider col in hits)
            {
                IDamageable damageable = col.GetComponentInParent<IDamageable>();
                if (damageable == null || damageable.IsDead || !damagedTargets.Add(damageable))
                {
                    continue;
                }

                float dist = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
                float falloff = 1f - Mathf.Clamp01(dist / explosionRadius);
                float finalDamage = maxDamage * falloff;

                if (finalDamage > 1f)
                {
                    damageable.TakeDamage(new DamageInfo
                    {
                        Amount = finalDamage,
                        HitPoint = col.ClosestPoint(transform.position),
                        HitNormal = (col.transform.position - transform.position).normalized,
                        Origin = transform.position,
                        Instigator = gameObject
                    });
                }
            }

            Destroy(gameObject);
        }
    }
}
