
using System;
using UnityEngine;

namespace SushiLab.RecipeGuide
{
    [Serializable]
    public class GuideIngredientVisual
    {
        public IngredientData ingredient;
        public Sprite icon;
    }

    [Serializable]
    public class GuideVisualStep
    {
        public Sprite icon;
        public string label;
    }

    [Serializable]
    public class GuideRecipeVisualOverride
    {
        public RecipeData recipe;

        public GuideVisualStep[] steps =
            new GuideVisualStep[0];
    }

    [CreateAssetMenu(
        fileName = "SO_RecipeGuideCatalog",
        menuName = "SushiLab/Recipe Guide/Visual Catalog"
    )]
    public class RecipeGuideCatalog : ScriptableObject
    {
        [Header("Recetas originales de Heidy")]

        public RecipeData[] recipes =
            new RecipeData[0];

        [Header("Iconos alternativos de ingredientes")]

        public GuideIngredientVisual[] ingredientVisuals =
            new GuideIngredientVisual[0];

        [Header("Posicion del arroz")]

        public Sprite riceCenter;
        public Sprite riceLeft;

        [Header("Acciones generales de cocina")]

        public Sprite rollIcon;
        public Sprite cutIcon;
        public Sprite coneIcon;
        public Sprite plateIcon;

        [Header("Imagenes especificas por receta")]

        public GuideRecipeVisualOverride[] recipeVisualOverrides =
            new GuideRecipeVisualOverride[0];

        // ========================================
        // IMAGENES DE INGREDIENTES
        // ========================================

        public Sprite GetIngredientIcon(
            IngredientData ingredient)
        {
            if (ingredient == null)
                return null;

            if (ingredientVisuals != null)
            {
                foreach (var visual in ingredientVisuals)
                {
                    if (visual != null &&
                        visual.ingredient == ingredient &&
                        visual.icon != null)
                    {
                        return visual.icon;
                    }
                }
            }

            return ingredient.sprite;
        }

        // ========================================
        // IMAGENES ESPECIFICAS POR RECETA
        // ========================================

        public GuideVisualStep GetVisualStep(
            RecipeData recipe,
            int stepIndex)
        {
            if (recipe == null ||
                recipeVisualOverrides == null ||
                stepIndex < 0)
            {
                return null;
            }

            foreach (var entry in recipeVisualOverrides)
            {
                if (entry == null ||
                    entry.recipe != recipe ||
                    entry.steps == null)
                {
                    continue;
                }

                if (stepIndex >= entry.steps.Length)
                    continue;

                return entry.steps[stepIndex];
            }

            return null;
        }

        // ========================================
        // IMAGEN DE CADA PASO
        // ========================================

        public Sprite GetStepIcon(
            RecipeData recipe,
            RecipeStep step,
            int index)
        {
            if (recipe == null || step == null)
                return null;

            // Prioridad: imagen especifica de la receta.
            GuideVisualStep visual =
                GetVisualStep(recipe, index);

            if (visual != null &&
                visual.icon != null)
            {
                return visual.icon;
            }

            // Respaldo: acciones generales.
            switch (step.stepType)
            {
                case RecipeStepType.AddIngredient:

                    if (step.ingredient == null)
                        return null;

                    bool isRice =
                        step.ingredient.id == "rice_shari";

                    if (isRice && index == 1)
                    {
                        if (recipe.recipeFamily ==
                            SushiFamily.Roll &&
                            riceCenter != null)
                        {
                            return riceCenter;
                        }

                        if (recipe.recipeFamily ==
                            SushiFamily.Temaki &&
                            riceLeft != null)
                        {
                            return riceLeft;
                        }
                    }

                    return GetIngredientIcon(
                        step.ingredient
                    );

                case RecipeStepType.Roll:
                    return rollIcon;

                case RecipeStepType.Cut:
                    return cutIcon;

                case RecipeStepType.FormCone:
                    return coneIcon;

                default:
                    return null;
            }
        }

        // ========================================
        // TEXTO CORTO DE CADA PASO
        // ========================================

        public string GetStepLabel(
            RecipeData recipe,
            RecipeStep step,
            int index)
        {
            if (recipe == null || step == null)
                return string.Empty;

            // Prioridad: texto especifico configurado.
            GuideVisualStep visual =
                GetVisualStep(recipe, index);

            if (visual != null &&
                !string.IsNullOrWhiteSpace(visual.label))
            {
                return visual.label;
            }

            switch (step.stepType)
            {
                case RecipeStepType.AddIngredient:

                    if (step.ingredient == null)
                        return "Ingrediente";

                    if (step.ingredient.id == "rice_shari")
                    {
                        if (index == 1)
                        {
                            if (recipe.recipeFamily ==
                                SushiFamily.Roll)
                            {
                                return "Arroz al centro";
                            }

                            if (recipe.recipeFamily ==
                                SushiFamily.Temaki)
                            {
                                return "Arroz a la izquierda";
                            }
                        }

                        return "Arroz";
                    }

                    return GetShortIngredientLabel(
                        step.ingredient
                    );

                case RecipeStepType.Roll:
                    return "Enrollar";

                case RecipeStepType.Cut:
                    return "Cortar";

                case RecipeStepType.FormCone:
                    return "Formar cono";

                default:
                    return "Preparar";
            }
        }

        // ========================================
        // NOMBRES CORTOS PARA LOS INGREDIENTES
        // ========================================

        private string GetShortIngredientLabel(
            IngredientData ingredient)
        {
            if (ingredient == null)
                return "Ingrediente";

            string id = ingredient.id ?? string.Empty;

            id = id.ToLowerInvariant();

            if (id.Contains("rice") ||
                id.Contains("shari"))
                return "Arroz";

            if (id.Contains("nori"))
                return "Nori";

            if (id.Contains("sauce") ||
                id.Contains("salsa"))
                return "Salsa";

            if (id.Contains("tuna") ||
                id.Contains("maguro") ||
                id.Contains("atun"))
                return "Atun";

            if (id.Contains("salmon") ||
                id.Contains("sake"))
                return "Salmon";

            if (id.Contains("cucumber") ||
                id.Contains("pepino"))
                return "Pepino";

            if (id.Contains("avocado") ||
                id.Contains("palta"))
                return "Palta";

            if (id.Contains("surimi"))
                return "Surimi";

            if (id.Contains("unagi") ||
                id.Contains("eel") ||
                id.Contains("anguila"))
                return "Anguila";

            if (id.Contains("tamago") ||
                id.Contains("egg"))
                return "Tamago";

            if (id.Contains("masago"))
                return "Masago";

            if (id.Contains("ikura") ||
                id.Contains("roe"))
                return "Huevas";

            if (string.IsNullOrWhiteSpace(id))
                return "Ingrediente";

            return id.Replace("_", " ");
        }

        // ========================================
        // IMAGEN FINAL DEL PLATILLO
        // ========================================

        public Sprite GetPlateIcon(RecipeData recipe)
        {
            // Cada receta muestra su propio resultado.
            if (recipe != null &&
                recipe.displaySprite != null)
            {
                return recipe.displaySprite;
            }

            // Icono general solamente como respaldo.
            return plateIcon;
        }
    }
}
