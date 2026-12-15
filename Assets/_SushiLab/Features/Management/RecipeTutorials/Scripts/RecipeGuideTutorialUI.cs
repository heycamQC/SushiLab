
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideTutorialUI : MonoBehaviour
    {
        [Header("Datos compartidos")]

        [SerializeField]
        private RecipeGuideCatalog catalog;

        [Header("Informacion visual")]

        [SerializeField]
        private TMP_Text recipeTitle;

        [SerializeField]
        private Image dishPreview;

        [SerializeField]
        private TMP_Text piecesText;

        [Header("Pasos")]

        [SerializeField]
        private RectTransform stepsRoot;

        [SerializeField]
        private RecipeGuideStepUI stepPrefab;

        [Header("Navegacion")]

        [SerializeField]
        private Button continueButton;

        [Header("Configuracion")]

        [SerializeField]
        private bool showActionLabels = true;

        private Action onFinished;

        private bool isPresenting;

        // ========================================
        // INICIALIZACION
        // ========================================

        private void Awake()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(
                    Finish
                );
            }
        }

        // ========================================
        // MOSTRAR TUTORIAL
        // ========================================

        public bool Present(
            RecipeData recipe,
            Action finishedCallback)
        {
            if (!ValidateReferences())
                return false;

            if (recipe == null)
            {
                Debug.LogError(
                    "Tutorial: receta no asignada.",
                    this
                );

                return false;
            }

            if (recipe.displaySprite == null ||
                recipe.orderedSteps == null ||
                recipe.orderedSteps.Count == 0)
            {
                Debug.LogError(
                    "Tutorial: receta incompleta: " +
                    recipe.displayName,
                    recipe
                );

                return false;
            }

            List<Sprite> sprites =
                new List<Sprite>();

            List<string> labels =
                new List<string>();

            // ====================================
            // LEER LOS PASOS ORIGINALES
            // ====================================

            for (int i = 0;
                 i < recipe.orderedSteps.Count;
                 i++)
            {
                RecipeStep step =
                    recipe.orderedSteps[i];

                if (step == null)
                {
                    Debug.LogError(
                        "Tutorial: paso nulo en " +
                        recipe.displayName +
                        " / Paso: " + (i + 1),
                        this
                    );

                    return false;
                }

                // El catalogo selecciona primero
                // la imagen especifica de la receta.
                Sprite icon =
                    catalog.GetStepIcon(
                        recipe,
                        step,
                        i
                    );

                string label =
                    catalog.GetStepLabel(
                        recipe,
                        step,
                        i
                    );

                if (icon == null)
                {
                    Debug.LogError(
                        "Tutorial: falta el sprite del paso "
                        + (i + 1)
                        + " de "
                        + recipe.displayName
                        + " / Accion: "
                        + label,
                        this
                    );

                    return false;
                }

                sprites.Add(icon);

                labels.Add(
                    string.IsNullOrWhiteSpace(label)
                        ? "Preparar"
                        : label
                );
            }

            // ====================================
            // ULTIMO PASO: EMPLATAR
            // ====================================

            Sprite plate =
                catalog.GetPlateIcon(recipe);

            if (plate == null)
            {
                Debug.LogError(
                    "Tutorial: falta la imagen final de " +
                    recipe.displayName,
                    this
                );

                return false;
            }

            sprites.Add(plate);
            labels.Add("Emplatar");

            if (sprites.Count > 9)
            {
                Debug.LogWarning(
                    "Tutorial: mas de nueve pasos en " +
                    recipe.displayName +
                    ". Revisar espacio del Grid.",
                    recipe
                );
            }

            // ====================================
            // ACTIVAR PANEL
            // ====================================

            onFinished = finishedCallback;
            isPresenting = true;

            gameObject.SetActive(true);

            transform.SetAsLastSibling();

            // ====================================
            // TITULO
            // ====================================

            if (recipeTitle != null)
            {
                recipeTitle.text =
                    recipe.displayName;

                recipeTitle.color =
                    new Color32(121, 84, 63, 255);
            }

            // ====================================
            // IMAGEN DEL PLATILLO
            // ====================================

            dishPreview.sprite =
                recipe.displaySprite;

            dishPreview.color =
                Color.white;

            dishPreview.preserveAspect =
                true;

            dishPreview.raycastTarget =
                false;

            // ====================================
            // CANTIDAD DE PIEZAS
            // ====================================

            if (piecesText != null)
            {
                int pieces =
                    recipe.piecesPerPortion;

                string unit =
                    pieces == 1
                        ? " pieza"
                        : " piezas";

                piecesText.text =
                    "x" + pieces + unit;
            }

            // ====================================
            // LIMPIAR PASOS ANTERIORES
            // ====================================

            ClearSteps();

            // ====================================
            // GENERAR TARJETAS DE PREPARACION
            // ====================================

            for (int i = 0;
                 i < sprites.Count;
                 i++)
            {
                RecipeGuideStepUI view =
                    Instantiate(
                        stepPrefab,
                        stepsRoot,
                        false
                    );

                view.name =
                    "TutorialStep_" + (i + 1);

                view.gameObject.SetActive(true);

                view.Bind(
                    sprites[i],
                    i + 1,
                    labels[i],
                    showActionLabels
                );
            }

            // ====================================
            // ACTUALIZAR DISTRIBUCION
            // ====================================

            Canvas.ForceUpdateCanvases();

            LayoutRebuilder
                .ForceRebuildLayoutImmediate(
                    stepsRoot
                );

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(
                    continueButton.gameObject
                );
            }

            Debug.Log(
                "Tutorial: " +
                recipe.displayName +
                " / Pasos: " +
                sprites.Count +
                " / Piezas: " +
                recipe.piecesPerPortion
            );

            return true;
        }

        // ========================================
        // VALIDAR REFERENCIAS
        // ========================================

        private bool ValidateReferences()
        {
            bool valid = true;

            if (catalog == null)
            {
                Debug.LogError(
                    "Tutorial: falta Catalog.",
                    this
                );

                valid = false;
            }

            if (dishPreview == null)
            {
                Debug.LogError(
                    "Tutorial: falta Dish Preview.",
                    this
                );

                valid = false;
            }

            if (stepsRoot == null)
            {
                Debug.LogError(
                    "Tutorial: falta Steps Root.",
                    this
                );

                valid = false;
            }

            if (stepPrefab == null)
            {
                Debug.LogError(
                    "Tutorial: falta Step Prefab.",
                    this
                );

                valid = false;
            }

            if (continueButton == null)
            {
                Debug.LogError(
                    "Tutorial: falta Continue Button.",
                    this
                );

                valid = false;
            }

            return valid;
        }

        // ========================================
        // ELIMINAR TARJETAS ANTERIORES
        // ========================================

        private void ClearSteps()
        {
            if (stepsRoot == null)
                return;

            for (int i = stepsRoot.childCount - 1;
                 i >= 0;
                 i--)
            {
                Transform child =
                    stepsRoot.GetChild(i);

                child.gameObject.SetActive(false);

                child.SetParent(null, false);

                Destroy(child.gameObject);
            }
        }

        // ========================================
        // BOTON ENTENDIDO
        // ========================================

        public void Finish()
        {
            if (!isPresenting)
                return;

            Action callback = onFinished;

            Hide();

            callback?.Invoke();
        }

        // ========================================
        // OCULTAR TUTORIAL
        // ========================================

        public void Hide()
        {
            isPresenting = false;
            onFinished = null;

            ClearSteps();

            gameObject.SetActive(false);
        }

        // ========================================
        // LIMPIEZA DE EVENTOS
        // ========================================

        private void OnDestroy()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(
                    Finish
                );
            }
        }
    }
}
