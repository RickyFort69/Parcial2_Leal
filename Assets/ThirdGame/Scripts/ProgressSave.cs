using UnityEngine;

/// Guarda el mejor progreso (0 a 1) de cada nivel con PlayerPrefs.
public static class ProgressSave
{
    static string Key(LevelData level) => $"best_{level.sceneName}";

    public static float GetBest(LevelData level) => PlayerPrefs.GetFloat(Key(level), 0f);

    public static void Submit(LevelData level, float progress)
    {
        if (level == null || progress <= GetBest(level)) return;
        PlayerPrefs.SetFloat(Key(level), Mathf.Clamp01(progress));
        PlayerPrefs.Save();
    }

    public static void Reset(LevelData level) => PlayerPrefs.DeleteKey(Key(level));
}
