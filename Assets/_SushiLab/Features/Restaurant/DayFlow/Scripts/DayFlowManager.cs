using System;
using UnityEngine;

public class DayFlowManager : MonoBehaviour
{
    public static DayFlowManager Instance { get; private set; }

    [Header("Configuración de Días")]
    [SerializeField] private int currentDay = 1;
    [SerializeField] private int currentOrdersCompleted = 0;
    [SerializeField] private int targetOrdersForToday = 5;

    // Eventos para que la UI se entere de los cambios
    public event Action<int> OnDayChanged; // (nuevo día)
    public event Action<int, int> OnOrderProgressChanged; // (completadas, meta)
    public event Action OnDayCompleted;

    public int CurrentDay => currentDay;
    public int CurrentOrders => currentOrdersCompleted;
    public int TargetOrders => targetOrdersForToday;
    public bool IsDayCompleted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Cargar el día desde PlayerPrefs (o de tu SaveSystem)
        currentDay = PlayerPrefs.GetInt("Game_CurrentDay", 1);
        CalculateTargetOrders();
    }

    private void CalculateTargetOrders()
    {
        targetOrdersForToday = 5;
        currentOrdersCompleted = 0;
        IsDayCompleted = false;
        OnOrderProgressChanged?.Invoke(currentOrdersCompleted, targetOrdersForToday);
    }

    // Se llama desde el TestOrderValidator o CustomerManager cuando un cliente se va satisfecho
    public void RegisterOrderCompleted()
    {
        if (IsDayCompleted || currentOrdersCompleted >= targetOrdersForToday)
            return;

        currentOrdersCompleted++;
        OnOrderProgressChanged?.Invoke(currentOrdersCompleted, targetOrdersForToday);

        if (currentOrdersCompleted >= targetOrdersForToday)
        {
            IsDayCompleted = true;
            Debug.Log("¡Día terminado! Mostrando resumen...");
            OnDayCompleted?.Invoke();
        }
    }

    public void AdvanceToNextDay()
    {
        currentDay++;
        PlayerPrefs.SetInt("Game_CurrentDay", currentDay);
        PlayerPrefs.Save();
        
        CalculateTargetOrders();
        OnDayChanged?.Invoke(currentDay);
    }


    public void RestartCurrentDay()
    {
        CustomerOrderSession.ClearOrder();
        CustomerOrderSession.ResetDailyCounters();

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.ResetDailyStats();

        CalculateTargetOrders();

        Debug.Log("Jornada reiniciada. Día " + currentDay);
    }

}