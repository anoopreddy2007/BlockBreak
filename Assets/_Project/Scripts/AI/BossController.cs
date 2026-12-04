using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Blockbreak.Core;
using Blockbreak.Utils;

namespace Blockbreak.AI
{
    /// <summary>
    /// Three-phase Boss AI for the final Boss Room (PRD Stretch / Week 5).
    /// Phase 1: Ranged burst. Phase 2: Minion summon + faster bursts. Phase 3: Enraged dash + spread volley.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(Health))]
    public class BossController : MonoBehaviour
    {
        public static event Action<string, float, float, int> OnBossHealthChanged;
        public static event Action OnBossDefeated;

        [Header("Identity & Rewards")]
        [SerializeField] private string bossName = "WARDEN CORE";
        [SerializeField] private int scoreValue = 1000;

        [Header("Navigation")]
        [SerializeField] private float baseMoveSpeed = 4.5f;
        [SerializeField] private float enragedMoveSpeed = 7.5f;
        [SerializeField] private float preferredRange = 14f;
        [SerializeField] private float pathUpdateInterval = 0.25f;

        [Header("Ranged Attacks")]
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private LayerMask attackHitMask = ~0;
        [SerializeField] private float shotDamage = 14f;
        [SerializeField] private float shotRange = 70f;
        [SerializeField] private float spreadDegrees = 3.5f;
        [SerializeField] private float phase1Cooldown = 1.6f;
        [SerializeField] private float phase2Cooldown = 1.1f;
        [SerializeField] private float phase3Cooldown = 0.75f;
        [SerializeField] private GameObject tracerPrefab;

        [Header("Phase 2 Minions")]
        [SerializeField] private BotController[] minionPrefabs;
        [SerializeField] private Transform[] minionSpawnPoints;

        [Header("Phase 3 Enraged Dash")]
        [SerializeField] private float dashCooldown = 4.5f;
        [SerializeField] private float dashSpeed = 18f;
        [SerializeField] private float dashDuration = 0.4f;
        [SerializeField] private float dashDamage = 25f;

        [Header("Events")]
        [SerializeField] private UnityEvent onDefeatedUnityEvent;

        private NavMeshAgent _agent;
        private Health _health;
        private Transform _playerTarget;
        private IDamageable _playerDamageable;
        private SimpleObjectPool _tracerPool;

        private int _currentPhase = 1;
        private bool _spawnedPhase2Minions;
        private float _pathTimer;
        private float _attackTimer;
        private float _dashTimer;
        private bool _isDashing;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<Health>();
            if (muzzlePoint == null) muzzlePoint = transform;

            _agent.speed = baseMoveSpeed;
            if (tracerPrefab != null)
            {
                _tracerPool = new SimpleObjectPool(tracerPrefab, defaultCapacity: 8, maxSize: 32);
            }
        }

        private void OnEnable()
        {
            _health.OnHealthChanged += HandleHealthChanged;
            _health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            _health.OnHealthChanged -= HandleHealthChanged;
            _health.OnDied -= HandleDied;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerTarget = player.transform;
                _playerDamageable = player.GetComponent<IDamageable>();
            }

