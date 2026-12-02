using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CancelToButton : MonoBehaviour
{
    public Button target;

    void Update()
    {
        if (target == null || !target.interactable) return;

        bool cancel = (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
                   || (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);

        if (cancel) target.onClick.Invoke();
    }
}