
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TestOrderValidator : MonoBehaviour
{
    [Serializable]
    public class TestOrderLine
    {
        public RecipeData recipe;

        [Min(1)]
        public int quantity = 1;
    }


    // Datos detallados de una validacion.
    [Serializable]
    public class OrderEvaluationResult
    {
        public int requestedPortions;
        public int preparedPortions;
        public int matchingPortions;
        public int missingPortions;
        public int extraPortions;
        public int defectivePortions;

        public bool isPerfect;
        public string message;
    }


    [Header("Bandeja de espera")]
    [SerializeField] private WaitingTray waitingTray;

    [Header("Pedido")]
    [SerializeField]
    private List<TestOrderLine> requestedPortions =
        new List<TestOrderLine>();

    [Header("Interfaz")]
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button deliverButton;

    [Header("Regreso al restaurante")]
    public string restaurantSceneName = "SC_Customers_Test";

    private bool orderDelivered = false;

    private void OnEnable()
    {
        if (waitingTray != null)
            waitingTray.OnTrayChanged += RefreshOrderProgress;
    }

    private void OnDisable()
    {
        if (waitingTray != null)
            waitingTray.OnTrayChanged -= RefreshOrderProgress;
    }

    private void Start()
    {
        LoadCustomerOrder();
        RefreshOrderProgress();
    }

    // Leer el pedido guardado en el restaurante
    private void LoadCustomerOrder()
    {
        if (!CustomerOrderSession.hasOrder)
        {
            Debug.Log("Modo de prueba: pedido manual de Heidy.");
            return;
        }

        requestedPortions.Clear();

        RecipeData[] recipes = CustomerOrderSession.recipes;
        int[] quantities = CustomerOrderSession.quantities;

        if (recipes == null || quantities == null)
        {
            Debug.LogWarning("El pedido no tiene datos.");
            return;
        }

        int count = Mathf.Min(
            recipes.Length,
            quantities.Length
        );

        for (int i = 0; i < count; i++)
        {
            if (recipes[i] == null || quantities[i] <= 0)
                continue;

            TestOrderLine newLine = new TestOrderLine();

            newLine.recipe = recipes[i];
            newLine.quantity = quantities[i];

            requestedPortions.Add(newLine);
        }

        Debug.Log("Pedido del cliente cargado en la cocina.");
    }

    // Actualizar el estado de la preparacion
    private void RefreshOrderProgress()
    {
        if (deliverButton != null)
            deliverButton.interactable = !orderDelivered;

        if (orderText != null)
        {
            string message = orderDelivered
                ? "PEDIDO ENTREGADO\n\n"
                : "PEDIDO DEL CLIENTE\n\n";

            foreach (TestOrderLine line in requestedPortions)
            {
                if (line == null || line.recipe == null)
                    continue;

                int prepared = orderDelivered
                    ? line.quantity
                    : (waitingTray != null
                        ? waitingTray.CountPortionsOf(line.recipe)
                        : 0);

                message += line.recipe.displayName
                    + " " + prepared + "/" + line.quantity;

                if (!orderDelivered && prepared > line.quantity)
                    message += " (Exceso)";

                message += "\n";
            }

            orderText.text = message;
        }

        if (orderDelivered)
        {
            SetResult("¡Pedido entregado!");
            return;
        }

        string validationMessage;

        if (CheckOrder(out validationMessage))
            SetResult("Pedido completo. Puedes entregar.");
        else
            SetResult("Pedido en preparacion.");
    }

    // Boton para revisar el pedido
    public void ValidateOrder()
    {
        if (orderDelivered)
        {
            SetResult("Este pedido ya fue entregado.");
            return;
        }

        if (CustomerOrderSession.hasOrder &&
            CustomerOrderSession.GetRemainingPatience() <= 0f)
        {
            SetResult("El cliente ya se fue.");
            return;
        }


        OrderEvaluationResult result = EvaluateOrder();

        SetResult(result.message);

        Debug.Log(
            "RESULTADO PEDIDO"
            + " | Solicitadas: " + result.requestedPortions
            + " | Preparadas: " + result.preparedPortions
            + " | Coincidentes: " + result.matchingPortions
            + " | Faltantes: " + result.missingPortions
            + " | Sobrantes: " + result.extraPortions
            + " | Defectuosas: " + result.defectivePortions
            + " | Perfecto: " + result.isPerfect
        );

    }

    // Boton ENTREGAR PEDIDO
    public void TryDeliverOrder()
    {
        if (orderDelivered)
        {
            SetResult("Este pedido ya fue entregado.");
            return;
        }

        // Comprobar que el cliente siga esperando
        if (CustomerOrderSession.hasOrder &&
            CustomerOrderSession.GetRemainingPatience() <= 0f)
        {
            SetResult("El cliente ya se fue.");
            return;
        }


        OrderEvaluationResult result = EvaluateOrder();

        if (!result.isPerfect)
        {
            SetResult(result.message);
            return;
        }

        string message;

        if (CustomerOrderSession.hasOrder &&
            !TryRewardOrder(out message))
        {
            SetResult(message);
            return;
        }

        if (CustomerOrderSession.hasOrder)
        {
            if (DayFlowManager.Instance != null)
            {
                DayFlowManager.Instance.RegisterOrderCompleted();
            }
            else
            {
                Debug.LogError(
                    "TestOrderValidator: DayFlowManager no está disponible; "
                    + "no se pudo registrar la orden del día."
                );
            }
        }
        // Guardar el resultado antes de vaciar la bandeja.
        Debug.Log(
            "ENTREGA CONFIRMADA"
            + " | Solicitadas: " + result.requestedPortions
            + " | Preparadas: " + result.preparedPortions
            + " | Perfecto: " + result.isPerfect
        );


        // Confirmar la entrega
        orderDelivered = true;

        // Retirar las porciones entregadas
        waitingTray.CompleteDelivery();

        RefreshOrderProgress();

        Debug.Log("Pedido entregado correctamente.");

        // Avisar al restaurante y regresar
        if (CustomerOrderSession.hasOrder)
        {
            CustomerOrderSession.orderDelivered = true;

            SceneManager.LoadScene(restaurantSceneName);
        }
    }

    private bool TryRewardOrder(out string message)
    {
        EconomyManager economy = EconomyManager.Instance;

        if (economy == null)
        {
            message = "No se pudo entregar: el sistema de economia no esta disponible.";
            Debug.LogError("TestOrderValidator: EconomyManager no esta disponible.");
            return false;
        }

        RecipeData[] recipes = CustomerOrderSession.recipes;
        int[] quantities = CustomerOrderSession.quantities;

        if (recipes == null || quantities == null ||
            recipes.Length != quantities.Length)
        {
            message = "No se pudo calcular el pago: el pedido tiene datos incompletos.";
            Debug.LogError("TestOrderValidator: datos incompletos en CustomerOrderSession.");
            return false;
        }

        
        int reward = 0;

        for (int i = 0; i < recipes.Length; i++)
        {
            if (recipes[i] == null || quantities[i] <= 0)
                continue;

            reward += recipes[i].basePrice * quantities[i];
        }
        if (CustomerOrderSession.isVipOrder)
        {
            int vipBonus = Mathf.CeilToInt(reward * 0.5f);

            reward += vipBonus;

            Debug.Log(
                "MICHI VIP: bono adicional de " +
                vipBonus + " SushiDolares."
            );
        }


        if (reward > 0 &&
            !economy.AddSushiDollars(
                reward,
                "restaurant_order_" + Guid.NewGuid()))
        {
            message = "No se pudo acreditar el pago del pedido.";
            Debug.LogError("TestOrderValidator: fallo al acreditar " + reward + " Sushi Dolares.");
            return false;
        }

        message = "Pedido validado. Pago: " + reward + " Sushi Dolares.";
        return true;
    }

    // Validar el pedido preparado

    // Revisar el pedido completo y mostrar todos los problemas.
    private bool CheckOrder(out string message)
    {
        if (waitingTray == null)
        {
            message = "La bandeja no esta configurada.";
            return false;
        }

        if (requestedPortions == null ||
            requestedPortions.Count == 0)
        {
            message = "El pedido esta vacio.";
            return false;
        }

        Dictionary<RecipeData, int> required =
            new Dictionary<RecipeData, int>();

        List<string> problems = new List<string>();

        // Agrupar las recetas solicitadas.
        foreach (TestOrderLine line in requestedPortions)
        {
            if (line == null ||
                line.recipe == null ||
                line.quantity < 1)
            {
                message = "El pedido tiene datos incompletos.";
                return false;
            }

            if (!required.ContainsKey(line.recipe))
                required.Add(line.recipe, 0);

            required[line.recipe] += line.quantity;
        }

        int preparedRequested = 0;

        // Comparar las cantidades de cada receta.
        foreach (KeyValuePair<RecipeData, int> item in required)
        {
            int prepared =
                waitingTray.CountPortionsOf(item.Key);

            preparedRequested += prepared;

            if (prepared < item.Value)
            {
                int missing = item.Value - prepared;

                problems.Add(
                    item.Key.displayName
                    + ": faltan " + missing + " porciones."
                );
            }
            else if (prepared > item.Value)
            {
                int excess = prepared - item.Value;

                problems.Add(
                    item.Key.displayName
                    + ": sobran " + excess + " porciones."
                );
            }
        }

        // Detectar porciones de recetas no solicitadas.
        int unexpectedPortions =
            waitingTray.PortionCount - preparedRequested;

        if (unexpectedPortions > 0)
        {
            problems.Add(
                "Hay " + unexpectedPortions
                + " porciones de recetas no solicitadas."
            );
        }

        // Detectar preparaciones defectuosas.
        if (waitingTray.HasPortionsWithErrors())
        {
            problems.Add(
                "Hay preparaciones con errores."
            );
        }

        // Mostrar todos los problemas encontrados.
        if (problems.Count > 0)
        {
            message = string.Join("\n", problems);
            return false;
        }

        message = "¡Pedido correcto!";
        return true;
    }

    // Calcula el resultado detallado sin modificar la bandeja.
    public OrderEvaluationResult EvaluateOrder()
    {
        OrderEvaluationResult result =
            new OrderEvaluationResult();

        // Aprovechamos la validacion que ya funciona.
        string validationMessage;
        result.isPerfect = CheckOrder(out validationMessage);
        result.message = validationMessage;

        if (waitingTray == null || requestedPortions == null)
            return result;

        result.preparedPortions = waitingTray.PortionCount;
        result.defectivePortions =
            waitingTray.CountDefectivePortions();

        Dictionary<RecipeData, int> required =
            new Dictionary<RecipeData, int>();

        // Agrupar las recetas del pedido.
        foreach (TestOrderLine line in requestedPortions)
        {
            if (line == null ||
                line.recipe == null ||
                line.quantity < 1)
            {
                return result;
            }

            if (!required.ContainsKey(line.recipe))
                required.Add(line.recipe, 0);

            required[line.recipe] += line.quantity;
            result.requestedPortions += line.quantity;
        }

        int preparedRequestedRecipes = 0;

        // Comparar cada receta solicitada.
        foreach (KeyValuePair<RecipeData, int> item in required)
        {
            int prepared =
                waitingTray.CountPortionsOf(item.Key);

            preparedRequestedRecipes += prepared;

            // Porciones que coinciden con el pedido.
            result.matchingPortions +=
                Mathf.Min(prepared, item.Value);

            // Porciones que todavia faltan.
            result.missingPortions +=
                Mathf.Max(0, item.Value - prepared);

            // Porciones sobrantes de esta misma receta.
            result.extraPortions +=
                Mathf.Max(0, prepared - item.Value);
        }

        // Porciones de recetas que nadie solicito.
        int unexpectedPortions =
            waitingTray.PortionCount - preparedRequestedRecipes;

        result.extraPortions +=
            Mathf.Max(0, unexpectedPortions);

        return result;
    }


    private void SetResult(string message)
    {
        if (resultText != null)
            resultText.text = message;
    }
}