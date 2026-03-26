using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerPlant : MonoBehaviour
{
    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Camera.main == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);

        if (hit.collider == null)
            return;

        Soil soil = hit.collider.GetComponent<Soil>();
        if (soil != null)
        {
            TryPlant(soil);
        }
    }

    void TryPlant(Soil soil)
    {
        if (soil == null)
            return;

        if (Inventory.Instance == null)
        {
            Debug.LogError("Inventory instance missing!");
            return;
        }

        ItemData item = Inventory.Instance.selectedItem;
        if (item == null)
        {
            Debug.Log("No selected item");
            return;
        }

        if (!(item is SeedData))
        {
            Debug.Log("Selected item is not a seed");
            return;
        }

        // ---- Chỗ sửa duy nhất ----
        bool planted = soil.Plant(item); // Soil.Plant() bây giờ trả bool
        if (!planted)
            return;

        bool removed = Inventory.Instance.RemoveItem(item, 1); // chỉ trừ khi trồng thành công
        if (!removed)
        {
            Debug.LogError("Plant succeeded but failed to remove seed from inventory!");
        }
        // ----------------------------
    }
}