using UnityEngine;
using System.Collections;

public class Plant : MonoBehaviour
{
    private SpriteRenderer sr;

    private SeedData data;
    private Soil soil;

    private int currentStage = 0;
    private bool isGrown = false;
    private int remainingExtraHarvests = 0;
    private Coroutine growRoutine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Init(SeedData seed, Soil soilRef)
    {
        data = seed;
        soil = soilRef;

        if (data == null)
        {
            Debug.LogError("Seed data is null!");
            return;
        }

        if (sr == null)
        {
            Debug.LogError("Missing SpriteRenderer!");
            return;
        }

        if (data.stages == null || data.stages.Length == 0)
        {
            Debug.LogError("Missing grow stages!");
            return;
        }

        currentStage = 0;
        isGrown = false;
        remainingExtraHarvests = data.extraHarvestTimes;
        sr.sprite = data.stages[currentStage];

        StartGrowRoutine(false);
    }

    void StartGrowRoutine(bool isRegrow)
    {
        if (growRoutine != null)
        {
            StopCoroutine(growRoutine);
        }

        growRoutine = StartCoroutine(Grow(isRegrow));
    }

    IEnumerator Grow(bool isRegrow)
    {
        if (isRegrow)
        {
            yield return new WaitForSeconds(data.regrowTime);

            currentStage = data.stages.Length - 1;
            sr.sprite = data.stages[currentStage];
            isGrown = true;
            growRoutine = null;

            Debug.Log("Plant regrown and ready to harvest!");
            yield break;
        }

        while (currentStage < data.stages.Length - 1)
        {
            yield return new WaitForSeconds(data.growTime);

            currentStage++;
            sr.sprite = data.stages[currentStage];

            //Debug.Log("Grow stage: " + currentStage);
        }

        isGrown = true;
        growRoutine = null;
        Debug.Log("Plant fully grown!");
    }

    void OnMouseDown()
    {
        TryHarvest();
    }

    void TryHarvest()
    {
        if (!isGrown)
        {
            Debug.Log("Not ready");
            return;
        }

        if (data == null || data.dropItem == null)
        {
            Debug.LogWarning("No drop item!");
            return;
        }

        if (Inventory.Instance == null)
        {
            Debug.LogError("Inventory instance missing!");
            return;
        }

        int amount = CalculateHarvestAmount();
        bool added = Inventory.Instance.AddItem(data.dropItem, amount);

        if (!added)
        {
            Debug.Log("Inventory full, cannot harvest.");
            return;
        }

        Debug.Log("Harvest: " + data.dropItem.itemName + " x" + amount);
        //Update quest
        QuestManager.Instance.UpdateQuestProgress(); // data là ScriptableObject ItemData

        if (data.canRegrow && remainingExtraHarvests > 0)
        {
            remainingExtraHarvests--;
            ResetForRegrow();
            return;
        }

        if (soil != null)
        {
            soil.ClearSoil();
        }

        Destroy(gameObject);
    }

    int CalculateHarvestAmount()
    {
        int baseAmount = data.minYield;

        if (data.maxYield <= data.minYield)
        {
            return baseAmount;
        }

        if (Random.value <= data.bonusYieldChance)
        {
            return Random.Range(data.minYield + 1, data.maxYield + 1);
        }

        return baseAmount;
    }

    void ResetForRegrow()
    {
        isGrown = false;

        int fallbackStage = Mathf.Max(0, data.stages.Length - 2);
        int stageIndex = data.regrowStageIndex >= 0 ? data.regrowStageIndex : fallbackStage;
        currentStage = Mathf.Clamp(stageIndex, 0, data.stages.Length - 1);
        sr.sprite = data.stages[currentStage];

        StartGrowRoutine(true);

        Debug.Log("Plant will regrow. Remaining extra harvests: " + remainingExtraHarvests);
    }
}
