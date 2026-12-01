using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Un solo objeto por escena (menu y juego). Se engancha solo a los eventos del juego.
// Si dejas un clip vacio, ese sonido simplemente no suena.
public class TankSfx : MonoBehaviour
{
    [Header("Combate")]
    public AudioClip shot;
    public AudioClip enemyHit;
    public AudioClip enemyDeath;
    public AudioClip playerHurt;

    [Header("Progreso")]
    public AudioClip gemPickup;
    public AudioClip levelUp;
    public AudioClip victory;
    public AudioClip defeat;

    [Header("Interfaz")]
    public AudioClip buttonClick;

    [Header("Volumen")]
    [Range(0f, 1f)] public float masterVolume = 0.8f;
    [Range(0f, 0.3f)] public float pitchVariation = 0.08f;

    AudioSource src;
    readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    PlayerXP xp;
    GameManager game;
    int levelUpFrame = -1;

    void Awake()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.ignoreListenerPause = true;   // que suene tambien con el juego en pausa (menu de pausa)
    }

    void OnEnable()
    {
        TankWeapon.OnFired += OnShot;
        Health.AnyDamaged += OnDamaged;
        Health.AnyDied += OnDied;
    }

    void OnDisable()
    {
        TankWeapon.OnFired -= OnShot;
        Health.AnyDamaged -= OnDamaged;
        Health.AnyDied -= OnDied;
    }

    void Start()
    {
        xp = FindFirstObjectByType<PlayerXP>();
        if (xp != null)
        {
            xp.OnLevelUp += OnLevelUp;
            xp.OnXPChanged += OnXP;
        }

        game = FindFirstObjectByType<GameManager>();
        if (game != null) game.OnStateChanged += OnState;
    }

    void OnDestroy()
    {
        if (xp != null)
        {
            xp.OnLevelUp -= OnLevelUp;
            xp.OnXPChanged -= OnXP;
        }
        if (game != null) game.OnStateChanged -= OnState;
    }

    // ---------- eventos del juego ----------

    void OnShot() => Play(shot, 0.7f, 0.03f);

    void OnDamaged(Health h)
    {
        if (h == null) return;
        if (h.CompareTag("Player")) Play(playerHurt, 1f, 0.3f);
        else Play(enemyHit, 0.6f, 0.06f);
    }

    void OnDied(Health h)
    {
        if (h == null || h.CompareTag("Player")) return;   // la derrota la maneja OnState
        Play(enemyDeath, 1f, 0.05f);
    }

    void OnLevelUp(int level)
    {
        levelUpFrame = Time.frameCount;
        Play(levelUp, 1f, 0f, false);
    }

    void OnXP(int current, int next)
    {
        if (levelUpFrame == Time.frameCount) return;       // al subir de nivel suena solo el de nivel
        Play(gemPickup, 0.6f, 0.04f);
    }

    void OnState(GameState s)
    {
        if (s == GameState.Won) Play(victory, 1f, 0f, false);
        else if (s == GameState.Lost) Play(defeat, 1f, 0f, false);
    }

    // ---------- click en botones (mouse, teclado y joystick) ----------

    void Update()
    {
        if (buttonClick == null) return;
        var es = EventSystem.current;
        if (es == null) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            var data = new PointerEventData(es) { position = Mouse.current.position.ReadValue() };
            hits.Clear();
            es.RaycastAll(data, hits);
            if (hits.Count > 0 && IsClickable(hits[0].gameObject))
                Play(buttonClick, 1f, 0.05f, false);
            return;
        }

        bool submit =
            (Keyboard.current != null && (Keyboard.current.enterKey.wasPressedThisFrame ||
                                          Keyboard.current.numpadEnterKey.wasPressedThisFrame)) ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (submit && IsClickable(es.currentSelectedGameObject))
            Play(buttonClick, 1f, 0.05f, false);
    }

    static bool IsClickable(GameObject go)
    {
        if (go == null) return false;
        var s = go.GetComponentInParent<Selectable>();
        return s != null && s.interactable && (s is Button || s is Toggle);
    }

    // ---------- reproduccion ----------

    void Play(AudioClip clip, float volume = 1f, float cooldown = 0.05f, bool vary = true)
    {
        if (clip == null || src == null) return;

        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(clip, out float last) && now - last < cooldown) return;
        lastPlayed[clip] = now;

        src.pitch = vary ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
        src.PlayOneShot(clip, volume * masterVolume);
    }
}
