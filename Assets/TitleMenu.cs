using UnityEngine;
using UnityEngine.SceneManagement;

/// Menu principal simple y generico: titulo, Jugar, Opciones y Salir.
/// Va en un objeto vacio FUERA del Canvas (para que nunca se apague).
public class TitleMenu : MonoBehaviour
{
    [Header("Escena a cargar al jugar (tiene que estar en Build Profiles)")]
    public string gameSceneName;

    [Header("Paneles")]
    public GameObject mainPanel;      // titulo + botones
    public GameObject optionsPanel;   // el prefab OptionsPanel

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ShowMain();
    }

    public void Play() => SceneManager.LoadScene(gameSceneName);

    public void ShowMain()
    {
        mainPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    public void ShowOptions()
    {
        mainPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
