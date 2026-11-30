using System.Globalization;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// Lee un TextAsset con el layout por beats y coloca los prefabs en la escena.
/// Se usa en el editor: clic derecho en el componente -> "Construir nivel".
public class LevelBuilder : MonoBehaviour
{
    [Header("Datos")]
    public LevelData level;
    public TextAsset layout;

    [Header("Prefabs (hechos con ProBuilder)")]
    public GameObject spikePrefab;       // pivote en la base, ~1 de ancho x 1 de alto
    public GameObject blockPrefab;       // pivote en la base, 1x1
    public GameObject platformPrefab;    // pivote en la base, 4 de ancho (1 beat), 1 de alto, layer Ground
    public GameObject ceilingPrefab;     // pivote en la base, 4 de ancho (1 beat), trigger, layer Hazard

    [Header("Padres en la jerarquia")]
    public Transform hazardsParent;
    public Transform platformsParent;
    public Transform sectionsParent;

    [Header("Medidas")]
    public float platformStartOffset = 1.5f;   // la plataforma empieza 1.5 u despues del beat de salto
    public float ceilingHeight = 1.6f;         // altura del borde inferior del techo
    public float doubleSpikeSpacing = 1f;

    float U => level.unitsPerBeat;

    [ContextMenu("Construir nivel")]
    public void Build()
    {
        Clear();
        int count = 0;
        foreach (var raw in layout.text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            var p = line.Split(',');

            if (p[0] == "SECTION")
            {
                var go = new GameObject($"Section_{p[2].Trim()}");
                go.transform.SetParent(sectionsParent, false);
                go.transform.position = new Vector3(Parse(p[1]) * U, 0f, 0f);
                continue;
            }

            float beat = Parse(p[0]);
            string type = p[1].Trim();
            int len = p.Length > 2 ? Mathf.RoundToInt(Parse(p[2])) : 1;
            float x = beat * U;

            switch (type)
            {
                case "S":  Place(spikePrefab, hazardsParent, x + U * 0.5f, 0f, $"Spike_{beat}"); break;
                case "SS":
                    Place(spikePrefab, hazardsParent, x + U * 0.5f - doubleSpikeSpacing * 0.5f, 0f, $"Spike_{beat}_A");
                    Place(spikePrefab, hazardsParent, x + U * 0.5f + doubleSpikeSpacing * 0.5f, 0f, $"Spike_{beat}_B");
                    break;
                case "B":  Place(blockPrefab, hazardsParent, x + U * 0.5f, 0f, $"Block_{beat}"); break;
                case "P":
                    for (int i = 0; i < len; i++)
                        Place(platformPrefab, platformsParent, x + platformStartOffset + U * 0.5f + U * i, 0f, $"Platform_{beat}_{i}");
                    break;
                case "C":
                    for (int i = 0; i < len; i++)
                        Place(ceilingPrefab, hazardsParent, x + U * 0.5f + U * i, ceilingHeight, $"Ceiling_{beat}_{i}");
                    break;
                default:
                    Debug.LogWarning($"LevelBuilder: tipo desconocido '{type}' en la linea '{line}'", this);
                    continue;
            }
            count++;
        }
        Debug.Log($"LevelBuilder: {count} elementos creados. Velocidad = {level.Speed:0.###} u/s", this);
    }

    [ContextMenu("Limpiar nivel")]
    public void Clear()
    {
        DestroyChildren(hazardsParent);
        DestroyChildren(platformsParent);
        DestroyChildren(sectionsParent);
    }

    void Place(GameObject prefab, Transform parent, float x, float y, string objName)
    {
        if (prefab == null) { Debug.LogError($"LevelBuilder: falta el prefab para {objName}", this); return; }
        GameObject go;
#if UNITY_EDITOR
        go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
#else
        go = Instantiate(prefab, parent);
#endif
        go.name = objName;
        go.transform.position = new Vector3(x, y, 0f);
    }

    static float Parse(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);

    static void DestroyChildren(Transform t)
    {
        if (t == null) return;
        for (int i = t.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) { Undo.DestroyObjectImmediate(t.GetChild(i).gameObject); continue; }
#endif
            Destroy(t.GetChild(i).gameObject);
        }
    }
}
