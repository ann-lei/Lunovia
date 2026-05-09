using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 20f;
    public float attackRange    = 2.5f;
    public float leashRange     = 30f;

    [Header("Combat")]
    public int   attackDamage   = 50;
    public float attackCooldown = 1.5f;

    [Header("Patrol")]
    public float patrolRadius   = 12f;
    public float patrolWaitTime = 0.5f;

    [Header("Speed")]
    public float walkSpeed = 3f;
    public float runSpeed  = 6f;

    enum State { Patrol, Chase, Attack }

    State        _state = State.Patrol;
    NavMeshAgent _agent;
    Animator     _animator;
    Transform    _player;
    PlayerHealth _playerHealth;

    EnemyAudio _audio;
    float   _attackTimer;
    float   _patrolWaitTimer;
    Vector3 _spawnPosition;

    static readonly int HashIdle        = Animator.StringToHash("Idle");
    static readonly int HashWalkForward = Animator.StringToHash("WalkForward");
    static readonly int HashRunForward  = Animator.StringToHash("Run Forward");
    static readonly int HashAttack1     = Animator.StringToHash("Attack1");
    static readonly int HashAttack2     = Animator.StringToHash("Attack2");
    static readonly int HashAttack3     = Animator.StringToHash("Attack3");

    void Start()
    {
        _agent         = GetComponent<NavMeshAgent>();
        _animator      = GetComponentInChildren<Animator>();
        _audio         = GetComponent<EnemyAudio>();
        _spawnPosition = transform.position;

        if (PlayerHealth.Instance != null)
        {
            _playerHealth = PlayerHealth.Instance;
            _player       = _playerHealth.transform;
        }

        GoToRandomPoint();
    }

    void Update()
    {
        if (_playerHealth == null)
        {
            _playerHealth = PlayerHealth.Instance;
            if (_playerHealth != null) _player = _playerHealth.transform;
            return;
        }

        if (_playerHealth.IsDead) return;

        // Use OverlapSphere to detect player directly
        bool playerNearby = Physics.OverlapSphere(transform.position, detectionRange, Physics.AllLayers).Length > 1;

        float dist = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.z),
            new Vector2(_player.position.x,   _player.position.z));

        switch (_state)
        {
            case State.Patrol: Patrol(dist); break;
            case State.Chase:  Chase(dist);  break;
            case State.Attack: Attack(dist); break;
        }

        if (_animator != null)
        {
            bool moving   = _agent.velocity.magnitude > 0.1f;
            bool running  = moving && _state == State.Chase;
            bool walking  = moving && _state == State.Patrol;
            _animator.SetBool(HashIdle,        !moving);
            _animator.SetBool(HashWalkForward, walking);
            _animator.SetBool(HashRunForward,  running);
        }
    }

    void Patrol(float dist)
    {
        _agent.speed = walkSpeed;

        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
        {
            _patrolWaitTimer -= Time.deltaTime;
            if (_patrolWaitTimer <= 0f)
            {
                GoToRandomPoint();
                _patrolWaitTimer = patrolWaitTime;
            }
        }

        if (dist <= detectionRange)
        {
            _audio?.PlayGrowl();
            _state = State.Chase;
        }
    }

    void Chase(float dist)
    {
        float distFromSpawn = Vector3.Distance(transform.position, _spawnPosition);
        if (dist > leashRange || distFromSpawn > leashRange)
        {
            _agent.stoppingDistance = 0f;
            _agent.SetDestination(_spawnPosition);
            _state = State.Patrol;
            return;
        }

        _agent.speed = runSpeed;
        _agent.stoppingDistance = attackRange * 0.8f;
        _agent.SetDestination(_player.position);

        if (dist <= attackRange)
            _state = State.Attack;
    }

    void Attack(float dist)
    {
        _agent.SetDestination(transform.position);

        Vector3 dir = (_player.position - transform.position).normalized;
        dir.y = 0f;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);

        _attackTimer -= Time.deltaTime;
        if (_attackTimer <= 0f)
        {
            _attackTimer = attackCooldown;
            if (_animator != null)
            {
                int[] attacks = new int[] { HashAttack1, HashAttack2, HashAttack3 };
                _animator.SetTrigger(attacks[Random.Range(0, attacks.Length)]);
            }
            _playerHealth.TakeDamage(attackDamage);
        }

        if (dist > attackRange)
            _state = State.Chase;
    }

    void GoToRandomPoint()
    {
        Vector3 random = _spawnPosition + Random.insideUnitSphere * patrolRadius;
        random.y = transform.position.y;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(random, out hit, patrolRadius, NavMesh.AllAreas))
            _agent.SetDestination(hit.position);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
