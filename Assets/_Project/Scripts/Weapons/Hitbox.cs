using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Collider marker on bots and target dummies to distinguish body vs headshot hits.
    /// </summary>
    public class Hitbox : MonoBehaviour
    {
        [SerializeField] private Health targetHealth;
        [SerializeField] private bool isHeadshot;
        [SerializeField] private float zoneMultiplier = 1f;

        public bool IsHeadshot => isHeadshot;

        private void Awake()
        {
            if (targetHealth == null)
            {
                targetHealth = GetComponentInParent<Health>();
            }
        }

        public bool ApplyHit(DamageInfo info, float weaponHeadshotMultiplier)
        {
            if (targetHealth == null || targetHealth.IsDead)
            {
                return false;
            }

            info.IsHeadshot = isHeadshot;
            float multiplier = isHeadshot ? weaponHeadshotMultiplier * zoneMultiplier : zoneMultiplier;
            info.Amount *= multiplier;

            targetHealth.TakeDamage(info);
            return true;
        }
    }
}
