using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Panel de opciones: slider de volumen y pantalla completa / ventana.
/// Se usa igual en el menu principal y en la pausa.
public class OptionsPanel : MonoBehaviour
{
    public Slider volumeSlider;          // Min 0, Max 1
    public TMP_Text volumeLabel;         // opcional ("80%")
    public Toggle fullscreenToggle;      // tildado = pantalla completa

    void OnEnable()
    {
        volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
        UpdateLabel(GameSettings.Volume);

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
    }

    void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        fullscreenToggle.onValueChanged.RemoveListener(OnFullscreenChanged);
        GameSettings.Save();
    }

    void OnVolumeChanged(float value)
    {
        GameSettings.Volume = value;
        UpdateLabel(value);
    }

    void OnFullscreenChanged(bool on) => GameSettings.Fullscreen = on;

    void UpdateLabel(float value)
    {
        if (volumeLabel != null) volumeLabel.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }
}
