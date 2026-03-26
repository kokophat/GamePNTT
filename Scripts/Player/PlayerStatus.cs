using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus Instance;

    [Header("Stats")]
    public int maxHP = 100;
    public int currentHP = 100;

    public int maxStamina = 100;
    public int currentStamina = 100;

    [Header("UI")]
    public Slider hpSlider;
    public Slider staminaSlider;
    public Text hpText;
    public Text staminaText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    // ======= HP =======
    public void TakeDamage(int amount)
    {
        currentHP -= amount;
        if (currentHP < 0) currentHP = 0;
        UpdateUI();
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;
        UpdateUI();
    }

    // ======= Stamina =======
    public void SpendStamina(int amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;
        UpdateUI();
    }

    public void RecoverStamina(int amount)
    {
        currentStamina += amount;
        if (currentStamina > maxStamina) currentStamina = maxStamina;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }
        if (hpText != null) hpText.text = $"{currentHP}/{maxHP}";
        if (staminaText != null) staminaText.text = $"{currentStamina}/{maxStamina}";
    }
}