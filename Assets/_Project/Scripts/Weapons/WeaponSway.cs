using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;
using Blockbreak.Player;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Adds subtle viewmodel mouse sway and walk/sprint bobbing (PRD F3).
    /// Attach to the WeaponHolder transform.
    /// </summary>
    public class WeaponSway : MonoBehaviour
    {
        [Header("Mouse Sway")]
        [SerializeField] private float swayAmount = 0.015f;
        [SerializeField] private float maxSway = 0.04f;
        [SerializeField] private float swaySmooth = 10f;

        [Header("Walk Bob")]
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private float bobFrequency = 10f;
        [SerializeField] private float bobAmplitude = 0.012f;

        private Vector3 _initialLocalPos;
        private float _bobTimer;

        private void Awake()
        {
            _initialLocalPos = transform.localPosition;
            if (playerMovement == null)
            {
                playerMovement = GetComponentInParent<PlayerMovement>();
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            Vector2 mouseDelta = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
            float swayX = Mathf.Clamp(-mouseDelta.x * swayAmount * 0.01f, -maxSway, maxSway);
            float swayY = Mathf.Clamp(-mouseDelta.y * swayAmount * 0.01f, -maxSway, maxSway);
            Vector3 swayOffset = new Vector3(swayX, swayY, 0f);

            Vector3 bobOffset = Vector3.zero;
            if (playerMovement != null && playerMovement.IsGrounded && !playerMovement.IsSliding && playerMovement.HorizontalSpeed > 1.5f)
            {
                _bobTimer += Time.deltaTime * bobFrequency;
                bobOffset.x = Mathf.Cos(_bobTimer * 0.5f) * bobAmplitude;
                bobOffset.y = Mathf.Sin(_bobTimer) * bobAmplitude;
            }
            else
            {
                _bobTimer = 0f;
            }

            Vector3 target = _initialLocalPos + swayOffset + bobOffset;
            transform.localPosition = Vector3.Lerp(transform.localPosition, target, 1f - Mathf.Exp(-swaySmooth * Time.deltaTime));
        }
    }
}
