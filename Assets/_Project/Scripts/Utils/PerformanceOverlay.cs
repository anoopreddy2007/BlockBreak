using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Toggleable (F4) FPS and frame-time profiler overlay for weekly performance checks (PRD Section 6/7).
    /// </summary>
    public class PerformanceOverlay : MonoBehaviour
    {
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private float sampleInterval = 0.4f;
        [SerializeField] private bool startVisible = true;

        private InputAction _toggleAction;
        private float _timer;
        private int _frames;
        private bool _visible;

        private void Awake()
        {
            _visible = startVisible;
            _toggleAction = new InputAction("TogglePerfOverlay", InputActionType.Button, "<Keyboard>/f4");
            if (statsText != null) statsText.gameObject.SetActive(_visible);
        }

        private void OnEnable()
        {
            _toggleAction?.Enable();
        }

        private void OnDisable()
        {
            _toggleAction?.Disable();
        }

        private void Update()
        {
            if (_toggleAction != null && _toggleAction.WasPressedThisFrame())
            {
                _visible = !_visible;
                if (statsText != null) statsText.gameObject.SetActive(_visible);
            }

            if (!_visible || statsText == null)
            {
                return;
            }

            _frames++;
            _timer += Time.unscaledDeltaTime;
            if (_timer >= sampleInterval)
            {
                float fps = _frames / _timer;
                float ms = 1000f / Mathf.Max(1f, fps);
                statsText.text = $"{fps:0} FPS ({ms:0.0} ms)";
                _frames = 0;
                _timer = 0f;
            }
        }
    }
}
