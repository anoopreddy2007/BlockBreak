using System.Collections;
using UnityEngine;
using Blockbreak.Core;

namespace Blockbreak.AI
{
    /// <summary>
    /// Week 1 shooting-range target dummy with hit flash and automatic respawn.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class TargetDummy : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private Color hitFlashColor = Color.red;
        [SerializeField] private float flashDuration = 0.08f;

        [Header("Respawn")]
        [SerializeField] private float respawnDelay = 2.0f;
        [SerializeField] private int scoreValue = 100;

        private Health _health;
        private Collider[] _colliders;
        private Color[] _originalColors;
        private MaterialPropertyBlock _propBlock;
        private Coroutine _flashRoutine;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private void Awake()
        {
            _health = GetComponent<Health>();
            _colliders = GetComponentsInChildren<Collider>();
            _propBlock = new MaterialPropertyBlock();

            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>();
            }

            _originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                Material mat = renderers[i].sharedMaterial;
                _originalColors[i] = mat != null && mat.HasProperty(BaseColorId)
                    ? mat.GetColor(BaseColorId)
                    : Color.white;
            }
        }

        private void OnEnable()
        {
            _health.OnDamaged += HandleDamaged;
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            _health.OnDamaged -= HandleDamaged;
            _health.OnDied -= HandleDied;
        }

        private void HandleDamaged(DamageInfo info)
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }
            _flashRoutine = StartCoroutine(FlashCoroutine());
        }

        private void HandleDied(DamageInfo killingBlow)
        {
            GameEvents.RaiseEnemyKilled("Target Dummy", killingBlow.IsHeadshot, scoreValue);
            StartCoroutine(RespawnCoroutine());
        }

        private IEnumerator FlashCoroutine()
        {
            SetColor(hitFlashColor);
            yield return new WaitForSeconds(flashDuration);
            RestoreOriginalColors();
            _flashRoutine = null;
        }

        private IEnumerator RespawnCoroutine()
        {
            SetActiveState(false);
            yield return new WaitForSeconds(respawnDelay);

            _health.ResetHealth();
            RestoreOriginalColors();
            SetActiveState(true);
        }

        private void SetActiveState(bool visible)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null) r.enabled = visible;
            }

            foreach (Collider c in _colliders)
            {
                if (c != null) c.enabled = visible;
            }
        }

        private void SetColor(Color color)
        {
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, color);
                _propBlock.SetColor(ColorId, color);
                r.SetPropertyBlock(_propBlock);
            }
        }

        private void RestoreOriginalColors()
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, _originalColors[i]);
                _propBlock.SetColor(ColorId, _originalColors[i]);
                renderers[i].SetPropertyBlock(_propBlock);
            }
        }
    }
}
