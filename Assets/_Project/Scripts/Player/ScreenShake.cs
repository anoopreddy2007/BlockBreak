using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.Player
{
    /// <summary>
    /// Trauma-based Perlin screen shake for weapon fire and incoming damage (PRD F9).
    /// Attach to a child holder above the Camera (below PlayerLook's cameraPivot).
    /// </summary>
    public class ScreenShake : MonoBehaviour
    {
        [SerializeField] private float maxAngleDegrees = 3.5f;
        [SerializeField] private float maxOffset = 0.08f;
        [SerializeField] private float frequency = 24f;
        [SerializeField] private float traumaDecay = 2.5f;
        [SerializeField] private float damageTrauma = 0.55f;

        private float _trauma;
        private float _seed;

        private void Awake()
        {
            _seed = Random.Range(0f, 100f);
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerDamaged += HandlePlayerDamaged;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerDamaged -= HandlePlayerDamaged;
        }

        private void Update()
        {
            if (_trauma <= 0f)
            {
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                return;
            }

            float shake = _trauma * _trauma;
            float t = Time.time * frequency;

            float offsetX = (Mathf.PerlinNoise(_seed, t) * 2f - 1f) * maxOffset * shake;
            float offsetY = (Mathf.PerlinNoise(_seed + 1f, t) * 2f - 1f) * maxOffset * shake;
            float rotZ = (Mathf.PerlinNoise(_seed + 2f, t) * 2f - 1f) * maxAngleDegrees * shake;

            transform.localPosition = new Vector3(offsetX, offsetY, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);

            _trauma = Mathf.Max(0f, _trauma - traumaDecay * Time.deltaTime);
        }

        public void AddTrauma(float amount)
        {
            _trauma = Mathf.Clamp01(_trauma + amount);
        }

        private void HandlePlayerDamaged(Vector3 origin)
        {
            AddTrauma(damageTrauma);
        }
    }
}