            OnBossHealthChanged?.Invoke(bossName, _health.CurrentHealth, _health.MaxHealth, _currentPhase);
        }

        private void Update()
        {
            if (_health.IsDead || _playerTarget == null)
            {
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }

            FacePlayer();
            UpdateMovement();

            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f && !_isDashing)
            {
                StartCoroutine(FireBurstCoroutine(_currentPhase >= 2 ? 4 : 3));
                _attackTimer = _currentPhase == 1 ? phase1Cooldown : (_currentPhase == 2 ? phase2Cooldown : phase3Cooldown);
            }

            if (_currentPhase == 3 && !_isDashing)
            {
                _dashTimer -= Time.deltaTime;
                if (_dashTimer <= 0f)
                {
                    _dashTimer = dashCooldown;
                    StartCoroutine(DashCoroutine());
                }
            }
        }

        private void UpdateMovement()
        {
            if (!_agent.isOnNavMesh || _isDashing) return;

            float dist = Vector3.Distance(transform.position, _playerTarget.position);
            if (dist <= preferredRange * 0.7f)
            {
                _agent.isStopped = true;
                return;
            }

            _agent.isStopped = false;
            _pathTimer -= Time.deltaTime;
            if (_pathTimer <= 0f)
            {
                _pathTimer = pathUpdateInterval;
                _agent.SetDestination(_playerTarget.position);
            }
        }

        private void FacePlayer()
        {
            Vector3 dir = _playerTarget.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), 10f * Time.deltaTime);
            }
        }

        private IEnumerator FireBurstCoroutine(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (_health.IsDead || _playerTarget == null) yield break;
                FireSingleShot();
                yield return new WaitForSeconds(0.11f);
            }
        }

        private void FireSingleShot()
        {
            Vector3 aimPoint = _playerTarget.position + Vector3.up * 0.6f;
            Vector3 forward = (aimPoint - muzzlePoint.position).normalized;
            Vector2 jitter = UnityEngine.Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Vector3 dir = (forward + Quaternion.LookRotation(forward) * new Vector3(jitter.x, jitter.y, 0f)).normalized;
            Vector3 endPoint = muzzlePoint.position + dir * shotRange;

            if (Physics.Raycast(muzzlePoint.position, dir, out RaycastHit hit, shotRange, attackHitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null && damageable == _playerDamageable && !damageable.IsDead)
                {
                    damageable.TakeDamage(new DamageInfo
                    {
                        Amount = shotDamage,
                        HitPoint = hit.point,
                        HitNormal = hit.normal,
                        Origin = muzzlePoint.position,
                        Instigator = gameObject
                    });
                }
            }

            if (_tracerPool != null)
            {
                GameObject tracer = _tracerPool.Get(muzzlePoint.position, Quaternion.identity);
                if (tracer.TryGetComponent<PooledEffect>(out var effect))
                {
                    effect.SetTracerPositions(muzzlePoint.position, endPoint);
                }
            }
        }

        private IEnumerator DashCoroutine()
        {
            _isDashing = true;
            float timer = dashDuration;
            bool hitPlayer = false;

            while (timer > 0f && !_health.IsDead && _playerTarget != null)
            {
                timer -= Time.deltaTime;
                Vector3 dir = _playerTarget.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f && _agent.isOnNavMesh)
                {
                    _agent.Move(dir.normalized * (dashSpeed * Time.deltaTime));
                }

                if (!hitPlayer && Vector3.Distance(transform.position, _playerTarget.position) <= 2.5f)
                {
                    if (_playerDamageable != null && !_playerDamageable.IsDead)
                    {
                        _playerDamageable.TakeDamage(new DamageInfo
                        {
                            Amount = dashDamage,
                            HitPoint = _playerTarget.position,
                            HitNormal = -dir.normalized,
                            Origin = transform.position,
                            Instigator = gameObject
                        });
                        hitPlayer = true;
                    }
                }

                yield return null;
            }

            _isDashing = false;
        }

        private void HandleHealthChanged(float current, float max)
        {
            float ratio = max > 0f ? current / max : 0f;
            int nextPhase = ratio > 0.66f ? 1 : (ratio > 0.33f ? 2 : 3);

            if (nextPhase != _currentPhase)
            {
                _currentPhase = nextPhase;
                if (_currentPhase == 2 && !_spawnedPhase2Minions)
                {
                    _spawnedPhase2Minions = true;
                    SpawnMinions();
                }
                else if (_currentPhase == 3)
                {
                    _agent.speed = enragedMoveSpeed;
                    _dashTimer = 1f;
                }
            }

            OnBossHealthChanged?.Invoke(bossName, current, max, _currentPhase);
        }

        private void SpawnMinions()
        {
            if (minionPrefabs == null || minionPrefabs.Length == 0) return;

            int count = minionSpawnPoints != null && minionSpawnPoints.Length > 0 ? minionSpawnPoints.Length : 2;
            for (int i = 0; i < count; i++)
            {
                BotController prefab = minionPrefabs[i % minionPrefabs.Length];
                if (prefab == null) continue;

                Transform sp = (minionSpawnPoints != null && minionSpawnPoints.Length > 0)
                    ? minionSpawnPoints[i % minionSpawnPoints.Length]
                    : transform;

                Instantiate(prefab, sp.position, sp.rotation);
            }
        }

        private void HandleDied(DamageInfo killingBlow)
        {
            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.enabled = false;
            }

            GameEvents.RaiseEnemyKilled(bossName, killingBlow.IsHeadshot, scoreValue);
            OnBossDefeated?.Invoke();
            onDefeatedUnityEvent?.Invoke();

            Destroy(gameObject, 0.35f);
        }
    }
}
