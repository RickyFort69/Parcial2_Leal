using UnityEngine;

/// Opciones guardadas en PlayerPrefs (volumen y pantalla completa).
/// Es generica a proposito: sirve igual para los tres juegos.
public static class GameSettings
{
    const string VolumeKey = "opt_volume";
    const string FullscreenKey = "opt_fullscreen";

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set
        {
            value = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
        }
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            ApplyFullscreen(value);
        }
    }

    static void ApplyFullscreen(bool on)
    {
        if (on)
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        else
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
    }

    /// Aplica lo guardado apenas arranca cualquier escena del juego.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplySaved()
    {
        AudioListener.volume = Volume;
        if (PlayerPrefs.HasKey(FullscreenKey)) ApplyFullscreen(Fullscreen);
    }

    public static void Save() => PlayerPrefs.Save();
}
