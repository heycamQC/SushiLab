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
        if (nameText != null)
            nameText.text = ingredient.id; // o ingredient.displayName si existe

        if (stockText != null)
            stockText.text = $"{stockPercent}%";

        if (icon != null)
            icon.sprite = ingredient.sprite; // ajusta si el campo se llama distinto
    }
}