#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// Crea los materiales de Luxury (personaje, decoraciones y suelo con grilla neon) con un clic.
/// IMPORTANTE: este archivo tiene que estar dentro de una carpeta llamada "Editor" (por ejemplo Assets/Editor).
/// Uso: menu Tools > Crear materiales de Luxury.
public static class CreateLuxuryMaterials
{
    // Cambiá esta ruta si querés que queden en otra carpeta
    const string Folder = "Assets/Luxury/Materials";

    [MenuItem("Tools/Crear materiales de Luxury")]
    static void Create()
    {
        EnsureFolder("Assets/Luxury");
        EnsureFolder(Folder);

        //   nombre                  color     brillo  metal  color emision  intensidad
        // --- personaje ---
        Make("Pj_Cuerpo",           "E9E6F5", 0.65f,  0.35f, null,          0f);      // perla
        Make("Pj_Anillos",          "22E0D0", 0.60f,  0.20f, "22E0D0",      1.6f);    // cian neon
        Make("Pj_Hexagono_A",       "FF2A8A", 0.55f,  0.20f, "FF2A8A",      1.4f);    // magenta neon
        Make("Pj_Hexagono_B",       "8A4DFF", 0.55f,  0.20f, "8A4DFF",      1.4f);    // violeta neon

        // --- decoraciones ---
        Make("Deco_Vasija_Cuerpo",  "2A1650", 0.75f,  0.50f, null,          0f);      // violeta muy oscuro
        Make("Deco_Vasija_Borde",   "C7A6FF", 0.80f,  0.80f, null,          0f);      // lavanda metalico
        Make("Deco_Bola_Base",      "FF2A8A", 0.70f,  0.30f, "FF2A8A",      0.8f);    // magenta
        Make("Deco_Bola_Detalle",   "22E0D0", 0.70f,  0.30f, "22E0D0",      1.0f);    // cian

        // --- elementos del nivel ---
        Make("Estrella",            "FFD23F", 0.70f,  0.40f, "FFC21A",      1.8f);    // dorado: lo que se recoge
        Make("Plataforma",          "4C8DFF", 0.55f,  0.20f, "4C8DFF",      0.6f);    // azul electrico: lo seguro
        Make("Obstaculo_Bloque",    "8E1B63", 0.50f,  0.20f, "FF2A8A",      0.7f);    // magenta oscuro
        Make("Pinchos",             "FF3355", 0.60f,  0.20f, "FF3355",      1.6f);    // rojo peligro
        Make("Techo",               "1A1238", 0.50f,  0.30f, "6A3DFF",      0.25f);   // casi negro, apenas violeta

        // --- suelo con grilla ---
        MakeFloor("Suelo_Nivel");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Materiales de Luxury creados en " + Folder);
    }

    static Shader FindShader()
    {
        // URP si el proyecto lo usa; si no, el shader Standard
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        return s != null ? s : Shader.Find("Standard");
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    static void Make(string name, string hex, float smoothness, float metallic, string emissionHex, float emission)
    {
        string path = Folder + "/" + name + ".mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
        {
            Debug.Log(name + " ya existe, no se toca.");
            return;
        }

        var mat = new Material(FindShader()) { name = name };
        Color color = Hex(hex);

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

        if (emissionHex != null && emission > 0f && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            mat.SetColor("_EmissionColor", Hex(emissionHex) * emission);
        }

        AssetDatabase.CreateAsset(mat, path);
    }

    static void MakeFloor(string name)
    {
        string path = Folder + "/" + name + ".mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
        {
            Debug.Log(name + " ya existe, no se toca.");
            return;
        }

        Texture2D grid = MakeGridTexture(Folder + "/Suelo_Grilla.png");

        var mat = new Material(FindShader()) { name = name };
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", Color.white);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.6f);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.6f);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);

        // la grilla se ve en el color y tambien brilla
        if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", grid); mat.SetTextureScale("_BaseMap", new Vector2(0.25f, 0.25f)); }
        if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", grid); mat.SetTextureScale("_MainTex", new Vector2(0.25f, 0.25f)); }

        if (mat.HasProperty("_EmissionMap"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            mat.SetTexture("_EmissionMap", grid);
            mat.SetColor("_EmissionColor", Color.white * 1.2f);
        }

        AssetDatabase.CreateAsset(mat, path);
    }

    // textura de 256x256: fondo azul muy oscuro y una linea cian en el borde de cada celda
    static Texture2D MakeGridTexture(string assetPath)
    {
        const int size = 256;
        const int line = 3;
        Color bg = Hex("0B0720");
        Color ln = Hex("37E6FF");

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, (x < line || y < line) ? ln : bg);
        tex.Apply();

        string full = Application.dataPath + assetPath.Substring("Assets".Length);
        File.WriteAllBytes(full, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(assetPath);
        var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.mipmapEnabled = true;
        importer.anisoLevel = 8;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif
