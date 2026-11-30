using UnityEngine;
using UnityEngine.EventSystems;

/// Deja seleccionado un elemento de la UI para poder navegar con joystick o teclado.
/// Ponelo en cada panel (menu, pausa, opciones, victoria).
public class UIFocus : MonoBehaviour
{
    public GameObject first;             // el boton que arranca seleccionado
    public Transform firstChildOf;       // alternativa: el primer hijo de un contenedor (lista de niveles)

    GameObject Target
    {
        get
        {
            if (first != null) return first;
            if (firstChildOf != null && firstChildOf.childCount > 0) return firstChildOf.GetChild(0).gameObject;
            return null;
        }
    }

    void OnEnable() => Select();

    void Update()
    {
        var es = EventSystem.current;
        if (es == null) return;

        var current = es.currentSelectedGameObject;
        if (current == null || !current.activeInHierarchy) Select();
    }

    void Select()
    {
        var es = EventSystem.current;
        var target = Target;
        if (es != null && target != null) es.SetSelectedGameObject(target);
    }
}
