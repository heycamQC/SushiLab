
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RestaurantDecorationUI : MonoBehaviour
{
    private const string SaveKey =
        "SushiLab.Decorator.LocalDraft.v1";

    [Header("Capas del restaurante")]
    [SerializeField] private Image wallImage;
    [SerializeField] private Image floorImage;
    [SerializeField] private Image[] cushionImages;

    [Header("Sprites disponibles")]
    [SerializeField] private Sprite[] wallSprites;
    [SerializeField] private Sprite[] floorSprites;
    [SerializeField] private Sprite[] cushionSprites;

    private readonly string[] wallIds =
    {
        "wall_shoj",
        "wall_bamboo",
        "wall_clay"
    };

    private readonly string[] floorIds =
    {
        "floor_classic",
        "floor_dark",
        "floor_wood"
    };

    private readonly string[] cushionIds =
    {
        "cushion_base",
        "cushion_lavender",
        "cushion_pink",
        "cushion_sage",
        "cushion_terracotta"
    };

    [Serializable]
    private class SaveData
    {
        public List<string> applied;
    }

    private void Start()
    {
        // Las decoraciones no deben bloquear botones.
        foreach (Image image in GetComponentsInChildren<Image>(true))
        {
            image.raycastTarget = false;
        }

        ApplySavedDecoration();
    }

    public void ApplySavedDecoration()
    {
        List<string> applied = new List<string>();

        if (PlayerPrefs.HasKey(SaveKey))
        {
            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(
                    PlayerPrefs.GetString(SaveKey)
                );

                if (data != null && data.applied != null)
                    applied = data.applied;
            }
            catch (Exception)
            {
                Debug.LogWarning(
                    "No se pudo leer la decoracion guardada."
                );
            }
        }

        Sprite wall = FindSprite(
            applied, wallIds, wallSprites
        );

        Sprite floor = FindSprite(
            applied, floorIds, floorSprites
        );

        Sprite cushion = FindSprite(
            applied, cushionIds, cushionSprites
        );

        if (wallImage != null && wall != null)
            wallImage.sprite = wall;

        if (floorImage != null && floor != null)
            floorImage.sprite = floor;

        if (cushionImages != null && cushion != null)
        {
            foreach (Image image in cushionImages)
            {
                if (image != null)
                    image.sprite = cushion;
            }
        }
    }

    private Sprite FindSprite(
        List<string> applied,
        string[] ids,
        Sprite[] sprites)
    {
        if (sprites == null || sprites.Length == 0)
            return null;

        for (int i = 0; i < ids.Length && i < sprites.Length; i++)
        {
            if (applied.Contains(ids[i]) && sprites[i] != null)
                return sprites[i];
        }

        // Si no hay decoracion guardada, usar la inicial.
        return sprites[0];
    }
}
