using UnityEngine;

/// Al morir: oculta el modelo, lanza particulas y sacude la camara.
public class DeathEffect : MonoBehaviour
{
    public PlayerRunner player;
    public GameObject modelToHide;
    public GameObject burstPrefab;          // Particle System (Play On Awake, Stop Action = Destroy)
    public CameraFollowX cameraFollow;
    public float shakeStrength = 0.5f;
    public float shakeDuration = 0.3f;

    void OnEnable() => player.OnDied += Play;
    void OnDisable() => player.OnDied -= Play;

    void Play()
    {
        if (modelToHide != null) modelToHide.SetActive(false);
        if (burstPrefab != null) Instantiate(burstPrefab, player.transform.position, Quaternion.identity);
        if (cameraFollow != null) cameraFollow.Shake(shakeStrength, shakeDuration);
    }
}
