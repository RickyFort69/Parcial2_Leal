using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class RunnerPauseMenu : MonoBehaviour
{
    public RunnerGameManager game;
    public PlayerRunner player;
    public Conductor conductor;

    public GameObject panel;
    public TMP_Text countdownText;
    public float countdownStep = 0.6f;

    InputAction pauseAction;
    bool paused, counting;

    void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Keyboard>/p");
        pauseAction.AddBinding("<Gamepad>/start");
    }

    void OnEnable() => pauseAction.Enable();
    void OnDisable() => pauseAction.Disable();
    void OnDestroy() => pauseAction.Dispose();

    void Start()
    {
        panel.SetActive(false);
        countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!pauseAction.WasPressedThisFrame()) return;
        if (paused) Resume(); else Pause();
    }

    public void Pause()
    {
        if (paused || counting || !player.IsAlive || conductor.SongTime < 0.1f) return;
        paused = true;
        conductor.Pause();
        Time.timeScale = 0f;
        panel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused || counting) return;
        StartCoroutine(ResumeRoutine());
    }

    IEnumerator ResumeRoutine()
    {
        counting = true;
        panel.SetActive(false);
        countdownText.gameObject.SetActive(true);

        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(countdownStep);
        }

        countdownText.gameObject.SetActive(false);
        conductor.Resume();
        Time.timeScale = 1f;
        paused = false;
        counting = false;
    }

    public void Restart() => game.Restart();
    public void GoToMenu() => game.GoToMenu();
}
