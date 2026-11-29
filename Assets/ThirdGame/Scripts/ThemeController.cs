using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// Cambia colores, bloom, aberracion cromatica y FOV segun la seccion de la cancion.
public class ThemeController : MonoBehaviour
{
    [Header("Datos")]
    public Conductor conductor;
    public LevelTheme theme;

    [Header("Referencias")]
    public Camera cam;               // Clear Flags / Background Type = Solid Color
    public Light mainLight;
    public Volume volume;            // Global Volume con Bloom y Chromatic Aberration

    [Header("Ajustes")]
    public float blendSpeed = 2f;    // que tan rapido cambia de seccion
    public float pulseDecay = 6f;    // que tan rapido se apaga el golpe del beat
    public float sectionFlash = 1f;  // golpe extra al entrar a una seccion nueva
    public float fovPunch = 1.5f;

    public static Color Primary { get; private set; } = Color.white;
    public static Color Accent { get; private set; } = Color.white;

    Bloom bloom;
    ChromaticAberration chroma;
    ThemeSection current;
    int sectionIndex;
    Color background;
    float bloomNow, pulse, baseFov;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void OnEnable() => conductor.OnBeat += HandleBeat;
    void OnDisable() => conductor.OnBeat -= HandleBeat;

    void Start()
    {
        if (theme == null || theme.sections == null || theme.sections.Length == 0)
        {
            Debug.LogError("ThemeController: falta el LevelTheme o no tiene secciones (usa 'Rellenar con valores de Luxury').", this);
            enabled = false;
            return;
        }

        if (volume != null)
        {
            volume.profile.TryGet(out bloom);
            volume.profile.TryGet(out chroma);
        }

        baseFov = cam.fieldOfView;
        current = theme.sections[0];
        sectionIndex = 0;
        Primary = current.primary;
        Accent = current.accent;
        background = current.background;
        bloomNow = current.bloom;
        foreach (var t in ThemeTint.All) t.Apply(Primary, Accent);
    }

    void HandleBeat(int beat)
    {
        if (current == null) return;

        int idx = theme.IndexForBeat(beat);
        if (idx != sectionIndex)
        {
            sectionIndex = idx;
            current = theme.sections[idx];
            pulse += sectionFlash;
        }
        pulse = Mathf.Max(pulse, current.pulse);
    }

    void Update()
    {
        if (current == null) return;

        float k = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);

        Color p = Color.Lerp(Primary, current.primary, k);
        Color a = Color.Lerp(Accent, current.accent, k);
        bool changed = Differs(p, Primary) || Differs(a, Accent);
        Primary = p;
        Accent = a;
        if (changed)
            foreach (var t in ThemeTint.All) t.Apply(Primary, Accent);

        background = Color.Lerp(background, current.background, k);
        cam.backgroundColor = background;
        RenderSettings.fogColor = background;
        if (mainLight != null) mainLight.color = Color.Lerp(Color.white, Primary, 0.35f);

        pulse = Mathf.Lerp(pulse, 0f, 1f - Mathf.Exp(-pulseDecay * Time.deltaTime));
        bloomNow = Mathf.Lerp(bloomNow, current.bloom, k);

        if (bloom != null)
        {
            bloom.intensity.overrideState = true;
            bloom.intensity.value = bloomNow + pulse * current.bloom * 0.5f;
        }
        if (chroma != null)
        {
            chroma.intensity.overrideState = true;
            chroma.intensity.value = Mathf.Clamp01(pulse * 0.25f);
        }
        if (!cam.orthographic) cam.fieldOfView = baseFov - pulse * fovPunch;
    }

    static bool Differs(Color a, Color b) =>
        Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) > 0.001f;
}
