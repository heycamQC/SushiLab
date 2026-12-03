
using UnityEngine;

public static class CustomerOrderSession
{
    public static RecipeData[] recipes;
    public static int[] quantities;

    public static string customerName;
    public static Sprite customerSprite;

    public static float patienceRemaining;
    public static float maxPatience;
    public static float preparationStartTime;

    public static bool hasOrder = false;
    public static bool orderDelivered = false;

    public static void SaveOrder(
        RecipeData[] orderRecipes,
        int[] orderQuantities,
        string name,
        Sprite sprite,
        float patience,
        float patienceMaximum)
    {
        recipes = (RecipeData[])orderRecipes.Clone();
        quantities = (int[])orderQuantities.Clone();

        customerName = name;
        customerSprite = sprite;

        patienceRemaining = patience;
        maxPatience = Mathf.Max(1f, patienceMaximum);

        preparationStartTime = Time.time;

        hasOrder = true;
        orderDelivered = false;
    }

    public static float GetRemainingPatience()
    {
        if (!hasOrder)
            return 0f;

        float elapsedTime = Time.time - preparationStartTime;

        return Mathf.Max(0f, patienceRemaining - elapsedTime);
    }

    public static void ClearOrder()
    {
        hasOrder = false;
        orderDelivered = false;

        recipes = null;
        quantities = null;

        customerName = "";
        customerSprite = null;

        patienceRemaining = 0f;
        maxPatience = 0f;
        preparationStartTime = 0f;
    }
}
