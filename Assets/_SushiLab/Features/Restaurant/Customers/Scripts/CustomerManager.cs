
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
        "Mochi", "Nori", "Yuki", "Miso", "Tama",
        "Kiko", "Haru", "Sora", "Momo", "Katsu"
    };

    [Header("UI Pedido")]
    public GameObject[] orderSlots;
    public Image[] orderImages;
    public TMP_Text[] orderQtyTexts;

    [Header("Progresion")]
    [Min(1)]
    public int currentDay = 1;

    [Header("Dificultad automatica")]
    public int maxDistinctRecipes = 1;
    public int minTotalPortions = 1;
    public int maxTotalPortions = 2;
    public float maxPatience = 90f;

    [Header("Evento Gato Distraido")]
    public GameObject distractedPanel;
    public TMP_Text distractedMessage;
    public TMP_Text distractedInstructions;

    public float distractedDuration = 4f;

    [Range(0, 100)]
    public int distractedChance = 12;

    [Header("Toques de campanita")]
    public int minBellTaps = 5;
    public int maxBellTaps = 10;

    private int requiredBellTaps;
    private int currentBellTaps;

    private float currentPatience;
    private int[] currentOrderCounts;

    private int lastCustomerSprite = -1;
    private int lastCustomerName = -1;

    private bool isDistracted = false;
    private bool doublePatienceSpeed = false;
    private bool eventUsedThisCustomer = false;

    private float distractedTimer;


    [Header("Evento Michi VIP")]
    public Sprite vipSprite;
    public string vipName = "Michi VIP";

    [Range(0, 100)]
    public int vipChance = 10;

    public int vipStartDay = 15;

    private bool isVipCustomer = false;

    public GameObject vipPanel;

    [Header("Evento Apagon Temporal")]
    public GameObject blackoutPanel;
    public BlackoutEvent blackoutEvent;

    public int blackoutStartDay = 20;

    [Range(0, 100)]
    public int blackoutChance = 10;

    public float blackoutPenalty = 15f;

    private bool isBlackoutActive = false;

    private void OnEnable()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnBalanceChanged +=
                UpdateSushiDollarsText;

            UpdateSushiDollarsText(
                EconomyManager.Instance.Balance
            );
        }
    }

    private void OnDisable()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnBalanceChanged -=
                UpdateSushiDollarsText;
        }
    }

    void Start()
    {
        if (recipes == null || recipes.Length == 0)
        {
            Debug.LogError(
                "CustomerManager: faltan recetas en Inspector."
            );
            return;
        }

        if (EconomyManager.Instance != null)
        {
            UpdateSushiDollarsText(
                EconomyManager.Instance.Balance
            );
        }

        currentOrderCounts = new int[recipes.Length];


        // Registrar resultado al volver de cocina.
        CustomerOrderSession.ProcessReturn();

        ConfigureDifficulty();

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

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

        if (currentOrderCounts == null)
            return;

        // EVENTO GATO DISTRAIDO
        if (isDistracted)
        {
            distractedTimer -= Time.deltaTime;

            if (distractedTimer <= 0f)
            {
                FailDistractedEvent();
                return;
            }

            UpdateDistractedMessage();

            // La paciencia se congela durante el evento.
            return;
        }

        // PACIENCIA DEL CLIENTE
        float speed = doublePatienceSpeed ? 2f : 1f;

        currentPatience -= Time.deltaTime * speed;

        if (patienceSlider != null)
        {
            patienceSlider.value = Mathf.Clamp01(
                currentPatience / maxPatience
            );
        }

        if (currentPatience <= 0f)
        {
            Debug.Log("Cliente perdido en mostrador.");

            CustomerOrderSession.RegisterCounterLoss();
            NewCustomer();
        }
    }

    void ConfigureDifficulty()
    {
        if (DayFlowManager.Instance != null)
        {
            currentDay = DayFlowManager.Instance.CurrentDay;
        }

        if (currentDay <= 5)
        {
            maxDistinctRecipes = 1;
            minTotalPortions = 1;
            maxTotalPortions = 2;
            maxPatience = 90f;
        }
        else if (currentDay <= 10)
        {
            maxDistinctRecipes = 2;
            minTotalPortions = 1;
            maxTotalPortions = 3;
            maxPatience = 85f;
        }
        else if (currentDay <= 15)
        {
            maxDistinctRecipes = 2;
            minTotalPortions = 2;
            maxTotalPortions = 4;
            maxPatience = 80f;
        }
        else if (currentDay <= 20)
        {
            maxDistinctRecipes = 2;
            minTotalPortions = 2;
            maxTotalPortions = 4;
            maxPatience = 75f;
        }
        else if (currentDay <= 25)
        {
            maxDistinctRecipes = 3;
            minTotalPortions = 2;
            maxTotalPortions = 5;
            maxPatience = 70f;
        }
        else if (currentDay <= 30)
        {
            maxDistinctRecipes = 3;
            minTotalPortions = 3;
            maxTotalPortions = 5;
            maxPatience = 65f;
        }
        else
        {
            maxDistinctRecipes = 3;
            minTotalPortions = 3;
            maxTotalPortions = 6;
            maxPatience = 60f;
        }

        Debug.Log(
            "DIA " + currentDay +
            " | Recetas max: " + maxDistinctRecipes +
            " | Porciones: " + minTotalPortions +
            "-" + maxTotalPortions +
            " | Paciencia: " + maxPatience + "s"
        );
    }

    void SetupOrderIcons()
    {
        for (int i = 0; i < orderImages.Length; i++)
        {
            if (i < recipeSprites.Length &&
                orderImages[i] != null &&
                recipeSprites[i] != null)
            {
                orderImages[i].sprite = recipeSprites[i];
                orderImages[i].preserveAspect = true;
            }
        }
    }

    void RandomCustomer()
    {
        if (customerNames != null &&
            customerNames.Length > 0)
        {
            int index = Random.Range(
                0, customerNames.Length
            );

            if (customerNames.Length > 1 &&
                index == lastCustomerName)
            {
                index = (index + 1) % customerNames.Length;
            }

            lastCustomerName = index;

            if (customerNameText != null)
                customerNameText.text = customerNames[index];
        }

        if (customerSprites != null &&
            customerSprites.Length > 0)
        {
            int index = Random.Range(
                0, customerSprites.Length
            );

            if (customerSprites.Length > 1 &&
                index == lastCustomerSprite)
            {
                index = (index + 1) % customerSprites.Length;
            }

            lastCustomerSprite = index;

            if (customerImage != null)
            {
                customerImage.sprite = customerSprites[index];
                customerImage.preserveAspect = true;
            }
        }
    }

        
        
    void SetVIPCustomer()
    {
        isVipCustomer = true;

        if (customerNameText != null)
            customerNameText.text = vipName;

        if (customerImage != null && vipSprite != null)
        {
            customerImage.sprite = vipSprite;
            customerImage.preserveAspect = true;
        }

        if (vipPanel != null)
            vipPanel.SetActive(true);

        for (int i = 0; i < currentOrderCounts.Length; i++)
        {
            currentOrderCounts[i] = 0;
        }

        GenerateRandomOrder();
        RefreshOrderUI();
        PrintOrderToConsole();

        Debug.Log("¡Michi VIP llegó con un pedido grande!");
    }


    public void NewCustomer()
    {
        if (DayFlowManager.Instance != null &&
            DayFlowManager.Instance.IsDayCompleted)
        {
            return;
        }

        if (currentOrderCounts == null)
            return;

        CustomerOrderSession.ClearOrder();

        isDistracted = false;
        doublePatienceSpeed = false;
        eventUsedThisCustomer = false;
        isVipCustomer = false;

        if (vipPanel != null)
            vipPanel.SetActive(false);

        currentBellTaps = 0;
        requiredBellTaps = 0;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        RandomCustomer();

        currentPatience = maxPatience;

        if (patienceSlider != null)
            patienceSlider.value = 1f;

        for (int i = 0; i < currentOrderCounts.Length; i++)
            currentOrderCounts[i] = 0;

        GenerateRandomOrder();
        RefreshOrderUI();
        PrintOrderToConsole();

        isBlackoutActive = false;

        if (blackoutEvent != null)
            blackoutEvent.CancelEvent();

        if (blackoutPanel != null)
            blackoutPanel.SetActive(false);

        if (currentDay >= vipStartDay &&
            Random.Range(0, 100) < vipChance)
        {
            SetVIPCustomer();
        }
        else if (currentDay >= 10 &&
                Random.Range(0, 100) < distractedChance)
        {
            TriggerDistractedEvent();
        }
        else if (currentDay >= blackoutStartDay &&
                Random.Range(0, 100) < blackoutChance)
        {
            TriggerBlackoutEvent();
        }

    }

    void GenerateRandomOrder()
    {
        List<int> available = new List<int>();

        for (int i = 0; i < recipes.Length; i++)
        {
            if (recipes[i] == null)
                continue;

            if (recipes[i].unlockDay > currentDay)
                continue;

            available.Add(i);
        }

        if (available.Count == 0)
            return;

        
        int maxDistinct = Mathf.Min(
            isVipCustomer ? 3 : maxDistinctRecipes,
            isVipCustomer ? 6 : maxTotalPortions,
            available.Count
        );

        int minDistinct = isVipCustomer
            ? Mathf.Min(2, maxDistinct)
            : 1;

        int distinct = Random.Range(
            minDistinct, maxDistinct + 1
        );

        List<int> chosen = new List<int>();

        for (int i = 0; i < distinct; i++)
        {
            int pick = Random.Range(
                0, available.Count
            );

            chosen.Add(available[pick]);
            available.RemoveAt(pick);
        }

        foreach (int index in chosen)
            currentOrderCounts[index] = 1;


        int maximum = Mathf.Min(
            isVipCustomer ? 6 : maxTotalPortions,
            distinct * 3
        );

        int minimum = Mathf.Min(
            maximum,
            Mathf.Max(
                isVipCustomer ? 5 : minTotalPortions,
                distinct
            )
        );

        int total = Random.Range(
            minimum,
            maximum + 1
        );

        int extras = total - distinct;

        while (extras > 0)
        {
            List<int> withSpace = new List<int>();

            foreach (int index in chosen)
            {
                if (currentOrderCounts[index] < 3)
                    withSpace.Add(index);
            }

            if (withSpace.Count == 0)
                break;

            int chosenIndex = withSpace[
                Random.Range(0, withSpace.Count)
            ];

            currentOrderCounts[chosenIndex]++;
            extras--;
        }
    }


    void RefreshOrderUI()
    {
        // Ocultar todos los espacios del pedido.
        foreach (GameObject slot in orderSlots)
        {
            if (slot != null)
                slot.SetActive(false);
        }

        int slotIndex = 0;

        // Mostrar únicamente las recetas solicitadas.
        for (int i = 0; i < recipes.Length; i++)
        {
            if (recipes[i] == null ||
                currentOrderCounts[i] <= 0)
                continue;

            if (slotIndex >= orderSlots.Length)
                break;

            if (orderSlots[slotIndex] != null)
                orderSlots[slotIndex].SetActive(true);

            if (slotIndex < orderImages.Length &&
                orderImages[slotIndex] != null)
            {
                orderImages[slotIndex].sprite =
                    recipes[i].displaySprite;

                orderImages[slotIndex].preserveAspect = true;
            }

            if (slotIndex < orderQtyTexts.Length &&
                orderQtyTexts[slotIndex] != null)
            {
                orderQtyTexts[slotIndex].text =
                    "x" + currentOrderCounts[i];
            }

            slotIndex++;
        }
    }


    void PrintOrderToConsole()
    {
        string message = "Nuevo pedido: ";

        for (int i = 0; i < currentOrderCounts.Length; i++)
        {
            if (currentOrderCounts[i] > 0 &&
                recipes[i] != null)
            {
                message += recipes[i].displayName +
                    " x" + currentOrderCounts[i] + " | ";
            }
        }

        Debug.Log(message);
    }

    [ContextMenu("TEST - Activar gato distraido")]
    public void TriggerDistractedEvent()
    {
        if (!Application.isPlaying ||
            isDistracted ||
            eventUsedThisCustomer)
        {
            return;
        }

        eventUsedThisCustomer = true;
        isDistracted = true;

        requiredBellTaps = Random.Range(
            Mathf.Max(1, minBellTaps),
            Mathf.Max(1, minBellTaps) +
                Mathf.Max(0, maxBellTaps - minBellTaps) + 1
        );

        currentBellTaps = 0;
        distractedTimer = distractedDuration;

        if (distractedPanel != null)
            distractedPanel.SetActive(true);

        UpdateDistractedMessage();

        Debug.Log(
            "GATO DISTRAIDO: necesitas " +
            requiredBellTaps + " toques en " +
            distractedDuration + " segundos."
        );
    }

        
    void UpdateDistractedMessage()
    {
        if (distractedMessage != null)
        {
            distractedMessage.text = "¡MICHI DISTRAÍDO!";
        }

        if (distractedInstructions != null)
        {
            distractedInstructions.text =
                "¡Toca la campanita!\n" +
                currentBellTaps + " / " +
                requiredBellTaps + " toques\n" +
                "Tiempo: " +
                Mathf.CeilToInt(
                    Mathf.Max(0f, distractedTimer)
                ) + "s";
        }
    }


    // BOTON CAMPANITA
    public void RingBell()
    {
        if (!isDistracted)
            return;

        // No aceptar toques fuera del tiempo.
        if (distractedTimer <= 0f)
        {
            FailDistractedEvent();
            return;
        }

        currentBellTaps++;

        Debug.Log(
            "Campanita: " + currentBellTaps +
            "/" + requiredBellTaps
        );

        if (currentBellTaps >= requiredBellTaps)
        {
            CompleteDistractedEvent();
        }
        else
        {
            UpdateDistractedMessage();
        }
    }

    // EXITO
    void CompleteDistractedEvent()
    {
        isDistracted = false;
        doublePatienceSpeed = false;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        Debug.Log(
            "¡Gato distraido superado! " +
            "Paciencia normal."
        );
    }

    // FRACASO
    void FailDistractedEvent()
    {
        if (!isDistracted)
            return;

        isDistracted = false;
        doublePatienceSpeed = true;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        Debug.Log(
            "¡Fallaste el evento! " +
            "Paciencia al doble en restaurante y cocina."
        );
    }

    public void PrepareOrder()
    {
        if (currentOrderCounts == null ||
            currentPatience <= 0f ||
            isDistracted ||
            isBlackoutActive)
        {
            return;
        }

        CustomerOrderSession.SaveOrder(
            recipes,
            currentOrderCounts,
            customerNameText != null
                ? customerNameText.text : "",
            customerImage != null
                ? customerImage.sprite : null,
            currentPatience,
            maxPatience,
            doublePatienceSpeed ? 2f : 1f,
            isVipCustomer
        );

        SceneManager.LoadScene(
            "SC_CustomerPreparation_Test"
        );
    }

    [ContextMenu("TEST - Perder cliente mostrador")]
    public void TestLoseCustomer()
    {
        if (!Application.isPlaying)
            return;

        isDistracted = false;

        if (distractedPanel != null)
            distractedPanel.SetActive(false);

        currentPatience = 0f;
    }

    [ContextMenu("TEST - Aplicar dia configurado")]
    public void TestDayDifficulty()
    {
        if (!Application.isPlaying)
            return;

        ConfigureDifficulty();
        NewCustomer();
    }


    [ContextMenu("TEST - Activar Michi VIP")]
    public void TestVIPCustomer()
    {
        if (!Application.isPlaying)
            return;

        if (isDistracted)
        {
            Debug.Log("No se puede activar VIP durante Gato distraido.");
            return;
        }

        SetVIPCustomer();
    }


    [ContextMenu("TEST - Activar Apagon")]
    public void TriggerBlackoutEvent()
    {
        if (!Application.isPlaying)
            return;

        if (isBlackoutActive || isDistracted || isVipCustomer)
            return;

        if (blackoutPanel == null || blackoutEvent == null)
        {
            Debug.LogError(
                "APAGON: faltan referencias en Inspector."
            );
            return;
        }

        isBlackoutActive = true;

        blackoutPanel.SetActive(true);
        blackoutEvent.BeginEvent();

        Debug.Log("¡Se corto la electricidad!");
    }

    public void FinishBlackout(bool success)
    {
        if (!isBlackoutActive)
            return;

        isBlackoutActive = false;

        if (blackoutPanel != null)
            blackoutPanel.SetActive(false);

        if (success)
        {
            Debug.Log("¡Electricidad restaurada!");
        }
        else
        {
            currentPatience = Mathf.Max(
                0f,
                currentPatience - blackoutPenalty
            );

            if (patienceSlider != null)
            {
                patienceSlider.value = Mathf.Clamp01(
                    currentPatience / maxPatience
                );
            }

            Debug.Log(
                "Apagon fallido: -" +
                blackoutPenalty + " segundos de paciencia."
            );
        }
    }

}
