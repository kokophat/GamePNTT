using UnityEngine;

public class NPCQuestGiver : MonoBehaviour
{
    public QuestData questToGive;
    private bool questGiven = false;

    [Header("Quest Icon")]
    public SpriteRenderer iconRenderer;
    public Sprite iconNone;               // không có quest / đã nhận thưởng
    public Sprite iconHaveQuest;          // có quest nhưng chưa nhận
    public Sprite iconInProgress;         // quest đang làm, chưa đủ item
    public Sprite iconCanReceiveReward;   // đủ item để nhận thưởng

    void Start()
    {
        UpdateIcon();
    }

    void OnEnable()
    {
        Inventory.InventoryChanged += RefreshIconFromInventory;
    }

    void OnDisable()
    {
        Inventory.InventoryChanged -= RefreshIconFromInventory;
    }

    // Player nhấn interact
    public void Interact()
    {
        if (questToGive == null) return;

        if (!questGiven)
        {
            // Player nhận quest
            questGiven = true;
            QuestManager.Instance.AddQuest(questToGive);
            UpdateIcon();
            return;
        }

        // Nếu player đủ item → nhận thưởng
        bool canTurnIn = true;
        foreach (var t in questToGive.targets)
        {
            if (Inventory.Instance.GetItemCount(t.targetItem) < t.targetAmount)
            {
                canTurnIn = false;
                break;
            }
        }

        if (canTurnIn)
        {
            // Remove item từ inventory
            foreach (var t in questToGive.targets)
                Inventory.Instance.RemoveItem(t.targetItem, t.targetAmount);

            // Cấp reward
            if (questToGive.rewardItem != null)
                Inventory.Instance.AddItem(questToGive.rewardItem, 1);

            if (questToGive.rewardGold > 0)
            {
                CoinManager.Instance.AddCoins(questToGive.rewardGold);
                Debug.Log($"Received {questToGive.rewardGold}G");
            }

            // Xóa quest khỏi QuestManager
            QuestManager.Instance.CompleteQuest(questToGive);

            // **Reset NPC → gán null để icon None**
            questToGive = null;
            questGiven = false;
            UpdateIcon();

            // UI refresh
            QuestUIManager.Instance.RefreshQuestUI();
        }
    }

    // Cập nhật icon dựa inventory và quest
    public void RefreshIconFromInventory()
    {
        if (questToGive == null)
        {
            iconRenderer.sprite = iconNone;
            return;
        }

        if (!questGiven)
        {
            iconRenderer.sprite = iconHaveQuest; // có quest nhưng chưa nhận
            return;
        }

        bool canReceiveReward = true;
        foreach (var t in questToGive.targets)
        {
            if (Inventory.Instance.GetItemCount(t.targetItem) < t.targetAmount)
            {
                canReceiveReward = false;
                break;
            }
        }

        if (canReceiveReward)
            iconRenderer.sprite = iconCanReceiveReward; // đủ item để nhận thưởng
        else
            iconRenderer.sprite = iconInProgress;       // chưa đủ item
    }

    public void UpdateIcon()
    {
        RefreshIconFromInventory();
    }
}