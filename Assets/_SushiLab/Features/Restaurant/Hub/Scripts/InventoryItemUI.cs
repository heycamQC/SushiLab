
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemUI : MonoBehaviour
{
    [Header("Ingrediente")]
    [SerializeField] private Image ingredientImage;
    [SerializeField] private TMP_Text ingredientName;

    [Header("Stock")]
    [SerializeField] private GameObject panelStock;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private Image stockFill;

    [Header("Bloqueado")]
    [SerializeField] private GameObject panelLocked;
    [SerializeField] private TMP_Text unlockDayText;

    private IngredientData ingredient;

    public void Configure(IngredientData data)
    {
        ingredient = data;

        ingredientImage.sprite = data.sprite;
        ingredientName.text = data.displayName;

        Refresh();
    }

    public void Refresh()
    {
        if (ingredient == null)
            return;

        int day = DayFlowManager.Instance.CurrentDay;

        bool unlocked = day >= ingredient.unlockDay;

        panelStock.SetActive(unlocked);
        panelLocked.SetActive(!unlocked);

        ingredientImage.color = unlocked
            ? Color.white
            : new Color(1f, 1f, 1f, 0.35f);

        if (unlocked)
        {
            int stock = InventoryManager.Instance
                .GetStockPercent(ingredient.id);

            stockText.text = $"{stock}%";

            stockFill.fillAmount = stock / 100f;
        }
        else
        {
            unlockDayText.text =
                $"Disponible día {ingredient.unlockDay}";
        }
    }
}
