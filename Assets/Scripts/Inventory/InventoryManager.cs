using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    static InventoryManager _instance;
    public static InventoryManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("InventoryManager");
                _instance = go.AddComponent<InventoryManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    public int maxSlots = 20;

    readonly List<ItemInstance>                _items    = new List<ItemInstance>();
    readonly Dictionary<ItemType, ItemInstance> _equipped = new Dictionary<ItemType, ItemInstance>();

    public event Action OnChanged;

    public IReadOnlyList<ItemInstance>                 Items    => _items;
    public IReadOnlyDictionary<ItemType, ItemInstance> Equipped => _equipped;

    void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool AddItem(ItemData data)
    {
        if (_items.Count >= maxSlots) return false;
        _items.Add(data.CreateInstance());
        OnChanged?.Invoke();
        return true;
    }

    public void RemoveItem(ItemInstance item) { _items.Remove(item); OnChanged?.Invoke(); }

    public void Equip(ItemInstance item)
    {
        if (_equipped.TryGetValue(item.data.itemType, out var current))
            _items.Add(current);
        _equipped[item.data.itemType] = item;
        _items.Remove(item);
        OnChanged?.Invoke();
    }

    public void Unequip(ItemType slot)
    {
        if (!_equipped.TryGetValue(slot, out var item)) return;
        _items.Add(item);
        _equipped.Remove(slot);
        OnChanged?.Invoke();
    }

    public void Clear()
    {
        _items.Clear();
        _equipped.Clear();
        OnChanged?.Invoke();
    }

    public void AddItemInstance(ItemInstance instance)
    {
        if (_items.Count >= maxSlots) return;
        _items.Add(instance);
        OnChanged?.Invoke();
    }

    public void EquipInstance(ItemType slot, ItemInstance instance)
    {
        _equipped[slot] = instance;
        OnChanged?.Invoke();
    }

    public int TotalAttack()  { int t = 0; foreach (var kv in _equipped) t += kv.Value.attackBonus;  return t; }
    public int TotalDefense() { int t = 0; foreach (var kv in _equipped) t += kv.Value.defenseBonus; return t; }
    public int TotalHealth()  { int t = 0; foreach (var kv in _equipped) t += kv.Value.healthBonus;  return t; }
    public int TotalStamina() { int t = 0; foreach (var kv in _equipped) t += kv.Value.staminaBonus; return t; }
    public int TotalSpeed()   { int t = 0; foreach (var kv in _equipped) t += kv.Value.speedBonus;   return t; }
}
