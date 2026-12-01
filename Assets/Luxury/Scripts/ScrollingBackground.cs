using UnityEngine;
using UnityEngine.UI;

/// Fondo de imagen que se desplaza. Va en un RawImage de un Canvas "Screen Space - Camera".
/// Con followTarget: se mueve segun la posicion X del jugador (parallax).
/// Sin followTarget: se desplaza solo (ideal para el menu).
[RequireComponent(typeof(RawImage))]
public class ScrollingBackground : MonoBehaviour
{
    public Transform followTarget;
    public float parallax = 0.002f;         // cuanto se corre la imagen por unidad recorrida
    public float autoScrollSpeed = 0.02f;   // solo si no hay followTarget

    [Header("Color segun la seccion de la cancion")]
    public bool tintWithTheme = false;
    [Range(0f, 1f)] public float tintAmount = 0.4f;

    RawImage image;
    Rect baseRect;

    void Awake()
    {
        image = GetComponent<RawImage>();
        baseRect = image.uvRect;
    }

    void Update()
    {
        float x = followTarget != null
            ? followTarget.position.x * parallax
            : Time.unscaledTime * autoScrollSpeed;

        image.uvRect = new Rect(baseRect.x + x, baseRect.y, baseRect.width, baseRect.height);

        if (tintWithTheme)
            image.color = Color.Lerp(Color.white, ThemeController.Primary, tintAmount);
    }
}
