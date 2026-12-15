
using System;
using UnityEngine;

public enum DecoratorCategory
{
    Wall,
    Floor,
    Cushion,
    Tablecloth
}

[Serializable]
public class DecoratorItem
{
    [Header("Identificación")]
    public string id;
    public string displayName;
    public DecoratorCategory category;

    [Header("Imágenes")]
    public Sprite roomSprite;
    public Sprite previewSprite;

    [Header("Economía")]
    [Min(0)]
    public int price;

    public bool defaultUnlocked;
}
