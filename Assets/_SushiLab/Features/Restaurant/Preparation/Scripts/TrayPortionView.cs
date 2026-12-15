
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrayPortionView : MonoBehaviour
{
    [Header("Elementos visuales")]
    [SerializeField] private Image portionImage;
    [SerializeField] private TMP_Text portionNameText;
    [SerializeField] private TMP_Text quantityText;

    [Header("Boton para retirar una porcion")]
    [SerializeField] private Button removeOneButton;

    private WaitingTray waitingTray;
    private RecipeData currentRecipe;

    private void Awake()
    {
        if (removeOneButton != null)
            removeOneButton.onClick.AddListener(RemoveOne);
    }

    private void OnDestroy()
    {
        if (removeOneButton != null)
            removeOneButton.onClick.RemoveListener(RemoveOne);
    }

    // Conectar esta tarjeta con la bandeja.
    public void ConfigureRemoval(
        WaitingTray tray,
        RecipeData recipe)
    {
        waitingTray = tray;
        currentRecipe = recipe;
    }

    // Se ejecuta cuando pulsamos el boton -1.
    private void RemoveOne()
    {
        if (waitingTray == null || currentRecipe == null)
            return;

        waitingTray.TryRemovePortion(currentRecipe);
    }

    // Actualiza la tarjeta visual.
    public void Setup(
        RecipeData recipe,
        int quantity,
        bool hasError)
    {
        if (recipe == null)
            return;

        if (portionImage != null)
        {
            portionImage.sprite = recipe.displaySprite;
            portionImage.preserveAspect = true;
            portionImage.enabled =
                recipe.displaySprite != null;
        }

        if (portionNameText != null)
        {
            portionNameText.text = recipe.displayName;

            if (hasError)
                portionNameText.text += "\n(Con error)";
        }

        if (quantityText != null)
        {
            quantityText.text = "×" + quantity;
        }
    }
}
