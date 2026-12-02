
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class KitchenOrderUI : MonoBehaviour
{
    [Header("Imagenes de los sushis")]
    public Sprite[] recipeSprites;

    [Header("Interfaz del pedido")]
    public GameObject[] orderSlots;
    public Image[] orderImages;
    public TMP_Text[] orderQtyTexts;

    [Header("Paciencia")]
    public Slider patienceSlider;
    public float maxPatience = 30f;

    [Header("Escena del restaurante")]
    public string restaurantSceneName = "SC_Customers_Test";

    private bool returning = false;

    void Start()
    {
        ShowOrder();

        if (CustomerOrderSession.hasOrder)
        {
            // Usar la paciencia maxima del restaurante
            maxPatience = Mathf.Max(
                1f,
                CustomerOrderSession.maxPatience
            );

            patienceSlider.minValue = 0f;
            patienceSlider.maxValue = 1f;

            patienceSlider.value = Mathf.Clamp01(
                CustomerOrderSession.GetRemainingPatience() / maxPatience
            );
        }
    }

    void Update()
    {
        if (!CustomerOrderSession.hasOrder || returning)
            return;

        float remaining =
            CustomerOrderSession.GetRemainingPatience();

        patienceSlider.value =
            Mathf.Clamp01(remaining / maxPatience);

        if (remaining <= 0f)
        {
            returning = true;

            Debug.Log("El cliente se fue mientras preparabas.");

            CustomerOrderSession.ClearOrder();

            SceneManager.LoadScene(restaurantSceneName);
        }
    }

    void ShowOrder()
    {
        if (!CustomerOrderSession.hasOrder)
        {
            Debug.Log("No hay un pedido activo.");

            for (int i = 0; i < orderSlots.Length; i++)
            {
                orderSlots[i].SetActive(false);
            }

            return;
        }

        int[] quantities = CustomerOrderSession.quantities;

        for (int i = 0; i < orderSlots.Length; i++)
        {
            bool requested =
                i < quantities.Length &&
                quantities[i] > 0;

            orderSlots[i].SetActive(requested);

            if (!requested)
                continue;

            orderQtyTexts[i].text = "x" + quantities[i];

            if (i < recipeSprites.Length &&
                recipeSprites[i] != null)
            {
                orderImages[i].sprite = recipeSprites[i];
                orderImages[i].preserveAspect = true;
            }
        }
    }
}