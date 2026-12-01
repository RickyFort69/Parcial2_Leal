using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// Reparte prefabs decorativos (tuyos) a lo largo del nivel, detras del camino.
/// Clic derecho en el componente -> "Decorar nivel". Con la misma seed siempre sale igual.
public class DecorationScatter : MonoBehaviour
{
    [Header("Datos")]
    public Transform parent;                 // objeto "Decoration" de la jerarquia
    public GameObject[] prefabs;             // decoraciones SIN collider

    [Header("Recorrido (en unidades)")]
    public float startX = 10f;
    public float endX = 1136f;
    public Vector2 spacing = new Vector2(6f, 14f);   // distancia entre decoraciones (min, max)

    [Header("Posicion")]
    public Vector2 depth = new Vector2(8f, 30f);     // Z: cuanto mas atras del camino
    public Vector2 height = new Vector2(-2f, 0f);    // Y: negativo = "sale desde abajo"
    public Vector2 scale = new Vector2(0.8f, 2f);
    public bool randomYaw = true;

    [Header("Aleatoriedad")]
    public int seed = 1234;

    System.Random rng;
    float R(Vector2 r) => r.x + (float)rng.NextDouble() * (r.y - r.x);

    [ContextMenu("Decorar nivel")]
    public void Scatter()
    {
        if (prefabs == null || prefabs.Length == 0 || parent == null)
        {
            Debug.LogError("DecorationScatter: falta el padre o la lista de prefabs.", this);
            return;
        }

        Clear();
        rng = new System.Random(seed);

        int count = 0;
        float x = startX;
        while (x < endX)
        {
            var prefab = prefabs[rng.Next(prefabs.Length)];
            if (prefab != null)
            {
                GameObject go;
#if UNITY_EDITOR
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                Undo.RegisterCreatedObjectUndo(go, "Decorar nivel");
#else
                go = Instantiate(prefab, parent);
#endif
                go.name = $"{prefab.name}_{count:000}";
                go.transform.position = new Vector3(x, R(height), R(depth));
                float s = R(scale);
                go.transform.localScale = Vector3.one * s;
                if (randomYaw) go.transform.rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);
                count++;
            }
            x += R(spacing);
        }
        Debug.Log($"DecorationScatter: {count} decoraciones creadas.", this);
    }

    [ContextMenu("Limpiar decoracion")]
    public void Clear()
    {
        if (parent == null) return;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) { Undo.DestroyObjectImmediate(parent.GetChild(i).gameObject); continue; }
#endif
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
