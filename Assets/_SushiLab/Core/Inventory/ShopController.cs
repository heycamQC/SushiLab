using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
    [Header("Configuración de la Tienda")]
    [SerializeField] private Transform contenedorItems;
    [SerializeField] private ShopItemUI prefabShopItem;

    [Header("Catálogo")]
    [SerializeField] private List<IngredientData> catalogoIngredientes;

    [Header("Progreso (Pruebas)")]
    [Tooltip("Cambia este número para probar el bloqueo de los candados.")]
    [SerializeField] private int diaActualDePrueba = 1;

    [Header("Cerrar tienda")]
    [SerializeField] private Button botonCerrar;
    [SerializeField] private GameObject panelTienda;

    private readonly List<ShopItemUI> itemsGenerados =
        new List<ShopItemUI>();

    private void OnEnable()
    {
        if (botonCerrar != null)
            botonCerrar.onClick.AddListener(CerrarTienda);

        PoblarTienda();
    }

    private void OnDisable()
    {
        if (botonCerrar != null)
            botonCerrar.onClick.RemoveListener(CerrarTienda);
    }

    public void CerrarTienda()
    {
        GameObject panel = panelTienda != null
            ? panelTienda
            : gameObject;

        panel.SetActive(false);
    }

    private void PoblarTienda()
    {
        if (contenedorItems == null)
        {
            Debug.LogError("ShopController: falta asignar el contenedor de items.", this);
            return;
        }

        if (prefabShopItem == null)
        {
            Debug.LogError("ShopController: falta asignar el prefab ShopItem.", this);
            return;
        }

        if (catalogoIngredientes == null)
        {
            Debug.LogError("ShopController: falta asignar el catálogo de ingredientes.", this);
            return;
        }

        foreach (ShopItemUI item in itemsGenerados)
        {
            if (item != null)
                Destroy(item.gameObject);
        }

        itemsGenerados.Clear();

        foreach (var ingrediente in catalogoIngredientes)
        {
            if (ingrediente != null)
            {
                ShopItemUI nuevoItem = Instantiate(prefabShopItem, contenedorItems);
                nuevoItem.Configurar(ingrediente, diaActualDePrueba);
                itemsGenerados.Add(nuevoItem);
            }
        }
    }
}