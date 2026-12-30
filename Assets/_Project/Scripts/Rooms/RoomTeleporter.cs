using UnityEngine;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Trigger volume that safely teleports a CharacterController player to a destination point.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class RoomTeleporter : MonoBehaviour
    {
        [SerializeField] private Transform destination;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (destination == null || !other.CompareTag("Player")) return;

            if (other.TryGetComponent<CharacterController>(out var controller))
            {
                controller.enabled = false;
                other.transform.SetPositionAndRotation(destination.position, destination.rotation);
                controller.enabled = true;
            }
            else
            {
                other.transform.SetPositionAndRotation(destination.position, destination.rotation);
            }
        }
    }
}
