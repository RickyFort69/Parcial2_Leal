using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ponelo en CADA panel del menu (Main Panel, LevelsPanel, OptionsPanel).
// - Al abrirse el panel, selecciona un boton.
// - Si despues se pierde la seleccion (por ejemplo, clickeaste con el mouse y el panel cambio),
//   la recupera apenas se toca el joystick, las flechas o Enter.
public class PanelAutoFocus : MonoBehaviour
{
    [Tooltip("Opcional: boton que queda seleccionado primero. Si esta vacio usa el primero que encuentre en el panel.")]
    public Selectable first;

    void OnEnable()
    {
        StartCoroutine(SelectAfterFrames());
    }

    IEnumerator SelectAfterFrames()
    {
        // esperamos un par de frames: los botones creados por codigo (niveles) ya existen
        yield return null;
        yield return null;
        Select();
    }

    void Update()
    {
        var es = EventSystem.current;
        if (es == null) return;

        var cur = es.currentSelectedGameObject;
        bool valid = cur != null && cur.activeInHierarchy && cur.transform.IsChildOf(transform);
        if (valid) return;

        if (UsedNavigationInput()) Select();
    }

    void Select()
    {
        var es = EventSystem.current;
        if (es == null) return;

        Selectable target = null;

        if (first != null && first.gameObject.activeInHierarchy && first.interactable)
            target = first;

        if (target == null)
        {
            foreach (var s in GetComponentsInChildren<Selectable>(false))
            {
                if (s.gameObject.activeInHierarchy && s.interactable) { target = s; break; }
            }
        }

        if (target == null) return;

        es.SetSelectedGameObject(null);
        es.SetSelectedGameObject(target.gameObject);
    }

    static bool UsedNavigationInput()
    {
        var g = Gamepad.current;
        if (g != null)
        {
            if (g.dpad.ReadValue().sqrMagnitude > 0.1f) return true;
            if (g.leftStick.ReadValue().sqrMagnitude > 0.25f) return true;
            if (g.buttonSouth.wasPressedThisFrame) return true;
        }

        var k = Keyboard.current;
        if (k != null)
        {
            if (k.upArrowKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame ||
                k.leftArrowKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame ||
                k.enterKey.wasPressedThisFrame) return true;
        }
        return false;
    }
}
