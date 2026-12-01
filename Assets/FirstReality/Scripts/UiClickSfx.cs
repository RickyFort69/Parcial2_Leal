using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Sonido de click y de "mover seleccion" para un boton, slider o toggle.
/// Sirve con mouse y con joystick/teclado (el sonido de mover suena cuando el foco llega al boton).
/// Si no le ponés clips usa los del AudioManager (Ui Click / Ui Move).
[RequireComponent(typeof(Selectable))]
public class UiClickSfx : MonoBehaviour, ISelectHandler, ISubmitHandler, IPointerClickHandler
{
    public AudioClip clickOverride;
    public AudioClip moveOverride;

    float enabledAt;

    // evita que suene al abrir un panel, cuando UIFocus deja seleccionado el primer boton
    void OnEnable() => enabledAt = Time.unscaledTime;

    public void OnSelect(BaseEventData eventData)
    {
        if (Time.unscaledTime - enabledAt < 0.15f) return;
        var am = AudioManager.Instance;
        AudioManager.Sfx(moveOverride != null ? moveOverride : am.uiMove);
    }

    public void OnSubmit(BaseEventData eventData) => Click();
    public void OnPointerClick(PointerEventData eventData) => Click();

    void Click()
    {
        var am = AudioManager.Instance;
        AudioManager.Sfx(clickOverride != null ? clickOverride : am.uiClick);
    }
}
