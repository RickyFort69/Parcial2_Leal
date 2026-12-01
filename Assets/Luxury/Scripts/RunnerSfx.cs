using UnityEngine;

/// Efectos de sonido del runner: salto, muerte, victoria y click de botones.
/// En el menu se puede usar sin Player (solo el click).
[RequireComponent(typeof(AudioSource))]
public class RunnerSfx : MonoBehaviour
{
    public PlayerRunner player;
    public AudioClip jump, death, win, click;
    [Range(0f, 1f)] public float volume = 0.8f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    void OnEnable()
    {
        if (player == null) return;
        player.OnJumped += PlayJump;
        player.OnDied += PlayDeath;
        player.OnWon += PlayWin;
    }

    void OnDisable()
    {
        if (player == null) return;
        player.OnJumped -= PlayJump;
        player.OnDied -= PlayDeath;
        player.OnWon -= PlayWin;
    }

    void PlayJump() => Play(jump);
    void PlayDeath() => Play(death);
    void PlayWin() => Play(win);

    /// Para el OnClick de los botones.
    public void PlayClick() => Play(click);

    void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}
