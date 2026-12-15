
using System.Collections.Generic;
using UnityEngine;

namespace SushiLab.RecipeGuide
{
    public class RecipeGuideKitchenTrigger : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private RecipeGuideCatalog catalog;

        [SerializeField] private RecipeGuideTutorialUI tutorialUI;

        [SerializeField] private IngredientShelfController shelf;

        [Header("Configuracion")]
        [SerializeField] private bool showStarterTutorials = true;

        [Header("Pruebas en Editor")]
        [SerializeField] private bool forceReplayInEditor = false;

        private const string SeenPrefix =
            "SushiLab.RecipeTutorial.Seen.v1.";

        private readonly Queue<RecipeData> pendingRecipes =
            new Queue<RecipeData>();

        private RecipeData currentRecipe;

        private bool pauseOwned;

        private float previousTimeScale = 1f;

        private bool persistProgress = true;

        private bool automaticFlowActive;

        private void Start()
        {
            if (catalog == null || tutorialUI == null)
            {
                Debug.LogError(
                    "KitchenTutorial: faltan referencias.",
                    this
                );

                return;
            }

            tutorialUI.Hide();

            DayFlowManager dayFlow =
                DayFlowManager.Instance;

            if (dayFlow == null)
            {
                Debug.LogWarning(
                    "KitchenTutorial: inicia desde SC_Bootstrap.",
                    this
                );

                return;
            }

            int actualDay =
                dayFlow.CurrentDay;

            int effectiveDay = shelf != null
                ? shelf.EffectiveDay
                : actualDay;

#if UNITY_EDITOR
            if (forceReplayInEditor ||
                actualDay != effectiveDay)
            {
                persistProgress = false;
            }
#endif

            BuildPendingQueue(effectiveDay);

            if (pendingRecipes.Count == 0)
                return;

            automaticFlowActive = true;

            PauseGameplay();

            ShowNextTutorial();
        }

        private void BuildPendingQueue(int day)
        {
            pendingRecipes.Clear();

            HashSet<string> added =
                new HashSet<string>();

            if (catalog.recipes == null)
                return;

            foreach (RecipeData recipe in catalog.recipes)
            {
                if (recipe == null ||
                    string.IsNullOrWhiteSpace(recipe.id))
                {
                    continue;
                }

                if (day < recipe.unlockDay)
                    continue;

                if (!showStarterTutorials &&
                    recipe.unlockDay == 1)
                {
                    continue;
                }

                if (!added.Add(recipe.id))
                    continue;

                bool seen = PlayerPrefs.GetInt(
                    SeenPrefix + recipe.id,
                    0
                ) == 1;

#if UNITY_EDITOR
                if (forceReplayInEditor)
                    seen = false;
#endif

                if (!seen)
                    pendingRecipes.Enqueue(recipe);
            }
        }

        private void ShowNextTutorial()
        {
            while (pendingRecipes.Count > 0)
            {
                currentRecipe =
                    pendingRecipes.Dequeue();

                bool opened = tutorialUI.Present(
                    currentRecipe,
                    CompleteCurrentTutorial
                );

                if (opened)
                    return;

                Debug.LogError(
                    "No se pudo mostrar el tutorial de "
                    + currentRecipe.displayName
                );

                // No se marca como visto si fallo.
                currentRecipe = null;
            }

            EndTutorialFlow();
        }

        private void CompleteCurrentTutorial()
        {
            if (currentRecipe != null &&
                persistProgress)
            {
                PlayerPrefs.SetInt(
                    SeenPrefix + currentRecipe.id,
                    1
                );

                PlayerPrefs.Save();
            }

            currentRecipe = null;

            ShowNextTutorial();
        }

        private void PauseGameplay()
        {
            if (pauseOwned)
                return;

            previousTimeScale = Time.timeScale;

            Time.timeScale = 0f;

            pauseOwned = true;
        }

        private void ResumeGameplay()
        {
            if (!pauseOwned)
                return;

            Time.timeScale = previousTimeScale;

            pauseOwned = false;
        }

        private void EndTutorialFlow()
        {
            if (tutorialUI != null)
                tutorialUI.Hide();

            currentRecipe = null;
            automaticFlowActive = false;

            ResumeGameplay();
        }

        private void OnDisable()
        {
            if (automaticFlowActive)
            {
                pendingRecipes.Clear();
                EndTutorialFlow();
            }
            else
            {
                ResumeGameplay();
            }
        }

        private void OnDestroy()
        {
            ResumeGameplay();
        }

#if UNITY_EDITOR
        [ContextMenu("Resetear tutoriales vistos")]
        private void ResetSeenTutorials()
        {
            if (catalog == null ||
                catalog.recipes == null)
            {
                return;
            }

            foreach (RecipeData recipe in catalog.recipes)
            {
                if (recipe == null)
                    continue;

                PlayerPrefs.DeleteKey(
                    SeenPrefix + recipe.id
                );
            }

            PlayerPrefs.Save();

            Debug.Log(
                "Tutoriales vistos reiniciados."
            );
        }
#endif
    }
}
