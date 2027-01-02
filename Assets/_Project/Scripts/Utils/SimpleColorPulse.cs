using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Smoothly pulses a renderer's _BaseColor between two colors using MaterialPropertyBlock.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class SimpleColorPulse : MonoBehaviour
    {
        [SerializeField] private Color colorA = Color.cyan;
        [SerializeField] private Color colorB = Color.white;
        [SerializeField] private float pulseSpeed = 2.5f;

        private Renderer _renderer;
        private MaterialPropertyBlock _propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _propBlock = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float t = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed);
            _renderer.GetPropertyBlock(_propBlock);
            _propBlock.SetColor(BaseColorId, Color.Lerp(colorA, colorB, t));
            _renderer.SetPropertyBlock(_propBlock);
        }
    }
}
