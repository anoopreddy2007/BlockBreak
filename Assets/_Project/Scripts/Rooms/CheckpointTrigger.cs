using UnityEngine;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Trigger volume that updates CheckpointManager when the player passes through.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private Transform checkpointPoint;
        private CheckpointManager _manager;
        private bool _activated;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            _manager = FindFirstObjectByType<CheckpointManager>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_activated || !other.CompareTag("Player")) return;

            _activated = true;
            _manager?.SetCheckpoint(checkpointPoint != null ? checkpointPoint : transform);
        }
    }
}
