
using UnityEngine;

[CreateAssetMenu(
    fileName = "RB_Recipe",
    menuName = "SushiLab/Recipe Book/Recipe Entry"
)]
public class RecipeBookEntry : ScriptableObject
{
    [Header("Identificacion")]
    public string recipeId;

    public string displayName;

    [Header("Ilustracion")]
    public Sprite dishSprite;

    [Header("Estado inicial")]
    public bool unlockedByDefault = true;
}
