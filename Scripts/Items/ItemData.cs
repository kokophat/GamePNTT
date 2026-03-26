using UnityEngine;

public enum ItemCategory
{
    Seed,
    Food,
    Weapon,
    Material,
    Tool,
    All
}

public abstract class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ItemCategory category; // dùng cho UI

    public virtual void Use()
    {
        Debug.Log("Use item: " + itemName);
    }
}
