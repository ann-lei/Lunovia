using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack")]
    public float attackRange  = 2f;
    public float attackAngle  = 90f;
    public int   attackDamage = 20;
    public float attackCooldown = 0.6f;

    [Header("Audio")]
    public AudioClip swingClip;

    private Animator     _animator;
    private PlayerHealth _health;
    private AudioSource  _audio;
    private float        _nextAttackTime;

    static readonly int HashAttack = Animator.StringToHash("Attack");

    void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _health   = GetComponent<PlayerHealth>();
        _audio    = gameObject.AddComponent<AudioSource>();
        _audio.spatialBlend = 0f;
        _audio.volume       = 0.15f;
    }

    void Update()
    {
        if (_health != null && _health.IsDead) return;
        if (Time.time < _nextAttackTime) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
            && !EventSystem.current.IsPointerOverGameObject())
            PerformAttack();
    }

    void PerformAttack()
    {
        _nextAttackTime = Time.time + attackCooldown;

        if (swingClip != null) _audio.PlayOneShot(swingClip);
        if (_animator != null) _animator.SetTrigger(HashAttack);

        // Sphere overlap in front of the player
        Collider[] hits = Physics.OverlapSphere(
            transform.position + Vector3.up,
            attackRange);

        foreach (Collider col in hits)
        {
            if (col.gameObject == gameObject) continue;

            // Check it's roughly in front
            Vector3 dir = (col.transform.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dir) > attackAngle * 0.5f) continue;

            // Deal damage to anything with a Health component
            var enemyHealth = col.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
            {
                int equipBonus = InventoryManager.Instance != null ? InventoryManager.Instance.TotalAttack() : 0;
                int levelBonus = PlayerLevel.Instance != null ? PlayerLevel.Instance.LevelAttackBonus : 0;
                enemyHealth.TakeDamage(attackDamage + equipBonus + levelBonus);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, attackRange);
    }
}
