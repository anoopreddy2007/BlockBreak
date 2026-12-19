using System.Collections;
using UnityEngine;
using Blockbreak.Core;
using Blockbreak.Player;
using Blockbreak.Utils;

namespace Blockbreak.Weapons
{
    /// <summary>
    /// Single hitscan weapon implementation driven by WeaponData ScriptableObjects.
    /// Supports Auto/Semi fire, shotgun pellet spread, ADS/scoping, reload, recoil, and pooled VFX.
    /// </summary>
    public class Weapon : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private WeaponData data;
        [SerializeField] private LayerMask hitLayers = ~0;

        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private Transform viewmodelTransform;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private ParticleSystem muzzleFlash;

        [Header("Viewmodel Kick")]
        [SerializeField] private Vector3 kickbackOffset = new Vector3(0f, 0.01f, -0.06f);
        [SerializeField] private float viewmodelReturnSpeed = 16f;

        private PlayerLook _playerLook;
        private SimpleObjectPool _tracerPool;
        private SimpleObjectPool _sparkPool;
        private SimpleObjectPool _decalPool;
        private Coroutine _reloadRoutine;

        private int _currentMag;
        private int _reserveAmmo;
        private float _nextFireTime;
        private bool _isReloading;
        private bool _isAiming;
        private Vector3 _viewmodelRestPos;

        public WeaponData Data => data;
        public int CurrentMag => _currentMag;
        public int ReserveAmmo => _reserveAmmo;
        public bool IsReloading => _isReloading;
        public bool IsAiming => _isAiming;

