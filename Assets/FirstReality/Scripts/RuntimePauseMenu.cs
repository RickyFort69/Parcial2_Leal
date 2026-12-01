using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Menu de pausa y opciones armado enteramente por codigo (sin prefabs ni paneles en la escena).
/// Esc / P / Start para abrir y cerrar. Se maneja con mouse, teclado o joystick.
/// Va en UN objeto vacio de la escena. Reemplaza a GamePause: no uses los dos a la vez.
public class RuntimePauseMenu : MonoBehaviour
{
    [Header("Escena del menu principal (vacio = sin boton de menu)")]
    public string menuSceneName;

    [Header("Opcional: no deja pausar cuando termino el combate")]
    public BattleManager battle;

    public bool blocked;

    [Header("Colores")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.9f, 0.3f);

    public bool IsPaused { get; private set; }

    class Row
    {
        public Image background;
        public TMP_Text label;
        public Func<string> getText;
        public Action submit;
        public Action<int> horizontal;
    }

    GameObject canvasGO;
    GameObject mainPanel, optionsPanel;
    readonly List<Row> mainRows = new List<Row>();
    readonly List<Row> optionRows = new List<Row>();
    List<Row> current;
    int index;
    bool inOptions;
    InputAction pauseAction;

    // ---------- ciclo de vida ----------

    void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Keyboard>/p");
        pauseAction.AddBinding("<Gamepad>/start");

        BuildUI();
        EnsureEventSystem();
        canvasGO.SetActive(false);
    }

    void OnEnable() => pauseAction.Enable();
    void OnDisable() => pauseAction.Disable();

    void OnDestroy()
    {
        pauseAction.Dispose();
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            if (inOptions) ShowMain();
            else if (IsPaused) Resume();
            else Pause();
            return;
        }

        if (!IsPaused) return;
        HandleInput();
    }

    // ---------- pausa ----------

    public void Pause()
    {
        if (IsPaused || blocked) return;
        if (battle != null && (battle.State == BattleState.Victory || battle.State == BattleState.Defeat)) return;

        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        canvasGO.SetActive(true);
        ShowMain();
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        GameSettings.Save();
        canvasGO.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(menuSceneName);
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

    // ---------- entrada (teclado, joystick) ----------

    void HandleInput()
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
            back = kb.backspaceKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame;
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
        else if (back)
        {
            if (inOptions) ShowMain(); else Resume();
        }
    }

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
        var row = current[index];
        AudioManager.Sfx(AudioManager.Instance.uiClick);
        row.submit?.Invoke();
        if (IsPaused) Refresh();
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
        canvasGO = new GameObject("PauseCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;   // arriba de todo

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // fondo oscuro que tambien tapa los clics del juego
        var dim = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(canvasGO.transform, false);
        var dimRt = (RectTransform)dim.transform;
        dimRt.anchorMin = Vector2.zero;
        dimRt.anchorMax = Vector2.one;
        dimRt.offsetMin = Vector2.zero;
        dimRt.offsetMax = Vector2.zero;
        dim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        // panel principal
        mainPanel = MakePanel("PanelPausa");
        MakeText(mainPanel.transform, "Titulo", "PAUSA", 100, new Vector2(0f, 330f), new Vector2(1000f, 140f), selectedColor);

        float y = 130f;
        AddRow(mainPanel.transform, mainRows, y, () => "Reanudar", Resume); y -= 110f;
        AddRow(mainPanel.transform, mainRows, y, () => "Opciones", ShowOptions); y -= 110f;
        AddRow(mainPanel.transform, mainRows, y, () => "Reiniciar", Restart); y -= 110f;
        if (!string.IsNullOrEmpty(menuSceneName))
            AddRow(mainPanel.transform, mainRows, y, () => "Menu principal", GoToMenu);

        // panel de opciones
        optionsPanel = MakePanel("PanelOpciones");
        MakeText(optionsPanel.transform, "Titulo", "OPCIONES", 100, new Vector2(0f, 330f), new Vector2(1000f, 140f), selectedColor);

        y = 130f;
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

        // mouse: clic y pasar por encima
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
            if (IsPaused) Refresh();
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
