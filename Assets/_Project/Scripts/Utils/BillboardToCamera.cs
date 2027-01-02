using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Keeps a world-space UI element or sprite facing the main camera.
    /// </summary>
    public class BillboardToCamera : MonoBehaviour
    {
        private Camera _mainCam;

        private void LateUpdate()
        {
            if (_mainCam == null) _mainCam = Camera.main;
            if (_mainCam != null)
            {
                transform.forward = _mainCam.transform.forward;
            }
        }
    }
}
