using UnityEngine;

[CreateAssetMenu(menuName = "Item/Seed")]
public class SeedData : ItemData
{
    [Header("Plant Prefab")]
    public GameObject plantPrefab; // prefab cây sẽ spawn

    [Header("Grow Settings")]
    public Sprite[] stages;   // các giai đoạn (🌱 → 🌿 → 🌾)
    public float growTime = 5f;

    [Header("Harvest")]
    public ItemData dropItem; // item nhận khi thu hoạch
    public int minYield = 1;
    public int maxYield = 3;

    [Range(0f, 1f)]
    public float bonusYieldChance = 0.25f; // xác suất ra sản lượng bonus

    [Header("Regrow")]
    public bool canRegrow = false;
    public int extraHarvestTimes = 0; // số lần ra quả thêm sau lần thu hoạch đầu tiên
    public float regrowTime = 5f;     // thời gian mọc lại sau mỗi lần thu hoạch

    [Tooltip("Stage sẽ lùi về sau khi thu hoạch để chờ mọc lại. -1 = tự lấy stage trước stage cuối.")]
    public int regrowStageIndex = -1;

    private void OnValidate()
    {
        category = ItemCategory.Seed;

        minYield = Mathf.Max(1, minYield);
        maxYield = Mathf.Max(minYield, maxYield);
        extraHarvestTimes = Mathf.Max(0, extraHarvestTimes);
        growTime = Mathf.Max(0.01f, growTime);
        regrowTime = Mathf.Max(0.01f, regrowTime);
    }

    public override void Use()
    {
        Debug.Log("Selected seed: " + itemName);
    }
}
