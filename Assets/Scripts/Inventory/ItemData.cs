using UnityEngine;

public enum ItemType { Weapon, Helmet, Chest, Boots }

public enum ItemTier
{
    Common    = 1,
    Uncommon  = 2,
    Rare      = 3,
    Epic      = 4,
    Legendary = 5
}

[System.Serializable]
public class StatRange
{
    public int min;
    public int max;
    public int Roll() => UnityEngine.Random.Range(min, max + 1);
}

[CreateAssetMenu(fileName = "NewItem", menuName = "Lunovia/Item")]
public class ItemData : ScriptableObject
{
    public string   itemName;
    public Sprite   icon;
    [TextArea]
    public string   description;
    public ItemType itemType;
    public ItemTier tier = ItemTier.Common;

    public StatRange defenseRange;
    public StatRange healthRange;
    public StatRange attackRange;
    public StatRange staminaRange;
    public StatRange speedRange;

    public ItemInstance CreateInstance()
    {
        return new ItemInstance
        {
            data         = this,
            defenseBonus = defenseRange.Roll(),
            healthBonus  = healthRange.Roll(),
            attackBonus  = attackRange.Roll(),
            staminaBonus = staminaRange.Roll(),
            speedBonus   = speedRange.Roll()
        };
    }

    public Color TierColor()
    {
        return tier switch
        {
            ItemTier.Common    => new Color(0.8f, 0.8f, 0.8f),
            ItemTier.Uncommon  => new Color(0.2f, 0.8f, 0.2f),
            ItemTier.Rare      => new Color(0.2f, 0.5f, 1f),
            ItemTier.Epic      => new Color(0.6f, 0.1f, 0.9f),
            ItemTier.Legendary => new Color(1f, 0.8f, 0f),
            _                  => Color.white
        };
    }
}

[System.Serializable]
public class ItemInstance
{
    public ItemData data;
    public int      defenseBonus;
    public int      healthBonus;
    public int      attackBonus;
    public int      staminaBonus;
    public int      speedBonus;
}
