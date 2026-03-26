using UnityEngine;

public class WorldItem : MonoBehaviour
{
    public ItemData item;
    public int amount = 1;

    private void Start()
    {
        // hiển thị icon của item
        if (item != null)
        {
            GetComponent<SpriteRenderer>().sprite = item.icon;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            bool added = Inventory.Instance.AddItem(item, amount);

            if (added)
            {
                Destroy(gameObject); // nhặt xong biến mất
            }
        }
    }
}