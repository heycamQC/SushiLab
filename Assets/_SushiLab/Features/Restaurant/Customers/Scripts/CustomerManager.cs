
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour
{
    [Header("Recetas")]
    public RecipeData[] recipes;
    public Sprite[] recipeSprites;

    [Header("UI Cliente")]
    public TMP_Text customerNameText;
    public Image customerImage;
    public Slider patienceSlider;
    public TMP_Text sushiDollarsText;

    [Header("Clientes")]
    public Sprite[] customerSprites;

    public string[] customerNames =
    {
        "Mochi",
        "Nori",
        "Yuki",
        "Miso",
        "Tama",
        "Kiko",
        "Haru",
        "Sora",
        "Momo",
        "Katsu"
    };

    [Header("UI Pedido")]
    public GameObject[] orderSlots;
    public Image[] orderImages;
    public TMP_Text[] orderQtyTexts;

    [Header("Progresion")]
    [Min(1)]
    public int currentDay = 1;

    [Header("Dificultad")]
    public int maxDistinctRecipes = 1;
    public int maxTotalPortions = 1;
    public float maxPatience = 90f;

    [Header("Evento Gato Distraido")]
    public GameObject distractedPanel;
    public TMP_Text distractedMessage;
    public float distractedDuration = 4f;

    [Range(0, 100)]
    public int distractedChance = 20;

    private float currentPatience;
    private int[] currentOrderCounts;

    private int lastCustomerSprite = -1;
    private int lastCustomerName = -1;

    private bool isDistracted = false;
    private bool doublePatienceSpeed = false;
    private bool eventUsedThisCustomer = false;

    private float distractedTimer;

    private void OnEnable()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnBalanceChanged += UpdateSushiDollarsText;
            UpdateSushiDollarsText(EconomyManager.Instance.Balance);
        }
    }

    private void OnDisable()
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnBalanceChanged -= UpdateSushiDollarsText;
    }

    void Start()
    {
        if (EconomyManager.Instance != null)
            UpdateSushiDollarsText(EconomyManager.Instance.Balance);

        currentOrderCounts = new int[recipes.Length];

        SetupOrderIcons();

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        if (CustomerOrderSession.orderDelivered)
        {
            Debug.Log("¡Pedido entregado correctamente!");
        }

        CustomerOrderSession.ClearOrder();

        ConfigureDifficulty();

        if (DayFlowManager.Instance != null &&
            DayFlowManager.Instance.IsDayCompleted)
        {
            return;
        }

        NewCustomer();
    }

    private void UpdateSushiDollarsText(int balance)
    {
        if (sushiDollarsText != null)
            sushiDollarsText.text = "$ " + balance;
    }

    void Update()
    {
        if (DayFlowManager.Instance != null &&
            DayFlowManager.Instance.IsDayCompleted)
        {
            return;
        }

        if (recipes.Length == 0 || maxPatience <= 0f)
            return;

        // Mientras el gatito esta distraido
        if (isDistracted)
        {
            distractedTimer -= Time.deltaTime;

            if (distractedMessage != null)
            {
                distractedMessage.text =
                    "¡MICHI DISTRAIDO! Toca la campana para continuar. Tiempo: " +
                    Mathf.CeilToInt(
                        Mathf.Max(0f, distractedTimer)
                    ) + "s";
            }

            // Se acabo el tiempo y no tocaron la campana
            if (distractedTimer <= 0f)
            {
                FailDistractedEvent();
            }

            return;
        }

        // Paciencia normal o al doble
        float patienceSpeed = doublePatienceSpeed ? 2f : 1f;

        currentPatience -=
            Time.deltaTime * patienceSpeed;

        patienceSlider.value =
            Mathf.Clamp01(currentPatience / maxPatience);

        if (currentPatience <= 0f)
        {
            Debug.Log("El cliente se fue.");
            NewCustomer();
        }
    }

    void ConfigureDifficulty()
    {
        if (DayFlowManager.Instance != null)
            currentDay = DayFlowManager.Instance.CurrentDay;

        if (currentDay <= 10)
        {
            maxDistinctRecipes = 1;
            maxTotalPortions = 1;
            maxPatience = 90f;
        }
        else if (currentDay <= 30)
        {
            maxDistinctRecipes = 2;
            maxTotalPortions = 4;
            maxPatience = 75f;
        }
        else
        {
            maxDistinctRecipes = 3;
            maxTotalPortions = 6;
            maxPatience = 60f;
        }
    }

    void SetupOrderIcons()
    {
        for (int i = 0; i < orderImages.Length; i++)
        {
            if (i < recipeSprites.Length &&
                recipeSprites[i] != null)
            {
                orderImages[i].sprite = recipeSprites[i];
                orderImages[i].preserveAspect = true;
            }
        }
    }

    void RandomCustomer()
    {
        if (customerNames.Length > 0)
        {
            int nameIndex;

            do
            {
                nameIndex = Random.Range(
                    0, customerNames.Length
                );
            }
            while (customerNames.Length > 1 &&
                   nameIndex == lastCustomerName);

            lastCustomerName = nameIndex;
            customerNameText.text = customerNames[nameIndex];
        }

        if (customerSprites.Length > 0)
        {
            int spriteIndex;

            do
            {
                spriteIndex = Random.Range(
                    0, customerSprites.Length
                );
            }
            while (customerSprites.Length > 1 &&
                   spriteIndex == lastCustomerSprite);

            lastCustomerSprite = spriteIndex;

            customerImage.sprite = customerSprites[spriteIndex];
            customerImage.preserveAspect = true;
        }
    }

    public void NewCustomer()
    {
        if (DayFlowManager.Instance != null &&
            DayFlowManager.Instance.IsDayCompleted)
        {
            return;
        }

        if (recipes.Length == 0 || maxTotalPortions < 1)
            return;

        CustomerOrderSession.ClearOrder();

        // Reiniciar el evento anterior
        isDistracted = false;
        doublePatienceSpeed = false;
        eventUsedThisCustomer = false;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        RandomCustomer();

        currentPatience = maxPatience;
        patienceSlider.value = 1f;

        for (int i = 0; i < currentOrderCounts.Length; i++)
        {
            currentOrderCounts[i] = 0;
        }

        GenerateRandomOrder();
        RefreshOrderUI();
        PrintOrderToConsole();

        // Eventos solo desde el dia 30
        if (currentDay >= 30)
        {
            int chance = Random.Range(0, 100);

            if (chance < distractedChance)
                TriggerDistractedEvent();
        }
    }

    void GenerateRandomOrder()
    {
        int distinctLimit = Mathf.Min(
            recipes.Length,
            maxDistinctRecipes,
            maxTotalPortions
        );

        distinctLimit = Mathf.Max(1, distinctLimit);

        int distinctCount = Random.Range(
            1, distinctLimit + 1
        );

        List<int> availableIndices = new List<int>();

        for (int i = 0; i < recipes.Length; i++)
            availableIndices.Add(i);

        List<int> chosenIndices = new List<int>();

        for (int i = 0; i < distinctCount; i++)
        {
            int randomIndex = Random.Range(
                0, availableIndices.Count
            );

            int recipeIndex = availableIndices[randomIndex];

            chosenIndices.Add(recipeIndex);
            availableIndices.RemoveAt(randomIndex);
        }

        foreach (int index in chosenIndices)
            currentOrderCounts[index] = 1;

        int maxPossiblePortions = Mathf.Min(
            maxTotalPortions,
            distinctCount * 3
        );

        int totalPortions = Random.Range(
            distinctCount,
            maxPossiblePortions + 1
        );

        int remainingPortions = totalPortions - distinctCount;

        while (remainingPortions > 0)
        {
            List<int> recipesWithSpace = new List<int>();

            foreach (int index in chosenIndices)
            {
                if (currentOrderCounts[index] < 3)
                    recipesWithSpace.Add(index);
            }

            if (recipesWithSpace.Count == 0)
                break;

            int randomIndex = Random.Range(
                0, recipesWithSpace.Count
            );

            int recipeIndex = recipesWithSpace[randomIndex];

            currentOrderCounts[recipeIndex]++;
            remainingPortions--;
        }
    }

    void RefreshOrderUI()
    {
        for (int i = 0; i < orderSlots.Length; i++)
        {
            bool hasOrder =
                i < currentOrderCounts.Length &&
                currentOrderCounts[i] > 0;

            orderSlots[i].SetActive(hasOrder);

            if (hasOrder)
            {
                orderQtyTexts[i].text =
                    "x" + currentOrderCounts[i];
            }
        }
    }

    void PrintOrderToConsole()
    {
        string message = "Nuevo pedido: ";

        for (int i = 0; i < recipes.Length; i++)
        {
            if (currentOrderCounts[i] > 0)
            {
                message += recipes[i].displayName +
                    " x" + currentOrderCounts[i] + " | ";
            }
        }

        Debug.Log(message);
    }

    // ACTIVAR GATO DISTRAIDO
    [ContextMenu("TEST - Activar gato distraido")]
    public void TriggerDistractedEvent()
    {
        if (!Application.isPlaying)
            return;

        if (isDistracted || eventUsedThisCustomer)
            return;

        eventUsedThisCustomer = true;
        isDistracted = true;

        distractedTimer = distractedDuration;

        if (distractedPanel != null)
            distractedPanel.SetActive(true);

        Debug.Log("¡Evento Gato Distraido activado!");
    }

    // BOTON CAMPANITA - EXITO
    public void RingBell()
    {
        if (!isDistracted)
            return;

        isDistracted = false;
        doublePatienceSpeed = false;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        Debug.Log(
            "¡El gatito volvio a prestar atencion! " +
            "Propina extra pendiente de conectar."
        );
    }

    // FALLA DEL EVENTO
    void FailDistractedEvent()
    {
        isDistracted = false;
        doublePatienceSpeed = true;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        Debug.Log(
            "¡No tocaste la campanita! " +
            "La paciencia baja al doble."
        );
    }

    public void PrepareOrder()
    {
        if (currentOrderCounts == null)
        {
            Debug.LogError("No se puede preparar: el pedido del cliente aún no está listo.");
            return;
        }

        if (currentPatience <= 0f)
        {
            Debug.Log("No se puede preparar: el cliente ya se fue.");
            return;
        }

        if (isDistracted)
        {
            Debug.Log("No se puede preparar todavía: toca la campana para atender al cliente.");
            return;
        }

        CustomerOrderSession.SaveOrder(
            recipes,
            currentOrderCounts,
            customerNameText.text,
            customerImage.sprite,
            currentPatience,
            maxPatience
        );

        Debug.Log("Entrando a preparar el pedido.");

        SceneManager.LoadScene(
            "SC_CustomerPreparation_Test"
        );
    }
}
