
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class RestaurantHubController : MonoBehaviour
{
    [Header("Panel de administracion")]
    [SerializeField] private GameObject panelTablet;

    [Header("Aplicaciones de la tablet")]
    [SerializeField] private GameObject panelApplications;
    [SerializeField] private GameObject panelInventory;
    [SerializeField] private GameObject panelShop;

    [Header("Textos del restaurante")]
    [SerializeField] private TMP_Text currentDayText;
    [SerializeField] private TMP_Text tabletDayText;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text startDayText;
    [Header("Panel de ingredientes faltantes")]
    [SerializeField] private GameObject preDayPanel;
    [SerializeField] private Transform preDayContent;
    [SerializeField] private MissingIngredientRow rowPrefab;
    [SerializeField] private GameObject emptyMessage;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button backButton;
    [SerializeField] private List<IngredientData> allIngredients;
    [SerializeField, Range(0, 100)] private int lowStockThresholdPercent = 20;

    private EconomyManager economyManager;
    private DayFlowManager dayFlowManager;

    private void Awake()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueDay);

        if (backButton != null)
            backButton.onClick.AddListener(ClosePreDayPanel);
    }

    private void Start()
    {
        if (TabletNavigation.ConsumeReturn())
        {
            OpenTablet();
        }
        else
        {
            CloseTablet();
        }

        if (preDayPanel != null)
            preDayPanel.SetActive(false);

        economyManager = EconomyManager.Instance;
        dayFlowManager = DayFlowManager.Instance;

        if (economyManager != null)
        {
            economyManager.OnBalanceChanged += RefreshBalance;
            RefreshBalance(economyManager.Balance);
        }
        else if (balanceText != null)
        {
            balanceText.text = "--";
        }

        if (dayFlowManager != null)
        {
            dayFlowManager.OnDayChanged += RefreshDay;
            RefreshDay(dayFlowManager.CurrentDay);
        }
        else
        {
            RefreshDay(PlayerPrefs.GetInt("Game_CurrentDay", 1));
        }
    }


    public void OpenPreDayPanel()
    {
        if (preDayPanel == null || preDayContent == null || rowPrefab == null)
        {
            Debug.LogError(
                "RestaurantHubController: asigna el panel, el Content y el prefab de ingredientes faltantes.",
                this
            );
            return;
        }

        if (allIngredients == null)
        {
            Debug.LogError(
                "RestaurantHubController: falta asignar la lista de ingredientes.",
                this
            );
            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError(
                "RestaurantHubController: no se encontro InventoryManager.",
                this
            );
            return;
        }

        int currentDay = DayFlowManager.Instance != null
            ? DayFlowManager.Instance.CurrentDay
            : PlayerPrefs.GetInt("Game_CurrentDay", 1);

        foreach (Transform child in preDayContent)
            Destroy(child.gameObject);

        int missingCount = 0;

        foreach (IngredientData ingredient in allIngredients)
        {
            if (ingredient == null)
                continue;

            // Ignorar ingredientes que todavía están bloqueados.
            if (currentDay < ingredient.unlockDay)
                continue;

            int stockPercent = InventoryManager.Instance
                .GetStockPercent(ingredient.id);

            if (stockPercent < lowStockThresholdPercent)
            {
                MissingIngredientRow row = Instantiate(
                    rowPrefab,
                    preDayContent
                );

                row.Setup(ingredient, stockPercent);
                missingCount++;
            }
        }

        // Si no faltan ingredientes, iniciar directamente.
        if (missingCount == 0)
        {
            preDayPanel.SetActive(false);
            StartDay();
            return;
        }

        // Mostrar el panel únicamente si existe stock bajo.
        if (emptyMessage != null)
            emptyMessage.SetActive(false);

        preDayPanel.SetActive(true);
    }


    private void OnContinueDay()
    {
        if (preDayPanel != null)
            preDayPanel.SetActive(false);

        StartDay();
    }

    private void ClosePreDayPanel()
    {
        if (preDayPanel != null)
            preDayPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (economyManager != null)
            economyManager.OnBalanceChanged -= RefreshBalance;

        if (dayFlowManager != null)
            dayFlowManager.OnDayChanged -= RefreshDay;

        if (continueButton != null)
            continueButton.onClick.RemoveListener(OnContinueDay);

        if (backButton != null)
            backButton.onClick.RemoveListener(ClosePreDayPanel);
    }

    private void RefreshDay(int day)
    {
        if (currentDayText != null)
            currentDayText.text = $"Día {day}";

        if (tabletDayText != null)
            tabletDayText.text = $"Día {day}";

        if (startDayText != null)
            startDayText.text = $"INICIAR DÍA {day}";
    }

    private void RefreshBalance(int balance)
    {
        if (balanceText != null)
            balanceText.text = balance.ToString();
    }

    public void OpenTablet()
    {
        OpenApplications();
        panelTablet.SetActive(true);
    }

    public void CloseTablet()
    {
        panelTablet.SetActive(false);
        OpenApplications();
    }

    public void StartDay()
    {
        if (dayFlowManager == null || economyManager == null)
        {
            Debug.LogWarning(
                "Inicia el juego desde SC_Bootstrap."
            );
            return;
        }

        if (dayFlowManager.IsDayCompleted)
        {
            Debug.LogWarning(
                "La jornada ya esta completada."
            );
            return;
        }

        SceneManager.LoadScene("SC_Customers_Test");
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("SC_MainMenu");
    }

    public void OpenArcade()
    {
        TabletNavigation.OpenFromTablet("SC_Arcade");
    }

    public void OpenInventory()
    {
        panelApplications.SetActive(false);
        panelShop.SetActive(false);
        panelInventory.SetActive(true);
    }
    public void OpenShop()
    {
        panelApplications.SetActive(false);
        panelInventory.SetActive(false);
        panelShop.SetActive(true);
    }

    public void OpenApplications()
    {
        panelInventory.SetActive(false);
        panelShop.SetActive(false);
        panelApplications.SetActive(true);
    }
    public void OpenDecoration()
    {
        TabletNavigation.OpenFromTablet("SC_Decorator");
    }

    public void OpenRecipeBook()
    {
        TabletNavigation.OpenFromTablet("SC_RecipeBook");
    }
}
