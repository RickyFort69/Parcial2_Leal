using UnityEngine;

/// Pone la musica de la escena al empezar. Un objeto vacio por escena (menu, juego, etc.).
/// Si la escena siguiente usa la misma cancion, no se reinicia.
public class SceneMusic : MonoBehaviour
{
    public AudioClip clip;
    public bool loop = true;

    void Start()
    {
        AudioManager.Music(clip, loop);
    }
}
