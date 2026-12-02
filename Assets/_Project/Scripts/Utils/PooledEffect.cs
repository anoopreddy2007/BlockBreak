using UnityEngine;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Automatically returns a pooled tracer or impact VFX object back to its SimpleObjectPool.
    /// </summary>
    public class PooledEffect : MonoBehaviour
    {
        [SerializeField] private float lifetime = 0.25f;

        private SimpleObjectPool _pool;
        private float _timer;
        private LineRenderer _lineRenderer;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        private void OnEnable()
        {
            _timer = lifetime;
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                ReturnToPool();
            }
        }

        public void SetPool(SimpleObjectPool pool)
        {
            _pool = pool;
        }

        /// <summary>
        /// Configures a LineRenderer tracer between muzzle and impact point.
        /// </summary>
        public void SetTracerPositions(Vector3 start, Vector3 end)
        {
            if (_lineRenderer != null)
            {
                _lineRenderer.positionCount = 2;
                _lineRenderer.SetPosition(0, start);
                _lineRenderer.SetPosition(1, end);
            }
        }

        private void ReturnToPool()
        {
            if (_pool != null)
            {
                _pool.Release(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
