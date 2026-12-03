using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DaySummaryUI : MonoBehaviour
{
    [Header("UI del Resumen")]
    [SerializeField] private GameObject panelResumen;
    [SerializeField] private TMP_Text textoGananciaBruta;
    [SerializeField] private TMP_Text textoGastos;
    [SerializeField] private TMP_Text textoGananciaReal;
    [SerializeField] private Button botonSiguienteDia;
    [SerializeField] private Button botonVolverMenuPrincipal;

    private void Start()
    {
        panelResumen.SetActive(false);
        
        if (DayFlowManager.Instance != null)
        {
            DayFlowManager.Instance.OnDayCompleted += MostrarResumen;

            if (DayFlowManager.Instance.IsDayCompleted)
                MostrarResumen();
        }

        if (botonVolverMenuPrincipal != null)
            botonVolverMenuPrincipal.onClick.AddListener(VolverAlMenuPrincipal);
    }

    private void OnDestroy()
    {
        if (DayFlowManager.Instance != null)
            DayFlowManager.Instance.OnDayCompleted -= MostrarResumen;

        if (botonVolverMenuPrincipal != null)
            botonVolverMenuPrincipal.onClick.RemoveListener(VolverAlMenuPrincipal);
    }

    private void MostrarResumen()
    {
        if (panelResumen == null)
        {
            Debug.LogError("DaySummaryUI: falta asignar el panel de resumen.", this);
            return;
        }

        panelResumen.SetActive(true);

        if (EconomyManager.Instance == null)
        {
            Debug.LogError("DaySummaryUI: EconomyManager no está disponible.", this);
            return;
        }

        int bruto = EconomyManager.Instance.DailyEarnings;
        int gastos = EconomyManager.Instance.DailyExpenses;
        int real = bruto - gastos;

        textoGananciaBruta.text = $"Ingresos: ${bruto}";
        textoGastos.text = $"Gastos: -${gastos}";
        textoGananciaReal.text = $"Ganancia Real: ${real}";

        botonSiguienteDia.onClick.RemoveAllListeners();
        botonSiguienteDia.onClick.AddListener(VolverAlRestaurante);
    }


    public void VolverAlMenuPrincipal()
    {
        FinalizarJornada("SC_MainMenu");
    }

    public void VolverAlRestaurante()
    {
        FinalizarJornada("SC_Restaurant");
    }

    private void FinalizarJornada(string escenaDestino)
    {
        if (DayFlowManager.Instance == null ||
            EconomyManager.Instance == null)
            return;

        if (!DayFlowManager.Instance.IsDayCompleted)
            return;

        EconomyManager.Instance.ResetDailyStats();
        DayFlowManager.Instance.AdvanceToNextDay();

        panelResumen.SetActive(false);

        SceneManager.LoadScene(escenaDestino);
    }

}