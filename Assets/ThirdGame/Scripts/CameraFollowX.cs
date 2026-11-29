using UnityEngine;

public class CameraFollowX : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(5f, 4f, -14f);
    public float smooth = 10f;

    Vector3 basePos;
    float shakeStrength, shakeDuration, shakeTimer;

    void Start() => basePos = transform.position;

    public void Shake(float strength, float duration)
    {
        shakeStrength = strength;
        shakeDuration = duration;
        shakeTimer = duration;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(target.position.x + offset.x, offset.y, offset.z);
        basePos = Vector3.Lerp(basePos, desired, smooth * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            float falloff = Mathf.Clamp01(shakeTimer / shakeDuration);
            shake = Random.insideUnitSphere * (shakeStrength * falloff);
        }
        transform.position = basePos + shake;
    }
}
