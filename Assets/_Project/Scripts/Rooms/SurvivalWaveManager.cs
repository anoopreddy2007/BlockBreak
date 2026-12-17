using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Core;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Endless survival wave manager that scales bot counts each wave (PRD Stretch).
    /// </summary>
    public class SurvivalWaveManager : MonoBehaviour
    {
        [Header("Spawning")]
        [SerializeField] private BotController[] botPrefabs;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private int baseBotsPerWave = 4;
        [SerializeField] private int additionalBotsPerWave = 2;
        [SerializeField] private int maxSimultaneousBots = 15;
        [SerializeField] private float timeBetweenWaves = 3.0f;
        [SerializeField] private float spawnInterval = 0.35f;

        private readonly List<BotController> _activeBots = new List<BotController>();
        private int _currentWave;
        private bool _running;

        public int CurrentWave => _currentWave;
        public event Action<int> OnSurvivalWaveStarted;

        private void Start()
        {
            BeginSurvival();
        }

        public void BeginSurvival()
        {
            if (_running || botPrefabs == null || botPrefabs.Length == 0)
            {
                return;
            }

            _running = true;
            _currentWave = 0;
            StartCoroutine(SurvivalLoopCoroutine());
        }

        private IEnumerator SurvivalLoopCoroutine()
        {
            while (_running)
            {
                if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.GameOver)
                {
                    yield break;
                }

                _currentWave++;
                OnSurvivalWaveStarted?.Invoke(_currentWave);

                int totalToSpawn = baseBotsPerWave + (_currentWave - 1) * additionalBotsPerWave;
                for (int i = 0; i < totalToSpawn; i++)
                {
                    while (_activeBots.Count >= maxSimultaneousBots)
                    {
                        _activeBots.RemoveAll(b => b == null || b.CurrentState == BotState.Dead);
                        yield return null;
                    }

                    SpawnRandomBot();
                    yield return new WaitForSeconds(spawnInterval);
                }

                while (_activeBots.Count > 0)
                {
                    _activeBots.RemoveAll(b => b == null || b.CurrentState == BotState.Dead);
                    yield return null;
                }

                yield return new WaitForSeconds(timeBetweenWaves);
            }
        }

        private void SpawnRandomBot()
        {
            BotController prefab = botPrefabs[UnityEngine.Random.Range(0, botPrefabs.Length)];
            if (prefab == null) return;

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
