
using UnityEngine;
using UnityEngine.EventSystems;

public class IngredientDropZone : MonoBehaviour, IDropHandler
{
    [Header("Estacion de preparacion")]
    [SerializeField] private PrepStation prepStation;

    [Header("Distribucion del arroz")]
    [SerializeField] private RectTransform ricePlacementArea;

    [SerializeField, Range(0.15f, 0.5f)]
    private float temakiZoneWidth = 0.33f;

    [Header("Pruebas")]
    [SerializeField] private bool debugRiceZone = false;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null ||
            prepStation == null)
            return;

        IngredientDragItem dragItem =
            eventData.pointerDrag
                .GetComponent<IngredientDragItem>();

        if (dragItem == null ||
            dragItem.Ingredient == null)
            return;

        IngredientData ingredient = dragItem.Ingredient;

        bool preferTemaki = false;

        // La posicion solo importa al colocar arroz.
        if (ingredient.id == "rice_shari")
        {
            preferTemaki = IsTemakiRiceDrop(eventData);

#if UNITY_EDITOR
            if (debugRiceZone)
            {
                Debug.Log(
                    preferTemaki
                        ? "Zona de arroz: TEMAKI"
                        : "Zona de arroz: NORMAL",
                    this
                );
            }
#endif
        }

        prepStation.TryAddIngredient(
            ingredient,
            preferTemaki
        );
    }

    private bool IsTemakiRiceDrop(
        PointerEventData eventData)
    {
        if (ricePlacementArea == null)
            return false;

        bool validPosition =
            RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    ricePlacementArea,
                    eventData.position,
                    eventData.enterEventCamera,
                    out Vector2 localPosition
                );

        if (!validPosition)
            return false;

        Rect area = ricePlacementArea.rect;

        // La posicion debe estar dentro del nori.
        if (!area.Contains(localPosition))
            return false;

        // Convertir la posicion horizontal
        // a un valor entre 0 y 1.
        float normalizedX = Mathf.InverseLerp(
            area.xMin,
            area.xMax,
            localPosition.x
        );

        // El extremo izquierdo corresponde a Temaki.
        return normalizedX <= temakiZoneWidth;
    }
}
