using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Menu principal (titulo, Jugar, Opciones, Salir) armado enteramente por codigo.
/// No necesita Canvas, paneles ni prefabs: va en UN objeto vacio de la escena del menu.
/// Se maneja con mouse, teclado o joystick. Las opciones usan GameSettings (volumen y pantalla completa).
public class RuntimeTitleMenu : MonoBehaviour
{
    [Header("Escena a cargar al jugar (tiene que estar en Build Profiles)")]
    public string gameSceneName;

    [Header("Aspecto")]
    public string title = "MI JUEGO";
    public Sprite background;                                       // opcional
    public Color backgroundColor = new Color(0.05f, 0.05f, 0.12f, 1f);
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

    GameObject canvasGO, mainPanel, optionsPanel;
    readonly List<Row> mainRows = new List<Row>();
    readonly List<Row> optionRows = new List<Row>();
    List<Row> current;
    int index;
    bool inOptions;

    // ---------- ciclo de vida ----------

    void Awake()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        BuildUI();
        EnsureEventSystem();
    }

    void Start() => ShowMain();

    void Update()
    {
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
        else if (back && inOptions) ShowMain();
    }

    // ---------- acciones ----------

    void Play() => SceneManager.LoadScene(gameSceneName);

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ShowMain()
    {
        inOptions = false;
        GameSettings.Save();
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
        current = mainRows;
        index = 0;
        Refresh();
    }

    void ShowOptions()
    {
        inOptions = true;
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
        current = optionRows;
        index = 0;
        Refresh();
    }

    // ---------- navegacion ----------

    void Move(int dir)
    {
        index = (index + dir + current.Count) % current.Count;
        Refresh();
        AudioManager.Sfx(AudioManager.Instance.uiMove);
    }

    void Horizontal(int dir)
    {
        var row = current[index];
        if (row.horizontal == null) return;
        row.horizontal(dir);
        Refresh();
        AudioManager.Sfx(AudioManager.Instance.uiMove);
    }

    void Submit()
    {
        AudioManager.Sfx(AudioManager.Instance.uiClick);
        current[index].submit?.Invoke();
        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < current.Count; i++)
        {
            var r = current[i];
            bool sel = i == index;
            r.label.text = r.getText();
            r.label.color = sel ? selectedColor : normalColor;
            r.background.color = sel ? new Color(1f, 1f, 1f, 0.18f) : new Color(0f, 0f, 0f, 0.5f);
        }
    }

    // ---------- construccion de la interfaz ----------

    void BuildUI()
    {
        canvasGO = new GameObject("TitleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // fondo (color liso o imagen)
        var bg = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(canvasGO.transform, false);
        var bgRt = (RectTransform)bg.transform;
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        var bgImg = bg.GetComponent<Image>();
        if (background != null) { bgImg.sprite = background; bgImg.color = Color.white; bgImg.preserveAspect = false; }
        else bgImg.color = backgroundColor;

        // menu principal
        mainPanel = MakePanel("PanelPrincipal");
        MakeText(mainPanel.transform, "Titulo", title, 130, new Vector2(0f, 300f), new Vector2(1600f, 200f), selectedColor);

        float y = 80f;
        AddRow(mainPanel.transform, mainRows, y, () => "Jugar", Play); y -= 110f;
        AddRow(mainPanel.transform, mainRows, y, () => "Opciones", ShowOptions); y -= 110f;
        AddRow(mainPanel.transform, mainRows, y, () => "Salir", Quit);

        // opciones
        optionsPanel = MakePanel("PanelOpciones");
        MakeText(optionsPanel.transform, "Titulo", "OPCIONES", 100, new Vector2(0f, 300f), new Vector2(1600f, 160f), selectedColor);

        y = 80f;
        AddRow(optionsPanel.transform, optionRows, y,
            () => "Volumen:  <  " + Mathf.RoundToInt(GameSettings.Volume * 100f) + "%  >",
            () => GameSettings.Volume = GameSettings.Volume >= 0.99f ? 0f : Mathf.Round((GameSettings.Volume + 0.1f) * 10f) / 10f,
            dir => GameSettings.Volume = Mathf.Round((GameSettings.Volume + dir * 0.1f) * 10f) / 10f);
        y -= 110f;
        AddRow(optionsPanel.transform, optionRows, y,
            () => "Pantalla completa:  " + (GameSettings.Fullscreen ? "Si" : "No"),
            () => GameSettings.Fullscreen = !GameSettings.Fullscreen,
            dir => GameSettings.Fullscreen = !GameSettings.Fullscreen);
        y -= 110f;
        AddRow(optionsPanel.transform, optionRows, y, () => "Volver", ShowMain);
    }

    GameObject MakePanel(string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(canvasGO.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }

    void AddRow(Transform parent, List<Row> list, float y, Func<string> getText, Action submit, Action<int> horizontal = null)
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
        list.Add(row);

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        btn.onClick.AddListener(() =>
        {
            current = list;
            index = list.IndexOf(row);
            AudioManager.Sfx(AudioManager.Instance.uiClick);
            // para que el EventSystem no repita el "Submit" del teclado sobre este boton
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            row.submit?.Invoke();
            Refresh();
        });

        var trig = go.GetComponent<EventTrigger>();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ =>
        {
            current = list;
            index = list.IndexOf(row);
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
