using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Player-specific health component bridging Health events to the global GameEvents bus.
    /// </summary>
    public class PlayerHealth : Health
    {
        protected override void Awake()
        {
            base.Awake();
            OnHealthChanged += HandleHealthChanged;
            OnDamaged += HandleDamaged;
            OnDied += HandleDied;
        }

        private void Start()
        {
            GameEvents.RaisePlayerHealthChanged(CurrentHealth, MaxHealth);
        }

        private void OnDestroy()
        {
            OnHealthChanged -= HandleHealthChanged;
            OnDamaged -= HandleDamaged;
            OnDied -= HandleDied;
        }

        private void HandleHealthChanged(float current, float max)
        {
            GameEvents.RaisePlayerHealthChanged(current, max);
        }

        private void HandleDamaged(DamageInfo info)
        {
            GameEvents.RaisePlayerDamaged(info.Origin);
        }

        private void HandleDied(DamageInfo killingBlow)
        {
            GameEvents.RaisePlayerDied();
        }
    }
}
