using UnityEngine;

/// Hace "latir" un objeto en cada beat. Sirve en prefabs: busca el Conductor solo.
public class BeatPulse : MonoBehaviour
{
    public Conductor conductor;
    public float pulseScale = 1.15f;
    public float returnSpeed = 8f;

    Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
        if (conductor == null) conductor = FindFirstObjectByType<Conductor>();
    }

    void OnEnable()
    {
        if (conductor != null) conductor.OnBeat += Pulse;
    }

    void OnDisable()
    {
        if (conductor != null) conductor.OnBeat -= Pulse;
    }

    void Pulse(int beat) => transform.localScale = baseScale * pulseScale;

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale, returnSpeed * Time.deltaTime);
    }
}
