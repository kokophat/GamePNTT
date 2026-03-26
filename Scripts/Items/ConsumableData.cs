using UnityEngine;

public abstract class ConsumableData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string description;
    public float cooldown = 0f; // thời gian chờ giữa các lần dùng
}