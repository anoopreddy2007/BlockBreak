using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Adds a smooth vertical sine-wave bobbing motion to props or beacons.
    /// </summary>
    public class FloatingBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.15f;
        [SerializeField] private float frequency = 2.0f;

        private Vector3 _startLocalPosition;

        private void Start()
        {
            _startLocalPosition = transform.localPosition;
        }

        private void Update()
        {
            float y = Mathf.Sin(Time.time * frequency) * amplitude;
            transform.localPosition = _startLocalPosition + Vector3.up * y;
        }
    }
}
