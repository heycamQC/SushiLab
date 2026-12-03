
using System.Collections.Generic;
using UnityEngine;

public class InventoryPanelUI : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private Transform content;
    [SerializeField] private InventoryItemUI itemPrefab;

    [Header("Catalogo de ingredientes")]
    [SerializeField] private List<IngredientData> ingredients;

    private readonly List<InventoryItemUI> items =
        new List<InventoryItemUI>();

    private void OnEnable()
    {
        if (InventoryManager.Instance == null ||
            DayFlowManager.Instance == null)
        {
            Debug.LogWarning(
                "Inicia el juego desde SC_Bootstrap."
            );
            return;
        }

        if (items.Count == 0)
        {
            GenerateItems();
        }
        else
        {
            RefreshItems();
        }
    }

    private void GenerateItems()
    {
        foreach (IngredientData ingredient in ingredients)
        {
            if (ingredient == null)
                continue;

            InventoryItemUI item =
                Instantiate(itemPrefab, content);

            item.Configure(ingredient);

            items.Add(item);
        }
    }

    private void RefreshItems()
    {
        foreach (InventoryItemUI item in items)
        {
            item.Refresh();
        }
    }
}
