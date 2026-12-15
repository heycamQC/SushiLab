
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideRowUI : MonoBehaviour
    {
        [SerializeField] private Image icon;

        [SerializeField] private TMP_Text ingredientName;

        [SerializeField] private TMP_Text amountText;

        public void Bind(
            IngredientData ingredient,
            int amount,
            Sprite visual)
        {
            if (ingredient == null)
                return;

            if (icon != null)
            {
                icon.sprite = visual;
                icon.preserveAspect = true;
                icon.color = Color.white;
                icon.enabled = visual != null;
            }

            if (ingredientName != null)
            {
                ingredientName.text =
                    ingredient.displayName;
            }

            if (amountText != null)
            {
                amountText.text =
                    "x" + amount;
            }
        }
    }
}
