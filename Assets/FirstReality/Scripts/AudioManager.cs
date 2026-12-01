using System.Collections;
using UnityEngine;

/// Musica y efectos de sonido para cualquier juego del proyecto.
/// No hace falta ponerlo a mano: la primera vez que algun script lo usa se crea solo
/// y sobrevive entre escenas (la musica del menu pasa suave a la del juego).
/// El volumen general lo controla GameSettings (AudioListener.volume), asi que el slider de opciones afecta todo.
public class AudioManager : MonoBehaviour
{
    static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<AudioManager>();
                if (instance == null)
                    instance = new GameObject("AudioManager").AddComponent<AudioManager>();
            }
            return instance;
        }
    }

    [Header("Volumenes (relativos al slider de opciones)")]
    [Range(0f, 1f)] public float musicVolume = 0.6f;
    [Range(0f, 1f)] public float sfxVolume = 0.9f;
    public float fadeTime = 1f;

    [Header("Sonidos de interfaz (opcional, los usa UiClickSfx)")]
    public AudioClip uiClick;
    public AudioClip uiMove;

    AudioSource music;
    AudioSource sfx;
    Coroutine fadeRoutine;

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;
        music.spatialBlend = 0f;
        music.volume = 0f;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;
        // los sonidos de interfaz tienen que sonar tambien con el juego en pausa
        sfx.ignoreListenerPause = true;
    }

    // ---------- atajos estaticos ----------

    public static void Music(AudioClip clip, bool loop = true) => Instance.PlayMusic(clip, loop);
    public static void Sfx(AudioClip clip, float volume = 1f) => Instance.PlaySfx(clip, volume);
    public static void Silence() => Instance.StopMusic();

    // ---------- musica ----------

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (clip == null) { StopMusic(); return; }
        // si ya esta sonando esa cancion no la reinicia
        if (music.clip == clip && music.isPlaying) return;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(SwapMusic(clip, loop));
    }

    public void StopMusic()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeOutAndStop());
    }

    IEnumerator SwapMusic(AudioClip clip, bool loop)
    {
        // baja la anterior
        if (music.isPlaying)
            yield return FadeTo(0f, fadeTime * 0.5f);

        music.clip = clip;
        music.loop = loop;
        music.Play();

        // sube la nueva
        yield return FadeTo(musicVolume, fadeTime * 0.5f);
        fadeRoutine = null;
    }

    IEnumerator FadeOutAndStop()
    {
        yield return FadeTo(0f, fadeTime * 0.5f);
        music.Stop();
        music.clip = null;
        fadeRoutine = null;
    }

    // usa tiempo "real" para que el fundido funcione aunque Time.timeScale sea 0
    IEnumerator FadeTo(float target, float time)
    {
        float start = music.volume;
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            music.volume = Mathf.Lerp(start, target, time <= 0f ? 1f : t / time);
            yield return null;
        }
        music.volume = target;
    }

    // ---------- efectos ----------

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        sfx.PlayOneShot(clip, sfxVolume * volume);
    }
}
