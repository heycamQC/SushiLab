
using UnityEngine;
using UnityEngine.UI;

public class PreparedDishView : MonoBehaviour
{
    [Header("Imagenes del Nigiri")]
    [SerializeField] private Image imageRiceMound;
    [SerializeField] private Image imageNigiriFinal;

    [Header("Unagi Nigiri")]
    [SerializeField] private Sprite unagiNoSauceSprite;

    [Header("Imagenes del Maki")]
    [SerializeField] private Image imageRollNori;
    [SerializeField] private Image imageRollRice;
    [SerializeField] private Image imageRollCucumber;
    [SerializeField] private Image imageRollUncut;
    [SerializeField] private Image imageRollCut;

    [Header("Rellenos adicionales de Roll")]
    [SerializeField] private Image imageRollSurimi;
    [SerializeField] private Image imageRollAvocado;

    [Header("California Roll")]
    [SerializeField] private Image imageCaliforniaRollUncut;
    [SerializeField] private Image imageCaliforniaRollCut;


    // Metodo auxiliar para mostrar u ocultar una imagen.
    private void SetImageVisible(Image image, bool visible)
    {
        if (image != null)
            image.enabled = visible;
    }


    // Oculta todas las imagenes de preparacion.
    public void ClearView()
    {
        SetImageVisible(imageRiceMound, false);
        SetImageVisible(imageNigiriFinal, false);

        SetImageVisible(imageRollNori, false);
        SetImageVisible(imageRollRice, false);
        SetImageVisible(imageRollCucumber, false);
        SetImageVisible(imageRollUncut, false);
        SetImageVisible(imageRollCut, false);

        SetImageVisible(imageRollSurimi, false);
        SetImageVisible(imageRollAvocado, false);

        SetImageVisible(imageCaliforniaRollUncut, false);
        SetImageVisible(imageCaliforniaRollCut, false);
    }


    // NIGIRI: mostrar arroz moldeado.
    public void ShowRice()
    {
        ClearView();

        SetImageVisible(imageRiceMound, true);
    }


    // UNAGI: anguila colocada, aun sin salsa.
    public void ShowUnagiNoSauce()
    {
        if (imageNigiriFinal == null ||
            unagiNoSauceSprite == null)
            return;

        ClearView();

        imageNigiriFinal.sprite = unagiNoSauceSprite;
        imageNigiriFinal.color = Color.white;
        imageNigiriFinal.enabled = true;
    }


    // NIGIRI: mostrar la porcion terminada.
    public void ShowFinal(RecipeData recipe)
    {
        if (recipe == null ||
            recipe.displaySprite == null ||
            imageNigiriFinal == null)
            return;

        ClearView();

        imageNigiriFinal.sprite = recipe.displaySprite;
        imageNigiriFinal.color = Color.white;
        imageNigiriFinal.enabled = true;
    }


    // ROLL: colocar el nori.
    public void ShowRollNori()
    {
        ClearView();

        SetImageVisible(imageRollNori, true);
    }


    // ROLL: extender el arroz sobre el nori.
    public void ShowRollRice()
    {
        ClearView();

        SetImageVisible(imageRollNori, true);
        SetImageVisible(imageRollRice, true);
    }


    // MAKI CLASSIC: colocar pepino.
    public void ShowRollCucumber()
    {
        ShowRollRice();

        SetImageVisible(imageRollCucumber, true);
    }


    // MAKI CLASSIC: roll entero.
    public void ShowRollUncut()
    {
        ClearView();

        SetImageVisible(imageRollUncut, true);
    }


    // MAKI CLASSIC: roll cortado.
    public void ShowRollCut()
    {
        ClearView();

        SetImageVisible(imageRollCut, true);
    }


    // CALIFORNIA ROLL: colocar surimi.
    public void ShowRollSurimi()
    {
        ShowRollRice();

        SetImageVisible(imageRollSurimi, true);
    }


    // CALIFORNIA ROLL: colocar palta
    // manteniendo el surimi visible.
    public void ShowRollSurimiAndAvocado()
    {
        ShowRollSurimi();

        SetImageVisible(imageRollAvocado, true);
    }


    // CALIFORNIA ROLL: roll entero.
    public void ShowCaliforniaRollUncut()
    {
        ClearView();

        SetImageVisible(
            imageCaliforniaRollUncut,
            true
        );
    }


    // CALIFORNIA ROLL: roll cortado.
    public void ShowCaliforniaRollCut()
    {
        ClearView();

        SetImageVisible(
            imageCaliforniaRollCut,
            true
        );
    }
}
