using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Blockbreak.AI;
using Blockbreak.Core;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Local-only timed bot deathmatch mode with respawning bots (PRD Stretch).
    /// </summary>
    public class BotDeathmatchManager : MonoBehaviour
    {
        [Header("Match Rules")]
        [SerializeField] private float matchDurationSeconds = 120f;
        [SerializeField] private int targetKills = 20;
        [SerializeField] private int maxActiveBots = 8;
        [SerializeField] private float botRespawnDelay = 2.5f;

        [Header("Spawning")]
        [SerializeField] private BotController[] botPrefabs;
        [SerializeField] private Transform[] spawnPoints;

        private readonly List<BotController> _activeBots = new List<BotController>();
        private float _timeRemaining;
        private bool _matchActive;

        public float TimeRemaining => _timeRemaining;

        private void Start()
        {
            StartMatch();
        }

        private void OnEnable()
        {
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
        }

        private void Update()
        {
            if (!_matchActive)
            {
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            _timeRemaining -= Time.deltaTime;
            if (_timeRemaining <= 0f)
            {
                EndMatch(victory: true);
            }
        }

        public void StartMatch()
        {
            if (botPrefabs == null || botPrefabs.Length == 0)
            {
                return;
            }

            _timeRemaining = matchDurationSeconds;
            _matchActive = true;

            for (int i = 0; i < maxActiveBots; i++)
            {
                SpawnBot();
            }
        }

        private void HandleEnemyKilled(string enemyName, bool isHeadshot, int points)
        {
            if (!_matchActive)
            {
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.Kills >= targetKills)
            {
                EndMatch(victory: true);
                return;
            }

            StartCoroutine(RespawnBotAfterDelay());
        }

        private IEnumerator RespawnBotAfterDelay()
        {
            yield return new WaitForSeconds(botRespawnDelay);
            if (_matchActive && _activeBots.Count < maxActiveBots)
            {
                SpawnBot();
            }
        }

        private void SpawnBot()
        {
            BotController prefab = botPrefabs[Random.Range(0, botPrefabs.Length)];
            if (prefab == null) return;

            Transform point = (spawnPoints != null && spawnPoints.Length > 0)
                ? spawnPoints[Random.Range(0, spawnPoints.Length)]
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

        private void EndMatch(bool victory)
        {
            _matchActive = false;
            if (GameManager.Instance != null)
            {
                int score = GameManager.Instance.ComputeTotalScore();
                SaveSystem.RecordOverallRun(GameManager.Instance.RunTimer, score);
                GameManager.Instance.SetState(victory ? GameState.Victory : GameState.GameOver);
            }
        }
    }
}
