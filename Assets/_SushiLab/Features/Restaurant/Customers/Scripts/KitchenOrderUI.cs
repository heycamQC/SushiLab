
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
    public TMP_Text sushiDollarsText;

    [Header("Escena del restaurante")]
    public string restaurantSceneName = "SC_Customers_Test";

    [Header("Indicador VIP")]
    public TMP_Text vipKitchenText;

    private bool returning = false;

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
        if (EconomyManager.Instance != null)
        {
            UpdateSushiDollarsText(
                EconomyManager.Instance.Balance
            );
        }

        ShowOrder();
        
        if (vipKitchenText != null)
        {
            vipKitchenText.gameObject.SetActive(
                CustomerOrderSession.hasOrder &&
                CustomerOrderSession.isVipOrder
            );
        }


        if (CustomerOrderSession.hasOrder)
        {
            maxPatience = Mathf.Max(
                1f,
                CustomerOrderSession.maxPatience
            );

            if (patienceSlider != null)
            {
                patienceSlider.minValue = 0f;
                patienceSlider.maxValue = 1f;

                patienceSlider.value = Mathf.Clamp01(
                    CustomerOrderSession.GetRemainingPatience()
                    / maxPatience
                );
            }
        }
    }

    private void UpdateSushiDollarsText(int balance)
    {
        if (sushiDollarsText != null)
        {
            sushiDollarsText.text =
                "$ " + balance + " Sushi Dolares";
        }
    }

    void Update()
    {
        if (!CustomerOrderSession.hasOrder || returning)
            return;

        float remaining =
            CustomerOrderSession.GetRemainingPatience();

        if (patienceSlider != null)
        {
            patienceSlider.value =
                Mathf.Clamp01(remaining / maxPatience);
        }

        if (remaining <= 0f)
        {
            returning = true;

            Debug.Log(
                "El cliente se fue mientras preparabas."
            );

            // Guardamos que el cliente se perdio.
            CustomerOrderSession.MarkLost();

            // NO limpiamos el pedido aqui.
            // CustomerManager registrara la perdida al volver.
            SceneManager.LoadScene(restaurantSceneName);
        }
    }

    void ShowOrder()
    {
        if (!CustomerOrderSession.hasOrder)
        {
            Debug.Log("No hay un pedido activo.");

            foreach (GameObject slot in orderSlots)
            {
                if (slot != null)
                    slot.SetActive(false);
            }

            return;
        }

        int[] quantities = CustomerOrderSession.quantities;

        for (int i = 0; i < orderSlots.Length; i++)
        {
            bool requested =
                i < quantities.Length &&
                quantities[i] > 0;

            if (orderSlots[i] != null)
                orderSlots[i].SetActive(requested);

            if (!requested)
                continue;

            if (i < orderQtyTexts.Length &&
                orderQtyTexts[i] != null)
            {
                orderQtyTexts[i].text =
                    "x" + quantities[i];
            }

            if (i < recipeSprites.Length &&
                recipeSprites[i] != null &&
                i < orderImages.Length &&
                orderImages[i] != null)
            {
                orderImages[i].sprite = recipeSprites[i];
                orderImages[i].preserveAspect = true;
            }
        }
    }
}
