using UnityEngine;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Trigger barrier that locks a RoomDoor once the player passes through it.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class OneWayDoor : MonoBehaviour
    {
        [SerializeField] private RoomDoor targetDoor;
        private bool _locked;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (_locked || targetDoor == null || !other.CompareTag("Player")) return;

            _locked = true;
            targetDoor.SetLocked(true);
        }
    }
}
