using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public const int FullStockPercent = 100;

    public static InventoryManager Instance { get; private set; }

    // ID de IngredientData -> porcentaje de stock.
    private readonly Dictionary<string, int> stock = new Dictionary<string, int>();

    public event Action<string, int> OnStockChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetStockPercent(string ingredientId)
    {
        if (string.IsNullOrEmpty(ingredientId))
            return 0;

        if (stock.TryGetValue(ingredientId, out int percentage))
            return percentage;

        percentage = Mathf.Clamp(
            SaveSystem.LoadIngredient(
                ingredientId,
                FullStockPercent),
            0,
            FullStockPercent
        );

        stock.Add(ingredientId, percentage);
        return percentage;
    }

    public bool HasEnough(string ingredientId, int amount)
    {
        return amount > 0 && GetStockPercent(ingredientId) >= amount;
    }

    public void Add(string ingredientId, int amount)
    {
        if (string.IsNullOrEmpty(ingredientId) || amount <= 0)
            return;

        SetStockPercent(
            ingredientId,
            GetStockPercent(ingredientId) + amount
        );
    }

    public bool TryConsumePercent(string ingredientId, int amount)
    {
        if (!HasEnough(ingredientId, amount)) return false;

        SetStockPercent(
            ingredientId,
            GetStockPercent(ingredientId) - amount
        );

        return true;
    }

    public bool TryConsume(string ingredientId, int amount)
    {
        return TryConsumePercent(ingredientId, amount);
    }

    public bool RefillToFull(string ingredientId)
    {
        if (string.IsNullOrEmpty(ingredientId) ||
            GetStockPercent(ingredientId) >= FullStockPercent)
        {
            return false;
        }

        SetStockPercent(ingredientId, FullStockPercent);
        return true;
    }

    public void SaveInventory()
    {
        foreach (KeyValuePair<string, int> item in stock)
            SaveSystem.SaveIngredient(item.Key, item.Value);

        PlayerPrefs.Save();
    }

    private void SetStockPercent(string ingredientId, int percentage)
    {
        percentage = Mathf.Clamp(percentage, 0, FullStockPercent);
        stock[ingredientId] = percentage;

        SaveSystem.SaveIngredient(ingredientId, percentage);
        OnStockChanged?.Invoke(ingredientId, percentage);
    }
}