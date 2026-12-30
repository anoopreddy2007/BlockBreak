using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Continuously rotates a GameObject around a local or world axis (useful for props and beacons).
    /// </summary>
    public class SimpleRotator : MonoBehaviour
    {
        [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 60f, 0f);
        [SerializeField] private Space space = Space.World;

        private void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, space);
        }
    }
}
