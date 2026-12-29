using UnityEngine;
using UnityEngine.InputSystem;
using Blockbreak.Core;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Re-locks the mouse cursor when clicking inside the game view during Playing state (helpful for WebGL).
    /// </summary>
    public class CursorLockGuard : MonoBehaviour
    {
        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}
