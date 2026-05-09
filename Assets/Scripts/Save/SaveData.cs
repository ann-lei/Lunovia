using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public float px, py, pz;
    public int   gold;
    public int   level;
    public int   xp;
    public List<SavedItem>     inventory  = new List<SavedItem>();
    public List<SavedEquipped> equipped   = new List<SavedEquipped>();
    public List<string>        checkpoints = new List<string>();
}

[System.Serializable]
public class SavedItem
{
    public string itemName;
    public int    attack, defense, health, stamina, speed;
}

[System.Serializable]
public class SavedEquipped : SavedItem
{
    public string slot;
}
