using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Adds a subtle pulsing scale animation to jump pads, beacons, or objective markers.
    /// </summary>
    public class SimpleScalePulse : MonoBehaviour
    {
        [SerializeField] private float scaleAmplitude = 0.08f;
        [SerializeField] private float pulseSpeed = 3.0f;

        private Vector3 _baseScale;

        private void Start()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            float factor = 1f + Mathf.Sin(Time.time * pulseSpeed) * scaleAmplitude;
            transform.localScale = _baseScale * factor;
        }
    }
}
