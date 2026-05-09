using UnityEngine;
using UnityEngine.InputSystem;

public class MerchantNPC : MonoBehaviour
{
    public ShopData itemPool;
    public int      shopSlots      = 5;
    public float    refreshMinutes = 10f;
    public float    interactRadius = 3f;

    Transform    _player;
    bool         _nearby;
    ShopEntry[]  _currentStock;
    float        _refreshTimer;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;

        _refreshTimer = refreshMinutes * 60f;
        RollStock();
    }

    void Update()
    {
        if (_player == null) return;

        _refreshTimer -= Time.deltaTime;
        if (_refreshTimer <= 0f)
        {
            _refreshTimer = refreshMinutes * 60f;
            RollStock();
            if (ShopUI.Instance != null && ShopUI.Instance.IsOpen)
                ShopUI.Instance.Open(_currentStock, _refreshTimer);
        }

        if (ShopUI.Instance != null && ShopUI.Instance.IsOpen)
            ShopUI.Instance.UpdateRefreshTimer(_refreshTimer);

        bool inRange = Vector3.Distance(transform.position, _player.position) <= interactRadius;

        if (inRange && !_nearby)
        {
            _nearby = true;
            ShrineUI.Instance?.ShowPrompt("trade");
        }
        else if (!inRange && _nearby)
        {
            _nearby = false;
            if (ShopUI.Instance == null || !ShopUI.Instance.IsOpen)
                ShrineUI.Instance?.HidePrompt();
        }

        if (_nearby && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (ShopUI.Instance == null) return;

            if (ShopUI.Instance.IsOpen)
                ShopUI.Instance.Close();
            else if (DialogueUI.Instance == null || !DialogueUI.Instance.IsOpen)
                ShopUI.Instance.Open(_currentStock, _refreshTimer);
        }
    }

    static int TierWeight(ItemTier tier) => tier switch
    {
        ItemTier.Common    => 100,
        ItemTier.Uncommon  => 50,
        ItemTier.Rare      => 20,
        ItemTier.Epic      => 5,
        ItemTier.Legendary => 1,
        _                  => 100
    };

    void RollStock()
    {
        if (itemPool == null || itemPool.items.Length == 0) return;

        var pool  = itemPool.items;
        int count = Mathf.Min(shopSlots, pool.Length);

        // Build total weight
        float totalWeight = 0f;
        foreach (var e in pool)
            if (e.item != null) totalWeight += TierWeight(e.item.tier);

        var picked  = new System.Collections.Generic.List<int>();
        var usedIdx = new System.Collections.Generic.HashSet<int>();

        int attempts = 0;
        while (picked.Count < count && attempts < 10000)
        {
            attempts++;
            float roll = Random.Range(0f, totalWeight);
            float acc  = 0f;
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i].item == null) continue;
                acc += TierWeight(pool[i].item.tier);
                if (roll < acc)
                {
                    if (!usedIdx.Contains(i))
                    {
                        usedIdx.Add(i);
                        picked.Add(i);
                    }
                    break;
                }
            }
        }

        _currentStock = new ShopEntry[picked.Count];
        for (int i = 0; i < picked.Count; i++)
        {
            var entry  = pool[picked[i]];
            float factor = Random.Range(0.75f, 1.25f);
            int   rolled = Mathf.Max(5, Mathf.RoundToInt(entry.price * factor / 5f) * 5);
            _currentStock[i] = new ShopEntry { item = entry.item, price = rolled };
        }
    }
}
