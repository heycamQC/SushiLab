
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideCardUI : MonoBehaviour
    {
        [Header("Referencias")]

        [SerializeField] private Image dishImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private Image lockIcon;
        [SerializeField] private TMP_Text unlockDayText;
        [SerializeField] private Button cardButton;

        [Header("Configuracion visual")]

        [SerializeField] private Color unlockedColor =
            Color.white;

        [SerializeField] private Color lockedColor =
            new Color32(255, 255, 255, 85);

        private RecipeData currentRecipe;
        private Action<RecipeData> onSelected;
        private bool isUnlocked;

        public void Bind(
            RecipeData recipe,
            bool unlocked,
            bool showName,
            Action<RecipeData> onClick)
        {
            if (recipe == null)
                return;

            currentRecipe = recipe;
            isUnlocked = unlocked;
            onSelected = onClick;

            // Imagen del platillo.
            if (dishImage != null)
            {
                dishImage.sprite = recipe.displaySprite;

                dishImage.preserveAspect = true;

                dishImage.color = unlocked
                    ? unlockedColor
                    : lockedColor;

                dishImage.raycastTarget = false;
            }

            // Nombre de la receta.
            if (nameText != null)
            {
                nameText.text = recipe.displayName;

                nameText.gameObject.SetActive(showName);

                nameText.raycastTarget = false;
            }

            // Mostrar candado solo si esta bloqueada.
            if (lockIcon != null)
            {
                lockIcon.gameObject.SetActive(!unlocked);

                lockIcon.raycastTarget = false;
            }

            // Mostrar dia solo si esta bloqueada.
            if (unlockDayText != null)
            {
                unlockDayText.text = unlocked
                    ? ""
                    : "Dia " + recipe.unlockDay;

                unlockDayText.gameObject.SetActive(
                    !unlocked
                );

                unlockDayText.raycastTarget = false;
            }

            // Configurar acceso a la receta.
            if (cardButton == null)
            {
                cardButton = GetComponent<Button>();
            }

            if (cardButton != null)
            {
                cardButton.onClick.RemoveListener(
                    HandleClick
                );

                cardButton.onClick.AddListener(
                    HandleClick
                );

                cardButton.interactable = unlocked;
            }
            else
            {
                Debug.LogError(
                    "RecipeCard: falta Card Button.",
                    this
                );
            }
        }

        private void HandleClick()
        {
            if (!isUnlocked || currentRecipe == null)
                return;

            onSelected?.Invoke(currentRecipe);
        }

        private void OnDestroy()
        {
            if (cardButton != null)
            {
                cardButton.onClick.RemoveListener(
                    HandleClick
                );
            }
        }
    }
}
