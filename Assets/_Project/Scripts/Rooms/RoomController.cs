using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Controls a single room encounter: locks doors on entry, runs WaveSpawner, unlocks exit on clear,
    /// and records checkpoint/best room time (PRD F6, F11).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class RoomController : MonoBehaviour
    {
        [Header("Room Identity")]
        [SerializeField] private int roomIndex;
        [SerializeField] private bool isFinalRoom;
        [SerializeField] private Transform checkpointSpawn;

        [Header("Doors & Spawner")]
        [SerializeField] private RoomDoor[] doorsToLockDuringCombat;
        [SerializeField] private WaveSpawner waveSpawner;

        [Header("Debug")]
        [SerializeField] private bool enableDebugKeys = true;

        private bool _started;
        private bool _cleared;
        private float _roomTimer;
        private InputAction _killAllAction;
        private InputAction _skipRoomAction;

        public int RoomIndex => roomIndex;
        public bool IsCleared => _cleared;
        public Transform CheckpointSpawn => checkpointSpawn != null ? checkpointSpawn : transform;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            if (waveSpawner == null)
            {
                waveSpawner = GetComponentInChildren<WaveSpawner>();
            }

            _killAllAction = new InputAction("DebugKillAll", InputActionType.Button, "<Keyboard>/f2");
            _skipRoomAction = new InputAction("DebugSkipRoom", InputActionType.Button, "<Keyboard>/f3");
        }

        private void OnEnable()
        {
            if (waveSpawner != null)
            {
                waveSpawner.OnAllWavesCleared += HandleRoomCleared;
            }

            _killAllAction?.Enable();
            _skipRoomAction?.Enable();
        }

        private void OnDisable()
        {
            if (waveSpawner != null)
            {
                waveSpawner.OnAllWavesCleared -= HandleRoomCleared;
            }

            _killAllAction?.Disable();
            _skipRoomAction?.Disable();
        }

        private void Update()
        {
            if (!_started || _cleared)
            {
                return;
            }

            if (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing)
            {
                _roomTimer += Time.deltaTime;
            }

            if (enableDebugKeys)
            {
                if (_killAllAction != null && _killAllAction.WasPressedThisFrame())
                {
                    waveSpawner?.KillAllActiveBots();
                }

                if (_skipRoomAction != null && _skipRoomAction.WasPressedThisFrame())
                {
                    waveSpawner?.KillAllActiveBots();
                    HandleRoomCleared();
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_started || _cleared || !other.CompareTag("Player"))
            {
                return;
            }

            StartRoom();
        }

        public void StartRoom()
        {
            if (_started || _cleared)
            {
                return;
            }

            _started = true;
            _roomTimer = 0f;
            SetDoorsLocked(true);

            if (waveSpawner != null)
            {
                waveSpawner.BeginWaves();
            }
            else
            {
                HandleRoomCleared();
            }
        }

        private void HandleRoomCleared()
        {
            if (_cleared)
            {
                return;
            }

            _cleared = true;
            SetDoorsLocked(false);

            int currentScore = GameManager.Instance != null ? GameManager.Instance.ComputeTotalScore() : 0;
            SaveSystem.RecordRoomResult(roomIndex, _roomTimer, currentScore);
            GameEvents.RaiseRoomCleared(roomIndex, _roomTimer);

            if (isFinalRoom && GameManager.Instance != null)
            {
                SaveSystem.RecordOverallRun(_roomTimer, currentScore);
                GameManager.Instance.SetState(GameState.Victory);
            }
        }

        private void SetDoorsLocked(bool locked)
        {
            if (doorsToLockDuringCombat == null)
            {
                return;
            }

            foreach (RoomDoor door in doorsToLockDuringCombat)
            {
                if (door != null)
                {
                    door.SetLocked(locked);
                }
            }
        }
    }
}
