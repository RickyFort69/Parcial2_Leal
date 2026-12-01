using UnityEngine;

/// Musica y SFX del combate. Escucha los eventos del BattleManager, no hay que tocar su codigo.
/// Va en un objeto vacio de la escena de combate.
public class BattleAudio : MonoBehaviour
{
    public BattleManager battle;
    public FFBattleUI ui;          // opcional: para los sonidos del menu de combate

    [Header("Musica")]
    public AudioClip battleMusic;
    public AudioClip victoryMusic;
    public AudioClip defeatMusic;

    [Header("SFX de combate")]
    public AudioClip waveStart;
    public AudioClip waveCleared;
    public AudioClip hit;          // cuando alguien recibe dano
    public AudioClip heal;         // cuando alguien se cura

    [Header("SFX del menu de combate")]
    public AudioClip cursor;
    public AudioClip confirm;
    public AudioClip cancel;
    public AudioClip denied;

    // un ataque a todos los enemigos dispara varios golpes juntos: se limita para que no suene a ruido
    const float MinGap = 0.06f;
    float lastHit;

    void OnEnable()
    {
        if (battle == null) return;
        battle.OnWaveStarted += HandleWaveStarted;
        battle.OnStateChanged += HandleState;
        battle.OnNumber += HandleNumber;

        if (ui != null)
        {
            ui.OnCursorMoved += PlayCursor;
            ui.OnConfirmed += PlayConfirm;
            ui.OnCancelled += PlayCancel;
            ui.OnDenied += PlayDenied;
        }
    }

    void OnDisable()
    {
        if (battle == null) return;
        battle.OnWaveStarted -= HandleWaveStarted;
        battle.OnStateChanged -= HandleState;
        battle.OnNumber -= HandleNumber;

        if (ui != null)
        {
            ui.OnCursorMoved -= PlayCursor;
            ui.OnConfirmed -= PlayConfirm;
            ui.OnCancelled -= PlayCancel;
            ui.OnDenied -= PlayDenied;
        }
    }

    void Start()
    {
        AudioManager.Music(battleMusic);
    }

    void HandleWaveStarted(int wave) => AudioManager.Sfx(waveStart);

    void HandleState(BattleState s)
    {
        switch (s)
        {
            case BattleState.WaveCleared:
                AudioManager.Sfx(waveCleared);
                break;
            case BattleState.Victory:
                AudioManager.Music(victoryMusic, false);
                break;
            case BattleState.Defeat:
                AudioManager.Music(defeatMusic, false);
                break;
        }
    }

    void HandleNumber(Combatant target, int amount, bool isHeal)
    {
        if (Time.unscaledTime - lastHit < MinGap) return;
        lastHit = Time.unscaledTime;
        AudioManager.Sfx(isHeal ? heal : hit);
    }

    // ---------- para conectar con el menu de combate ----------
    // FFBattleUI los dispara por eventos; no hace falta llamarlos a mano.

    public void PlayCursor() => AudioManager.Sfx(cursor);
    public void PlayConfirm() => AudioManager.Sfx(confirm);
    public void PlayCancel() => AudioManager.Sfx(cancel);
    public void PlayDenied() => AudioManager.Sfx(denied);
}
