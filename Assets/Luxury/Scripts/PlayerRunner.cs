using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRunner : MonoBehaviour
{
    [Header("Datos")]
    public LevelData level;
    public Conductor conductor;

    [Header("Salto")]
    public float jumpVelocity = 12f;
    [Tooltip("Calcula la gravedad extra para que cada salto dure EXACTAMENTE 1 beat")]
    public bool syncJumpToBeat = true;
    public float extraGravity = 36.2f;     // se ignora si syncJumpToBeat esta activo
    public float jumpBuffer = 0.1f;        // segundos que se recuerda un click apretado antes de aterrizar
    public bool holdToRepeat = false;      // false = hay que apretar de nuevo en cada salto (mas ritmico)
    public Transform groundCheck;
    public float groundRadius = 0.25f;
    public LayerMask groundMask;

    [Header("Choque contra paredes")]
    public float stuckTime = 0.12f;        // si va mas lento que la mitad de la velocidad este tiempo, muere

    [Header("Visual")]
    public Transform model;
    public float spinSpeed = 360f;

    public event Action OnJumped;
    public event Action OnDied;
    public event Action OnWon;
    public bool IsAlive { get; private set; } = true;
    public bool IsGrounded { get; private set; }

    Rigidbody rb;
    InputAction jumpAction;
    float bufferTimer;
    float stuckTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // salto de exactamente 1 beat: tiempo de vuelo T = 2*v/g  ->  g = 2*v/T
        if (syncJumpToBeat)
            extraGravity = Mathf.Max(0f, 2f * jumpVelocity / level.SecondsPerBeat - Physics.gravity.magnitude);

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/upArrow");
        jumpAction.AddBinding("<Mouse>/leftButton");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");
    }

    void OnEnable() => jumpAction.Enable();
    void OnDisable() => jumpAction.Disable();
    void OnDestroy() => jumpAction.Dispose();

    void Update()
    {
        if (!IsAlive || Time.timeScale == 0f) return;   // en pausa se ignoran los clicks

        if (jumpAction.WasPressedThisFrame() || (holdToRepeat && jumpAction.IsPressed()))
            bufferTimer = jumpBuffer;
        else
            bufferTimer -= Time.deltaTime;

        if (model == null) return;
        if (IsGrounded)
            model.localRotation = Quaternion.Slerp(model.localRotation, SnapToQuarter(model.localRotation), 15f * Time.deltaTime);
        else
            model.Rotate(0f, 0f, -spinSpeed * Time.deltaTime, Space.Self);
    }

    void FixedUpdate()
    {
        if (!IsAlive) return;

        IsGrounded = Physics.CheckSphere(groundCheck.position, groundRadius, groundMask, QueryTriggerInteraction.Ignore);

        bool running = conductor.SongTime >= 0f;
        float speed = running ? level.Speed : 0f;

        Vector3 vel = rb.linearVelocity;

        // detectar choque de frente contra una plataforma/pared
        if (running && conductor.SongTime > 0.5f)
        {
            stuckTimer = vel.x < speed * 0.5f ? stuckTimer + Time.fixedDeltaTime : 0f;
            if (stuckTimer >= stuckTime) { Die(); return; }
        }

        vel.x = speed;

        bool jumped = false;
        if (bufferTimer > 0f && IsGrounded && running)
        {
            vel.y = jumpVelocity;
            bufferTimer = 0f;
            jumped = true;
            OnJumped?.Invoke();
        }

        if (!jumped) vel.y -= extraGravity * Time.fixedDeltaTime;
        rb.linearVelocity = vel;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsAlive) return;

        if (other.gameObject.layer == LayerMask.NameToLayer("Hazard")) Die();
        else if (other.CompareTag("Finish")) Win();
    }

    void Die()
    {
        IsAlive = false;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        OnDied?.Invoke();
    }

    void Win()
    {
        IsAlive = false;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        OnWon?.Invoke();
    }

    static Quaternion SnapToQuarter(Quaternion q)
    {
        float z = Mathf.Round(q.eulerAngles.z / 90f) * 90f;
        return Quaternion.Euler(0f, 0f, z);
    }
}
