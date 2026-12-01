using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// Ventana de opciones (volumen y pantalla completa) armada por codigo, para agregar a un menu que YA existe.
/// Va en un objeto vacio de la escena. Despues, en el OnClick del boton "Opciones" de tu menu:
/// arrastrá ese objeto y elegí OptionsPopup > Open.
/// Se maneja con mouse, teclado o joystick; Esc / B / Retroceso la cierran.
public class OptionsPopup : MonoBehaviour
{
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.9f, 0.3f);

    class Row
    {
        public Image background;
        public TMP_Text label;
        public Func<string> getText;
        public Action submit;
        public Action<int> horizontal;
    }

    GameObject canvasGO;
    readonly List<Row> rows = new List<Row>();
    int index;
    bool isOpen;
    bool navWasEnabled = true;
    int openedFrame = -1;

    public bool IsOpen => isOpen;

    void Awake()
    {
        BuildUI();
        EnsureEventSystem();
        canvasGO.SetActive(false);
    }

    void OnDisable()
    {
        if (isOpen) Close();
    }

    // ---------- abrir y cerrar ----------

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        openedFrame = Time.frameCount;
        index = 0;
        canvasGO.SetActive(true);

        // mientras esta abierta, el EventSystem no manda "Submit" al boton que tenia el menu de atras
        if (EventSystem.current != null)
        {
            navWasEnabled = EventSystem.current.sendNavigationEvents;
            EventSystem.current.sendNavigationEvents = false;
        }
        Refresh();
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        GameSettings.Save();
        canvasGO.SetActive(false);

        // se devuelve la navegacion un frame despues, para que el mismo "aceptar" no active el boton de atras
        if (gameObject.activeInHierarchy) StartCoroutine(RestoreNavigation());
        else RestoreNow();
    }

    IEnumerator RestoreNavigation()
    {
        yield return null;
        RestoreNow();
    }

    void RestoreNow()
    {
        if (EventSystem.current != null) EventSystem.current.sendNavigationEvents = navWasEnabled;
    }

    // ---------- entrada ----------

    void Update()
    {
        if (!isOpen) return;
        if (Time.frameCount == openedFrame) return;   // el mismo "aceptar" que la abrio no cuenta

        var kb = Keyboard.current;
        var gp = Gamepad.current;

        bool up = false, down = false, left = false, right = false, ok = false, back = false;

        if (kb != null)
        {
            up = kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame;
            down = kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame;
            left = kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame;
            right = kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame;
            ok = kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.zKey.wasPressedThisFrame;
            back = kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame;
        }
        if (gp != null)
        {
            up |= gp.dpad.up.wasPressedThisFrame || gp.leftStick.up.wasPressedThisFrame;
            down |= gp.dpad.down.wasPressedThisFrame || gp.leftStick.down.wasPressedThisFrame;
            left |= gp.dpad.left.wasPressedThisFrame || gp.leftStick.left.wasPressedThisFrame;
            right |= gp.dpad.right.wasPressedThisFrame || gp.leftStick.right.wasPressedThisFrame;
            ok |= gp.buttonSouth.wasPressedThisFrame;
            back |= gp.buttonEast.wasPressedThisFrame;
        }

        if (up) Move(-1);
        else if (down) Move(1);
        else if (left) Horizontal(-1);
        else if (right) Horizontal(1);
        else if (ok) Submit();
        else if (back) Close();
    }

    void Move(int dir)
    {
        index = (index + dir + rows.Count) % rows.Count;
        Refresh();
        AudioManager.Sfx(AudioManager.Instance.uiMove);
    }

    void Horizontal(int dir)
    {
        var row = rows[index];
        if (row.horizontal == null) return;
        row.horizontal(dir);
        Refresh();
        AudioManager.Sfx(AudioManager.Instance.uiMove);
    }

    void Submit()
    {
        AudioManager.Sfx(AudioManager.Instance.uiClick);
        rows[index].submit?.Invoke();
        if (isOpen) Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            bool sel = i == index;
            r.label.text = r.getText();
            r.label.color = sel ? selectedColor : normalColor;
            r.background.color = sel ? new Color(1f, 1f, 1f, 0.18f) : new Color(0f, 0f, 0f, 0.5f);
        }
    }

    // ---------- construccion de la interfaz ----------

    void BuildUI()
    {
        canvasGO = new GameObject("OptionsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 2000;   // arriba de todo, tambien de la pausa

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // fondo oscuro que tapa los clics del menu de atras
        var dim = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(canvasGO.transform, false);
        var dimRt = (RectTransform)dim.transform;
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;
        dimRt.offsetMin = Vector2.zero;
        dimRt.offsetMax = Vector2.zero;
        dim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        MakeText(canvasGO.transform, "Titulo", "OPCIONES", 100, new Vector2(0f, 300f), new Vector2(1600f, 160f), selectedColor);

        float y = 80f;
        AddRow(canvasGO.transform, y,
            () => "Volumen:  <  " + Mathf.RoundToInt(GameSettings.Volume * 100f) + "%  >",
            () => GameSettings.Volume = GameSettings.Volume >= 0.99f ? 0f : Mathf.Round((GameSettings.Volume + 0.1f) * 10f) / 10f,
            dir => GameSettings.Volume = Mathf.Round((GameSettings.Volume + dir * 0.1f) * 10f) / 10f);
        y -= 110f;
        AddRow(canvasGO.transform, y,
            () => "Pantalla completa:  " + (GameSettings.Fullscreen ? "Si" : "No"),
            () => GameSettings.Fullscreen = !GameSettings.Fullscreen,
            dir => GameSettings.Fullscreen = !GameSettings.Fullscreen);
        y -= 110f;
        AddRow(canvasGO.transform, y, () => "Volver", Close);
    }

    void AddRow(Transform parent, float y, Func<string> getText, Action submit, Action<int> horizontal = null)
    {
        var go = new GameObject("Boton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(900f, 90f);

        var img = go.GetComponent<Image>();
        var row = new Row
        {
            background = img,
            getText = getText,
            submit = submit,
            horizontal = horizontal,
            label = MakeText(go.transform, "Texto", "", 48, Vector2.zero, new Vector2(880f, 90f), normalColor)
        };
        rows.Add(row);

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        btn.onClick.AddListener(() =>
        {
            index = rows.IndexOf(row);
            AudioManager.Sfx(AudioManager.Instance.uiClick);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            row.submit?.Invoke();
            if (isOpen) Refresh();
        });

        var trig = go.GetComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ =>
        {
            index = rows.IndexOf(row);
            Refresh();
        });
        trig.triggers.Add(enter);
    }

    TMP_Text MakeText(Transform parent, string name, string content, int size, Vector2 pos, Vector2 sz, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = sz;

        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = content;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Midline;
        t.color = color;
        t.raycastTarget = false;
        return t;
    }

    static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }
}
