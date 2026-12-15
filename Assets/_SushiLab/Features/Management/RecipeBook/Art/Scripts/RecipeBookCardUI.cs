
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeBookCardUI : MonoBehaviour
{
    [Header("Referencias visuales")]
    [SerializeField] private Image dishImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image lockIcon;

    public void Setup(
        RecipeBookEntry recipe,
        bool showName)
    {
        if (recipe == null)
        {
            Debug.LogWarning(
                "Receta no asignada.",
                this
            );

            return;
        }

        if (dishImage != null)
        {
            dishImage.sprite = recipe.dishSprite;

            dishImage.preserveAspect = true;

            dishImage.color =
                recipe.unlockedByDefault
                ? Color.white
                : new Color(1f, 1f, 1f, 0.35f);
        }

        if (nameText != null)
        {
            nameText.text = recipe.displayName;

            nameText.gameObject.SetActive(
                showName
            );
        }

        if (lockIcon != null)
        {
            lockIcon.gameObject.SetActive(
                !recipe.unlockedByDefault
            );
        }
    }
}
