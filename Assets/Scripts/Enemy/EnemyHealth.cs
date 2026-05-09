using UnityEngine;
using System;

[Serializable]
public class LootEntry
{
    public ItemData item;
    public GameObject pickupPrefab;
    [Range(0f, 1f)]
    public float dropChance = 0.3f;
}

public class EnemyHealth : MonoBehaviour
{
    public static event Action<string> OnAnyEnemyDied;

    public int maxHealth = 50;

    public int currentHealth => _healthSystem != null
        ? (int)_healthSystem.CurrentHealth
        : _fallbackHealth;

    public event Action OnDied;

    HealthSystemForDummies _healthSystem;
    int _fallbackHealth;
    bool _dead;

    void Awake()
    {
        _healthSystem  = GetComponent<HealthSystemForDummies>();
        _fallbackHealth = maxHealth;

        if (_healthSystem != null)
        {
            _healthSystem.MaximumHealth = maxHealth;
            _healthSystem.CurrentHealth = maxHealth;
            _healthSystem.IsAlive       = true;
            _healthSystem.OnIsAliveChanged.AddListener(OnIsAliveChanged);
        }
    }

    public string     enemyName         = "Wolf";
    public int        xpReward          = 25;
    public GameObject damageNumberPrefab;
    public GameObject hitEffectPrefab;
    public GameObject goldPickupPrefab;
    public int        goldMin           = 5;
    public int        goldMax           = 15;
    public LootEntry[] lootTable;

    EnemyAudio _audio;

    void Start() { _audio = GetComponent<EnemyAudio>(); }

    public void TakeDamage(int amount)
    {
        if (_dead) return;

        if (_healthSystem != null)
            _healthSystem.AddToCurrentHealth(-amount);
        else
        {
            _fallbackHealth -= amount;
            if (_fallbackHealth <= 0) Die();
        }

        _audio?.PlayHit();

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);

        if (damageNumberPrefab != null)
        {
            Vector3 offset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), 0.8f, 0f);
            Vector3 pos    = transform.position + offset;
            Instantiate(damageNumberPrefab, pos, Quaternion.identity)
                .GetComponent<DamageNumber>()?.Init(amount);
        }

        if (!_dead && EnemyTargetUI.Instance != null && _healthSystem != null)
            EnemyTargetUI.Instance.SetTarget(_healthSystem, enemyName);
    }

    void OnIsAliveChanged(bool isAlive)
    {
        if (!isAlive) Die();
    }

    void Die()
    {
        if (_dead) return;
        _dead = true;
        _audio?.PlayDeath();
        OnDied?.Invoke();
        OnAnyEnemyDied?.Invoke(enemyName);
        PlayerLevel.Instance?.AddXP(xpReward);
        if (EnemyTargetUI.Instance != null)
            EnemyTargetUI.Instance.Hide();

        if (goldPickupPrefab != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
            var pickup = Instantiate(goldPickupPrefab, spawnPos, Quaternion.identity);
            pickup.GetComponent<GoldPickup>().goldAmount = UnityEngine.Random.Range(goldMin, goldMax + 1);
        }

        if (lootTable != null)
        {
            foreach (var entry in lootTable)
            {
                if (entry.item == null || entry.pickupPrefab == null) continue;
                if (UnityEngine.Random.value <= entry.dropChance)
                {
                    Vector3 pos = transform.position + Vector3.up * 0.5f +
                                  new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), 0f,
                                              UnityEngine.Random.Range(-0.5f, 0.5f));
                    var pickup = Instantiate(entry.pickupPrefab, pos, entry.pickupPrefab.transform.rotation)
                        .GetComponent<ItemPickup>();
                    if (pickup != null) pickup.item = entry.item;
                }
            }
        }

        Destroy(gameObject, 0.5f);
    }
}
