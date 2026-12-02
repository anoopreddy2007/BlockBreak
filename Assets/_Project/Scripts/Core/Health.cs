using System;
using UnityEngine;

namespace Blockbreak.Core
{
    /// <summary>
    /// Reusable health component for players, bots, and test target dummies.
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private bool invulnerable;

        private float _currentHealth;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => _currentHealth;
        public bool IsDead { get; private set; }
        public bool IsInvulnerable
        {
            get => invulnerable;
            set => invulnerable = value;
        }

        public event Action<float, float> OnHealthChanged;
        public event Action<DamageInfo> OnDamaged;
        public event Action<DamageInfo> OnDied;

        protected virtual void Awake()
        {
            ResetHealth();
        }

        /// <summary>
        /// Restores health to full and clears dead state.
        /// </summary>
        public virtual void ResetHealth()
        {
            IsDead = false;
            _currentHealth = maxHealth;
            NotifyHealthChanged();
        }

        public virtual void TakeDamage(DamageInfo info)
        {
            if (IsDead || invulnerable || info.Amount <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);
            OnDamaged?.Invoke(info);
            NotifyHealthChanged();

            if (_currentHealth <= 0f)
            {
                Die(info);
            }
        }

        public virtual void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);
            NotifyHealthChanged();
        }

        protected virtual void Die(DamageInfo killingBlow)
        {
            if (IsDead)
            {
                return;
            }

            IsDead = true;
            OnDied?.Invoke(killingBlow);
        }

        protected void NotifyHealthChanged()
        {
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }
    }
}
