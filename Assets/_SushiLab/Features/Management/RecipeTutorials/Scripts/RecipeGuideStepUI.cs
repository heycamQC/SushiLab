
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideStepUI : MonoBehaviour
    {
        [Header("Referencias visuales")]

        [SerializeField] private Image stepIcon;

        [SerializeField] private TMP_Text stepNumber;

        [SerializeField] private TMP_Text actionLabel;

        public void Bind(
            Sprite icon,
            int number,
            string label,
            bool showActionLabels)
        {
            if (stepIcon != null)
            {
                stepIcon.sprite = icon;
                stepIcon.color = Color.white;
                stepIcon.preserveAspect = true;
                stepIcon.raycastTarget = false;

                stepIcon.enabled = icon != null;
            }

            if (stepNumber != null)
            {
                stepNumber.text = number.ToString();
                stepNumber.raycastTarget = false;
            }

            if (actionLabel != null)
            {
                actionLabel.text = label ?? string.Empty;
                actionLabel.raycastTarget = false;

                actionLabel.gameObject.SetActive(
                    showActionLabels
                );
            }
        }
    }
}
