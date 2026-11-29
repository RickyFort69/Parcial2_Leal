using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Conductor : MonoBehaviour
{
    public LevelData level;

    public event Action<int> OnBeat;
    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }

    public float SongTime
    {
        get
        {
            if (!IsPlaying) return 0f;
            double now = IsPaused ? pauseStart : AudioSettings.dspTime;
            return (float)(now - dspStart);
        }
    }

    AudioSource source;
    double dspStart;
    double pauseStart;
    int lastBeat = -1;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.clip = level.song;
        source.playOnAwake = false;
    }

    void Start()
    {
        dspStart = AudioSettings.dspTime + level.startDelay;
        source.PlayScheduled(dspStart);
        IsPlaying = true;
    }

    void Update()
    {
        if (!IsPlaying || IsPaused) return;
        float t = SongTime;
        if (t < 0f) return;

        int beat = Mathf.FloorToInt(t / level.SecondsPerBeat);
        if (beat != lastBeat)
        {
            lastBeat = beat;
            OnBeat?.Invoke(beat);
        }
    }

    /// Pausa la musica y congela SongTime. No hace nada durante la cuenta inicial.
    public void Pause()
    {
        if (!IsPlaying || IsPaused || SongTime < 0f) return;
        IsPaused = true;
        pauseStart = AudioSettings.dspTime;
        source.Pause();
    }

    /// Reanuda y corre dspStart para que no se pierda la sincronia.
    public void Resume()
    {
        if (!IsPaused) return;
        dspStart += AudioSettings.dspTime - pauseStart;
        IsPaused = false;
        source.UnPause();
    }

    public void Stop()
    {
        IsPlaying = false;
        IsPaused = false;
        source.Stop();
    }
}
