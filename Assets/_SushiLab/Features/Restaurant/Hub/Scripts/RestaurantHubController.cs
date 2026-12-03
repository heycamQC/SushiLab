
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RestaurantHubController : MonoBehaviour
{
    [Header("Panel de administracion")]
    [SerializeField] private GameObject panelTablet;

    [Header("Aplicaciones de la tablet")]
    [SerializeField] private GameObject panelApplications;
    [SerializeField] private GameObject panelInventory;

    [Header("Textos del restaurante")]
    [SerializeField] private TMP_Text currentDayText;
    [SerializeField] private TMP_Text tabletDayText;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text startDayText;

    private EconomyManager economyManager;
    private DayFlowManager dayFlowManager;

    private void Start()
    {
        CloseTablet();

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

    private void OnDestroy()
    {
        if (economyManager != null)
            economyManager.OnBalanceChanged -= RefreshBalance;

        if (dayFlowManager != null)
            dayFlowManager.OnDayChanged -= RefreshDay;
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
        SceneManager.LoadScene("SC_Arcade");
    }

    public void OpenInventory()
    {
        panelApplications.SetActive(false);
        panelInventory.SetActive(true);
    }

    public void OpenApplications()
    {
        panelInventory.SetActive(false);
        panelApplications.SetActive(true);
    }
    public void OpenDecoration()
    {
        SceneManager.LoadScene("SC_Decorator");
    }
}
