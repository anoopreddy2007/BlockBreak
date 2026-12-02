using UnityEngine;
using UnityEngine.Pool;

namespace Blockbreak.Utils
{
    /// <summary>
    /// Lightweight wrapper around UnityEngine.Pool.ObjectPool for tracers, hit sparks, and decals.
    /// </summary>
    public class SimpleObjectPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly ObjectPool<GameObject> _pool;

        public SimpleObjectPool(GameObject prefab, Transform parent = null, int defaultCapacity = 16, int maxSize = 64)
        {
            _prefab = prefab;
            _parent = parent;
            _pool = new ObjectPool<GameObject>(
                CreateItem,
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            GameObject instance = _pool.Get();
            instance.transform.SetPositionAndRotation(position, rotation);
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (instance != null)
            {
                _pool.Release(instance);
            }
        }

        private GameObject CreateItem()
        {
            GameObject go = Object.Instantiate(_prefab, _parent);
            if (go.TryGetComponent<PooledEffect>(out var effect))
            {
                effect.SetPool(this);
            }
            return go;
        }

        private static void OnTakeFromPool(GameObject go)
        {
            go.SetActive(true);
        }

        private static void OnReturnedToPool(GameObject go)
        {
            go.SetActive(false);
        }

        private static void OnDestroyPoolObject(GameObject go)
        {
            Object.Destroy(go);
        }
    }
}
