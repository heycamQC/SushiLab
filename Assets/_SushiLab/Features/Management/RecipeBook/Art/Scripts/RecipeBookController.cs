
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RecipeBookController : MonoBehaviour
{
    [Header("Catalogo de recetas")]
    [SerializeField]
    private RectTransform contentRoot;

    [SerializeField]
    private RecipeBookCardUI recipeCardPrefab;

    [SerializeField]
    private RecipeBookEntry[] recipes;

    [SerializeField]
    private ScrollRect recipeScroll;

    [Header("Interfaz superior")]
    [SerializeField]
    private TMP_Text energyText;

    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text gemText;

    [Header("Configuracion visual")]
    [SerializeField]
    private bool showCardNames = false;

    [Header("Navegacion")]
    [SerializeField]
    private string returnScene = "SC_MainMenu";

    private void Start()
    {
        SetStatusValues("—", "—", "—");

        BuildGrid();
    }

    public void BuildGrid()
    {
        if (contentRoot == null)
        {
            Debug.LogError(
                "RecipeBook: falta Content.",
                this
            );

            return;
        }

        if (recipeCardPrefab == null)
        {
            Debug.LogError(
                "RecipeBook: falta el prefab.",
                this
            );

            return;
        }

        // Eliminar tarjetas anteriores.
        for (int i = contentRoot.childCount - 1;
             i >= 0;
             i--)
        {
            GameObject child =
                contentRoot.GetChild(i).gameObject;

            child.SetActive(false);

            Destroy(child);
        }

        if (recipes == null ||
            recipes.Length == 0)
        {
            Debug.LogWarning(
                "RecipeBook: catalogo vacio.",
                this
            );

            return;
        }

        HashSet<string> usedIds =
            new HashSet<string>();

        int createdCards = 0;

        // Crear una tarjeta por cada receta.
        foreach (RecipeBookEntry recipe in recipes)
        {
            if (recipe == null)
                continue;

            if (string.IsNullOrWhiteSpace(
                recipe.recipeId))
            {
                Debug.LogWarning(
                    "RecipeBook: receta sin ID.",
                    recipe
                );

                continue;
            }

            if (!usedIds.Add(recipe.recipeId))
            {
                Debug.LogWarning(
                    "RecipeBook: ID repetido: " +
                    recipe.recipeId,
                    recipe
                );

                continue;
            }

            if (recipe.dishSprite == null)
            {
                Debug.LogWarning(
                    "RecipeBook: falta imagen de " +
                    recipe.displayName,
                    recipe
                );

                continue;
            }

            RecipeBookCardUI newCard =
                Instantiate(
                    recipeCardPrefab,
                    contentRoot,
                    false
                );

            newCard.gameObject.name =
                "Card_" + recipe.recipeId;

            newCard.Setup(
                recipe,
                showCardNames
            );

            createdCards++;
        }

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder
            .ForceRebuildLayoutImmediate(
                contentRoot
            );

        if (recipeScroll != null)
        {
            recipeScroll.StopMovement();

            recipeScroll.horizontalNormalizedPosition
                = 0f;
        }

        Debug.Log(
            "RecipeBook: " +
            createdCards +
            " recetas cargadas."
        );
    }

    public void SetStatusValues(
        string energy,
        string money,
        string gems)
    {
        if (energyText != null)
            energyText.text = energy;

        if (moneyText != null)
            moneyText.text = money;

        if (gemText != null)
            gemText.text = gems;
    }

    public void CloseBook()
    {
        if (!Application.CanStreamedLevelBeLoaded(
            returnScene))
        {
            Debug.LogWarning(
                "RecipeBook: escena no registrada: " +
                returnScene
            );

            return;
        }

        SceneManager.LoadScene(returnScene);
    }
}
