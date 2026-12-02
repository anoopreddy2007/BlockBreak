using System;
using UnityEngine;

namespace Blockbreak.Core
{
    /// <summary>
    /// High-level game states matching the PRD GameManager state machine.
    /// </summary>
    public enum GameState
    {
        Menu,
        Playing,
        Paused,
        RoomCleared,
        GameOver,
        Victory
    }

    /// <summary>
    /// Central static event bus for decoupling gameplay logic from UI, audio, and effects.
    /// Call <see cref="ResetAll"/> on scene load when domain reload is disabled.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<GameState> OnGameStateChanged;
        public static event Action<string, bool, int> OnEnemyKilled;
        public static event Action<int, float> OnRoomCleared;
        public static event Action OnPlayerDied;

        public static event Action<float, float> OnPlayerHealthChanged;
        public static event Action<Vector3> OnPlayerDamaged;

        public static event Action<int, int, bool> OnAmmoChanged;
        public static event Action<string, int> OnWeaponSwitched;
        public static event Action<bool, bool> OnHitConfirmed;

        public static void RaiseGameStateChanged(GameState newState) => OnGameStateChanged?.Invoke(newState);
        public static void RaiseEnemyKilled(string enemyName, bool isHeadshot, int points) => OnEnemyKilled?.Invoke(enemyName, isHeadshot, points);
        public static void RaiseRoomCleared(int roomIndex, float clearTimeSeconds) => OnRoomCleared?.Invoke(roomIndex, clearTimeSeconds);
        public static void RaisePlayerDied() => OnPlayerDied?.Invoke();

        public static void RaisePlayerHealthChanged(float current, float max) => OnPlayerHealthChanged?.Invoke(current, max);
        public static void RaisePlayerDamaged(Vector3 damageOrigin) => OnPlayerDamaged?.Invoke(damageOrigin);

        public static void RaiseAmmoChanged(int currentMag, int reserveAmmo, bool isReloading) => OnAmmoChanged?.Invoke(currentMag, reserveAmmo, isReloading);
        public static void RaiseWeaponSwitched(string weaponName, int slotIndex) => OnWeaponSwitched?.Invoke(weaponName, slotIndex);
        public static void RaiseHitConfirmed(bool isHeadshot, bool isKill) => OnHitConfirmed?.Invoke(isHeadshot, isKill);

        public static void ResetAll()
        {
            OnGameStateChanged = null;
            OnEnemyKilled = null;
            OnRoomCleared = null;
            OnPlayerDied = null;
            OnPlayerHealthChanged = null;
            OnPlayerDamaged = null;
            OnAmmoChanged = null;
            OnWeaponSwitched = null;
            OnHitConfirmed = null;
        }
    }
}
