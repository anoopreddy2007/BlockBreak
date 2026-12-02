using UnityEngine;

namespace Blockbreak.Core
{
    /// <summary>
    /// Payload passed when any damageable entity takes damage.
    /// </summary>
    public struct DamageInfo
    {
        public float Amount;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public Vector3 Origin;
        public bool IsHeadshot;
        public GameObject Instigator;
    }

    /// <summary>
    /// Contract for anything that can receive hitscan or melee damage.
    /// </summary>
    public interface IDamageable
    {
        bool IsDead { get; }
        void TakeDamage(DamageInfo info);
    }
}
