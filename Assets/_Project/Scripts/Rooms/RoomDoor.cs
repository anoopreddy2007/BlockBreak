using UnityEngine;

namespace Blockbreak.Rooms
{
    /// <summary>
    /// Room barrier that locks during combat and opens/unlocks when the room is cleared (PRD F6).
    /// </summary>
    public class RoomDoor : MonoBehaviour
    {
        [SerializeField] private Collider blockingCollider;
        [SerializeField] private Renderer doorRenderer;
        [SerializeField] private Transform doorMesh;
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 4f, 0f);
        [SerializeField] private float slideSpeed = 6f;
        [SerializeField] private Color lockedColor = new Color(0.9f, 0.2f, 0.2f);
        [SerializeField] private Color unlockedColor = new Color(0.2f, 0.9f, 0.4f);

        private Vector3 _closedLocalPos;
        private bool _isLocked;
        private MaterialPropertyBlock _propBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public bool IsLocked => _isLocked;

        private void Awake()
        {
            if (blockingCollider == null) blockingCollider = GetComponent<Collider>();
            if (doorRenderer == null) doorRenderer = GetComponentInChildren<Renderer>();
            if (doorMesh == null) doorMesh = transform;

            _closedLocalPos = doorMesh.localPosition;
            _propBlock = new MaterialPropertyBlock();
            SetLocked(false);
        }

        private void Update()
        {
            if (doorMesh == null) return;

            Vector3 targetPos = _isLocked ? _closedLocalPos : _closedLocalPos + openOffset;
            doorMesh.localPosition = Vector3.Lerp(doorMesh.localPosition, targetPos, 1f - Mathf.Exp(-slideSpeed * Time.deltaTime));
        }

        public void SetLocked(bool locked)
        {
            _isLocked = locked;
            if (blockingCollider != null)
            {
                blockingCollider.enabled = locked;
            }

            if (doorRenderer != null)
            {
                doorRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, locked ? lockedColor : unlockedColor);
                doorRenderer.SetPropertyBlock(_propBlock);
            }
        }
    }
}
