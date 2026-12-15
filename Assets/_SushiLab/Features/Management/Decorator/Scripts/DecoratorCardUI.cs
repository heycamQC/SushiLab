
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecoratorCardUI : MonoBehaviour
{
    [Header("Referencias visuales")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private TMP_Text actionText;
    [SerializeField] private Image previewImage;
    [SerializeField] private Image cardFrame;

    [Header("Botones")]
    [SerializeField] private Button previewButton;
    [SerializeField] private Button actionButton;

    private DecoratorItem item;

    public DecoratorItem Item => item;

    public void Bind(
        DecoratorItem newItem,
        Action<DecoratorItem> onPreview,
        Action<DecoratorItem> onAction)
    {
        item = newItem;

        if (nameText == null ||
            stateText == null ||
            actionText == null ||
            previewImage == null ||
            previewButton == null ||
            actionButton == null)
        {
            Debug.LogError(
                "Faltan referencias en DecoratorCardUI.",
                this
            );

            item = null;
            return;
        }

        nameText.text = item.displayName;

        previewImage.sprite =
            item.previewSprite != null
            ? item.previewSprite
            : item.roomSprite;

        previewImage.preserveAspect = true;

        previewButton.onClick.RemoveAllListeners();
        actionButton.onClick.RemoveAllListeners();

        previewButton.onClick.AddListener(
            () => onPreview?.Invoke(item)
        );

        actionButton.onClick.AddListener(
            () => onAction?.Invoke(item)
        );
    }

    public void SetState(
        bool owned,
        bool applied,
        bool previewing,
        bool busy)
    {
        if (item == null)
            return;

        if (applied)
        {
            stateText.text = "Equipado";
            actionText.text = "Aplicado";
        }
        else if (owned)
        {
            stateText.text = previewing
                ? "Vista previa"
                : "Adquirido";

            actionText.text = "Aplicar";
        }
        else
        {
            stateText.text = previewing
                ? "Vista previa"
                : "No adquirido";

            actionText.text = item.price == 0
                ? "Obtener"
                : "Comprar " + item.price;
        }

        previewButton.interactable = !busy;

        actionButton.interactable =
            !busy && !applied;

        if (cardFrame != null)
        {
            cardFrame.color = previewing || applied
                ? new Color32(225, 237, 205, 255)
                : Color.white;
        }
    }
}
