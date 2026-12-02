using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Blockbreak.Core
{
    /// <summary>
    /// Coordinates overall game state, run scoring/timing, cursor lock, and pause flow.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Startup")]
        [SerializeField] private GameState initialState = GameState.Playing;

        [Header("Scoring")]
        [SerializeField] private int targetParTimeSeconds = 180;
        [SerializeField] private int speedBonusPerSecondRemaining = 10;
        [SerializeField] private int maxAccuracyBonus = 500;

        [Header("Debug")]
        [SerializeField] private bool enableDebugTools = true;

        private InputAction _pauseAction;
        private InputAction _godModeAction;
        private InputAction _restartAction;

        public GameState CurrentState { get; private set; }
        public float RunTimer { get; private set; }
        public int KillScore { get; private set; }
        public int Kills { get; private set; }
        public int Headshots { get; private set; }
        public int ShotsFired { get; private set; }
        public int ShotsHit { get; private set; }
        public bool GodModeEnabled { get; private set; }

        public float Accuracy01 => ShotsFired > 0 ? Mathf.Clamp01((float)ShotsHit / ShotsFired) : 0f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SetupInput();
        }

        private void OnEnable()
        {
            GameEvents.OnEnemyKilled += HandleEnemyKilled;
            GameEvents.OnPlayerDied += HandlePlayerDied;

            _pauseAction?.Enable();
            _godModeAction?.Enable();
            _restartAction?.Enable();
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyKilled -= HandleEnemyKilled;
            GameEvents.OnPlayerDied -= HandlePlayerDied;

            _pauseAction?.Disable();
            _godModeAction?.Disable();
            _restartAction?.Disable();
        }

        private void Start()
        {
            ResetRunStats();
            SetState(initialState);
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                RunTimer += Time.deltaTime;
            }

            if (_pauseAction != null && _pauseAction.WasPressedThisFrame())
            {
                TogglePause();
            }

            if (enableDebugTools)
            {
                HandleDebugInput();
            }
        }

        private void SetupInput()
        {
            _pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            _godModeAction = new InputAction("DebugGodMode", InputActionType.Button, "<Keyboard>/f1");
            _restartAction = new InputAction("DebugRestart", InputActionType.Button, "<Keyboard>/f5");
        }

        private void HandleDebugInput()
        {
            if (_godModeAction != null && _godModeAction.WasPressedThisFrame())
            {
                ToggleGodMode();
            }

            if (_restartAction != null && _restartAction.WasPressedThisFrame())
            {
                RestartScene();
            }
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;

            bool isPlaying = newState == GameState.Playing || newState == GameState.RoomCleared;
            Time.timeScale = newState == GameState.Paused ? 0f : 1f;
            Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isPlaying;

            GameEvents.RaiseGameStateChanged(newState);
        }

        public void TogglePause()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void RegisterShotFired()
        {
            ShotsFired++;
        }

        public void RegisterShotHit()
        {
            ShotsHit++;
        }

        public int ComputeTotalScore()
        {
            int secondsSaved = Mathf.Max(0, targetParTimeSeconds - Mathf.FloorToInt(RunTimer));
            int speedBonus = secondsSaved * speedBonusPerSecondRemaining;
            int accuracyBonus = Mathf.RoundToInt(Accuracy01 * maxAccuracyBonus);
            return KillScore + speedBonus + accuracyBonus;
        }

        public void ResetRunStats()
        {
            RunTimer = 0f;
            KillScore = 0;
            Kills = 0;
            Headshots = 0;
            ShotsFired = 0;
            ShotsHit = 0;
        }

        public void RestartScene()
        {
            Time.timeScale = 1f;
            GameEvents.ResetAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ToggleGodMode()
        {
            GodModeEnabled = !GodModeEnabled;
            var playerHealth = FindFirstObjectByType<Player.PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.IsInvulnerable = GodModeEnabled;
            }
            Debug.Log($"[Blockbreak] God Mode: {(GodModeEnabled ? "ON" : "OFF")}");
        }

        private void HandleEnemyKilled(string enemyName, bool isHeadshot, int points)
        {
            Kills++;
            if (isHeadshot)
            {
                Headshots++;
            }
            KillScore += points;
        }

        private void HandlePlayerDied()
        {
            SetState(GameState.GameOver);
        }
    }
}
