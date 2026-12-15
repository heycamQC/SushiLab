using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class MissingIngredientRow : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text stockText;

    public void Setup(IngredientData ingredient, int stockPercent)
    {
        if (ingredient == null)
            return;

        if (nameText != null)
            nameText.text = ingredient.displayName;

        if (stockText != null)
            stockText.text = $"{stockPercent}%";

        if (icon != null)
            icon.sprite = ingredient.sprite;
    }
}
