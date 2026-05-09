using UnityEngine;
using System;

public class GoldSystem : MonoBehaviour
{
    public static GoldSystem Instance { get; private set; }

    public int gold { get; private set; }

    public event Action<int> OnGoldChanged;

    void Awake()
    {
        Instance = this;
    }

    public void AddGold(int amount)
    {
        gold += amount;
        OnGoldChanged?.Invoke(gold);
    }

    public void RemoveGold(int amount)
    {
        gold = Mathf.Max(0, gold - amount);
        OnGoldChanged?.Invoke(gold);
    }

    public void DeductDeathPenalty()
    {
        int penalty = Mathf.RoundToInt(gold * 0.2f);
        RemoveGold(penalty);
    }

    public void SetGold(int amount)
    {
        gold = Mathf.Max(0, amount);
        OnGoldChanged?.Invoke(gold);
    }
}
