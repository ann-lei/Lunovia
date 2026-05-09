using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class GoblinBossAI : MonoBehaviour
{
    public float detectionRange  = 20f;
    public float attackRange     = 4f;
    public float attackCooldown  = 2f;
    public float normalSpeed     = 3.5f;
    public float rageSpeed       = 6f;
    public float rageThreshold   = 0.3f;
    public float wanderRadius    = 10f;
    public float wanderInterval  = 4f;

    NavMeshAgent _agent;
    EnemyHealth  _health;
    Animator     _animator;
    Transform    _player;
    Vector3      _prevPos;
    bool         _dead;
    bool         _enraged;
    float        _wanderTimer;
    float        _attackTimer;

    static readonly int HashSpeed  = Animator.StringToHash("Speed");
    static readonly int HashDead   = Animator.StringToHash("Dead");
    static readonly int HashAttack = Animator.StringToHash("Attack");

    void Start()
    {
        _agent    = GetComponent<NavMeshAgent>();
        _health   = GetComponent<EnemyHealth>();
        _animator = GetComponentInChildren<Animator>();

        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;

        _agent.speed  = normalSpeed;
        _wanderTimer  = Random.Range(0f, 2f);
        _health.OnDied += OnDied;
    }

    void OnDestroy()
    {
        if (_health != null) _health.OnDied -= OnDied;
    }

    void OnDied()
    {
        _dead = true;
        _animator?.SetTrigger(HashDead);
        if (_agent != null) _agent.enabled = false;
    }

    void Update()
    {
        if (_dead || _player == null || _agent == null || !_agent.enabled) return;

        float healthPct = (float)_health.currentHealth / _health.maxHealth;
        if (!_enraged && healthPct <= rageThreshold)
        {
            _enraged = true;
            _agent.speed = rageSpeed;
            Debug.Log("[GoblinBoss] Enraged!");
        }

        float dist = Vector3.Distance(transform.position, _player.position);

        float rawSpeed = (transform.position - _prevPos).magnitude / Time.deltaTime;
        _prevPos = transform.position;
        float currentSpeed = _animator != null ? _animator.GetFloat(HashSpeed) : 0f;
        _animator?.SetFloat(HashSpeed, Mathf.Lerp(currentSpeed, rawSpeed, Time.deltaTime * 8f));

        if (dist <= attackRange)
        {
            _agent.ResetPath();
            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                _attackTimer = attackCooldown;
                _animator?.SetTrigger(HashAttack);
                PlayerHealth.Instance?.TakeDamage(25);
            }
        }
        else if (dist <= detectionRange || _agent.hasPath)
        {
            _agent.SetDestination(_player.position);
        }
        else
        {
            _wanderTimer -= Time.deltaTime;
            bool reachedDest = !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance;
            if (_wanderTimer <= 0f || reachedDest)
            {
                _wanderTimer = wanderInterval + Random.Range(0f, 2f);
                Vector3 randomOffset = new Vector3(
                    Random.Range(-wanderRadius, wanderRadius), 0f,
                    Random.Range(-wanderRadius, wanderRadius));
                Vector3 target = transform.position + randomOffset;
                if (NavMesh.SamplePosition(target, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
                    _agent.SetDestination(hit.position);
            }
        }
    }
}
