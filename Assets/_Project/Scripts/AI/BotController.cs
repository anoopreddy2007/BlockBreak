using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Blockbreak.Core;
using Blockbreak.Utils;

namespace Blockbreak.AI
{
    public enum BotState
    {
        Idle,
        Chase,
        Attack,
        Dead
    }

    /// <summary>
    /// NavMesh-driven bot state machine supporting Grunt, Rusher, and Sniper archetypes (PRD F4).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(Health))]
    public class BotController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private BotData data;
        [SerializeField] private LayerMask lineOfSightMask = ~0;
        [SerializeField] private LayerMask attackHitMask = ~0;

        [Header("References")]
        [SerializeField] private Transform eyePoint;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Renderer[] renderers;
        [SerializeField] private Color hitFlashColor = Color.white;

        private NavMeshAgent _agent;
        private Health _health;
        private Transform _playerTarget;
        private IDamageable _playerDamageable;
        private SimpleObjectPool _tracerPool;
        private MaterialPropertyBlock _propBlock;

        private BotState _state = BotState.Idle;
        private float _pathTimer;
        private float _attackTimer;
        private float _reactionTimer;
        private bool _hasReacted;
        private bool _isDashing;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public BotState CurrentState => _state;
        public event Action<BotController> OnBotDied;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<Health>();
            _propBlock = new MaterialPropertyBlock();

