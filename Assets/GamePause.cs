using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Pausa generica para cualquier juego: Esc / P / Start del joystick.
/// Frena el tiempo y el audio. Va en un objeto vacio que NO sea el panel.
public class GamePause : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panel;           // panel de pausa (Reanudar, Opciones, Reiniciar, Menu)
    public GameObject optionsPanel;    // el prefab OptionsPanel

    [Header("Escena del menu principal")]
    public string menuSceneName;

    /// Ponelo en true desde otro script cuando no se deba poder pausar (game over, cinematica...)
    public bool blocked;

    public bool IsPaused { get; private set; }

    InputAction pauseAction;

    void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Keyboard>/p");
        pauseAction.AddBinding("<Gamepad>/start");
    }

    void OnEnable() => pauseAction.Enable();
    void OnDisable() => pauseAction.Disable();

    void OnDestroy()
    {
        pauseAction.Dispose();
        // por si salimos de la escena en pausa
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Start()
    {
        panel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    void Update()
    {
        if (!pauseAction.WasPressedThisFrame()) return;

        // si las opciones estan abiertas, Esc / Start las cierra primero
        if (optionsPanel != null && optionsPanel.activeSelf)
        {
            optionsPanel.SetActive(false);
            return;
        }

        if (IsPaused) Resume(); else Pause();
    }

    public void Pause()
    {
        if (IsPaused || blocked) return;
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        panel.SetActive(true);
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        panel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(menuSceneName);
    }
}