        public float CurrentSpreadDegrees =>
            data == null ? 0f : (_isAiming ? data.scopedSpreadDegrees : data.hipfireSpreadDegrees);

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponentInParent<Camera>();
            }

            _playerLook = GetComponentInParent<PlayerLook>();

            if (viewmodelTransform == null)
            {
                viewmodelTransform = transform;
            }
            _viewmodelRestPos = viewmodelTransform.localPosition;

            if (data != null)
            {
                _currentMag = data.magazineSize;
                _reserveAmmo = data.startingReserveAmmo;
                InitializePools();
            }
        }

        private void OnEnable()
        {
            NotifyAmmo();
        }

        private void OnDisable()
        {
            if (_reloadRoutine != null)
            {
                StopCoroutine(_reloadRoutine);
                _reloadRoutine = null;
            }

            _isReloading = false;
            SetAiming(false);
        }

        private void Update()
        {
            if (viewmodelTransform != null)
            {
                viewmodelTransform.localPosition = Vector3.Lerp(
                    viewmodelTransform.localPosition,
                    _viewmodelRestPos,
                    1f - Mathf.Exp(-viewmodelReturnSpeed * Time.deltaTime));
            }
        }

        public void SetAiming(bool aiming)
        {
            bool canScope = aiming && data != null && data.supportsScope && !_isReloading;
            if (_isAiming == canScope)
            {
                return;
            }

            _isAiming = canScope;
            if (_playerLook != null)
            {
                _playerLook.SetScopedFov(_isAiming ? data.scopedFov : null);
            }
        }

        public void TryFire(bool triggerHeld, bool triggerPressedThisFrame)
        {
            if (data == null || _isReloading || Time.time < _nextFireTime)
            {
                return;
            }

            bool wantsFire = data.fireMode == FireMode.Auto ? triggerHeld : triggerPressedThisFrame;
            if (!wantsFire)
            {
                return;
            }

            if (_currentMag <= 0)
            {
                _nextFireTime = Time.time + 0.25f;
                PlayClip(data.dryFireClip);
                if (_reserveAmmo > 0)
                {
                    StartReload();
                }
                return;
            }

            FireShot();
        }

        public void StartReload()
        {
            if (data == null || _isReloading || _currentMag >= data.magazineSize || _reserveAmmo <= 0)
            {
                return;
            }

            _reloadRoutine = StartCoroutine(ReloadCoroutine());
        }

        public void AddAmmo(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _reserveAmmo += amount;
            NotifyAmmo();
        }

        private void FireShot()
        {
            _nextFireTime = Time.time + data.SecondsBetweenShots;
            _currentMag--;

            GameManager.Instance?.RegisterShotFired();

            if (muzzleFlash != null)
            {
                muzzleFlash.Play();
            }

            PlayClip(data.fireClip);
            ApplyKickAndRecoil();

            bool registeredHit = false;
            Vector3 rayOrigin = playerCamera != null ? playerCamera.transform.position : transform.position;
            Vector3 forward = playerCamera != null ? playerCamera.transform.forward : transform.forward;
            Vector3 tracerStart = muzzlePoint != null ? muzzlePoint.position : rayOrigin;

            for (int i = 0; i < data.pelletsPerShot; i++)
            {
                Vector3 dir = ApplySpread(forward, CurrentSpreadDegrees);
                Vector3 tracerEnd = rayOrigin + dir * data.range;

                if (Physics.Raycast(rayOrigin, dir, out RaycastHit hit, data.range, hitLayers, QueryTriggerInteraction.Ignore))
                {
                    tracerEnd = hit.point;
                    SpawnSpark(hit.point, hit.normal);

                    if (HandleHit(hit, rayOrigin))
                    {
                        registeredHit = true;
                    }
                    else
                    {
                        SpawnDecal(hit.point, hit.normal);
                    }
                }

                SpawnTracer(tracerStart, tracerEnd);
            }

            if (registeredHit)
            {
                GameManager.Instance?.RegisterShotHit();
            }

            NotifyAmmo();
        }

        private bool HandleHit(RaycastHit hit, Vector3 origin)
        {
            var info = new DamageInfo
            {
                Amount = data.damage,
                HitPoint = hit.point,
                HitNormal = hit.normal,
                Origin = origin,
                Instigator = gameObject
            };

            if (hit.collider.TryGetComponent<Hitbox>(out var hitbox))
            {
                if (hitbox.ApplyHit(info, data.headshotMultiplier))
                {
                    bool targetDead = hitbox.GetComponentInParent<Health>()?.IsDead ?? false;
                    GameEvents.RaiseHitConfirmed(hitbox.IsHeadshot, targetDead);
                    return true;
                }
                return false;
            }

            var damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null && !damageable.IsDead)
            {
                damageable.TakeDamage(info);
                GameEvents.RaiseHitConfirmed(false, damageable.IsDead);
                return true;
            }

            return false;
        }

        private void ApplyKickAndRecoil()
        {
            if (_playerLook != null)
            {
                float yaw = Random.Range(-data.recoilYawRandom, data.recoilYawRandom);
                _playerLook.AddRecoil(data.recoilPitch, yaw);
            }

            if (viewmodelTransform != null)
            {
                viewmodelTransform.localPosition = _viewmodelRestPos + kickbackOffset;
            }
        }

        private Vector3 ApplySpread(Vector3 forward, float spreadDegrees)
        {
            if (spreadDegrees <= 0.001f)
            {
                return forward;
            }

            Vector2 randomCircle = Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Vector3 right = playerCamera != null ? playerCamera.transform.right : transform.right;
            Vector3 up = playerCamera != null ? playerCamera.transform.up : transform.up;
            return (forward + right * randomCircle.x + up * randomCircle.y).normalized;
        }

        private IEnumerator ReloadCoroutine()
        {
            _isReloading = true;
            SetAiming(false);
            PlayClip(data.reloadClip);
            NotifyAmmo();

            yield return new WaitForSeconds(data.reloadTime);

            int needed = data.magazineSize - _currentMag;
            int toLoad = Mathf.Min(needed, _reserveAmmo);
            _currentMag += toLoad;
            _reserveAmmo -= toLoad;

            _isReloading = false;
            _reloadRoutine = null;
            NotifyAmmo();
        }

        private void InitializePools()
        {
            if (data.tracerPrefab != null)
            {
                _tracerPool = new SimpleObjectPool(data.tracerPrefab, defaultCapacity: 12, maxSize: 48);
            }

            if (data.hitSparkPrefab != null)
            {
                _sparkPool = new SimpleObjectPool(data.hitSparkPrefab, defaultCapacity: 12, maxSize: 48);
            }

            if (data.impactDecalPrefab != null)
            {
                _decalPool = new SimpleObjectPool(data.impactDecalPrefab, defaultCapacity: 16, maxSize: 64);
            }
        }

        private void SpawnTracer(Vector3 start, Vector3 end)
        {
            if (_tracerPool == null)
            {
                return;
            }

            GameObject tracerObj = _tracerPool.Get(start, Quaternion.identity);
            if (tracerObj.TryGetComponent<PooledEffect>(out var effect))
            {
                effect.SetTracerPositions(start, end);
            }
        }

        private void SpawnSpark(Vector3 point, Vector3 normal)
        {
            if (_sparkPool == null)
            {
                return;
            }

            _sparkPool.Get(point, Quaternion.LookRotation(normal));
        }

        private void SpawnDecal(Vector3 point, Vector3 normal)
        {
            if (_decalPool == null)
            {
                return;
            }

            _decalPool.Get(point + normal * 0.01f, Quaternion.LookRotation(-normal));
        }

        private void PlayClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        private void NotifyAmmo()
        {
            GameEvents.RaiseAmmoChanged(_currentMag, _reserveAmmo, _isReloading);
        }
    }
}
