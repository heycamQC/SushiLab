using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class MainMenuController : MonoBehaviour
{
    [Header("Paneles UI")]
    [SerializeField] private GameObject panelAjustes;
    [SerializeField] private GameObject panelRecetario;
    [Header("Botones")]
    [SerializeField] private Button botonAjustes;
    [SerializeField] private Button botonRecetario;
    [SerializeField] private Button botonIrRestaurante;
    [SerializeField] private Button botonIrArcade;
    [SerializeField] private Button botonSalirAjustes;
    [SerializeField] private Button botonSalirRecetario;

    [Header("Controles de audio")]
    [SerializeField] private Slider sliderVolumenTotal;
    [SerializeField] private Slider sliderVolumenMusica;
    [SerializeField] private Slider sliderVolumenEfectos;
    [SerializeField] private Toggle toggleMusica;
    [SerializeField] private Toggle toggleEfectos;

    private AudioManager audioManager;

    private void Start()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (panelRecetario != null) panelRecetario.SetActive(false);
        
        if (botonAjustes != null) botonAjustes.onClick.AddListener(AbrirAjustes);
        if (botonRecetario != null) botonRecetario.onClick.AddListener(AbrirRecetario);       
        if (botonSalirAjustes != null) botonSalirAjustes.onClick.AddListener(CerrarAjustes);
        if (botonSalirRecetario != null) botonSalirRecetario.onClick.AddListener(CerrarRecetario);
        if (botonIrRestaurante != null) botonIrRestaurante.onClick.AddListener(IrAlRestaurante);
        if (botonIrArcade != null) botonIrArcade.onClick.AddListener(IrAlArcade);

        audioManager = AudioManager.Instance;
        if (audioManager == null)
        {
            Debug.LogError(
                "MainMenuController: no se encontro AudioManager. Inicia el juego desde SC_Bootstrap.",
                this
            );
            return;
        }

        if (sliderVolumenTotal != null)
        {
            sliderVolumenTotal.SetValueWithoutNotify(audioManager.MasterVolume);
            sliderVolumenTotal.onValueChanged.AddListener(audioManager.SetMasterVolume);
        }

        if (sliderVolumenMusica != null)
        {
            sliderVolumenMusica.SetValueWithoutNotify(audioManager.MusicVolume);
            sliderVolumenMusica.onValueChanged.AddListener(audioManager.SetMusicVolume);
        }

        if (sliderVolumenEfectos != null)
        {
            sliderVolumenEfectos.SetValueWithoutNotify(audioManager.SfxVolume);
            sliderVolumenEfectos.onValueChanged.AddListener(audioManager.SetSfxVolume);
        }

        if (toggleMusica != null)
        {
            toggleMusica.SetIsOnWithoutNotify(audioManager.MusicEnabled);
            toggleMusica.onValueChanged.AddListener(audioManager.SetMusicEnabled);
        }

        if (toggleEfectos != null)
        {
            toggleEfectos.SetIsOnWithoutNotify(audioManager.SfxEnabled);
            toggleEfectos.onValueChanged.AddListener(audioManager.SetSfxEnabled);
        }
    }

    private void OnDestroy()
    {
        if (sliderVolumenTotal != null && audioManager != null)
            sliderVolumenTotal.onValueChanged.RemoveListener(audioManager.SetMasterVolume);

        if (sliderVolumenMusica != null && audioManager != null)
            sliderVolumenMusica.onValueChanged.RemoveListener(audioManager.SetMusicVolume);

        if (sliderVolumenEfectos != null && audioManager != null)
            sliderVolumenEfectos.onValueChanged.RemoveListener(audioManager.SetSfxVolume);

        if (toggleMusica != null && audioManager != null)
            toggleMusica.onValueChanged.RemoveListener(audioManager.SetMusicEnabled);

        if (toggleEfectos != null && audioManager != null)
            toggleEfectos.onValueChanged.RemoveListener(audioManager.SetSfxEnabled);

        if (botonAjustes != null) botonAjustes.onClick.RemoveListener(AbrirAjustes);
        if (botonRecetario != null) botonRecetario.onClick.RemoveListener(AbrirRecetario);
        if (botonSalirAjustes != null) botonSalirAjustes.onClick.RemoveListener(CerrarAjustes);
        if (botonSalirRecetario != null) botonSalirRecetario.onClick.RemoveListener(CerrarRecetario);
        if (botonIrRestaurante != null) botonIrRestaurante.onClick.RemoveListener(IrAlRestaurante);
        if (botonIrArcade != null) botonIrArcade.onClick.RemoveListener(IrAlArcade);
    }

    // ==========================================
    // BOTONES DE PANELES
    // ==========================================
    
    public void AbrirAjustes()
    {
        if (panelAjustes != null) panelAjustes.SetActive(true);
    }

    public void CerrarAjustes()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
    }

    public void AbrirRecetario()
    {
        if (panelRecetario != null) panelRecetario.SetActive(true);
    }

    public void CerrarRecetario()
    {
        if (panelRecetario != null) panelRecetario.SetActive(false);
    }



    public void IrAlRestaurante()
    {
        SceneManager.LoadScene("SC_Restaurant");
    }
    public void IrAlArcade()
    {
        TabletNavigation.Clear();
        SceneManager.LoadScene("SC_Arcade");
    }
}