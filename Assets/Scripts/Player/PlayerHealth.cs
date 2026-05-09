using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    private HealthSystemForDummies _healthSystem;
    private Animator _animator;
    private PlayerController _controller;

    static readonly int HashIsDead = Animator.StringToHash("IsDead");
    static readonly int HashHit    = Animator.StringToHash("Hit");

    [Header("Regen")]
    public float regenDelay    = 5f;
    public int   regenAmount   = 5;
    public float regenInterval = 1f;

    float _timeSinceHit  = 0f;
    float _regenTimer    = 0f;

    public bool IsDead => _healthSystem != null && !_healthSystem.IsAlive;
    public int currentHealth => _healthSystem != null ? (int)_healthSystem.CurrentHealth : 0;
    public int maxHealth     => _healthSystem != null ? (int)_healthSystem.MaximumHealth : 100;

    void Awake()
    {
        Instance = this;
        _healthSystem = GetComponent<HealthSystemForDummies>();
        _animator     = GetComponentInChildren<Animator>();
        _controller   = GetComponent<PlayerController>();

        if (_healthSystem == null)
            Debug.LogError("PlayerHealth: add HealthSystemForDummies component to the Player.");
        else
            _healthSystem.IsAlive = true;
    }

    void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnChanged += RefreshMaxHealth;
        PlayerLevel.OnLevelUp += _ => RefreshMaxHealth();
    }

    void RefreshMaxHealth()
    {
        if (_healthSystem == null) return;
        int equipBonus = InventoryManager.Instance != null ? InventoryManager.Instance.TotalHealth() : 0;
        int levelBonus = PlayerLevel.Instance != null ? PlayerLevel.Instance.LevelHealthBonus : 0;
        _healthSystem.MaximumHealth = 100 + equipBonus + levelBonus;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || _healthSystem == null) return;
        int defense = InventoryManager.Instance != null ? InventoryManager.Instance.TotalDefense() : 0;
        int reduced = Mathf.Max(1, amount - defense / 5);
        _healthSystem.AddToCurrentHealth(-reduced);
        _timeSinceHit = 0f;

        if (IsDead)
        {
            if (_animator != null) _animator.SetBool(HashIsDead, true);
            if (_controller != null) _controller.enabled = false;
        }
        else
        {
            if (_animator != null) _animator.SetTrigger(HashHit);
        }
    }

    public void Heal(int amount)
    {
        if (_healthSystem == null) return;
        _healthSystem.AddToCurrentHealth(amount);
    }

    public void Revive()
    {
        if (_healthSystem == null) return;
        _healthSystem.IsAlive = true;
        _healthSystem.AddToCurrentHealth(_healthSystem.MaximumHealth);
        if (_animator != null)
        {
            _animator.SetBool(HashIsDead, false);
            _animator.Rebind();
            _animator.Update(0f);
        }
        var controller = _controller ?? GetComponentInParent<PlayerController>();
        if (controller != null) controller.enabled = true;
    }

    public ItemData testItem;

    void Update()
    {
        if (!IsDead && _healthSystem != null && currentHealth < maxHealth)
        {
            _timeSinceHit += Time.deltaTime;
            if (_timeSinceHit >= regenDelay)
            {
                _regenTimer += Time.deltaTime;
                if (_regenTimer >= regenInterval)
                {
                    _healthSystem.AddToCurrentHealth(regenAmount);
                    _regenTimer = 0f;
                }
            }
        }

        if (UnityEngine.InputSystem.Keyboard.current.hKey.wasPressedThisFrame)
            TakeDamage(10);
        if (UnityEngine.InputSystem.Keyboard.current.tKey.wasPressedThisFrame && testItem != null)
            InventoryManager.Instance?.AddItem(testItem);
    }
}