            if (eyePoint == null) eyePoint = transform;
            if (muzzlePoint == null) muzzlePoint = eyePoint;
            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>();
            }

            if (data != null)
            {
                _agent.speed = data.moveSpeed;
                _agent.stoppingDistance = data.stopDistance;
                if (data.tracerPrefab != null)
                {
                    _tracerPool = new SimpleObjectPool(data.tracerPrefab, defaultCapacity: 6, maxSize: 24);
                }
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

        private void Start()
        {
            FindPlayer();
        }

        private void Update()
        {
            if (_state == BotState.Dead || data == null)
            {
                return;
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_agent.isOnNavMesh) _agent.isStopped = true;
                return;
            }

            if (_playerTarget == null)
            {
                FindPlayer();
                if (_playerTarget == null) return;
            }

            _attackTimer -= Time.deltaTime;
            float distToPlayer = Vector3.Distance(transform.position, _playerTarget.position);
            bool hasLos = HasLineOfSight();

            UpdateStateTransitions(distToPlayer, hasLos);
            ExecuteState(distToPlayer, hasLos);
        }

        public void SetTarget(Transform target)
        {
            _playerTarget = target;
            _playerDamageable = target != null ? target.GetComponentInParent<IDamageable>() : null;
        }

        private void FindPlayer()
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                SetTarget(playerObj.transform);
            }
        }

        private void UpdateStateTransitions(float dist, bool hasLos)
        {
            if (dist > data.detectionRange && _state == BotState.Idle)
            {
                return;
            }

            if (hasLos && dist <= data.preferredAttackRange)
            {
                if (_state != BotState.Attack)
                {
                    _state = BotState.Attack;
                    _hasReacted = false;
                    _reactionTimer = data.reactionDelay;
                }
            }
            else
            {
                _state = BotState.Chase;
                _hasReacted = false;
            }
        }

        private void ExecuteState(float dist, bool hasLos)
        {
            switch (_state)
            {
                case BotState.Idle:
                    if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;

                case BotState.Chase:
                    if (!_isDashing)
                    {
                        MoveTowardPlayer();
                    }
                    break;

                case BotState.Attack:
                    FacePlayer();

                    if (data.archetype == BotArchetype.Sniper)
                    {
                        if (_agent.isOnNavMesh) _agent.isStopped = true;
                    }
                    else if (data.archetype == BotArchetype.Grunt)
                    {
                        if (dist > data.stopDistance)
                        {
                            MoveTowardPlayer();
                        }
                        else if (_agent.isOnNavMesh)
                        {
                            _agent.isStopped = true;
                        }
                    }
                    else if (data.archetype == BotArchetype.Rusher && !_isDashing)
                    {
                        MoveTowardPlayer();
                    }

                    if (!_hasReacted)
                    {
                        _reactionTimer -= Time.deltaTime;
                        if (_reactionTimer <= 0f)
                        {
                            _hasReacted = true;
                        }
                        return;
                    }

                    if (hasLos && _attackTimer <= 0f && !_isDashing)
                    {
                        PerformAttack(dist);
                    }
                    break;
            }
        }

        private void MoveTowardPlayer()
        {
            if (!_agent.isOnNavMesh)
            {
                return;
            }

            _agent.isStopped = false;
            _pathTimer -= Time.deltaTime;
            if (_pathTimer <= 0f)
            {
                _pathTimer = data.pathUpdateInterval;
                _agent.SetDestination(_playerTarget.position);
            }
        }

        private void FacePlayer()
        {
            Vector3 lookDir = _playerTarget.position - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 12f * Time.deltaTime);
            }
        }

        private bool HasLineOfSight()
        {
            Vector3 targetPos = _playerTarget.position + Vector3.up * 0.6f;
            Vector3 dir = targetPos - eyePoint.position;
            float dist = dir.magnitude;
            if (dist <= 0.01f) return true;

            if (Physics.Raycast(eyePoint.position, dir.normalized, out RaycastHit hit, dist, lineOfSightMask, QueryTriggerInteraction.Ignore))
            {
                return hit.transform.IsChildOf(_playerTarget) || hit.transform == _playerTarget;
            }

            return true;
        }

        private void PerformAttack(float dist)
        {
            _attackTimer = data.attackCooldown;

            if (data.archetype == BotArchetype.Rusher)
            {
                StartCoroutine(RusherDashCoroutine());
                return;
            }

            FireHitscanShot();
        }

        private void FireHitscanShot()
        {
            PlayClip(data.attackClip);

            Vector3 targetAim = _playerTarget.position + Vector3.up * 0.6f;
            Vector3 baseDir = (targetAim - muzzlePoint.position).normalized;
            Vector3 spreadDir = ApplySpread(baseDir, data.inaccuracyDegrees);
            Vector3 endPoint = muzzlePoint.position + spreadDir * data.projectileRange;

            if (Physics.Raycast(muzzlePoint.position, spreadDir, out RaycastHit hit, data.projectileRange, attackHitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null && damageable == _playerDamageable && !damageable.IsDead)
                {
                    damageable.TakeDamage(new DamageInfo
                    {
                        Amount = data.damage,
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

        private IEnumerator RusherDashCoroutine()
        {
            _isDashing = true;
            PlayClip(data.attackClip);

            float timer = data.dashDuration;
            bool dealtDamage = false;

            while (timer > 0f && _state != BotState.Dead && _playerTarget != null)
            {
                timer -= Time.deltaTime;
                Vector3 dir = (_playerTarget.position - transform.position);
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f && _agent.isOnNavMesh)
                {
                    _agent.Move(dir.normalized * (data.dashSpeed * Time.deltaTime));
                }

                if (!dealtDamage && Vector3.Distance(transform.position, _playerTarget.position) <= data.meleeRange)
                {
                    if (_playerDamageable != null && !_playerDamageable.IsDead)
                    {
                        _playerDamageable.TakeDamage(new DamageInfo
                        {
                            Amount = data.damage,
                            HitPoint = _playerTarget.position,
                            HitNormal = -dir.normalized,
                            Origin = transform.position,
                            Instigator = gameObject
                        });
                        dealtDamage = true;
                    }
                }

                yield return null;
            }

            _isDashing = false;
        }

        private static Vector3 ApplySpread(Vector3 forward, float spreadDegrees)
        {
            if (spreadDegrees <= 0.001f) return forward;
            Vector2 circle = UnityEngine.Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
            Quaternion rot = Quaternion.LookRotation(forward);
            return (forward + rot * new Vector3(circle.x, circle.y, 0f)).normalized;
        }

        private void HandleDamaged(DamageInfo info)
        {
            if (_state == BotState.Idle)
            {
                _state = BotState.Chase;
            }
            StartCoroutine(FlashCoroutine());
        }

        private void HandleDied(DamageInfo killingBlow)
        {
            _state = BotState.Dead;
            _isDashing = false;
            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.enabled = false;
            }

            PlayClip(data != null ? data.deathClip : null);

            string botName = data != null ? data.botName : name;
            int points = data != null ? data.scoreValue : 100;
            GameEvents.RaiseEnemyKilled(botName, killingBlow.IsHeadshot, points);
            OnBotDied?.Invoke(this);

            Destroy(gameObject, 0.25f);
        }

        private IEnumerator FlashCoroutine()
        {
            SetFlashColor(hitFlashColor);
            yield return new WaitForSeconds(0.07f);
            SetFlashColor(Color.white);
        }

        private void SetFlashColor(Color color)
        {
            foreach (Renderer r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorId, color);
                r.SetPropertyBlock(_propBlock);
            }
        }

        private void PlayClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
