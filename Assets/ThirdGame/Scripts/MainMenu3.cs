using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu3 : MonoBehaviour
{
    [Header("Datos")]
    public LevelCatalog catalog;

    [Header("UI")]
    public GameObject mainPanel;
    public GameObject levelsPanel;
    public Transform levelsContainer;   // con Vertical o Horizontal Layout Group
    public LevelButton levelButtonPrefab;

    void Start()
    {
        Time.timeScale = 1f;
        BuildLevelList();
        ShowMain();
    }

    void BuildLevelList()
    {
        foreach (Transform child in levelsContainer) Destroy(child.gameObject);

        foreach (var level in catalog.levels)
        {
            var card = Instantiate(levelButtonPrefab, levelsContainer);
            card.name = $"LevelButton_{level.levelName}";
            card.Setup(level, Play);
        }
    }

    void Play(LevelData level)
    {
        RunnerGameManager.Attempts = 1;
        SceneManager.LoadScene(level.sceneName);
    }

    public void ShowMain()
    {
        mainPanel.SetActive(true);
        levelsPanel.SetActive(false);
    }

    public void ShowLevels()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(true);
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
