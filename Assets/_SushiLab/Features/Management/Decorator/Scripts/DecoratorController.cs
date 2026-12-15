
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DecoratorController : MonoBehaviour
{
    [Header("Capas del restaurante")]
    [SerializeField] private Image wallImage;
    [SerializeField] private Image floorImage;
    [SerializeField] private Image[] cushionImages;
    [SerializeField] private Image[] tableclothImages;

    [Header("Catálogo")]
    [SerializeField] private DecoratorItem[] catalog;
    [SerializeField] private DecoratorCardUI cardPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private ScrollRect catalogScroll;

    [Header("Botones de categorías")]
    [SerializeField] private Button wallsButton;
    [SerializeField] private Button floorsButton;
    [SerializeField] private Button cushionsButton;
    [SerializeField] private Button tableclothsButton;

    [Header("Interfaz")]
    [SerializeField] private GameObject topHUD;
    [SerializeField] private GameObject bottomPanel;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text hideButtonText;

    [Header("Colores de categorías")]
    [SerializeField] private Color selectedTabColor =
        new Color32(168, 181, 138, 255);

    [SerializeField] private Color normalTabColor =
        new Color32(228, 183, 129, 255);

    [Header("Economía de prueba")]
    [SerializeField] private bool demoMode = true;

    [SerializeField, Min(0)]
    private int demoStartingBalance = 1000;

    [Header("Economía real")]
    [SerializeField] private DecoratorWallet wallet;

    [SerializeField]
    private bool enableConnectedPurchases = false;

    [Header("Navegación")]
    [SerializeField]
    private string returnScene = "SC_MainMenu";

    private const string DemoSaveKey =
        "SushiLab.Decorator.Demo.v1";

    private const string DraftSaveKey =
        "SushiLab.Decorator.LocalDraft.v1";

    [Serializable]
    private class SaveData
    {
        public int demoBalance;

        public List<string> owned =
            new List<string>();

        public List<string> applied =
            new List<string>();
    }

    private SaveData state;

    private readonly Dictionary<string, DecoratorItem>
        itemsById =
        new Dictionary<string, DecoratorItem>();

    private readonly Dictionary<
        DecoratorCategory, DecoratorItem>
        defaults =
        new Dictionary<DecoratorCategory, DecoratorItem>();

    private readonly List<DecoratorCardUI> activeCards =
        new List<DecoratorCardUI>();

    private DecoratorCategory currentCategory;

    private string previewId;

    private bool ready;
    private bool busy;
    private bool uiHidden;

    private float nextBalanceRefresh;

    private string SaveKey =>
        demoMode ? DemoSaveKey : DraftSaveKey;

    private void Start()
    {
        if (!ValidateReferences())
            return;

        if (!BuildCatalogIndex())
            return;

        state = LoadState();

        EnsureDefaults();

        RestoreAppliedVisuals();

        ready = true;

        ShowWalls();

        RefreshBalance();

        SaveState();
    }

    private void Update()
    {
        if (!ready)
            return;

        if (Time.unscaledTime >= nextBalanceRefresh)
        {
            nextBalanceRefresh =
                Time.unscaledTime + 0.5f;

            RefreshBalance();
        }
    }

    private bool ValidateReferences()
{
    bool valid = true;

    void Check(UnityEngine.Object reference, string fieldName)
    {
        if (reference == null)
        {
            Debug.LogError(
                "Decorator: falta asignar " + fieldName,
                this
            );

            valid = false;
        }
    }

    Check(wallImage, "Wall Image");
    Check(floorImage, "Floor Image");

    Check(cardPrefab, "Card Prefab");
    Check(content, "Content");
    Check(catalogScroll, "Catalog Scroll");

    Check(wallsButton, "Walls Button");
    Check(floorsButton, "Floors Button");
    Check(cushionsButton, "Cushions Button");

    Check(topHUD, "Top HUD");
    Check(bottomPanel, "Bottom Panel");
    Check(balanceText, "Balance Text");
    Check(statusText, "Status Text");
    Check(hideButtonText, "Hide Button Text");

    if (cushionImages == null || cushionImages.Length == 0)
    {
        Debug.LogError(
            "Decorator: falta asignar los cojines.",
            this
        );

        valid = false;
    }
    else
    {
        for (int i = 0; i < cushionImages.Length; i++)
        {
            Check(
                cushionImages[i],
                "Cushion Images Element " + i
            );
        }
    }

    return valid;
}
    private bool BuildCatalogIndex()
    {
        itemsById.Clear();
        defaults.Clear();

        if (catalog == null || catalog.Length == 0)
        {
            Debug.LogError(
                "Decorator: el catálogo está vacío.",
                this
            );

            return false;
        }

        foreach (DecoratorItem item in catalog)
        {
            if (item == null ||
                string.IsNullOrWhiteSpace(item.id) ||
                string.IsNullOrWhiteSpace(item.displayName) ||
                item.roomSprite == null ||
                item.price < 0)
            {
                Debug.LogError(
                    "Decorator: hay un artículo incompleto.",
                    this
                );

                return false;
            }

            if (itemsById.ContainsKey(item.id))
            {
                Debug.LogError(
                    "Decorator: ID repetido: " + item.id,
                    this
                );

                return false;
            }

            itemsById.Add(item.id, item);

            if (item.defaultUnlocked)
            {
                if (defaults.ContainsKey(item.category))
                {
                    Debug.LogError(
                        "Decorator: más de un artículo inicial en " +
                        item.category,
                        this
                    );

                    return false;
                }

                if (item.price != 0)
                {
                    Debug.LogError(
                        "Decorator: el artículo inicial debe costar 0.",
                        this
                    );

                    return false;
                }

                defaults.Add(item.category, item);
            }
        }

        foreach (DecoratorCategory category in
                 Enum.GetValues(typeof(DecoratorCategory)))
        {
            if (category == DecoratorCategory.Tablecloth)
               continue;
            if (!defaults.ContainsKey(category))
            {
                Debug.LogError(
                    "Decorator: falta artículo inicial de " +
                    category,
                    this
                );

                return false;
            }
        }

        return true;
    }

    // ==========================================
    // GUARDADO
    // ==========================================

    private SaveData LoadState()
    {
        SaveData loaded = null;

        if (PlayerPrefs.HasKey(SaveKey))
        {
            try
            {
                loaded = JsonUtility.FromJson<SaveData>(
                    PlayerPrefs.GetString(SaveKey)
                );
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    "Decorator: guardado local inválido. " +
                    exception.Message
                );
            }
        }

        if (loaded == null)
        {
            loaded = new SaveData
            {
                demoBalance =
                    demoMode ? demoStartingBalance : 0
            };
        }

        if (loaded.owned == null)
            loaded.owned = new List<string>();

        if (loaded.applied == null)
            loaded.applied = new List<string>();

        loaded.demoBalance =
            Mathf.Max(0, loaded.demoBalance);

        return loaded;
    }

    private void EnsureDefaults()
    {
        state.owned.RemoveAll(
            id => string.IsNullOrEmpty(id) ||
                  !itemsById.ContainsKey(id)
        );

        foreach (DecoratorItem item in defaults.Values)
        {
            if (!state.owned.Contains(item.id))
                state.owned.Add(item.id);
        }

        List<string> validApplied =
            new List<string>();

        foreach (DecoratorCategory category in
                 Enum.GetValues(typeof(DecoratorCategory)))
        {
            if (category == DecoratorCategory.Tablecloth)
                continue;
            string equippedId = state.applied.Find(
                id =>
                    !string.IsNullOrEmpty(id) &&
                    itemsById.TryGetValue(
                        id, out DecoratorItem item
                    ) &&
                    item.category == category &&
                    state.owned.Contains(id)
            );

            if (string.IsNullOrEmpty(equippedId))
                equippedId = defaults[category].id;

            validApplied.Add(equippedId);
        }

        state.applied = validApplied;
    }

    private void SaveState()
    {
        if (state == null)
            return;

        string json = JsonUtility.ToJson(state);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    // ==========================================
    // CATEGORÍAS
    // ==========================================

    public void ShowWalls()
    {
        ShowCategory(DecoratorCategory.Wall);
    }

    public void ShowFloors()
    {
        ShowCategory(DecoratorCategory.Floor);
    }

    public void ShowCushions()
    {
        ShowCategory(DecoratorCategory.Cushion);
    }
    public void ShowTablecloths()
    {
        // Categoria deshabilitada.
    }

    private void ShowCategory(DecoratorCategory category)
    {
        if (!ready || busy)
            return;

        currentCategory = category;

        previewId = null;

        RestoreAppliedVisuals();

        ClearCards();

        foreach (DecoratorItem item in catalog)
        {
            if (item.category != currentCategory)
                continue;

            DecoratorCardUI card = Instantiate(
                cardPrefab, content
            );

            card.Bind(
                item,
                PreviewItem,
                PurchaseOrApply
            );

            activeCards.Add(card);
        }

        UpdateTabColors();

        RefreshCards();

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            content
        );

        catalogScroll.StopMovement();
        catalogScroll.horizontalNormalizedPosition = 0f;

        SetStatus("Selecciona una opción para probarla.");
    }

    private void ClearCards()
    {
        activeCards.Clear();

        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child =
                content.GetChild(i).gameObject;

            child.SetActive(false);

            Destroy(child);
        }
    }

    private void UpdateTabColors()
    {
        SetTabColor(
            wallsButton,
            currentCategory == DecoratorCategory.Wall
        );

        SetTabColor(
            floorsButton,
            currentCategory == DecoratorCategory.Floor
        );

        SetTabColor(
            cushionsButton,
            currentCategory == DecoratorCategory.Cushion
        );

        SetTabColor(
            tableclothsButton,
            currentCategory == DecoratorCategory.Tablecloth
        );
    }

    private void SetTabColor(Button button, bool selected)
    {
        if (button != null && button.image != null)
        {
            button.image.color = selected
                ? selectedTabColor
                : normalTabColor;
        }
    }

    // ==========================================
    // VISTA PREVIA Y CAPAS
    // ==========================================

    private void PreviewItem(DecoratorItem item)
    {
        if (!ready || busy || item == null)
            return;

        RestoreAppliedVisuals();

        previewId = item.id;

        ApplyVisual(item);

        if (state.applied.Contains(item.id))
        {
            SetStatus(
                item.displayName + " ya está equipado."
            );
        }
        else
        {
            SetStatus(
                "Vista previa: " + item.displayName +
                ". Compra o aplica para conservar."
            );
        }

        RefreshCards();
    }

    private void RestoreAppliedVisuals()
    {
        foreach (string id in state.applied)
        {
            if (itemsById.TryGetValue(
                id, out DecoratorItem item))
            {
                ApplyVisual(item);
            }
        }
    }

   private void ApplyVisual(DecoratorItem item)
{
    switch (item.category)
    {
        case DecoratorCategory.Wall:
            wallImage.sprite = item.roomSprite;
            break;

        case DecoratorCategory.Floor:
            floorImage.sprite = item.roomSprite;
            break;

        case DecoratorCategory.Cushion:
            foreach (Image cushion in cushionImages)
            {
                cushion.sprite = item.roomSprite;
            }
            break;
    }
}

    // ==========================================
    // COMPRA Y APLICACIÓN
    // ==========================================

    private void PurchaseOrApply(DecoratorItem item)
    {
        if (!ready || busy || item == null)
            return;

        if (state.owned.Contains(item.id))
        {
            ConfirmSelection(item);
            return;
        }

        if (item.price == 0)
        {
            ConfirmSelection(item);
            return;
        }

        if (demoMode)
        {
            PurchaseDemo(item);
            return;
        }

        PurchaseConnected(item);
    }

    private void PurchaseDemo(DecoratorItem item)
    {
        if (state.demoBalance < item.price)
        {
            SetStatus(
                "Saldo de prueba insuficiente."
            );

            return;
        }

        state.demoBalance -= item.price;

        ConfirmSelection(item);
    }

    private void PurchaseConnected(DecoratorItem item)
    {
        if (wallet == null ||
            !enableConnectedPurchases)
        {
            SetStatus(
                "Compras reales aún no conectadas."
            );

            return;
        }

        if (!wallet.TryGetBalance(out int balance))
        {
            SetStatus(
                "El saldo todavía no está disponible."
            );

            return;
        }

        if (balance < item.price)
        {
            SetStatus(
                "No tienes suficientes Sushi Dólares."
            );

            return;
        }

        busy = true;
        RefreshCards();

        SetStatus("Procesando compra...");

        try
        {
            wallet.TryPurchase(
                item.id,
                item.price,
                (success, message) =>
                {
                    if (this == null || !busy)
                        return;

                    busy = false;

                    if (success)
                    {
                        ConfirmSelection(item);
                    }
                    else
                    {
                        SetStatus(
                            string.IsNullOrEmpty(message)
                            ? "No se pudo completar la compra."
                            : message
                        );

                        RefreshCards();
                        RefreshBalance();
                    }
                }
            );
        }
        catch (Exception exception)
        {
            busy = false;

            Debug.LogException(exception, this);

            SetStatus(
                "Error de compra. Verifica el saldo antes de reintentar."
            );

            RefreshCards();
            RefreshBalance();
        }
    }

    private void ConfirmSelection(DecoratorItem item)
    {
        if (!state.owned.Contains(item.id))
            state.owned.Add(item.id);

        state.applied.RemoveAll(
            id => itemsById.TryGetValue(
                id, out DecoratorItem previous
            ) &&
            previous.category == item.category
        );

        state.applied.Add(item.id);

        previewId = null;

        RestoreAppliedVisuals();

        SaveState();

        RefreshCards();

        RefreshBalance();

        SetStatus(
            item.displayName + " aplicado correctamente."
        );
    }

    // ==========================================
    // INTERFAZ
    // ==========================================

    private void RefreshCards()
    {
        foreach (DecoratorCardUI card in activeCards)
        {
            if (card == null || card.Item == null)
                continue;

            string id = card.Item.id;

            card.SetState(
                state.owned.Contains(id),
                state.applied.Contains(id),
                previewId == id,
                busy
            );
        }
    }

    private void RefreshBalance()
    {
        if (demoMode)
        {
            balanceText.text =
                "PRUEBA: " + state.demoBalance + " SD";

            return;
        }

        if (wallet != null &&
            wallet.TryGetBalance(out int balance))
        {
            balanceText.text =
                "Sushi Dólares: " + balance;
        }
        else
        {
            balanceText.text =
                "Sushi Dólares: —";
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    public void ToggleInterface()
    {
        if (!ready)
            return;

        uiHidden = !uiHidden;

        topHUD.SetActive(!uiHidden);
        bottomPanel.SetActive(!uiHidden);

        hideButtonText.text = uiHidden
            ? "Mostrar UI"
            : "Ocultar UI";
    }

    public void CloseDecorator()
    {
        if (busy)
        {
            SetStatus(
                "Espera a que termine la compra."
            );

            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(
            returnScene))
        {
            SetStatus(
                "La escena de retorno no está registrada."
            );

            Debug.LogWarning(
                "Decorator: escena no disponible: " +
                returnScene,
                this
            );

            return;
        }

        SaveState();

        SceneManager.LoadScene(returnScene);
    }

    // ==========================================
    // UTILIDAD PARA PRUEBAS
    // ==========================================

    [ContextMenu("Reset Demo Save")]
    private void ResetDemoSave()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning(
                "Detén Play Mode antes de reiniciar la prueba."
            );

            return;
        }

        PlayerPrefs.DeleteKey(DemoSaveKey);
        PlayerPrefs.Save();

        Debug.Log(
            "Decorator: guardado de prueba eliminado."
        );
    }
}
