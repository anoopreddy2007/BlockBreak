using System.Collections.Generic;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Player;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Tracks room checkpoints and supports respawning the player at the latest cleared room (PRD F6).
    /// </summary>
    public class CheckpointManager : MonoBehaviour
    {
        [SerializeField] private Transform initialSpawn;
        [SerializeField] private List<RoomController> rooms = new List<RoomController>();

        private Transform _currentCheckpoint;
        private CharacterController _playerController;
        private PlayerHealth _playerHealth;

        private void Awake()
        {
            _currentCheckpoint = initialSpawn != null ? initialSpawn : transform;
            _playerController = FindFirstObjectByType<CharacterController>();
            _playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        private void OnEnable()
        {
            GameEvents.OnRoomCleared += HandleRoomCleared;
        }

        private void OnDisable()
        {
            GameEvents.OnRoomCleared -= HandleRoomCleared;
        }

        public void SetCheckpoint(Transform checkpoint)
        {
            if (checkpoint != null)
            {
                _currentCheckpoint = checkpoint;
            }
        }

        public void RespawnAtLastCheckpoint()
        {
            if (_playerController == null)
            {
                _playerController = FindFirstObjectByType<CharacterController>();
            }
            if (_playerHealth == null)
            {
                _playerHealth = FindFirstObjectByType<PlayerHealth>();
            }

            if (_playerController != null && _currentCheckpoint != null)
            {
                _playerController.enabled = false;
                _playerController.transform.SetPositionAndRotation(_currentCheckpoint.position, _currentCheckpoint.rotation);
                _playerController.enabled = true;
            }

            _playerHealth?.ResetHealth();
            GameManager.Instance?.SetState(GameState.Playing);
        }

        private void HandleRoomCleared(int roomIndex, float clearTime)
        {
            RoomController cleared = rooms.Find(r => r != null && r.RoomIndex == roomIndex);
            if (cleared != null && cleared.CheckpointSpawn != null)
            {
                _currentCheckpoint = cleared.CheckpointSpawn;
            }
        }
    }
}
