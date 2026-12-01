using UnityEngine;
using UnityEngine.UI;

/// Fuerza a un panel (la pausa o las opciones) a dibujarse POR ENCIMA de cualquier otra interfaz,
/// aunque el combate cree su propio Canvas por codigo. Se agrega al panel "Pause" y a "OptionsPanel".
/// Funciona tambien si el panel no esta dentro de un Canvas: en ese caso se convierte en uno.
public class PausePanelOnTop : MonoBehaviour
{
    public int sortingOrder = 500;

    void Awake()
    {
        var canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();

        canvas.overrideSorting = true;
        canvas.sortingOrder = sortingOrder;

        if (GetComponent<GraphicRaycaster>() == null)
            gameObject.AddComponent<GraphicRaycaster>();

        // si no tenia ningun Canvas arriba, ahora es uno raiz: necesita su escalador
        if (canvas.isRootCanvas && GetComponent<CanvasScaler>() == null)
        {
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }
    }
}
