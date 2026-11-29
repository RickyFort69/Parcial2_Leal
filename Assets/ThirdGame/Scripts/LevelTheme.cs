using UnityEngine;

[System.Serializable]
public class ThemeSection
{
    public string name;
    public int startBeat;
    public Color primary = Color.white;     // piso, columnas
    public Color accent = Color.white;      // obstaculos (tiene que contrastar con primary)
    public Color background = Color.black;  // fondo y niebla
    [Range(0f, 5f)] public float bloom = 1.5f;
    [Range(0f, 3f)] public float pulse = 0.5f;   // fuerza del golpe en cada beat
}

[CreateAssetMenu(menuName = "Rhythm/Level Theme")]
public class LevelTheme : ScriptableObject
{
    public ThemeSection[] sections;

    public int IndexForBeat(int beat)
    {
        int idx = 0;
        for (int i = 0; i < sections.Length; i++)
            if (beat >= sections[i].startBeat) idx = i;
        return idx;
    }

    [ContextMenu("Rellenar con valores de Luxury")]
    void FillLuxury()
    {
        sections = new[]
        {
            Make("Intro",     0,   0.00f,0.85f,1.00f,  1.00f,0.20f,0.50f,  0.03f,0.05f,0.12f, 1.0f,0.3f),
            Make("Drop A",    32,  0.90f,0.10f,0.80f,  1.00f,0.90f,0.20f,  0.10f,0.02f,0.12f, 2.0f,0.8f),
            Make("Break",     60,  0.60f,0.60f,0.90f,  1.00f,1.00f,1.00f,  0.02f,0.02f,0.05f, 0.6f,0.1f),
            Make("Drop B",    64,  0.10f,1.00f,0.50f,  1.00f,0.20f,0.60f,  0.02f,0.10f,0.08f, 2.2f,1.0f),
            Make("Breakdown", 160, 0.55f,0.40f,1.00f,  1.00f,0.60f,0.20f,  0.05f,0.03f,0.12f, 1.0f,0.2f),
            Make("Drop C",    192, 1.00f,0.20f,0.15f,  0.20f,0.90f,1.00f,  0.12f,0.02f,0.02f, 3.0f,1.3f),
            Make("Outro",     256, 0.30f,0.80f,1.00f,  1.00f,0.80f,0.30f,  0.03f,0.05f,0.12f, 0.8f,0.2f),
        };
    }

    static ThemeSection Make(string n, int beat,
        float pr, float pg, float pb, float ar, float ag, float ab,
        float br, float bg, float bb, float bloom, float pulse) => new ThemeSection
    {
        name = n, startBeat = beat,
        primary = new Color(pr, pg, pb), accent = new Color(ar, ag, ab), background = new Color(br, bg, bb),
        bloom = bloom, pulse = pulse
    };
}
