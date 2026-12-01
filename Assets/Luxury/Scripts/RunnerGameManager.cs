using UnityEngine;
using UnityEngine.SceneManagement;

public class RunnerGameManager : MonoBehaviour
{
    public static int Attempts = 1;   // sobrevive al recargar la escena

    [Header("Datos")]
    public LevelData level;
    public string menuSceneName = "MainMenu";

    [Header("Referencias")]
    public PlayerRunner player;
    public Conductor conductor;
    public Transform startPoint;
    public Transform finishPoint;

    bool finished;

    public float Progress
    {
        get
        {
            float total = finishPoint.position.x - startPoint.position.x;
            return Mathf.Clamp01((player.transform.position.x - startPoint.position.x) / total);
        }
    }

    void OnEnable()
    {
        player.OnDied += HandleDeath;
        player.OnWon += HandleWin;
    }

    void OnDisable()
    {
        player.OnDied -= HandleDeath;
        player.OnWon -= HandleWin;
    }

    void HandleDeath()
    {
        if (finished) return;
        finished = true;
        ProgressSave.Submit(level, Progress);
        conductor.Stop();
        Attempts++;
        Invoke(nameof(Restart), 1f);   // reinicio rapido, como Geometry Dash
    }

    void HandleWin()
    {
        if (finished) return;
        finished = true;
        ProgressSave.Submit(level, 1f);
        conductor.Stop();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ResetAttempts()
    {
        Attempts = 1;
        Restart();
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
