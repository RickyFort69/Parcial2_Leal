using UnityEngine;
using UnityEngine.InputSystem;

public class TankWeapon : MonoBehaviour
{
    [Header("Referencias")]
    public Transform turret;          // la torreta (tu objeto Gun)
    public Transform firePoint;       // objeto vacío en la punta del cañón
    public Projectile projectilePrefab;
    public static event System.Action OnFired;

    [Header("Stats")]
    public float fireRate = 2f;           // disparos por segundo (attack speed)
    public float damage = 10f;
    public float projectileSpeed = 18f;
    public float range = 12f;
    public float turretTurnSpeed = 720f;  // grados por segundo
    public int projectileCount = 1;
    public int pierce = 0;
    public float spreadAngle = 12f; // grados entre proyectiles
    float nextFireTime;
    Camera cam;

    void Start() => cam = Camera.main;

    bool usingGamepad;   // true cuando el ultimo que apunto fue el joystick

    void Update()
    {
        if (Time.timeScale == 0f) return;              // pausa / menu de mejoras
        if (cam == null) return;

        var mouse = Mouse.current;
        var pad = Gamepad.current;
        bool shoot = false;

        if (pad != null)
        {
            Vector2 stick = pad.rightStick.ReadValue();
            if (stick.sqrMagnitude > 0.16f)
            {
                usingGamepad = true;
                AimWithStick(stick);
            }
            // gatillo derecho (RT / R2) o boton R1 / RB
            if (pad.rightTrigger.ReadValue() > 0.4f || pad.rightShoulder.isPressed)
            {
                usingGamepad = true;
                shoot = true;
            }
        }

        if (mouse != null)
        {
            // si se mueve el mouse o se hace clic, vuelve a apuntar con el mouse
            if (mouse.delta.ReadValue().sqrMagnitude > 0.5f || mouse.leftButton.wasPressedThisFrame)
                usingGamepad = false;

            if (!usingGamepad) AimAtMouse();
            if (mouse.leftButton.isPressed) shoot = true;
        }

        if (shoot) TryShoot();
    }

    void AimWithStick(Vector2 stick)
    {
        // "arriba" del stick = arriba en la pantalla, sin importar como este inclinada la camara
        Vector3 up = cam.transform.up;
        Vector3 right = cam.transform.right;
        up.y = 0f;
        right.y = 0f;
        if (up.sqrMagnitude < 0.001f || right.sqrMagnitude < 0.001f) return;

        Vector3 dir = right.normalized * stick.x + up.normalized * stick.y;
        if (dir.sqrMagnitude < 0.01f) return;

        turret.rotation = Quaternion.RotateTowards(
            turret.rotation, Quaternion.LookRotation(dir), turretTurnSpeed * Time.deltaTime);
    }

    void AimAtMouse()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane ground = new Plane(Vector3.up, new Vector3(0f, firePoint.position.y, 0f));
        if (!ground.Raycast(ray, out float dist)) return;

        Vector3 dir = ray.GetPoint(dist) - turret.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        turret.rotation = Quaternion.RotateTowards(
            turret.rotation, Quaternion.LookRotation(dir), turretTurnSpeed * Time.deltaTime);
    }

    void TryShoot()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + 1f / fireRate;
        OnFired?.Invoke();

        Vector3 dir = turret.forward;
        dir.y = 0f;
        dir.Normalize();
        Quaternion baseRot = Quaternion.LookRotation(dir);

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = (i - (projectileCount - 1) / 2f) * spreadAngle;
            Quaternion rot = baseRot * Quaternion.Euler(0f, angle, 0f);
            var p = Instantiate(projectilePrefab, firePoint.position, rot);
            p.Init(damage, projectileSpeed, range / projectileSpeed, pierce);
        }
    }
}