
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

    [Header("Estadisticas de Clientes")]
    [SerializeField] private TMP_Text textoAtendidos;
    [SerializeField] private TMP_Text textoPerdidos;

    [Header("Resumen de Eventos")]
    [SerializeField] private TMP_Text textoEventos;

    private void Start()
    {
        if (panelResumen != null)
            panelResumen.SetActive(false);

        if (DayFlowManager.Instance != null)
        {
            DayFlowManager.Instance.OnDayCompleted +=
                MostrarResumen;

            if (DayFlowManager.Instance.IsDayCompleted)
                MostrarResumen();
        }

        if (botonVolverMenuPrincipal != null)
        {
            botonVolverMenuPrincipal.onClick.AddListener(
                VolverAlMenuPrincipal
            );
        }
    }

    private void OnDestroy()
    {
        if (DayFlowManager.Instance != null)
        {
            DayFlowManager.Instance.OnDayCompleted -=
                MostrarResumen;
        }

        if (botonVolverMenuPrincipal != null)
        {
            botonVolverMenuPrincipal.onClick.RemoveListener(
                VolverAlMenuPrincipal
            );
        }

        if (botonSiguienteDia != null)
        {
            botonSiguienteDia.onClick.RemoveListener(
                VolverAlRestaurante
            );
        }
    }

    private void MostrarResumen()
    {
        if (panelResumen == null)
        {
            Debug.LogError(
                "DaySummaryUI: falta el panel de resumen.",
                this
            );
            return;
        }

        panelResumen.SetActive(true);

        if (textoAtendidos != null)
        {
            textoAtendidos.text =
                "Atendidos: " +
                (
                    CustomerOrderSession.customersServed +
                    (CustomerOrderSession.hasOrder &&
                    CustomerOrderSession.orderDelivered ? 1 : 0)
                );
        }

        if (textoPerdidos != null)
        {
            textoPerdidos.text =
                "Perdidos: " +
                CustomerOrderSession.customersLost;
        }

        if (textoEventos != null)
        {
            int gatos = CustomerOrderSession.distractedCompleted;
            int vip = CustomerOrderSession.vipCompleted;
            int apagones = CustomerOrderSession.blackoutsCompleted;

            if (CustomerOrderSession.hasOrder &&
                CustomerOrderSession.orderDelivered &&
                CustomerOrderSession.isVipOrder)
            {
                vip++;
            }

            textoEventos.text =
                "EVENTOS ESPECIALES\n" +
                "Gato distraido: " + gatos +
                "     Michi VIP: " + vip +
                "     Apagon: " + apagones;
        }


        if (EconomyManager.Instance == null)
        {
            Debug.LogError(
                "DaySummaryUI: no se encontro EconomyManager.",
                this
            );
            return;
        }

        int bruto = EconomyManager.Instance.DailyEarnings;
        int gastos = EconomyManager.Instance.DailyExpenses;
        int real = bruto - gastos;

        if (textoGananciaBruta != null)
            textoGananciaBruta.text = $"${bruto}";

        if (textoGastos != null)
            textoGastos.text = $"-${gastos}";

        if (textoGananciaReal != null)
            textoGananciaReal.text = $"${real}";

        if (botonSiguienteDia != null)
        {
            botonSiguienteDia.onClick.RemoveListener(
                VolverAlRestaurante
            );

            botonSiguienteDia.onClick.AddListener(
                VolverAlRestaurante
            );
        }

        Debug.Log(
            "RESUMEN DEL DIA | Atendidos: " +
            CustomerOrderSession.customersServed +
            " | Perdidos: " +
            CustomerOrderSession.customersLost
        );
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
        {
            return;
        }

        if (!DayFlowManager.Instance.IsDayCompleted)
            return;

        // Reiniciar los datos diarios de Valentina
        EconomyManager.Instance.ResetDailyStats();

        // Avanzar al siguiente dia
        DayFlowManager.Instance.AdvanceToNextDay();

        // Reiniciar nuestros contadores diarios
        CustomerOrderSession.ResetDailyCounters();

        if (panelResumen != null)
            panelResumen.SetActive(false);

        SceneManager.LoadScene(escenaDestino);
    }
}
