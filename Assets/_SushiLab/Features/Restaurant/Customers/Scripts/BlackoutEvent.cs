
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class BlackoutEvent : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerExitHandler
{
    [Header("Referencias")]
    public CustomerManager customerManager;
    public TMP_Text timerText;

    [Header("Configuracion")]
    public int minimumTime = 5;
    public int maximumTime = 8;
    public float timeToStart = 5f;
    public float loseLimit = 10f;

    private float remainingTime;
    private float startTimer;

    private bool eventActive = false;
    private bool isHolding = false;
    private bool hasStarted = false;

    public void BeginEvent()
    {
        // Numero entero aleatorio entre 5 y 8
        remainingTime = Random.Range(
            minimumTime,
            maximumTime + 1
        );

        startTimer = timeToStart;

        eventActive = true;
        isHolding = false;
        hasStarted = false;

        UpdateTimerText();

        Debug.Log(
            "APAGON INICIADO. Tiempo: " +
            remainingTime
        );
    }

    void Update()
    {
        if (!eventActive)
            return;

        // Tiene 5 segundos para empezar a presionar
        if (!hasStarted)
        {
            startTimer -= Time.deltaTime;

            if (startTimer <= 0f)
            {
                LoseEvent();
                return;
            }
        }

        if (isHolding)
        {
            // Mientras presiona, el contador baja
            remainingTime -= Time.deltaTime;
        }
        else if (hasStarted)
        {
            // Cuando suelta, el contador sube
            remainingTime += Time.deltaTime;
        }

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerText();
            WinEvent();
            return;
        }

        if (remainingTime >= loseLimit)
        {
            remainingTime = loseLimit;
            UpdateTimerText();
            LoseEvent();
            return;
        }

        UpdateTimerText();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!eventActive)
            return;

        isHolding = true;
        hasStarted = true;

        Debug.Log("FOQUITO PRESIONADO");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!eventActive)
            return;

        isHolding = false;

        Debug.Log("FOQUITO SOLTADO");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!eventActive)
            return;

        isHolding = false;
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            // Mostrar segundos enteros
            int seconds = Mathf.CeilToInt(
                Mathf.Max(0f, remainingTime)
            );

            timerText.text = seconds + " s";
        }
    }

    void WinEvent()
    {
        eventActive = false;
        isHolding = false;

        Debug.Log("APAGON SUPERADO");

        if (customerManager != null)
            customerManager.FinishBlackout(true);
    }

    void LoseEvent()
    {
        eventActive = false;
        isHolding = false;

        Debug.Log("APAGON FALLIDO");

        if (customerManager != null)
            customerManager.FinishBlackout(false);
    }

    public void CancelEvent()
    {
        eventActive = false;
        isHolding = false;
        hasStarted = false;
    }
}
