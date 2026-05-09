using UnityEngine;

[System.Serializable]
public struct ShopEntry
{
    public ItemData item;
    public int      price;
}

[CreateAssetMenu(fileName = "ShopData", menuName = "Lunovia/ShopData")]
public class ShopData : ScriptableObject
{
    public ShopEntry[] items;
}
