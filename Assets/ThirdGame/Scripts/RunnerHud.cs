using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunnerHud : MonoBehaviour
{
    public RunnerGameManager game;
    public PlayerRunner player;

    public Slider progressBar;
    public TMP_Text progressText;
    public TMP_Text attemptsText;
    public GameObject winPanel;

    void OnEnable() => player.OnWon += ShowWin;
    void OnDisable() => player.OnWon -= ShowWin;

    void Start()
    {
        winPanel.SetActive(false);
        attemptsText.text = $"Intento {RunnerGameManager.Attempts}";
    }

    void ShowWin()
    {
        progressBar.value = 1f;
        progressText.text = "100%";
        winPanel.SetActive(true);
    }

    void Update()
    {
        if (!player.IsAlive) return;
        float p = game.Progress;
        progressBar.value = p;
        progressText.text = $"{Mathf.RoundToInt(p * 100f)}%";
    }
}
