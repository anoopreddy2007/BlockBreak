using TMPro;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.UI
{
    /// <summary>
    /// Displays the player's current room progress (e.g., ROOM 1 / 4 or BOSS ROOM).
    /// </summary>
    public class RoomProgressUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text roomText;
        [SerializeField] private int totalRooms = 4;

        private void OnEnable()
        {
            GameEvents.OnRoomCleared += HandleRoomCleared;
        }

        private void OnDisable()
        {
            GameEvents.OnRoomCleared -= HandleRoomCleared;
        }

        private void Start()
        {
            SetRoomDisplay(0);
        }

        private void HandleRoomCleared(int clearedRoomIndex, float clearTime)
        {
            int nextIndex = Mathf.Min(clearedRoomIndex + 1, totalRooms - 1);
            SetRoomDisplay(nextIndex);
        }

        public void SetRoomDisplay(int roomIndex)
        {
            if (roomText == null) return;

            bool isBoss = roomIndex >= totalRooms - 1;
            roomText.text = isBoss ? "BOSS ROOM" : $"ROOM {roomIndex + 1} / {totalRooms}";
        }
    }
}
