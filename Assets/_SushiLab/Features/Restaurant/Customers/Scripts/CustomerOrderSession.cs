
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
    public static float patienceSpeed = 1f;

    public static bool hasOrder = false;
    public static bool orderDelivered = false;
    public static bool orderLost = false;

    // Estadisticas del dia
    public static int customersServed = 0;
    public static int customersLost = 0;

    // Reiniciar los datos cuando comienza Play
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForPlay()
    {
        customersServed = 0;
        customersLost = 0;
        ClearOrder();
    }

    public static void SaveOrder(
        RecipeData[] orderRecipes,
        int[] orderQuantities,
        string name,
        Sprite sprite,
        float patience,
        float patienceMaximum,
        float speed = 1f)
    {
        recipes = (RecipeData[])orderRecipes.Clone();
        quantities = (int[])orderQuantities.Clone();

        customerName = name;
        customerSprite = sprite;

        patienceRemaining = patience;
        maxPatience = Mathf.Max(1f, patienceMaximum);
        patienceSpeed = Mathf.Max(1f, speed);

        preparationStartTime = Time.time;

        hasOrder = true;
        orderDelivered = false;
        orderLost = false;
    }

    public static float GetRemainingPatience()
    {
        if (!hasOrder)
            return 0f;

        float elapsedTime = Time.time - preparationStartTime;

        return Mathf.Max(
            0f,
            patienceRemaining - elapsedTime * patienceSpeed
        );
    }

    // Cliente perdido mientras esta en el mostrador
    public static void RegisterCounterLoss()
    {
        customersLost++;

        Debug.Log(
            "Cliente perdido. Total del dia: " + customersLost
        );
    }

    // Cliente perdido mientras estamos en cocina
    public static void MarkLost()
    {
        if (!hasOrder || orderDelivered || orderLost)
            return;

        orderLost = true;
    }

    // Procesar resultado al regresar al restaurante
    public static void ProcessReturn()
    {
        if (!hasOrder)
            return;

        if (orderDelivered)
        {
            customersServed++;

            Debug.Log(
                "Cliente atendido. Total del dia: " +
                customersServed
            );
        }
        else if (orderLost)
        {
            customersLost++;

            Debug.Log(
                "Cliente perdido en cocina. Total del dia: " +
                customersLost
            );
        }

        ClearOrder();
    }

    // Se ejecuta al comenzar el siguiente dia
    public static void ResetDailyCounters()
    {
        customersServed = 0;
        customersLost = 0;
    }

    public static void ClearOrder()
    {
        hasOrder = false;
        orderDelivered = false;
        orderLost = false;

        recipes = null;
        quantities = null;

        customerName = "";
        customerSprite = null;

        patienceRemaining = 0f;
        maxPatience = 0f;
        preparationStartTime = 0f;
        patienceSpeed = 1f;
    }
}
