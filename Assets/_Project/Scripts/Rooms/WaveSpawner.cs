using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Core;

namespace Blockbreak.Rooms
{
    [Serializable]
    public struct WaveEntry
    {
        public BotController botPrefab;
        [Min(1)] public int count;
    }

    [Serializable]
    public class WaveDefinition
    {
        public string waveName = "Wave";
        public float delayBeforeWave = 0.75f;
        public float spawnInterval = 0.25f;
        public WaveEntry[] entries;
    }

    /// <summary>
    /// Spawns sequential waves of bots inside a room and signals when all waves are cleared (PRD F6).
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private WaveDefinition[] waves;

        private readonly List<BotController> _activeBots = new List<BotController>();
        private Coroutine _spawnRoutine;
        private int _currentWaveIndex;
        private bool _isRunning;

        public int CurrentWaveNumber => _currentWaveIndex + 1;
        public int TotalWaves => waves != null ? waves.Length : 0;
        public int AliveBotCount => _activeBots.Count;

        public event Action<int, int> OnWaveStarted;
        public event Action OnAllWavesCleared;

        public void BeginWaves()
        {
            if (_isRunning || waves == null || waves.Length == 0)
            {
                if (waves == null || waves.Length == 0)
                {
                    OnAllWavesCleared?.Invoke();
                }
                return;
            }

            _isRunning = true;
            _spawnRoutine = StartCoroutine(RunWavesCoroutine());
        }

        /// <summary>
        /// Debug helper to clear all active bots in the current wave.
        /// </summary>
        public void KillAllActiveBots()
        {
            for (int i = _activeBots.Count - 1; i >= 0; i--)
            {
                BotController bot = _activeBots[i];
                if (bot != null && bot.TryGetComponent<Health>(out var health) && !health.IsDead)
                {
                    health.TakeDamage(new DamageInfo { Amount = 99999f, Origin = transform.position });
                }
            }
        }

        private IEnumerator RunWavesCoroutine()
        {
            for (_currentWaveIndex = 0; _currentWaveIndex < waves.Length; _currentWaveIndex++)
            {
                WaveDefinition wave = waves[_currentWaveIndex];
                if (wave.delayBeforeWave > 0f)
                {
                    yield return new WaitForSeconds(wave.delayBeforeWave);
                }

                OnWaveStarted?.Invoke(_currentWaveIndex + 1, waves.Length);

                if (wave.entries != null)
                {
                    foreach (WaveEntry entry in wave.entries)
                    {
                        if (entry.botPrefab == null) continue;

                        for (int i = 0; i < entry.count; i++)
                        {
                            SpawnBot(entry.botPrefab);
                            if (wave.spawnInterval > 0f)
                            {
                                yield return new WaitForSeconds(wave.spawnInterval);
                            }
                        }
                    }
                }

                while (_activeBots.Count > 0)
                {
                    _activeBots.RemoveAll(b => b == null || b.CurrentState == BotState.Dead);
                    yield return null;
                }
            }

            _isRunning = false;
            _spawnRoutine = null;
            OnAllWavesCleared?.Invoke();
        }

        private void SpawnBot(BotController prefab)
        {
            Transform point = (spawnPoints != null && spawnPoints.Length > 0)
                ? spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)]
                : transform;

            BotController bot = Instantiate(prefab, point.position, point.rotation);
            bot.OnBotDied += HandleBotDied;
            _activeBots.Add(bot);
        }

        private void HandleBotDied(BotController bot)
        {
            if (bot != null)
            {
                bot.OnBotDied -= HandleBotDied;
                _activeBots.Remove(bot);
            }
        }
    }
}
