using UnityEngine;

[CreateAssetMenu(menuName = "Items/Food")]
public class FoodData : ConsumableData
{
    [Header("Restore stats")]
    public int restoreHP = 0;
    public int restoreStamina = 0;

    [Header("Buffs")]
    public int buffDamage = 0;       // tăng damage
    public float buffDuration = 0f;  // thời gian buff
}