
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientShelfController : MonoBehaviour
{
    [Header("Mostrador de ingredientes")]
    [SerializeField] private RectTransform ingredientShelf;

    [Header("Configuracion de paginas")]
    [SerializeField, Min(1)]
    private int ingredientsPerPage = 5;

    [Header("Navegacion")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text pageText;

    [Header("Pruebas de desarrollo")]
    [Tooltip("0 = dia real. Mayor a 0 = dia de prueba en el Editor.")]
    [SerializeField, Min(0)]
    private int testDay = 0;

    private IngredientDragItem[] ingredientSlots;

    private List<IngredientDragItem> unlockedSlots =
        new List<IngredientDragItem>();

    private DayFlowManager dayFlowManager;

    private int currentPage = 0;

    public int EffectiveDay
    {
        get
        {
#if UNITY_EDITOR
            if (testDay > 0)
                return testDay;
#endif

            return DayFlowManager.Instance != null
                ? DayFlowManager.Instance.CurrentDay
                : 1;
        }
    }

    private int TotalPages
    {
        get
        {
            return Mathf.Max(
                1,
                Mathf.CeilToInt(
                    unlockedSlots.Count /
                    (float)ingredientsPerPage
                )
            );
        }
    }

    private void Start()
    {
        if (ingredientShelf == null)
        {
            Debug.LogError(
                "IngredientShelfController: falta asignar el mostrador.",
                this
            );
            return;
        }

        ingredientSlots =
            ingredientShelf.GetComponentsInChildren
                <IngredientDragItem>(true);

        dayFlowManager = DayFlowManager.Instance;

        if (dayFlowManager != null)
            dayFlowManager.OnDayChanged += HandleDayChanged;

        if (previousButton != null)
            previousButton.onClick.AddListener(PreviousPage);

        if (nextButton != null)
            nextButton.onClick.AddListener(NextPage);

        RefreshUnlockedIngredients();
    }

    private void HandleDayChanged(int newDay)
    {
        RefreshUnlockedIngredients();
    }

    private void RefreshUnlockedIngredients()
    {
        unlockedSlots.Clear();

        int day = EffectiveDay;

        foreach (IngredientDragItem slot in ingredientSlots)
        {
            if (slot.Ingredient == null)
                continue;

            if (day >= slot.Ingredient.unlockDay)
                unlockedSlots.Add(slot);
        }

        currentPage = 0;

        RefreshPage();
    }

    public void PreviousPage()
    {
        if (currentPage <= 0)
            return;

        currentPage--;

        RefreshPage();
    }

    public void NextPage()
    {
        if (currentPage >= TotalPages - 1)
            return;

        currentPage++;

        RefreshPage();
    }

    private void RefreshPage()
    {
        if (ingredientSlots == null)
            return;

        currentPage = Mathf.Clamp(
            currentPage,
            0,
            TotalPages - 1
        );

        int startIndex =
            currentPage * ingredientsPerPage;

        int endIndex =
            startIndex + ingredientsPerPage;

        foreach (IngredientDragItem slot in ingredientSlots)
        {
            int index = unlockedSlots.IndexOf(slot);

            bool isVisible =
                index >= startIndex &&
                index < endIndex;

            slot.gameObject.SetActive(isVisible);
        }

        UpdateNavigation();

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            ingredientShelf
        );
    }

    private void UpdateNavigation()
    {
        bool needsNavigation = TotalPages > 1;

        if (previousButton != null)
        {
            previousButton.gameObject.SetActive(needsNavigation);

            previousButton.interactable =
                currentPage > 0;
        }

        if (nextButton != null)
        {
            nextButton.gameObject.SetActive(needsNavigation);

            nextButton.interactable =
                currentPage < TotalPages - 1;
        }

        if (pageText != null)
        {
            pageText.gameObject.SetActive(needsNavigation);

            pageText.text =
                $"{currentPage + 1} / {TotalPages}";
        }
    }

    private void OnDestroy()
    {
        if (dayFlowManager != null)
            dayFlowManager.OnDayChanged -= HandleDayChanged;

        if (previousButton != null)
            previousButton.onClick.RemoveListener(PreviousPage);

        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextPage);
    }
}
