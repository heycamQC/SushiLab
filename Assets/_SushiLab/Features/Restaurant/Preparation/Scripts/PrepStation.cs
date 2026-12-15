using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrepStation : MonoBehaviour
{
    private const int IngredientUseCost = 2;

    [Header("Recetas disponibles")]
    [SerializeField]
    private List<RecipeData> availableRecipes =
        new List<RecipeData>();

    [Header("Recursos de desarrollo")]
    [Tooltip("Permite probar recetas sin gastar dinero ni stock. Solo en Unity Editor.")]
    [SerializeField]
    private bool debugUnlimitedResources = false;

    [Header("Modo de prueba manual (opcional)")]
    [SerializeField] private bool manualTestMode = false;
    [SerializeField] private RecipeData testRecipe;

    [Header("Progresion de cocina")]
    [SerializeField]
    private IngredientShelfController ingredientShelfController;

    [Header("Elementos visuales")]
    [SerializeField] private PreparedDishView dishView;
    [SerializeField] private TMP_Text preparationStatus;

    [Header("Bandeja de espera")]
    [SerializeField] private WaitingTray waitingTray;

    [Header("Inventario")]
    [SerializeField, Range(1, 100)] private int ingredientUsePercent = 5;
    [SerializeField, Range(0, 100)] private int lowStockThresholdPercent = 80;
    [SerializeField] private GameObject lowStockAlert;
    [SerializeField] private Sprite lowStockAlertSprite;

    [Header("Tienda")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button openShopButton;

    [Header("Acciones de preparacion")]
    [SerializeField] private GameObject rollButton;
    [SerializeField] private GameObject formConeButton;

    private int currentStep;
    private bool hasError;

    // Recetas que siguen siendo posibles con los pasos realizados.
    private List<RecipeData> possibleRecipes =
        new List<RecipeData>();

    // Receta reconocida al terminar la preparacion.
    private RecipeData completedRecipe;

    private void Awake()
    {
        if (lowStockAlert == null && lowStockAlertSprite != null)
        {
            GameObject alertObject = new GameObject(
                "LowStockAlert",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            alertObject.transform.SetParent(transform, false);

            RectTransform alertRect =
                alertObject.GetComponent<RectTransform>();
            alertRect.anchorMin = Vector2.one;
            alertRect.anchorMax = Vector2.one;
            alertRect.pivot = Vector2.one;
            alertRect.anchoredPosition = new Vector2(-60f, -80f);
            alertRect.sizeDelta = new Vector2(70f, 86f);

            Image alertImage = alertObject.GetComponent<Image>();
            alertImage.sprite = lowStockAlertSprite;
            alertImage.preserveAspect = true;
            alertImage.raycastTarget = false;

            lowStockAlert = alertObject;
            lowStockAlert.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (openShopButton != null)
            openShopButton.onClick.AddListener(OpenShopPanel);

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnStockChanged += HandleStockChanged;
    }

    private void OnDisable()
    {
        if (openShopButton != null)
            openShopButton.onClick.RemoveListener(OpenShopPanel);

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnStockChanged -= HandleStockChanged;
    }

    private void Start()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        ResetPreparation();
    }

    // Recibe el ingrediente que soltamos sobre la mesa.
    public void TryAddIngredient(IngredientData ingredient)
    {
        TryAddIngredient(ingredient, false);
    }

    public void TryAddIngredient(
        IngredientData ingredient,
        bool preferTemaki)
    {
        if (ingredient == null)
            return;

        if (waitingTray != null && waitingTray.IsClosed)
        {
            SetStatus("Pedido entregado. Espera el siguiente pedido.");
            return;
        }

        if (completedRecipe != null)
        {
            SetStatus("Primero debes emplatar o descartar.");
            return;
        }

        if (possibleRecipes.Count == 0)
        {
            SetStatus("No hay recetas disponibles.");
            return;
        }
        #if UNITY_EDITOR
                if (debugUnlimitedResources)
                {
                    TryAdvance(
                        RecipeStepType.AddIngredient,
                        ingredient,
                        preferTemaki
                    );

                    return;
                }
        #endif

        InventoryManager inventory = InventoryManager.Instance;

        if (inventory == null)
        {
            SetStatus("No se pudo usar el ingrediente: falta el inventario.");
            Debug.LogError("PrepStation: InventoryManager no esta disponible.");
            return;
        }

        if (string.IsNullOrEmpty(ingredient.id) ||
            !inventory.HasEnough(
                ingredient.id,
                ingredientUsePercent))
        {
            SetStatus(
                ingredient.displayName
                + " esta agotado. Abre la tienda para rellenarlo."
            );
            UpdateLowStockAlert();
            return;
        }

        if (EconomyManager.Instance == null)
        {
            SetStatus("No se pudo cobrar: falta el sistema de economia.");
            Debug.LogError("PrepStation: EconomyManager no esta disponible.");
            return;
        }

        string transactionId = "ingredient_use_" + Guid.NewGuid();

        if (!EconomyManager.Instance.TrySpend(
                IngredientUseCost,
                transactionId))
        {
            SetStatus("Necesitas 2 Sushi Dolares para usar un ingrediente.");
            return;
        }

        if (!inventory.TryConsumePercent(
                ingredient.id,
                ingredientUsePercent))
        {
            if (!EconomyManager.Instance.AddSushiDollars(
                    IngredientUseCost,
                    "ingredient_refund_" + Guid.NewGuid()))
            {
                Debug.LogError(
                    "PrepStation: no se pudo reembolsar el costo del ingrediente."
                );
            }

            SetStatus("No se pudo descontar el ingrediente del inventario.");
            return;
        }

        TryAdvance(
                        RecipeStepType.AddIngredient,
                        ingredient,
                        preferTemaki
                    );
    }

    public void OpenShopPanel()
    {
        if (shopPanel == null)
        {
            Debug.LogError("PrepStation: asigna el panel de tienda en el Inspector.", this);
            return;
        }

        shopPanel.SetActive(true);
    }

    public void CloseShopPanel()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    // Boton Enrollar.
    public void TryRoll()
    {
        TryAdvance(RecipeStepType.Roll, null);
    }
    // Boton Formar cono.
    public void TryFormCone()
    {
        TryAdvance(RecipeStepType.FormCone, null);
    }

    // Boton Cortar.
    public void TryCut()
    {
        TryAdvance(RecipeStepType.Cut, null);
    }

    // Comprueba si el ingrediente o accion coincide
    // con alguna de las recetas que siguen siendo posibles.
    private void TryAdvance(
        RecipeStepType action,
        IngredientData ingredient,
        bool preferTemaki = false)
    {
        // No permitir cocinar despues de entregar el pedido.
        if (waitingTray != null && waitingTray.IsClosed)
        {
            SetStatus("Pedido entregado. Espera el siguiente pedido.");
            return;
        }
        if (completedRecipe != null)
        {
            SetStatus("Primero debes emplatar o descartar.");
            return;
        }

        List<RecipeData> matchingRecipes =
            new List<RecipeData>();

        foreach (RecipeData recipe in possibleRecipes)
        {
            if (recipe == null || recipe.orderedSteps == null)
                continue;

            if (currentStep >= recipe.orderedSteps.Count)
                continue;

            RecipeStep nextStep =
                recipe.orderedSteps[currentStep];

            // El tipo de accion debe coincidir.
            if (nextStep.stepType != action)
                continue;

            // Si se agrega un ingrediente, debe ser el correcto.
            if (action == RecipeStepType.AddIngredient &&
                nextStep.ingredient != ingredient)
                continue;

            matchingRecipes.Add(recipe);
        }


        // Diferenciar Temaki y Rolls al colocar el arroz.
        if (action == RecipeStepType.AddIngredient &&
            ingredient != null &&
            ingredient.id == "rice_shari" &&
            currentStep == 1)
        {
            bool hasTemaki = matchingRecipes.Exists(
                recipe => recipe.recipeFamily == SushiFamily.Temaki
            );

            bool hasRoll = matchingRecipes.Exists(
                recipe => recipe.recipeFamily == SushiFamily.Roll
            );

            // Solo elegir una familia cuando ambas
            // estan disponibles como candidatas.
            if (hasTemaki && hasRoll)
            {
                if (preferTemaki)
                {
                    matchingRecipes.RemoveAll(
                        recipe =>
                            recipe.recipeFamily != SushiFamily.Temaki
                    );
                }
                else
                {
                    matchingRecipes.RemoveAll(
                        recipe =>
                            recipe.recipeFamily == SushiFamily.Temaki
                    );
                }
            }
        }



        // Ninguna receta coincide con esta accion.
        if (matchingRecipes.Count == 0)
        {
            if (action == RecipeStepType.AddIngredient)
            {
                // El ingrediente se rechaza y no afecta
                // la preparacion que ya llevamos.
                SetStatus(
                    "Ingrediente incorrecto. Intenta con otro."
                );

                Debug.Log(
                    "Ingrediente rechazado: "
                    + ingredient.displayName
                );
            }
            else
            {
                SetStatus("Esta accion no corresponde todavia.");
            }

            return;
        }
























        // Conservar solamente las recetas compatibles.
        possibleRecipes = matchingRecipes;

        // Registrar que completamos un paso.
        currentStep++;

        // Comprobar si alguna receta ya se completo.
        foreach (RecipeData recipe in possibleRecipes)
        {
            if (currentStep == recipe.orderedSteps.Count)
            {
                completedRecipe = recipe;
                break;
            }
        }

        // Actualizar la representacion visual.
        UpdatePreparationView();
        UpdateFormConeButton();

        // Mostrar el estado de la preparacion.
        if (completedRecipe != null)
        {
            FinishPreparation();
        }
        else
        {
            UpdateProgressMessage();
        }
    }

    // Decide que imagen mostrar segun lo preparado.

    private void UpdatePreparationView()
    {
        if (dishView == null || possibleRecipes.Count == 0)
            return;

        RecipeData activeRecipe =
            completedRecipe ?? possibleRecipes[0];

        SushiFamily family = activeRecipe.recipeFamily;

        // NIGIRI
        if (family == SushiFamily.Nigiri)
        {
            if (completedRecipe != null)
            {
                dishView.ShowFinal(completedRecipe);
            }
            else if (
                currentStep == 2 &&
                activeRecipe.id == "unagi_nigiri")
            {
                dishView.ShowUnagiNoSauce();
            }
            else
            {
                dishView.ShowRice();
            }
        }
        // GUNKAN IKURA
        else if (family == SushiFamily.Gunkan)
        {
            switch (currentStep)
            {
                case 1:
                    dishView.ShowRice();
                    break;

                case 2:
                    dishView.ShowGunkanNoriWrapped();
                    break;

                case 3:
                    dishView.ShowGunkanFinal();
                    break;
            }
        }


        // TEMAKI
        else if (family == SushiFamily.Temaki)
        {
            switch (currentStep)
            {
                case 1:
                    dishView.ShowRollNori();
                    break;

                case 2:
                    dishView.ShowTemakiRice();
                    break;

                case 3:
                    dishView.ShowTemakiSalmon();
                    break;

                case 4:
                    dishView.ShowTemakiSalmonAndAvocado();
                    break;

                case 5:
                    dishView.ShowTemakiFormed();
                    break;
            }
        }


        // ROLLS
        else if (family == SushiFamily.Roll)
        {


            // Estados iniciales compartidos.
            if (currentStep == 1)
            {
                dishView.ShowRollNori();
                return;
            }

            if (currentStep == 2)
            {
                dishView.ShowRollRice();
                return;
            }

            // FUTOMAKI ESPECIAL
            bool isFutomaki =
                possibleRecipes.Count == 1 &&
                possibleRecipes[0].id == "futomaki_especial";

            if (isFutomaki)
            {
                switch (currentStep)
                {
                    case 1:
                        dishView.ShowRollNori();
                        break;

                    case 2:
                        dishView.ShowRollRice();
                        break;

                    case 3:
                        dishView.ShowFutomakiSalmon();
                        break;

                    case 4:
                        dishView.ShowFutomakiTuna();
                        break;

                    case 5:
                        dishView.ShowFutomakiTamago();
                        break;

                    case 6:
                        dishView.ShowFutomakiAvocado();
                        break;

                    case 7:
                        dishView.ShowFutomakiUncut();
                        break;

                    case 8:
                        dishView.ShowFutomakiCut();
                        break;
                }

                return;
            }


            // CALIFORNIA ROLL
            if (activeRecipe.id == "california_roll")
            {
                switch (currentStep)
                {
                    case 3:
                        dishView.ShowRollSurimi();
                        break;

                    case 4:
                        dishView.ShowRollSurimiAndAvocado();
                        break;

                    case 5:
                        dishView.ShowCaliforniaRollUncut();
                        break;

                    case 6:
                        dishView.ShowCaliforniaRollCut();
                        break;
                }
            }

            // MAKI CLASSIC
            else
            {
                switch (currentStep)
                {
                    case 3:
                        dishView.ShowRollCucumber();
                        break;

                    case 4:
                        dishView.ShowRollUncut();
                        break;

                    case 5:
                        dishView.ShowRollCut();
                        break;
                }
            }
        }
    }


    // Mensajes segun el progreso de la receta.

    private void UpdateProgressMessage()
    {
        if (possibleRecipes.Count == 0)
            return;

        // Explicar las dos formas de distribuir el arroz.
        if (currentStep == 1)
        {
            bool hasTemaki = possibleRecipes.Exists(
                recipe => recipe != null &&
                recipe.recipeFamily == SushiFamily.Temaki
            );

            bool hasRoll = possibleRecipes.Exists(
                recipe => recipe != null &&
                recipe.recipeFamily == SushiFamily.Roll
            );

            if (hasTemaki && hasRoll)
            {
                SetStatus(
                    "Arroz a la izquierda: Temaki. " +
                    "Al centro: Roll."
                );

                return;
            }
        }


        List<string> nextActions = new List<string>();

        foreach (RecipeData recipe in possibleRecipes)
        {
            if (recipe == null ||
                recipe.orderedSteps == null ||
                currentStep >= recipe.orderedSteps.Count)
                continue;

            RecipeStep nextStep =
                recipe.orderedSteps[currentStep];

            if (nextStep == null)
                continue;

            string actionText = "";

            switch (nextStep.stepType)
            {
                case RecipeStepType.AddIngredient:

                    if (nextStep.ingredient != null)
                    {
                        actionText =
                            "Agrega " +
                            nextStep.ingredient.displayName;
                    }

                    break;

                case RecipeStepType.Roll:
                    actionText = "Presiona Enrollar";
                    break;

                case RecipeStepType.Cut:
                    actionText = "Presiona Cortar";
                    break;

                case RecipeStepType.FormCone:
                    actionText = "Forma el cono";
                    break;
            }

            if (!string.IsNullOrEmpty(actionText) &&
                !nextActions.Contains(actionText))
            {
                nextActions.Add(actionText);
            }
        }

        if (nextActions.Count > 0)
        {
            SetStatus(
                string.Join(" o ", nextActions) + "."
            );
        }
    }


    // Mostrar el resultado cuando se reconoce una receta.
    private void FinishPreparation()
    {
        if (completedRecipe == null)
            return;

        if (hasError)
        {
            SetStatus(
                completedRecipe.displayName
                + " terminado con errores."
            );
        }
        else
        {
            SetStatus(
                "¡" + completedRecipe.displayName
                + " listo! (" + completedRecipe.piecesPerPortion
                + " piezas)"
            );
        }

        Debug.Log(
            "Receta reconocida: " + completedRecipe.displayName
        );
    }

    // Boton Emplatar.
    public void TryPlate()
    {
        if (completedRecipe == null)
        {
            SetStatus("Primero debes terminar un sushi.");
            return;
        }

        if (waitingTray == null)
        {
            SetStatus("La bandeja no esta configurada.");
            return;
        }

        // Emplatar exactamente la receta reconocida.
        RecipeData platedRecipe = completedRecipe;

        bool plated = waitingTray.TryAddPortion(
            platedRecipe,
            hasError
        );

        if (!plated)
        {
            SetStatus("No se pudo emplatar.");
            return;
        }

        // La mesa queda libre para otra preparacion.
        ResetPreparation();

        SetStatus(
            platedRecipe.displayName + " emplatado."
        );
    }
    private int GetEffectiveDay()
    {
        if (ingredientShelfController != null)
            return ingredientShelfController.EffectiveDay;

        if (DayFlowManager.Instance != null)
            return DayFlowManager.Instance.CurrentDay;

        return 1;
    }

    private bool IsRecipeUnlocked(RecipeData recipe)
    {
        return recipe != null &&
               GetEffectiveDay() >= recipe.unlockDay;
    }

    // Reiniciar solamente la mesa de preparacion.

    // Conservamos este metodo para los botones
    // del selector antiguo, utilizados en pruebas.
    public void SelectRecipe(RecipeData recipe)
    {
        if (!manualTestMode)
        {
            SetStatus("Modo automatico: cocina directamente.");
            return;
        }

        if (recipe == null)
            return;

        if (currentStep > 0)
        {
            SetStatus("Primero debes emplatar o descartar.");
            return;
        }

        testRecipe = recipe;
        ResetPreparation();

        SetStatus("Receta de prueba: " + recipe.displayName);
    }

    private void UpdateFormConeButton()
    {
        bool canFormCone = false;

        if (completedRecipe == null &&
            possibleRecipes != null &&
            (waitingTray == null || !waitingTray.IsClosed))
        {
            foreach (RecipeData recipe in possibleRecipes)
            {
                if (recipe == null ||
                    recipe.orderedSteps == null ||
                    currentStep >= recipe.orderedSteps.Count)
                    continue;

                RecipeStep nextStep =
                    recipe.orderedSteps[currentStep];

                if (nextStep != null &&
                    nextStep.stepType == RecipeStepType.FormCone)
                {
                    canFormCone = true;
                    break;
                }
            }
        }

        if (formConeButton != null)
            formConeButton.SetActive(canFormCone);

        if (rollButton != null)
            rollButton.SetActive(
                !canFormCone || formConeButton == null
            );
    }


    public void ResetPreparation()
    {
        currentStep = 0;
        hasError = false;
        completedRecipe = null;

        possibleRecipes = new List<RecipeData>();

        if (manualTestMode && testRecipe != null)
        {
            possibleRecipes.Add(testRecipe);
        }
        else
        {
            foreach (RecipeData recipe in availableRecipes)
            {
                if (IsRecipeUnlocked(recipe))
                    possibleRecipes.Add(recipe);
            }
        }

        if (dishView != null)
            dishView.ClearView();

        if (possibleRecipes.Count == 0)
            SetStatus("No hay recetas disponibles.");
        else
            SetStatus("Arrastra un ingrediente para comenzar.");

        UpdateLowStockAlert();
        UpdateFormConeButton();
    }

    private void SetStatus(string message)
    {
        if (preparationStatus != null)
            preparationStatus.text = message;
    }

    private void HandleStockChanged(string ingredientId, int stockPercent)
    {
        UpdateLowStockAlert();
    }

    private void UpdateLowStockAlert()
    {
        if (lowStockAlert == null)
            return;

        InventoryManager inventory = InventoryManager.Instance;
        bool showAlert = inventory == null;

        if (inventory != null)
        {
            if (manualTestMode)
            {
                showAlert = HasLowIngredientStock(testRecipe, inventory);
            }
            else
            {
                foreach (RecipeData recipe in availableRecipes)
                {
                    if (!IsRecipeUnlocked(recipe))
                        continue;

                    if (HasLowIngredientStock(recipe, inventory))
                    {
                        showAlert = true;
                        break;
                    }
                }
            }
        }

        lowStockAlert.SetActive(showAlert);
    }

    private bool HasLowIngredientStock(
        RecipeData recipe,
        InventoryManager inventory)
    {
        if (recipe == null || recipe.orderedSteps == null)
            return false;

        foreach (RecipeStep step in recipe.orderedSteps)
        {
            if (step == null ||
                step.stepType != RecipeStepType.AddIngredient ||
                step.ingredient == null ||
                string.IsNullOrEmpty(step.ingredient.id))
            {
                continue;
            }

            if (inventory.GetStockPercent(step.ingredient.id) <=
                lowStockThresholdPercent)
            {
                return true;
            }
        }

        return false;
    }
}
