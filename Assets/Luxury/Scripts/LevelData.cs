using UnityEngine;

[CreateAssetMenu(menuName = "Rhythm/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Identidad")]
    public string levelName = "Nivel 1";
    public string sceneName = "Level_Luxury";   // debe estar en Build Settings
    [Range(1, 5)] public int difficulty = 3;
    public Sprite thumbnail;

    [Header("Musica")]
    public AudioClip song;
    public float bpm = 115f;
    public float unitsPerBeat = 4f;   // metros que recorre el jugador por beat
    public float startDelay = 1.5f;   // segundos antes de arrancar

    public float SecondsPerBeat => 60f / bpm;
    public float Speed => unitsPerBeat * bpm / 60f;
}
