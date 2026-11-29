using System.Collections.Generic;
using UnityEngine;

/// Pone a un objeto (y sus hijos) el color de la seccion actual. Usa MaterialPropertyBlock,
/// asi que no se modifican los materiales. El material tiene que ser URP/Lit con Emission activada.
public class ThemeTint : MonoBehaviour
{
    public enum Role { Primary, Accent }

    public static readonly List<ThemeTint> All = new List<ThemeTint>();

    public Role role = Role.Primary;
    [Range(0f, 1f)] public float brightness = 1f;
    public float emission = 1.5f;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    Renderer[] renderers;
    MaterialPropertyBlock block;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        All.Add(this);
        Apply(ThemeController.Primary, ThemeController.Accent);
    }

    void OnDisable() => All.Remove(this);

    public void Apply(Color primary, Color accent)
    {
        Color c = (role == Role.Primary ? primary : accent) * brightness;
        c.a = 1f;
        foreach (var r in renderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor(BaseColor, c);
            block.SetColor(EmissionColor, c * emission);
            r.SetPropertyBlock(block);
        }
    }
}
