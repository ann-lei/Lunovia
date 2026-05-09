using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public static PlayerLevel Instance { get; private set; }

    public int Level    { get; private set; } = 1;
    public int XP       { get; private set; } = 0;
    public int MaxLevel = 20;

    public static event System.Action<int> OnLevelUp;

    void Awake() { Instance = this; }

    // Cumulative XP needed to reach a given level
    public int XpToReach(int level) =>
        level <= 1 ? 0 : Mathf.RoundToInt(Mathf.Pow(level - 1, 2f) * 80f);

    public int XPThisLevel    => XpToReach(Level);
    public int XPForNextLevel => XpToReach(Level + 1);

    public int LevelAttackBonus => (Level - 1) * 2;
    public int LevelHealthBonus => (Level - 1) * 10;

    public void LoadState(int level, int xp)
    {
        Level = Mathf.Clamp(level, 1, MaxLevel);
        XP    = xp;
    }

    public void AddXP(int amount)
    {
        if (Level >= MaxLevel) return;
        XP += amount;
        while (Level < MaxLevel && XP >= XpToReach(Level + 1))
        {
            Level++;
            OnLevelUp?.Invoke(Level);
        }
    }
}
