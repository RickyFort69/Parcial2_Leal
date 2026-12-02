using UnityEngine;

/// Pone un Quad detras de todo y lo agranda para que cubra siempre la pantalla,
/// sin importar la resolucion (16:9, 16:10, 21:9...). Va en el objeto Quad del fondo.
[ExecuteAlways]
public class FitQuadToCamera : MonoBehaviour
{
    public Camera cam;                      // vacio = Main Camera
    [Tooltip("Distancia desde la camara. Tiene que ser MAYOR que la de los personajes")]
    public float distance = 20f;
    [Tooltip("Ancho / alto de la imagen (16:9 = 1.78). Con 0 se estira a la pantalla.")]
    public float imageAspect = 1.78f;
    public float margin = 1.02f;            // un poquito de sobra para que no se vea el borde

    void LateUpdate() => Fit();

    void Fit()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        float h = cam.orthographic
            ? cam.orthographicSize * 2f
            : 2f * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float w = h * cam.aspect;

        // "cover": mantiene la proporcion de la imagen y llena la pantalla
        if (imageAspect > 0f)
        {
            if (w / h > imageAspect) h = w / imageAspect;
            else w = h * imageAspect;
        }

        var t = cam.transform;
        transform.SetPositionAndRotation(t.position + t.forward * distance, t.rotation);
        transform.localScale = new Vector3(w * margin, h * margin, 1f);
    }
}
