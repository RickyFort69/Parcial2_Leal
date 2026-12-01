using UnityEngine;
using UnityEngine.EventSystems;

/// Agranda un boton cuando esta seleccionado (con joystick o teclado), para ver donde esta el foco.
/// Funciona aunque el boton no tenga transicion de color.
public class UiSelectScale : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public float scale = 1.1f;
    Vector3 original;
    bool captured;

    void Capture()
    {
        if (captured) return;
        original = transform.localScale;
        captured = true;
    }

    void Awake() => Capture();

    public void OnSelect(BaseEventData eventData)
    {
        Capture();
        transform.localScale = original * scale;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Capture();
        transform.localScale = original;
    }

    void OnDisable()
    {
        if (captured) transform.localScale = original;
    }
}
