
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideBookController : MonoBehaviour
    {
        [Header("Datos compartidos")]
        [SerializeField] private RecipeGuideCatalog catalog;

        [Header("Catalogo")]
        [SerializeField] private RectTransform contentRoot;

        [SerializeField] private RecipeGuideCardUI cardPrefab;

        [SerializeField] private ScrollRect catalogScroll;

        [SerializeField] private GameObject leftTab;

        [Header("Ficha individual")]
        [SerializeField] private GameObject detailPanel;

        [SerializeField] private Image dishLargeImage;

        [SerializeField] private TMP_Text recipeNameText;

        [SerializeField] private TMP_Text priceText;

        [SerializeField] private RectTransform ingredientsContent;

        [SerializeField] private RecipeGuideRowUI ingredientRowPrefab;

        [Header("Tutorial")]
        [SerializeField] private RecipeGuideTutorialUI tutorialUI;

        [Header("Barra superior")]
        [SerializeField] private TMP_Text moneyText;

        [Header("Configuracion visual")]
        [SerializeField] private bool showCardNames = false;

        [Header("Pruebas en Editor")]
        [SerializeField] private bool previewAllRecipes = false;

        [SerializeField, Min(0)] private int previewDay = 0;

        [Header("Navegacion")]
        [SerializeField] private string returnScene =
            "SC_MainMenu";

        private RecipeData selectedRecipe;

        private EconomyManager economy;
        private DayFlowManager dayFlow;

        private bool detailOpen;

        private void Start()
        {
            economy = EconomyManager.Instance;
            dayFlow = DayFlowManager.Instance;

            if (economy != null)
            {
                economy.OnBalanceChanged += UpdateMoney;

                UpdateMoney(economy.Balance);
            }
            else
            {
                if (moneyText != null)
                    moneyText.text = "--";

                Debug.LogWarning(
                    "RecipeBook: iniciar desde SC_Bootstrap."
                );
            }

            if (dayFlow != null)
            {
                dayFlow.OnDayChanged += OnDayChanged;
            }

            if (tutorialUI != null)
                tutorialUI.Hide();

            ShowCatalog();
            BuildGrid();
        }

        private int GetCurrentDay()
        {
#if UNITY_EDITOR
            if (previewDay > 0)
                return previewDay;
#endif

            return dayFlow != null
                ? dayFlow.CurrentDay
                : 1;
        }

        private bool IsUnlocked(RecipeData recipe)
        {
            if (recipe == null)
                return false;

#if UNITY_EDITOR
            if (previewAllRecipes)
                return true;
#endif

            return GetCurrentDay() >= recipe.unlockDay;
        }

        private void OnDayChanged(int newDay)
        {
            if (tutorialUI != null)
                tutorialUI.Hide();

            ShowCatalog();
            BuildGrid();
        }

        private void UpdateMoney(int balance)
        {
            if (moneyText != null)
            {
                moneyText.text =
                    balance.ToString();
            }
        }

        private void ClearChildren(RectTransform root)
        {
            if (root == null)
                return;

            for (int i = root.childCount - 1;
                 i >= 0;
                 i--)
            {
                GameObject child =
                    root.GetChild(i).gameObject;

                child.SetActive(false);
                Destroy(child);
            }
        }

        public void BuildGrid()
        {
            if (catalog == null ||
                contentRoot == null ||
                cardPrefab == null)
            {
                Debug.LogError(
                    "RecipeBook: catalogo incompleto.",
                    this
                );

                return;
            }

            ClearChildren(contentRoot);

            if (catalog.recipes == null)
                return;

            HashSet<string> usedIds =
                new HashSet<string>();

            int count = 0;

            foreach (RecipeData recipe in catalog.recipes)
            {
                if (recipe == null ||
                    recipe.displaySprite == null ||
                    string.IsNullOrWhiteSpace(recipe.id))
                {
                    continue;
                }

                if (!usedIds.Add(recipe.id))
                    continue;

                RecipeGuideCardUI card =
                    Instantiate(
                        cardPrefab,
                        contentRoot,
                        false
                    );

                card.name =
                    "Card_" + recipe.id;

                card.Bind(
                    recipe,
                    IsUnlocked(recipe),
                    showCardNames,
                    OpenRecipe
                );

                count++;
            }

            Canvas.ForceUpdateCanvases();

            LayoutRebuilder
                .ForceRebuildLayoutImmediate(
                    contentRoot
                );

            if (catalogScroll != null)
            {
                catalogScroll.StopMovement();

                catalogScroll.horizontalNormalizedPosition
                    = 0f;
            }

            Debug.Log(
                "RecipeBook: " + count +
                " recetas cargadas."
            );
        }

        public void OpenRecipe(RecipeData recipe)
        {
            if (!IsUnlocked(recipe))
                return;

            if (detailPanel == null ||
                dishLargeImage == null ||
                ingredientsContent == null ||
                ingredientRowPrefab == null)
            {
                Debug.LogError(
                    "RecipeBook: falta configurar el detalle.",
                    this
                );

                return;
            }

            if (catalogScroll != null)
            {
                catalogScroll.StopMovement();
                catalogScroll.gameObject.SetActive(false);
            }

            if (leftTab != null)
                leftTab.SetActive(false);

            selectedRecipe = recipe;

            detailPanel.SetActive(true);

            detailOpen = true;

            dishLargeImage.sprite = recipe.displaySprite;
            dishLargeImage.preserveAspect = true;
            dishLargeImage.color = Color.white;

            if (recipeNameText != null)
            {
                recipeNameText.text =
                    recipe.displayName;
            }

            if (priceText != null)
            {
                priceText.text =
                    recipe.basePrice.ToString();
            }

            BuildIngredients(recipe);
        }

        private void BuildIngredients(RecipeData recipe)
        {
            ClearChildren(ingredientsContent);

            if (recipe.orderedSteps == null)
                return;

            List<IngredientData> ingredientOrder =
                new List<IngredientData>();

            Dictionary<IngredientData, int> totals =
                new Dictionary<IngredientData, int>();

            foreach (RecipeStep step in recipe.orderedSteps)
            {
                if (step == null ||
                    step.stepType !=
                        RecipeStepType.AddIngredient ||
                    step.ingredient == null)
                {
                    continue;
                }

                IngredientData ingredient =
                    step.ingredient;

                if (!totals.ContainsKey(ingredient))
                {
                    ingredientOrder.Add(ingredient);
                    totals.Add(ingredient, 0);
                }

                totals[ingredient] +=
                    Mathf.Max(1, step.amount);
            }

            foreach (IngredientData ingredient
                     in ingredientOrder)
            {
                RecipeGuideRowUI row =
                    Instantiate(
                        ingredientRowPrefab,
                        ingredientsContent,
                        false
                    );

                row.name =
                    "Ingredient_" + ingredient.id;

                row.Bind(
                    ingredient,
                    totals[ingredient],
                    catalog.GetIngredientIcon(ingredient)
                );
            }

            Canvas.ForceUpdateCanvases();

            LayoutRebuilder
                .ForceRebuildLayoutImmediate(
                    ingredientsContent
                );
        }

        public void OpenTutorial()
        {
            if (selectedRecipe == null ||
                tutorialUI == null)
            {
                return;
            }

            tutorialUI.Present(
                selectedRecipe,
                null
            );
        }

        public void ShowCatalog()
        {
            if (detailPanel != null)
                detailPanel.SetActive(false);

            if (catalogScroll != null)
                catalogScroll.gameObject.SetActive(true);

            if (leftTab != null)
                leftTab.SetActive(true);

            selectedRecipe = null;
            detailOpen = false;
        }

        public void CloseBook()
        {
            if (tutorialUI != null &&
                tutorialUI.gameObject.activeSelf)
            {
                tutorialUI.Hide();
                return;
            }

            if (detailOpen)
            {
                ShowCatalog();
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(
                    returnScene))
            {
                SceneManager.LoadScene(returnScene);
            }
            else
            {
                Debug.LogError(
                    "RecipeBook: escena no registrada: "
                    + returnScene
                );
            }
        }

        private void OnDestroy()
        {
            if (economy != null)
                economy.OnBalanceChanged -= UpdateMoney;

            if (dayFlow != null)
                dayFlow.OnDayChanged -= OnDayChanged;
        }
    }
}
