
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

    public static bool isVipOrder = false;

    public static int customersServed = 0;
    public static int customersLost = 0;

    public static int distractedCompleted = 0;
    public static int vipCompleted = 0;
    public static int blackoutsCompleted = 0;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForPlay()
    {
        customersServed = 0;
        customersLost = 0;

        distractedCompleted = 0;
        vipCompleted = 0;
        blackoutsCompleted = 0;

        ClearOrder();
    }


    public static void SaveOrder(
        RecipeData[] orderRecipes,
        int[] orderQuantities,
        string name,
        Sprite sprite,
        float patience,
        float patienceMaximum,
        float speed = 1f,
        bool vip = false)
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

        // Guardar si es un pedido VIP
        isVipOrder = vip;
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

    public static void RegisterCounterLoss()
    {
        customersLost++;

        Debug.Log(
            "Cliente perdido. Total del dia: " +
            customersLost
        );
    }

    public static void MarkLost()
    {
        if (!hasOrder || orderDelivered || orderLost)
            return;

        orderLost = true;
    }

    public static void ProcessReturn()
    {
        if (!hasOrder)
            return;

        if (orderDelivered)
        {
            customersServed++;

            if (isVipOrder)
            {
                vipCompleted++;
                Debug.Log("Michi VIP atendido: " + vipCompleted);
            }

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

    public static void ResetDailyCounters()
    {
        customersServed = 0;
        customersLost = 0;

        distractedCompleted = 0;
        vipCompleted = 0;
        blackoutsCompleted = 0;
    }


    public static void ClearOrder()
    {
        hasOrder = false;
        orderDelivered = false;
        orderLost = false;
        isVipOrder = false;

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
