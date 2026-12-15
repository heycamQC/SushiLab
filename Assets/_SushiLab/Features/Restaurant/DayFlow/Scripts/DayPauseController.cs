
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.LightProbeProxyVolume;

public class DayPauseController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text ordersText;

    [SerializeField] private TMP_Text moneyText;
    private EconomyManager economy;

    [Header("Paneles")]
    [SerializeField] private GameObject pauseRoot;
    [SerializeField] private GameObject panelActions;
    [SerializeField] private GameObject panelShop;
    [SerializeField] private GameObject panelConfirmation;

    [Header("Textos")]
    [SerializeField] private TMP_Text pauseInfoText;
    [SerializeField] private TMP_Text confirmationText;


    private bool paused;
    private float previousTimeScale = 1f;

    private string pendingScene;
    private bool restartRequested;

    private DayFlowManager dayFlow;

    private void Start()
    {
        pauseRoot.SetActive(false);

        dayFlow = DayFlowManager.Instance;

        if (dayFlow != null)
        {
            dayFlow.OnDayChanged += HandleDayChanged;
            dayFlow.OnOrderProgressChanged += HandleProgress;
        }

        economy = EconomyManager.Instance;

        if (economy != null)
        {
            economy.OnBalanceChanged += RefreshMoney;
            RefreshMoney(economy.Balance);
        }

        RefreshHUD();
    }

    private void HandleDayChanged(int day)
    {
        RefreshHUD();
    }

    private void HandleProgress(int completed, int target)
    {
        RefreshHUD();
    }

    private void RefreshHUD()
    {
        if (DayFlowManager.Instance == null)
            return;

        int day = DayFlowManager.Instance.CurrentDay;
        int orders = DayFlowManager.Instance.CurrentOrders;
        int target = DayFlowManager.Instance.TargetOrders;

        if (dayText != null)
            dayText.text = $"Día {day}";

        if (ordersText != null)
            ordersText.text = $"{orders}/{target}";

        if (pauseInfoText != null)
            pauseInfoText.text =
                $"Día {day} - {orders}/{target} pedidos";
    }

    public void OpenPause()
    {
        Debug.Log(
       $"PAUSA: Click recibido | paused={paused} | " +
       $"TimeScale={Time.timeScale}"
   );
        if (paused || Time.timeScale <= 0f)
            return;

        if (DayFlowManager.Instance != null &&
            DayFlowManager.Instance.IsDayCompleted)
            return;

        previousTimeScale = Time.timeScale;

        paused = true;
        Time.timeScale = 0f;

        RefreshHUD();

        panelActions.SetActive(true);

        if (panelShop != null)
            panelShop.SetActive(false);

        panelConfirmation.SetActive(false);
        pauseRoot.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!paused)
            return;

        pauseRoot.SetActive(false);
        ReleasePause();
    }

    public void OpenShop()
    {
        if (!paused || panelShop == null)
            return;

        panelActions.SetActive(false);
        panelConfirmation.SetActive(false);
        panelShop.SetActive(true);
    }

    public void CloseShop()
    {
        if (!paused)
            return;

        if (panelShop != null)
            panelShop.SetActive(false);

        panelActions.SetActive(true);
    }

    public void RequestRestart()
    {
        ShowConfirmation(
            "¿Reiniciar la jornada?\n" +
            "Se perderá el progreso de los pedidos.",
            "SC_Customers_Test",
            true
        );
    }

    public void RequestRestaurant()
    {
        ShowConfirmation(
            "¿Volver al restaurante?\n" +
            "Perderás el pedido actual.",
            "SC_Restaurant",
            false
        );
    }

    public void RequestMainMenu()
    {
        ShowConfirmation(
            "¿Salir al menú principal?\n" +
            "Perderás el pedido actual.",
            "SC_MainMenu",
            false
        );
    }

    private void ShowConfirmation(
        string message,
        string destination,
        bool restart)
    {
        if (!paused)
            return;

        pendingScene = destination;
        restartRequested = restart;

        if (confirmationText != null)
            confirmationText.text = message;

        panelActions.SetActive(false);
        panelConfirmation.SetActive(true);
    }

    public void CancelConfirmation()
    {
        panelConfirmation.SetActive(false);
        panelActions.SetActive(true);

        pendingScene = null;
        restartRequested = false;
    }

    public void ConfirmAction()
    {
        if (!paused ||
            string.IsNullOrEmpty(pendingScene))
            return;

        if (!Application.CanStreamedLevelBeLoaded(
            pendingScene))
        {
            Debug.LogError(
                "Escena no disponible: " + pendingScene
            );
            return;
        }

        if (restartRequested)
        {
            if (DayFlowManager.Instance == null)
                return;

            DayFlowManager.Instance.RestartCurrentDay();
        }
        else
        {
            // Registrar el abandono del pedido actual.
            if (CustomerOrderSession.hasOrder)
            {
                CustomerOrderSession.MarkLost();
                CustomerOrderSession.ProcessReturn();
            }
            else if (
                SceneManager.GetActiveScene().name ==
                "SC_Customers_Test")
            {
                CustomerOrderSession.RegisterCounterLoss();
            }

            CustomerOrderSession.ClearOrder();
        }

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.SaveInventory();

        string destination = pendingScene;

        pendingScene = null;
        restartRequested = false;

        ReleasePause();

        SceneManager.LoadScene(destination);
    }

    private void ReleasePause()
    {
        if (!paused)
            return;

        paused = false;
        Time.timeScale = previousTimeScale;
    }

    private void OnDisable()
    {
        ReleasePause();
    }

    private void OnDestroy()
    {

        if (economy != null)
            economy.OnBalanceChanged -= RefreshMoney;

        if (dayFlow != null)
        {
            dayFlow.OnDayChanged -= HandleDayChanged;
            dayFlow.OnOrderProgressChanged -= HandleProgress;
        }

        ReleasePause();
    }
    private void RefreshMoney(int balance)
    {
        if (moneyText != null)
            moneyText.text = $"{balance} SD";
    }
}
