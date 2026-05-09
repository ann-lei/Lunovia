using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class GoblinAI : MonoBehaviour
{
    public float detectionRange  = 12f;
    public float chaseRange      = 20f;
    public float attackRange     = 1.8f;
    public int   attackDamage    = 10;
    public float attackCooldown  = 1.5f;

    public float wanderRadius    = 8f;
    public float wanderInterval  = 3f;

    NavMeshAgent _agent;
    EnemyHealth  _health;
    Animator     _animator;
    Transform    _player;
    Vector3      _prevPos;
    float        _attackTimer;
    float        _wanderTimer;
    bool         _dead;

    static readonly int HashSpeed = Animator.StringToHash("Speed");

    void Start()
    {
        _agent    = GetComponent<NavMeshAgent>();
        _health   = GetComponent<EnemyHealth>();
        _animator = GetComponentInChildren<Animator>();

        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;

        _wanderTimer = Random.Range(0f, 1f);
        _health.OnDied += OnDied;
    }

    void OnDestroy()
    {
        if (_health != null) _health.OnDied -= OnDied;
    }

    void OnDied()
    {
        _dead = true;
        if (_agent != null) _agent.enabled = false;
    }

    void Update()
    {
        if (_dead || _player == null || _agent == null || !_agent.enabled) return;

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
                PlayerHealth.Instance?.TakeDamage(attackDamage);
            }
        }
        else if (dist <= detectionRange || (dist <= chaseRange && _agent.hasPath))
        {
            _agent.SetDestination(_player.position);
        }
        else
        {
            // Wander randomly when player is out of range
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
