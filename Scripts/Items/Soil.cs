using UnityEngine;

public class Soil : MonoBehaviour
{
    public Transform plantPoint;

    private bool isPlanted = false;
    private Plant currentPlant;

    public bool CanPlant(ItemData item)
    {
        return !isPlanted && item is SeedData;
    }

    public bool Plant(ItemData item)
    {
        if (!CanPlant(item))
        {
            Debug.Log("Cannot plant");
            return false;
        }

        if (plantPoint == null)
        {
            Debug.LogError("Missing plantPoint!");
            return false;
        }

        SeedData seed = item as SeedData;
        if (seed == null)
        {
            Debug.LogError("Selected item is not a seed!");
            return false;
        }

        if (seed.plantPrefab == null)
        {
            Debug.LogError("Missing plantPrefab!");
            return false;
        }

        GameObject plantObj = Instantiate(seed.plantPrefab, plantPoint.position, Quaternion.identity);
        Plant plant = plantObj.GetComponent<Plant>();

        if (plant == null)
        {
            Debug.LogError("Plant prefab missing Plant script!");
            Destroy(plantObj);
            return false;
        }

        plant.Init(seed, this);

        currentPlant = plant;
        isPlanted = true;

        Debug.Log("Planted: " + seed.itemName);
        return true;
    }

    public void ClearSoil()
    {
        isPlanted = false;
        currentPlant = null;
    }
}
